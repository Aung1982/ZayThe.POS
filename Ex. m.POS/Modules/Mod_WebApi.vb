Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Module Mod_WebApi
    'Public WCatg_Table As DataTable = Nothing
    'Public WSubCatg_Table As DataTable = Nothing
    Public HostApi As String

    Public Sub jWeb_CBox(ByVal iBox As ComboBox, ByVal api_ As String, ByVal Clm As String)
        ServicePointManager.Expect100Continue = True
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        Dim json As String = (New WebClient).DownloadString(HostApi & api_) ' "/get/item/byshop/" & RegKey)
        Dim dt As DataTable = Tabulate(json)
        iBox.DataSource = dt
        iBox.DisplayMember = Clm
    End Sub

    Public Function Tabulate(ByVal json As String) As DataTable
        Dim Dt As New DataTable
        Dt = Nothing
        Try
            Dim jsonLinq = JObject.Parse(json)
            ' Find the first array using Linq
            Dim srcArray = jsonLinq.Descendants().Where(Function(d) (TypeOf d Is JArray)).First()
            Dim trgArray = New JArray()
            For Each row As JObject In srcArray.Children(Of JObject)()
                Dim cleanRow = New JObject()
                For Each column As JProperty In row.Properties()
                    ' Only include JValue types
                    If TypeOf column.Value Is JValue Then
                        cleanRow.Add(column.Name, column.Value)
                    End If
                Next
                trgArray.Add(cleanRow)
            Next
            Return JsonConvert.DeserializeObject(Of DataTable)(trgArray.ToString())
        Catch ex As Exception
            Return Dt
        End Try
    End Function
    Public Function SetToApiWimg(ByVal dta() As String, ByVal subUrl As String, ByVal byt() As Byte) As Integer
        Dim params = New Dictionary(Of String, String)
        Dim imgB64Str = Convert.ToBase64String(byt)
        params.Add("name", dta(0))
        params.Add("category_id", dta(1))
        params.Add("subcategory_id", dta(2))
        params.Add("childcategory_id", dta(3))
        params.Add("discount_per", dta(4))
        params.Add("price", dta(5))
        params.Add("day_limit", dta(6))
        params.Add("description", dta(7))
        params.Add("brand", dta(8))
        params.Add("rkey", RegKey)
        params.Add("img", imgB64Str)
        params.Add("min_price", dta(9))
        params.Add("type_id", dta(10))
        params.Add("type", dta(11))
        Dim jsonResult = CallWebService(HostApi & subUrl, params)
        Dim status = 1
        Try
            status = jsonResult.Item("status")
        Catch ex As Exception

        End Try
        Return status
    End Function
    Public Function CallWebService(serviceUrl As String, params As Dictionary(Of String, String)) As Dictionary(Of String, Object)
        Dim request As HttpWebRequest
        Dim writer As StreamWriter
        Dim response As HttpWebResponse = Nothing
        Dim reader As StreamReader
        Dim result As String
        Dim jsonResult As Dictionary(Of String, Object)
        Try
            'SERIALIZE JSON
            Dim jsonData = JsonConvert.SerializeObject(params)

            'POST REQUEST
            request = DirectCast(WebRequest.Create(serviceUrl), HttpWebRequest)
            request.ContentType = "application/json"
            request.Method = "POST"
            writer = New StreamWriter(request.GetRequestStream())
            writer.Write(jsonData)
            writer.Flush()
            writer.Close()

            'RESPONSE
            response = DirectCast(request.GetResponse(), HttpWebResponse)
            reader = New StreamReader(response.GetResponseStream())
            result = reader.ReadToEnd()
            jsonResult = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
        Catch ex As Exception
            jsonResult = New Dictionary(Of String, Object)
            jsonResult.Add("Error", ex.Message)
            MsgBox("Connection Error : " + ex.Message, MsgBoxStyle.DefaultButton1, "Error")
        End Try
        Return jsonResult
    End Function
    Public Function imgToByteConverter(ByVal inImg As Image) As Byte()
        Dim imgCon As New ImageConverter()
        Return DirectCast(imgCon.ConvertTo(inImg, GetType(Byte())), Byte())
    End Function

    Public Function wDTable(ByVal json As String) As DataTable
        Dim Dt As New DataTable
        Dt = Nothing
        Try
            Dim jsonLinq = JObject.Parse(json)
            Dim srcArray = jsonLinq.Descendants().Where(Function(d) (TypeOf d Is JArray)).First()
            Dim trgArray = New JArray()
            For Each row As JObject In srcArray.Children(Of JObject)()
                Dim cleanRow = New JObject()
                For Each column As JProperty In row.Properties()
                    ' Only include JValue types
                    If TypeOf column.Value Is JValue Then
                        cleanRow.Add(column.Name, column.Value)
                    End If
                Next
                trgArray.Add(cleanRow)
            Next
            Return JsonConvert.DeserializeObject(Of DataTable)(trgArray.ToString())
        Catch ex As Exception
            Return Dt
        End Try
    End Function
    Public Function Api_DtTable(ByVal url As String) As DataTable
        Try
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim tClient As WebClient = New WebClient
            'tClient.DownloadDataAsync()
            Dim Str = tClient.DownloadData(url)
            Dim get_ As String = Encoding.UTF8.GetString(Str)
            Dim dt As DataTable = CType(JsonConvert.DeserializeObject(get_, (GetType(DataTable))), DataTable)
            Return dt
        Catch ex As Exception
            Return Nothing
        End Try

    End Function


    Public Function GetSh_id(ByVal url As String, ByVal clm As String) As String
        Try
            Dim SName As String = ""
            Dim MyCredentials As System.Net.NetworkCredential
            MyCredentials = New System.Net.NetworkCredential(userName:="...", password:="...")
            '"http://www.emarketmm.com/api/get/post/count/mPosReg2"
            Dim request As WebRequest = WebRequest.Create(HostApi & url) 'HostApi & "/get/shop/" & rKey)
            request.Method = "GET"
            request.Credentials = MyCredentials
            Dim response As WebResponse = request.GetResponse()
            Dim inputstream1 As Stream = response.GetResponseStream()
            Dim reader As New StreamReader(inputstream1)
            Dim workspace As String = reader.ReadToEnd
            Dim allData As JObject = JObject.Parse(workspace)
            'For Each token As JToken In allData("result")
            SName = allData(clm)
            'Next
            inputstream1.Dispose()
            reader.Close()
            response.Close()
            Return SName
        Catch ex As Exception
            Return ""
        End Try
    End Function

End Module
