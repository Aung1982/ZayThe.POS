
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json

Module ApiHelperForHttps
    'Public Sub InitApiBaseUrl(ByVal domain As String)
    '    Dim testPath As String = "/api/ControlRpt/getBonusLink"
    '    ServicePointManager.Expect100Continue = True
    '    ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)

    '    Dim httpsBase As String = "https://" & domain
    '    Dim httpBase As String = "http://" & domain
    '    '1. HTTPS အရင်စမ်း
    '    If TestApi(httpsBase & testPath) Then
    '        ApiBaseUrlForControl = httpsBase
    '        SaveBaseUrlSQLite(httpsBase)
    '        Exit Sub
    '    End If
    '    '2. SQLite Saved URL စမ်း
    '    Dim savedBase As String = GetBaseUrlSQLite()
    '    If savedBase <> "" Then
    '        If TestApi(savedBase & testPath) Then
    '            ApiBaseUrlForControl = savedBase
    '            Exit Sub
    '        End If
    '    End If
    '    '3. HTTP fallback
    '    If TestApi(httpBase & testPath) Then
    '        ApiBaseUrlForControl = httpBase
    '        SaveBaseUrlSQLite(httpBase)
    '        Exit Sub
    '    End If
    '    ApiBaseUrlForControl = ""
    '    Throw New Exception("API Server Connection Failed")
    'End Sub
    'Private Function TestApi(ByVal url As String) As Boolean
    '    Try
    '        Using wc As New WebClient()
    '            wc.DownloadData(url)
    '            Return True
    '        End Using
    '    Catch
    '        Return False
    '    End Try
    'End Function
    'Private Sub SaveBaseUrlSQLite(ByVal baseUrl As String)
    '    Try
    '        If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
    '            Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
    '            If CreateTBL_Off(CrSql_) = False Then
    '                MsgBox("Erorr")
    '                End
    '            End If
    '        End If
    '        CreateTBL_Off("INSERT OR REPLACE INTO ApiSetting(KeyName, KeyValue) VALUES('BaseUrl', '" & baseUrl & "')")

    '    Catch ex As Exception
    '    End Try

    'End Sub
    'Private Function GetBaseUrlSQLite() As String
    '    Try
    '        If Chk_Db_Off("SELECT  KeyName FROM ApiSetting Limit 1") = False Then
    '            Dim CrSql_ As String = "CREATE TABLE IF NOT EXISTS ApiSetting(KeyName TEXT PRIMARY KEY,KeyValue TEXT);"
    '            If CreateTBL_Off(CrSql_) = False Then
    '                MsgBox("Erorr")
    '                End
    '            End If
    '        End If
    '        Return GetID_to_String_off("SELECT KeyValue  FROM ApiSetting   WHERE KeyName = 'BaseUrl' Limit 1")
    '    Catch ex As Exception
    '    End Try
    '    Return ""

    'End Function
    'Public Function Api_DtTable_no_Anyc_Control(ByVal apiPath As String) As DataTable
    '    Try
    '        If ApiBaseUrlForControl = "" Then
    '            Return Nothing
    '        End If
    '        If Not apiPath.StartsWith("/") Then
    '            apiPath = "/" & apiPath
    '        End If

    '        Dim finalUrl As String = ApiBaseUrlForControl & apiPath
    '        Using tClient As New WebClient()
    '            Dim Str = tClient.DownloadData(finalUrl)
    '            Dim get_ As String = Encoding.UTF8.GetString(Str)
    '            Return CType(JsonConvert.DeserializeObject(get_, GetType(DataTable)), DataTable)
    '        End Using
    '    Catch
    '        Return Nothing
    '    End Try
    'End Function
    'Public Async Function Api_DtTable_Anyc_Control(ByVal apiPath As String) As Task(Of DataTable)
    '    Try
    '        If ApiBaseUrlForControl = "" Then
    '            Return Nothing
    '        End If
    '        If Not apiPath.StartsWith("/") Then
    '            apiPath = "/" & apiPath
    '        End If
    '        Dim finalUrl As String = ApiBaseUrlForControl & apiPath
    '        Using client As New HttpClient()
    '            ' ⏱ Timeout (IMPORTANT)
    '            client.Timeout = TimeSpan.FromSeconds(30)
    '            ' ✅ Async GET
    '            Dim response As HttpResponseMessage = Await client.GetAsync(finalUrl)
    '            If Not response.IsSuccessStatusCode Then
    '                Return Nothing
    '            End If
    '            Dim json As String = Await response.Content.ReadAsStringAsync()
    '            Dim dt As DataTable = JsonConvert.DeserializeObject(Of DataTable)(json)
    '            Return dt
    '        End Using
    '    Catch ex As TaskCanceledException
    '        ' Timeout
    '        Return Nothing
    '    Catch ex As Exception
    '        Return Nothing
    '    End Try

    'End Function
End Module