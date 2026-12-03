Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Diagnostics
Imports System.Threading
Imports System.Threading.Tasks
Imports Microsoft.AspNetCore.SignalR.Client

' Keep one instance for the online login. Await StopAsync before changing login/store.
Public NotInheritable Class StockSignalClient
    Private ReadOnly _hub As HubConnection
    Private ReadOnly _account As String
    Private ReadOnly _refresh As Action
    Private ReadOnly _stop As New CancellationTokenSource()
    Private ReadOnly _pending As New SemaphoreSlim(0, 1)
    Private ReadOnly _gate As New Object()
    Private ReadOnly _subscription As IDisposable
    Private ReadOnly _listener As Task
    Private ReadOnly _worker As Task
    Private _shutdown As Task

    Private ReadOnly _sqliteSubscription As IDisposable
    Private ReadOnly _executeSqlite As Action(Of String)
    ' apiRoot is the assigned POS API origin (no /api suffix).
    ' refreshStock runs on a worker thread and should throw if the sync fails.
    'Public Sub New(apiRoot As String, accessKey As String, regAcNo As String, refreshStock As Action)

    '    If String.IsNullOrWhiteSpace(accessKey) Then Throw New ArgumentException(NameOf(accessKey))
    '    If String.IsNullOrWhiteSpace(regAcNo) Then Throw New ArgumentException(NameOf(regAcNo))
    '    If refreshStock Is Nothing Then Throw New ArgumentNullException(NameOf(refreshStock))
    '    Try
    '        _account = regAcNo.Trim()
    '        _refresh = refreshStock
    '        Dim hubUrl As New Uri(New Uri(apiRoot, UriKind.Absolute), "/hubs/stock")
    '        _hub = New HubConnectionBuilder().WithUrl(
    '            hubUrl, Sub(options) options.Headers("X-Zaythe-Access-Key") = accessKey).Build()
    '        _subscription = _hub.[On](Of String)("getStockChanges", AddressOf OnStockChanged)

    '        Dim token = _stop.Token
    '        _worker = Task.Run(Function() RefreshLoopAsync(token))
    '        _listener = Task.Run(Function() ListenAsync(token))
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Public Sub New(apiRoot As String, accessKey As String, regAcNo As String, refreshStock As Action, executeSqlite As Action(Of String))
        If String.IsNullOrWhiteSpace(accessKey) Then Throw New ArgumentException(NameOf(accessKey))
        If String.IsNullOrWhiteSpace(regAcNo) Then Throw New ArgumentException(NameOf(regAcNo))
        If refreshStock Is Nothing Then Throw New ArgumentNullException(NameOf(refreshStock))
        If executeSqlite Is Nothing Then Throw New ArgumentNullException(NameOf(executeSqlite))
        Try
            _account = regAcNo.Trim()
            _refresh = refreshStock
            _executeSqlite = executeSqlite

            Dim hubUrl As New Uri(New Uri(apiRoot, UriKind.Absolute), "/hubs/stock")
            _hub = New HubConnectionBuilder().WithUrl(hubUrl, Sub(options) options.Headers("X-Zaythe-Access-Key") = accessKey).Build()

            ' Stock Changes
            _subscription = _hub.[On](Of String)("getStockChanges", AddressOf OnStockChanged)
            ' Common SQLite Command
            _sqliteSubscription = _hub.[On](Of String, String, String)("SQLiteCommand", AddressOf OnSqliteCommand)
            Dim token = _stop.Token
            _worker = Task.Run(Function() RefreshLoopAsync(token))
            _listener = Task.Run(Function() ListenAsync(token))

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub OnSqliteCommand(senderRegAcNo As String, title As String, message As String)
        If _stop.IsCancellationRequested Then Return
        If String.IsNullOrWhiteSpace(senderRegAcNo) Then Return
        If String.IsNullOrWhiteSpace(message) Then Return
        'If String.Equals(senderRegAcNo.Trim(), _account, StringComparison.Ordinal) Then Return 
        ' Ignore commands from the same account
        Try
            _executeSqlite.Invoke(message)
        Catch ex As Exception
            Trace.TraceWarning("SQLiteCommand [{0}] Error: {1}", title, ex.Message)
        End Try
    End Sub

    Private Sub OnStockChanged(senderRegAcNo As String)
        If Not String.Equals(If(senderRegAcNo, "").Trim(), _account, StringComparison.Ordinal) Then
            RequestRefresh()
        End If
    End Sub

    Private Sub RequestRefresh()
        SyncLock _gate
            If Not _stop.IsCancellationRequested AndAlso _pending.CurrentCount = 0 Then
                _pending.Release()
            End If
        End SyncLock
    End Sub

    Private Async Function ListenAsync(token As CancellationToken) As Task
        Try
            Do
                token.ThrowIfCancellationRequested()
                Dim closed As New TaskCompletionSource(Of Boolean)(TaskCreationOptions.RunContinuationsAsynchronously)
                Dim onClosed As Func(Of Exception, Task) =
                    Function(reason)
                        closed.TrySetResult(True)
                        Return Task.CompletedTask
                    End Function
                AddHandler _hub.Closed, onClosed
                Try
                    Using registration = token.Register(Sub() closed.TrySetCanceled())
                        Await _hub.StartAsync(token).ConfigureAwait(False)
                        ' Catch up on commits made before connection or during an outage.
                        RequestRefresh()
                        Await closed.Task.ConfigureAwait(False)
                    End Using
                Catch ex As Exception
                    If token.IsCancellationRequested Then Return
                    Trace.TraceWarning("Stock hub connection: {0}", ex.Message)
                Finally
                    RemoveHandler _hub.Closed, onClosed
                End Try
                ' Retry the connection only. A healthy connection waits for a push.
                Await Task.Delay(TimeSpan.FromSeconds(15), token).ConfigureAwait(False)
            Loop
        Catch ex As OperationCanceledException When token.IsCancellationRequested
            Return
        End Try
    End Function

    Private Async Function RefreshLoopAsync(token As CancellationToken) As Task
        Try
            Do
                Await _pending.WaitAsync(token).ConfigureAwait(False)
                token.ThrowIfCancellationRequested()
                Dim failed As Boolean = False
                Try
                    _refresh.Invoke()
                Catch ex As Exception
                    Trace.TraceWarning("Stock cache sync: {0}", ex.Message)
                    failed = True
                End Try
                If failed Then
                    Await Task.Delay(TimeSpan.FromSeconds(15), token).ConfigureAwait(False)
                    RequestRefresh()
                End If
            Loop
        Catch ex As OperationCanceledException When token.IsCancellationRequested
            Return
        End Try
    End Function

    Public Function StopAsync() As Task
        SyncLock _gate
            If _shutdown Is Nothing Then _shutdown = StopCoreAsync()
            Return _shutdown
        End SyncLock
    End Function

    Private Async Function StopCoreAsync() As Task
        _stop.Cancel()
        _subscription.Dispose()
        _sqliteSubscription.Dispose()
        Dim failure As Exception = Nothing
        Try
            Await Task.WhenAll(_listener, _worker).ConfigureAwait(False)
        Catch ex As Exception
            failure = ex
        End Try
        Try
            Await _hub.DisposeAsync().AsTask().ConfigureAwait(False)
        Finally
            _pending.Dispose()
            _stop.Dispose()
        End Try
        If failure IsNot Nothing Then Throw New InvalidOperationException("Stock listener stopped unexpectedly.", failure)
    End Function
End Class
