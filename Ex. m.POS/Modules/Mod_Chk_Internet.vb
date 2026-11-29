Imports System.Net.Http
Imports System.Threading.Tasks

Module Mod_Chk_Internet

    Private ReadOnly Client As New HttpClient() With {
        .Timeout = TimeSpan.FromSeconds(5)
    }

    ' အရင်က ခေါ်ထားတဲ့နေရာတွေအတွက်
    Public Function IsConnectedToInternet() As Boolean
        Return IsConnectedToInternetAsync().GetAwaiter().GetResult()
    End Function

    ' Timer နဲ့ Button Click မှာ Await နဲ့ ခေါ်ဖို့
    Public Async Function IsConnectedToInternetAsync() As Task(Of Boolean)
        Const checkUrl As String = "http://www.msftconnecttest.com/connecttest.txt"
        Try
            Dim reply As String = Await Client.GetStringAsync(checkUrl).ConfigureAwait(False)
            Return String.Equals(reply.Trim(), "Microsoft Connect Test", StringComparison.Ordinal)
        Catch ex As HttpRequestException
            Return False
        Catch ex As OperationCanceledException
            Return False
        End Try
    End Function
End Module
'Imports System.Net.NetworkInformation
'Imports System.Net.Sockets
'Imports System.Threading.Tasks

'Module Mod_Chk_Internet

'    ' SrvAddress မှာ သုံးထားတဲ့ service ရဲ့ တကယ့် TCP port ကို ထည့်ပါ
'    Private Const ServerPort As Integer = 443
'    Private Const TimeoutMs As Integer = 3000

'    ' အရင်က ခေါ်ထားတဲ့နေရာတွေအတွက်
'    Public Function IsConnectedToInternet() As Boolean
'        Return IsConnectedToInternetAsync().GetAwaiter().GetResult()
'    End Function

'    ' Timer / Button Click စတဲ့ UI event တွေအတွက်
'    Public Async Function IsConnectedToInternetAsync() As Task(Of Boolean)
'        Dim host As String = SrvIPAddress
'        Dim port As Integer = ServerPort

'        If String.IsNullOrWhiteSpace(host) Then
'            host = "www.google.com"
'            port = 443
'        End If

'        Try
'            If Not NetworkInterface.GetIsNetworkAvailable() Then Return False

'            Using client As New TcpClient()
'                Dim checkTask As Task(Of Boolean) =
'                    TryConnectAsync(client, host.Trim(), port)

'                Dim completed As Task =
'                    Await Task.WhenAny(checkTask, Task.Delay(TimeoutMs)).
'                        ConfigureAwait(False)

'                If completed Is checkTask Then
'                    Return Await checkTask.ConfigureAwait(False)
'                End If

'                Return False
'            End Using

'        Catch ex As NetworkInformationException
'            Return False
'        Catch ex As SocketException
'            Return False
'        End Try
'    End Function

'    Private Async Function TryConnectAsync(client As TcpClient,
'                                           host As String,
'                                           port As Integer) As Task(Of Boolean)
'        Try
'            Await client.ConnectAsync(host, port).ConfigureAwait(False)
'            Return True
'        Catch ex As SocketException
'            Return False
'        Catch ex As ObjectDisposedException
'            ' Timeout ဖြစ်လို့ Using က client ကို ပိတ်ပြီးသား
'            Return False
'        Catch ex As ArgumentException
'            Return False
'        End Try
'    End Function

'End Module
'Imports System.Net

'Module Mod_Chk_Internet
'    Public Function IsConnectedToInternet() As Boolean
'        Try
'            If My.Computer.Network.IsAvailable Then

'                Try
'                    Dim chkIp As String = "www.google.com" ' LoginConn.DataSource "150.95.88.102" '
'                    If SrvAddress <> "" Then chkIp = SrvAddress
'                    Dim IPHost As IPHostEntry = Dns.GetHostEntry(chkIp) '"www.google.com") '150.95.90.22
'                    Return True
'                Catch ex As Exception
'                    Return reCheckIp()
'                End Try
'            Else
'                Return False
'            End If
'        Catch ex As Exception
'            MsgBox("er. " & ex.Message)
'        End Try

'    End Function

'    Private Function reCheckIp() As Boolean
'        Try
'            Dim chkIp As String = "www.google.com"
'            If SrvAddress <> "" Then chkIp = SrvAddress
'            Dim addresses As IPAddress() = Dns.GetHostAddresses(chkIp)
'            If addresses.Length > 0 Then
'                Return True
'            Else
'                Return False
'            End If
'        Catch ex As Exception
'            Return False
'        End Try
'    End Function
'End Module
