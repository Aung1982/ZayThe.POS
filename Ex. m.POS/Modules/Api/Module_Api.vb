Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SQLite
Imports System.Net.Http
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Module Module_Api

    ' The existing Control route is the source of HttpPrefix, DbName and RegKey.
    ' Only explicitly known legacy POS hosts use the old login endpoint.
    'Private ReadOnly LegacyPosHosts As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
    '    "api.zaythe.shop"
    '}

    Private NotInheritable Class PosSessionState
        Public ReadOnly BaseUri As Uri
        Public ReadOnly Key As String
        Public Sub New(baseUri As Uri, key As String)
            Me.BaseUri = baseUri
            Me.Key = key
        End Sub
    End Class

    Private ReadOnly SessionLock As New Object()
    Private CurrentSession As PosSessionState
    Private SessionExpired As Boolean

    ' Reuse connections. Do not follow redirects for credentials/session keys.
    Private ReadOnly SecureClient As New HttpClient(New HttpClientHandler With {
        .AllowAutoRedirect = False, .UseCookies = False
    }) With {.Timeout = Timeout.InfiniteTimeSpan}

    ' Keep redirect behaviour for existing non-session calls, e.g. Control API.
    Private ReadOnly LegacyClient As New HttpClient(New HttpClientHandler With {
        .AllowAutoRedirect = True, .UseCookies = False
    }) With {.Timeout = Timeout.InfiniteTimeSpan}

    Public ReadOnly Property ApiAccessKey As String
        Get
            SyncLock SessionLock
                Return If(CurrentSession Is Nothing, "", CurrentSession.Key)
            End SyncLock
        End Get
    End Property

    Public ReadOnly Property ApiSessionExpired As Boolean
        Get
            SyncLock SessionLock
                Return SessionExpired
            End SyncLock
        End Get
    End Property

    Public Sub ClearApiSession()
        SyncLock SessionLock
            CurrentSession = Nothing
            SessionExpired = False
        End SyncLock
    End Sub
    '===============
    Private ReadOnly SplashClient As New HttpClient() With {
    .Timeout = TimeSpan.FromSeconds(150)
}
    Public Async Function Get_SpleshData_JsonAsync(ByVal dbName As String, ByVal rkey As String, Optional ByVal cancellationToken As CancellationToken = Nothing) As Task(Of String)

        Dim fullUrl As String =
        HttpPrefix.TrimEnd("/"c) &
        "/api/Updated/Get_SpleshData_Json/" &
        Uri.EscapeDataString(dbName.Trim()) & "/" &
        Uri.EscapeDataString(rkey.Trim())

        Dim target As Uri = BusinessUri(fullUrl)
        'Client.DefaultRequestHeaders.Add("X-Zaythe-Access-Key", SessionFor(target).Key)

        If String.IsNullOrWhiteSpace(SessionFor(target).Key) Then
            Throw New InvalidOperationException("Access Key မရှိပါ။")
        End If
        Using request As New HttpRequestMessage(HttpMethod.Get, fullUrl)
            request.Headers.Add("X-Zaythe-Access-Key", SessionFor(target).Key)
            request.Headers.Accept.ParseAdd("application/json")
            Using response As HttpResponseMessage = Await SplashClient.SendAsync(request, cancellationToken)
                Dim json As String = Await response.Content.ReadAsStringAsync()
                If Not response.IsSuccessStatusCode Then
                    Dim msg As String = response.ReasonPhrase
                    Try
                        Dim err As JObject = JObject.Parse(json)
                        If err("message") IsNot Nothing Then
                            msg = err("message").ToString()
                        End If
                    Catch
                        'Response is not JSON
                    End Try
                    Throw New HttpRequestException(CInt(response.StatusCode).ToString() & " - " & msg)
                End If
                If String.IsNullOrWhiteSpace(json) Then
                    Throw New Exception("Splash Data မရရှိပါ။")
                End If
                Return json
            End Using
        End Using

    End Function
    '===============
    Private Function ApiBaseUri() As Uri
        Dim prefix As String = HttpPrefix.Trim().TrimEnd("/"c)
        If Not prefix.EndsWith("/api", StringComparison.OrdinalIgnoreCase) Then
            prefix &= "/api"
        End If
        Dim baseUri As New Uri(prefix & "/", UriKind.Absolute)
        If (baseUri.Scheme <> Uri.UriSchemeHttps AndAlso baseUri.Scheme <> Uri.UriSchemeHttp) OrElse
            baseUri.UserInfo <> "" OrElse baseUri.Query <> "" OrElse baseUri.Fragment <> "" Then
            Throw New InvalidOperationException("Invalid POS API URL.")
        End If
        Return baseUri
    End Function

    'Public Function UsesSessionApi() As Boolean
    '    Return Not LegacyPosHosts.Contains(ApiBaseUri().Host)
    'End Function

    Public Function CheckSaleReturnQty(ByVal _VNo As String, ByVal _qtyList As String, ByVal _aidList As String) As String
        Dim url = HttpPrefix & "/api/Updated/chk_Rtn_qty_std"
        Dim obj = New With {
        .DbName = wDbName,
        .rKey = RegKey,
        .VNo = _VNo,
        .QList = _qtyList,
        .IdList = _aidList}
        Dim target As Uri = BusinessUri(url)
        Dim json = JsonConvert.SerializeObject(obj)
        Using client As New HttpClient()
            client.Timeout = TimeSpan.FromMinutes(5)
            client.DefaultRequestHeaders.Add("X-Zaythe-Access-Key", SessionFor(target).Key)
            Dim content = New StringContent(json, Encoding.UTF8, "application/json")
            ' 🔥 SYNC (wait result)
            Dim response = client.PostAsync(url, content).Result
            Dim result = response.Content.ReadAsStringAsync().Result
            Dim jObj = JObject.Parse(result)
            Return jObj("message")?.ToString()
        End Using

    End Function

    Public Function StartupApiSession() As ApiResult
        Dim result As ApiResult = NewApiResult()

        Try
            LogoutApiSession()
            Dim baseUri As Uri = ApiBaseUri()
            If baseUri.Scheme <> Uri.UriSchemeHttps Then
                Throw New InvalidOperationException("HTTPS required.")
            End If
            'If String.IsNullOrWhiteSpace(startupProof) Then
            '    Throw New InvalidOperationException("Startup credential required.")
            'End If
            Dim body As New JObject()
            body("RegKey") = RegKey
            'body("StartupProof") = startupProof
            Dim target As Uri = BusinessUri("Auth/Startup")
            Dim response = SendApiAsync(HttpMethod.Post, target, body.ToString(), 60, Nothing, True).GetAwaiter().GetResult()
            If Not response.Success Then
                result.ErrorCode = response.StatusCode
                result.Message = response.ErrorMessage
                Return result
            End If
            Dim obj As JObject = JObject.Parse(response.Body)
            Dim key As String = obj.Value(Of String)("accessKey")
            PublicSessionKey = key
            If obj.Value(Of Integer?)("std").GetValueOrDefault(-1) <> 0 OrElse
           String.IsNullOrWhiteSpace(key) Then
                result.ErrorCode = -1
                result.Message = "Startup authentication failed."
                Return result
            End If

            SyncLock SessionLock
                CurrentSession = New PosSessionState(baseUri, key)
                SessionExpired = False
            End SyncLock

            result.Success = True
            result.Message = "Success"
            result.ErrorCode = 0

        Catch ex As TaskCanceledException
            result.ErrorCode = -2
            result.Message = "Request Timeout"

        Catch ex As Exception
            result.ErrorCode = -1
            result.Message = ex.Message

            Debug.WriteLine(ex.ToString())
        End Try

        Return result

    End Function

    Private Function BusinessUri(subUrl As String) As Uri
        Return New Uri(ApiBaseUri(), subUrl.TrimStart("/"c) & "/" & Uri.EscapeDataString(DbName))
    End Function

    Private Function SessionFor(target As Uri) As PosSessionState
        SyncLock SessionLock
            Dim s As PosSessionState = CurrentSession
            If s Is Nothing OrElse target.Scheme <> Uri.UriSchemeHttps Then Return Nothing
            ' Never send POS keys to Control, another server, or unrelated paths.
            If Not String.Equals(target.Host, s.BaseUri.Host, StringComparison.OrdinalIgnoreCase) OrElse
                target.Port <> s.BaseUri.Port OrElse
                Not target.AbsolutePath.StartsWith(s.BaseUri.AbsolutePath, StringComparison.OrdinalIgnoreCase) Then
                Return Nothing
            End If
            Return s
        End SyncLock
    End Function

    Public Async Function GetReportProfitFromApiAsync(ByVal dbName As String, ByVal year_ As String, ByVal month_ As Integer,
    ByVal store_ As String, ByVal stProfitSys As Integer, ByVal regKey As String) As Task(Of ReportProfitResponse)
        Dim baseUrl As String = HttpPrefix & "/api/report/profit-report/"
        'Dim baseUrl As String = "http://localhost:61554/api/report/profit-report/"
        ' Query Parameters များကို စုစည်းခြင်း

        Dim queryParams As String = "?year=" & Uri.EscapeDataString(year_) &
                                "&month=" & month_.ToString() &
                                "&store=" & Uri.EscapeDataString(store_) &
                                "&stProfitSys=" & stProfitSys.ToString() &
                                "&_regKey=" & Uri.EscapeDataString(regKey)
        Dim fullUrl As String = baseUrl & Uri.EscapeDataString(dbName) & queryParams
        Using client As New HttpClient()
            Try
                Dim target As Uri = BusinessUri(baseUrl)
                client.DefaultRequestHeaders.Add("X-Zaythe-Access-Key", SessionFor(target).Key)
                Dim response As HttpResponseMessage = Await client.GetAsync(fullUrl)
                If response.IsSuccessStatusCode Then
                    Dim jsonString As String = Await response.Content.ReadAsStringAsync()
                    ' Newtonsoft.Json (Json.NET) ကို အသုံးပြု၍ Model သို့ Parse လုပ်ခြင်း
                    Dim result As ReportProfitResponse = JsonConvert.DeserializeObject(Of ReportProfitResponse)(jsonString)
                    Return result
                Else
                    Throw New Exception("API Error: " & response.ReasonPhrase)
                End If
            Catch ex As Exception
                MessageBox.Show("Error calling API: " & ex.Message)
                Return Nothing
            End Try
        End Using
    End Function

    Private NotInheritable Class ApiHttpResponse
        Public StatusCode As Integer
        Public Reason As String
        Public Body As String
        Public Expired As Boolean
        Public ReadOnly Property Success As Boolean
            Get
                Return StatusCode >= 200 AndAlso StatusCode < 300
            End Get
        End Property
        Public ReadOnly Property ErrorMessage As String
            Get
                If Expired Then Return "API session expired. Please login again."
                Return "HTTP Error: " & StatusCode.ToString() & " - " & Reason
            End Get
        End Property
    End Class

    Private Async Function SendApiAsync(method As HttpMethod, target As Uri, json As String, seconds As Integer, session As PosSessionState, Optional forceSecure As Boolean = False) As Task(Of ApiHttpResponse)
        Dim client As HttpClient = If(session IsNot Nothing OrElse forceSecure, SecureClient, LegacyClient)
        Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(seconds))
            Using request As New HttpRequestMessage(method, target)
                request.Headers.Accept.ParseAdd("application/json")
                If session IsNot Nothing Then
                    request.Headers.Add("X-Zaythe-Access-Key", session.Key)
                End If
                If method = HttpMethod.Post Then
                    request.Content = New StringContent(If(json, ""), Encoding.UTF8, "application/json")
                End If
                Using response As HttpResponseMessage = Await client.SendAsync(request, cts.Token).ConfigureAwait(False)
                    Dim result As New ApiHttpResponse With {
                        .StatusCode = CInt(response.StatusCode),
                        .Reason = response.ReasonPhrase,
                        .Body = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    }
                    If result.StatusCode = 401 AndAlso session IsNot Nothing Then
                        result.Expired = True
                        SyncLock SessionLock
                            If CurrentSession Is session Then
                                CurrentSession = Nothing
                                SessionExpired = True
                            End If
                        End SyncLock
                    End If
                    Return result
                End Using
            End Using
        End Using
    End Function

    Private Function NewApiResult() As ApiResult
        Dim result As New ApiResult()
        result.Table = New DataTable()
        result.Success = False
        result.Message = ""
        result.ErrorCode = 0
        result.val_1 = ""
        result.val_2 = ""
        result.val_3 = ""
        Return result
    End Function

    Private Function ResponseMessage(body As String, fallback As String) As String
        Try
            Dim msg As JToken = JObject.Parse(body).GetValue("message", StringComparison.OrdinalIgnoreCase)
            If msg IsNot Nothing AndAlso msg.Type = JTokenType.String Then Return msg.ToString()
        Catch
            ' Non-JSON responses use the HTTP status message instead.
        End Try
        Return fallback
    End Function

    Private Function ParseDataTable(body As String) As DataTable
        ' Existing endpoints may return a JSON-encoded string or a JSON array.
        Dim token As JToken = JToken.Parse(body)
        If token.Type = JTokenType.String Then token = JToken.Parse(token.ToString())
        If token.Type <> JTokenType.Array Then Throw New JsonSerializationException("Expected a JSON DataTable array.")
        Return If(token.ToObject(Of DataTable)(), New DataTable())
    End Function

    Private Sub SetTableResult(ByRef result As ApiResult, table As DataTable)
        result.Table = table
        result.Success = True
        result.Message = "Success"
        result.ErrorCode = 0
        If table.Rows.Count > 0 AndAlso table.Columns.Count > 0 Then
            result.val_1 = table.Rows(0)(0).ToString()
            If table.Columns.Count > 1 Then result.val_2 = table.Rows(0)(1).ToString()
            If table.Columns.Count > 2 Then result.val_3 = table.Rows(0)(2).ToString()
        End If
    End Sub

    Private Sub RevokeSession(session As PosSessionState)
        Try
            Dim target As New Uri(session.BaseUri, "Auth/Logout")
            SendApiAsync(HttpMethod.Post, target, "", 5, session, True).GetAwaiter().GetResult()
        Catch
            ' Best effort; clear the local key even if the server cannot be reached.
        End Try
    End Sub

    Public Sub LogoutApiSession()
        Dim s As PosSessionState
        SyncLock SessionLock
            s = CurrentSession
            CurrentSession = Nothing
            SessionExpired = False
        End SyncLock
        If s IsNot Nothing Then RevokeSession(s)
    End Sub

    Private Async Function PostTableAsync(subUrl As String, jsonString As String) As Task(Of ApiResult)
        Dim result As ApiResult = NewApiResult()
        Try
            Dim target As Uri = BusinessUri(subUrl)
            Dim response = Await SendApiAsync(HttpMethod.Post, target, jsonString, 60, SessionFor(target)).ConfigureAwait(False)
            If response.Success Then
                SetTableResult(result, ParseDataTable(response.Body))
            Else
                result.ErrorCode = response.StatusCode
                result.Message = response.ErrorMessage
            End If
        Catch ex As TaskCanceledException
            result.ErrorCode = -2
            result.Message = "Request Timeout"
        Catch ex As Exception
            result.ErrorCode = -1
            result.Message = ex.Message
        End Try
        Return result
    End Function

    ' Existing public names, arguments and return types are unchanged.
    Public Function PostJsonToApi_2(subUrl As String, jsonString As String) As ApiResult
        Return PostTableAsync(subUrl, jsonString).GetAwaiter().GetResult()
    End Function

    Public Async Function PostJsonToApi_DT(subUrl As String, jsonString As String) As Task(Of ApiResult)
        Return Await PostTableAsync(subUrl, jsonString).ConfigureAwait(False)
    End Function

    Public Function PostJsonToApi_DT_No_Anyc(subUrl As String, jsonString As String) As ApiResult
        Return PostTableAsync(subUrl, jsonString).GetAwaiter().GetResult()
    End Function

    Public Function PostJsonToApi(subUrl As String, jsonString As String) As Dictionary(Of String, Object)
        Dim result As New Dictionary(Of String, Object)()
        Try
            Dim target As Uri = BusinessUri(subUrl)
            Dim response = SendApiAsync(HttpMethod.Post, target, jsonString, 60, SessionFor(target)).GetAwaiter().GetResult()
            If response.Success Then
                result = JsonToDictionary(JObject.Parse(response.Body))
            Else
                MsgBox(response.ErrorMessage & vbCrLf & ResponseMessage(response.Body, ""))
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return result
    End Function

    Private Async Function GetTableAsync(url As String) As Task(Of DataTable)
        Try
            Dim target As New Uri(url, UriKind.Absolute)
            Dim response = Await SendApiAsync(HttpMethod.Get, target, Nothing, 30, SessionFor(target)).ConfigureAwait(False)
            If Not response.Success Then Return Nothing
            Return ParseDataTable(response.Body)
        Catch
            Return Nothing
        End Try
    End Function

    Public Function Api_DtTable_no_Anyc(ByVal url As String) As DataTable
        Return GetTableAsync(url).GetAwaiter().GetResult()
    End Function

    Public Async Function Api_DtTable_Anyc(ByVal url As String) As Task(Of DataTable)
        Return Await GetTableAsync(url).ConfigureAwait(False)
    End Function

    Public Function JsonToDictionary(json As JObject) As Dictionary(Of String, Object)
        Dim dict As New Dictionary(Of String, Object)()
        For Each prop As JProperty In json.Properties()
            dict(prop.Name) = prop.Value
        Next
        Return dict
    End Function

    Public Function GetDataFromApi(ByVal mPosCode As String) As String
        Try
            Dim target As New Uri(mPosCode, UriKind.Absolute)
            Dim response = SendApiAsync(HttpMethod.Get, target, Nothing, 30, SessionFor(target)).GetAwaiter().GetResult()
            If response.Success Then Return response.Body
            Return "Internet connection problem, Message: " & response.ErrorMessage & " " & ResponseMessage(response.Body, "")
        Catch ex As Exception
            Return "Internet connection problem, Message: " & ex.Message
        End Try
    End Function

    Public Function GetData2valFromApi(ByVal url As String) As String()
        Try
            Dim target As New Uri(url, UriKind.Absolute)
            Dim response = SendApiAsync(HttpMethod.Get, target, Nothing, 30, SessionFor(target)).GetAwaiter().GetResult()
            If response.Success Then
                Return If(JsonConvert.DeserializeObject(Of String())(response.Body), New String() {"0", "0"})
            End If
            Return New String() {"Internet connection problem, Message: " & response.ErrorMessage & " " & ResponseMessage(response.Body, ""), "0"}
        Catch ex As Exception
            Return New String() {"Internet connection problem, Message: " & ex.Message, "0"}
        End Try
    End Function


    Public Sub SyncSplashToSQLite(
    ByVal sqliteConn As String,
    Optional ByVal reportProgress As Action(Of Integer) = Nothing)

        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey

        Dim api As ApiResult =
        PostJsonToApi_2(
            "Updated/Get_SpleshData",
            jsonObject.ToString()
        )

        If Not api.Success Then
            Throw New InvalidOperationException(
            api.Message & " (Code: " & api.ErrorCode & ")")
        End If

        Dim dt_s As DataTable = api.Table

        If dt_s Is Nothing OrElse dt_s.Rows.Count = 0 Then
            Throw New InvalidOperationException(
            "Splash Data is empty.")
        End If

        'Check account data before deleting local data
        Dim hasAccount As Boolean = False

        For Each row As DataRow In dt_s.Rows
            If row("sTable").ToString() = "TblAccount" AndAlso
            row("sData").ToString() <> "" AndAlso
            row("sColumns").ToString() <> "" Then

                hasAccount = True
                Exit For
            End If
        Next

        If Not hasAccount Then
            Throw New InvalidOperationException(
            "Account data is missing.")
        End If

        Dim totalRows As Integer = dt_s.Rows.Count

        Dim dl As String =
        "DELETE FROM TblAppSett;" &
        "DELETE FROM TblLogin;" &
        "DELETE FROM TblStore;" &
        "DELETE FROM TblCounter;" &
        "DELETE FROM TblBankAcc;" &
        "DELETE FROM TblSaleInSP;" &
        "DELETE FROM TblAccount;" &
        "DELETE FROM TblTopup;" &
        "DELETE FROM TblServices;" &
        "DELETE FROM TblCatg;" &
        "DELETE FROM TblCurrency;" &
        "DELETE FROM TblUnit;" &
        "DELETE FROM TblCProfile;" &
        "DELETE FROM TblSProfile;"

        Dim sb As New StringBuilder()
        Dim batchSize As Integer = 1000
        Dim lastProgress As Integer = 55
        If reportProgress IsNot Nothing Then
            reportProgress(55)
        End If
        Using cn As New SQLiteConnection(sqliteConn)
            cn.Open()
            Using tran As SQLiteTransaction = cn.BeginTransaction()
                Using cmd As SQLiteCommand = cn.CreateCommand()
                    cmd.Transaction = tran
                    'Delete inside transaction
                    cmd.CommandText = dl
                    cmd.ExecuteNonQuery()

                    For j As Integer = 0 To totalRows - 1
                        Dim row As DataRow = dt_s.Rows(j)
                        If row("sData").ToString() <> "" AndAlso
                        row("sColumns").ToString() <> "" Then
                            Dim cl As String = row("sColumns").ToString()
                            Dim dat As String = row("sData").ToString().Replace("¢", "'")
                            sb.Append(cl)
                            sb.Append(dat)
                            sb.AppendLine(";")
                        End If

                        'Execute every 1000 rows
                        If (j + 1) Mod batchSize = 0 AndAlso
                        sb.Length > 0 Then

                            cmd.CommandText = sb.ToString()
                            cmd.ExecuteNonQuery()
                            sb.Clear()

                        End If

                        Dim progress As Integer =
                        55 + CInt(Math.Floor(
                        ((j + 1) / CDbl(totalRows)) * 39))

                        If progress > lastProgress Then

                            lastProgress = progress

                            If reportProgress IsNot Nothing Then
                                reportProgress(progress)
                            End If

                        End If

                    Next

                    'Execute remaining rows
                    If sb.Length > 0 Then
                        cmd.CommandText = sb.ToString()
                        cmd.ExecuteNonQuery()
                        sb.Clear()
                    End If

                End Using

                tran.Commit()

            End Using

        End Using

        If reportProgress IsNot Nothing Then
            reportProgress(95)
        End If

    End Sub
    '===============================
    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal st As String) As String
        Try
            If Not String.Equals(TblName, "TblStock", StringComparison.OrdinalIgnoreCase) Then
                Throw New ArgumentException("Unsupported stock table: " & TblName)
            End If
            Dim target As New Uri(HttpPrefix.TrimEnd("/"c) & "/api/Updated/getStockChanges/" & Uri.EscapeDataString(DbName))
            '       Dim response = SendApiAsync(HttpMethod.Post, target, body.ToString(), 60, Nothing, True).GetAwaiter().GetResult()
            Dim fetchStock As Func(Of JObject, String) = Function(body As JObject) As String
                                                             Dim response = SendApiAsync_DrtKey(HttpMethod.Post, target, body.ToString(Formatting.None), 60, True).GetAwaiter().GetResult()
                                                             If response.StatusCode < 200 OrElse response.StatusCode >= 300 Then
                                                                 Throw New HttpRequestException("Stock sync HTTP " & response.StatusCode & " - " & response.Reason)
                                                             End If
                                                             Return response.Body
                                                         End Function

            StockCacheSync.SyncStock(SqLiteconnString, RegKey, st, fetchStock,
            Function(name As String) MMWords(name))
            Return ""
        Catch ex As Exception
            System.Diagnostics.Trace.TraceError(
            "FillCopy_SqLite_Stock failed for {0}: {1}", st, ex.Message)
            Return TblName
        End Try
    End Function
    Private Async Function SendApiAsync_DrtKey(method As HttpMethod, target As Uri, json As String, seconds As Integer, Optional forceSecure As Boolean = False) As Task(Of ApiHttpResponse)
        Dim client As New HttpClient ' = If(session IsNot Nothing OrElse forceSecure, SecureClient, LegacyClient)
        Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(seconds))
            Using request As New HttpRequestMessage(method, target)
                request.Headers.Accept.ParseAdd("application/json")
                'If session IsNot Nothing Then
                request.Headers.Add("X-Zaythe-Access-Key", PublicSessionKey)
                'End If
                If method = HttpMethod.Post Then
                    request.Content = New StringContent(If(json, ""), Encoding.UTF8, "application/json")
                End If
                Using response As HttpResponseMessage = Await client.SendAsync(request, cts.Token).ConfigureAwait(False)
                    Dim result As New ApiHttpResponse With {
                        .StatusCode = CInt(response.StatusCode),
                        .Reason = response.ReasonPhrase,
                        .Body = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    }
                    If result.StatusCode = 401 Then
                        result.Expired = True
                        'SyncLock SessionLock
                        '    If CurrentSession Is session Then
                        '        CurrentSession = Nothing
                        '        SessionExpired = True
                        '    End If
                        'End SyncLock
                    End If
                    Return result
                End Using
            End Using
        End Using
    End Function
End Module


