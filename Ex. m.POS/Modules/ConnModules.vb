'Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.IO.Compression
Imports System.Management
Imports System.Net
Imports System.Xml
Imports Newtonsoft.Json.Linq

Module ConnModules
    Public Color1 As Color = Color.FromArgb(102, 102, 102) 'Color.White
    Public Color2 As Color = Color.FromArgb(102, 102, 102) '(191, 219, 255)

    Public Function Readfile(ByVal v1 As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & v1
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                MsgBox("Error_" & Ex.Message)
                Return ""
            End Try
        End If
    End Function
    Public Function ChangeNumberToMyanDate(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "0"
                        t = t & "၀"
                    Case "1"
                        t = t & "၁"
                    Case "2"
                        t = t & "၂"
                    Case "3"
                        t = t & "၃"
                    Case "4"
                        t = t & "၄"
                    Case "5"
                        t = t & "၅"
                    Case "6"
                        t = t & "၆"
                    Case "7"
                        t = t & "၇"
                    Case "8"
                        t = t & "၈"
                    Case "9"
                        t = t & "၉"
                        ' ENG
                    Case "၀"
                        t = t & "၀"
                    Case "၁"
                        t = t & "၁"
                    Case "၂"
                        t = t & "၂"
                    Case "၃"
                        t = t & "၃"
                    Case "၄"
                        t = t & "၄"
                    Case "၅"
                        t = t & "၅"
                    Case "၆"
                        t = t & "၆"
                    Case "၇"
                        t = t & "၇"
                    Case "၈"
                        t = t & "၈"
                    Case "၉"
                        t = t & "၉"
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                    Case ":"
                        t = t & ":"
                    Case "/"
                        t = t & "/"
                    Case "\"
                        t = t & "\"
                        '  t = t & "/"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumberToMyanDate = "၀"
                Else
                    ChangeNumberToMyanDate = t
                End If
                ChangeNumberToMyanDate = t
            Else
                ChangeNumberToMyanDate = "၀"
            End If
        Catch ex As Exception
            ChangeNumberToMyanDate = "၀"
        End Try
    End Function

    Public Sub Form_Gradient(ByVal sender As Control, ByVal e As PaintEventArgs, ByVal color1 As Color, ByVal color2 As Color, ByVal Lgm As LinearGradientMode)
        Try
            Dim Oops As LinearGradientBrush
            Dim rec As Rectangle = New Rectangle(0, 0, sender.Width, sender.Height)
            Oops = New System.Drawing.Drawing2D.LinearGradientBrush(rec, color1, color2, Lgm)
            e.Graphics.FillRectangle(Oops, rec)
        Catch ex As Exception

        End Try
    End Sub

    Public Function Tp(ByVal v1 As String) As String
        If v1.Trim <> "" Then
            If x_VrInPoint = True Then
                Return Format(Double.Parse(v1), "###,###,###,###,##0.00")
            Else
                Return Format(Double.Parse(v1), "###,###,###,###,##0")
            End If
        Else
            Return 0.0
        End If
    End Function

#Region "ChangeMyanmarZawgiToNumber"
    Public Function ChangeNumber(ByVal k As String) As Double
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        t = t & "."
                    Case "-"
                        t = t & "-"
                End Select
            Next i
            If t <> "" Then
                If t = "." Then
                    ChangeNumber = "0"
                Else
                    ChangeNumber = t
                End If
                ChangeNumber = t
            Else
                ChangeNumber = "0"
            End If
        Catch ex As Exception
            ChangeNumber = "0"
        End Try
    End Function
#End Region
    Public Function ChangePhNoNumber(ByVal k As String) As String
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "၀"
                        t = t & 0
                    Case "၁"
                        t = t & 1
                    Case "၂"
                        t = t & 2
                    Case "၃"
                        t = t & 3
                    Case "၄"
                        t = t & 4
                    Case "၅"
                        t = t & 5
                    Case "၆"
                        t = t & 6
                    Case "၇"
                        t = t & 7
                    Case "၈"
                        t = t & 8
                    Case "၉"
                        t = t & 9
                        ' ENG
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                End Select
            Next i
            Return t
        Catch ex As Exception
            Return "0"
        End Try
    End Function
    Public Sub WriteToDLL(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(TxtBody)
            End Using
        End If
    End Sub
    Public Function ReadFromDLL(ByVal FileName As String) As String
        Dim fileLoc As String = Application.StartupPath & "\" & FileName & ".dll"
        Dim fs As FileStream = Nothing
        If File.Exists(fileLoc) Then
            Dim strContents As String
            Dim objReader As StreamReader
            Try
                objReader = New StreamReader(fileLoc)
                strContents = objReader.ReadToEnd()
                objReader.Close()
                Return strContents
            Catch Ex As Exception
                Return ""
            End Try
        Else
            Return ""
        End If
    End Function
    Public Sub WriteToFile(ByVal FileName As String, ByVal TxtBody As String) 'PrintNum
        Dim fileLoc As String = Application.StartupPath & "\" & FileName '& ".dll"
        Dim fs As FileStream = Nothing
        If (Not File.Exists(fileLoc)) Then
            fs = File.Create(fileLoc)
            Using fs
            End Using
        End If
        If File.Exists(fileLoc) Then
            Using sw As StreamWriter = New StreamWriter(fileLoc)
                sw.Write(TxtBody)
            End Using
        End If
    End Sub

    'Public Function GetString_to_ID(ByVal v1 As String) As Integer
    '    Try
    '        Dim rtn As Integer = 0
    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("query") = v1
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/GetIDToString", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            rtn = ChangeNumber(responseDictnew("message").ToString())
    '        End If
    '        Return rtn

    '    Catch ex As Exception
    '        Return 0
    '    End Try
    'End Function

    Public Function GetLocalMachineId() As String 'Guid
        Try
            Dim objMOS As New ManagementObjectSearcher("Select * From Win32_Processor")
            Dim computerinfo As String = My.Computer.Name
            For Each objMO As Management.ManagementObject In objMOS.Get
                computerinfo &= objMO("ProcessorID")
            Next
            Return computerinfo
        Catch ex As Exception
            Return "Error Processor ID."
        End Try
    End Function


    Public Function ChkLoginUserStd() As String
        Try
            'Dim sql As String = "SELECT TOP(1) Mac,ISNULL(getSLiteDb,'') AS db     FROM TblAccount  WHERE UserName = @UserName AND rKey = @rKey"
            'Dim dt As DataTable = GetDataTable(sql, New SqlParameter("@UserName", RegAcNo),
            '                               New SqlParameter("@rKey", RegKey))
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("UserName") = RegAcNo
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Shop/getCheckDuplicateUsingAc", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            ' No data
            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                Return "User မတွေ့ပါ။"
            End If
            Dim mac As String = dt.Rows(0)("Mac").ToString()
            Dim db As String = dt.Rows(0)("db").ToString()
            Dim localMac As String = GetLocalMachineId()
            ' Internet error check
            If mac = "error" Then
                Return "Internet connection မရပါ။"
            End If
            ' Same machine
            If localMac = mac Then
                If db <> "" Then
                    ' Clear flag + send file (Parallel style)
                    Task.Run(Sub()
                                 Try
                                     Dim upd As String = "UPDATE TblAccount SET getSLiteDb = '' WHERE UserName = @UserName AND rKey = @rKey"
                                     DoAccountUpdateForOffDbDown()
                                     'ExecuteNonQuery(upd, New SqlParameter("@UserName", RegAcNo), New SqlParameter("@rKey", RegKey))
                                     SendSqliteFile(db)
                                 Catch
                                 End Try
                             End Sub)
                End If
                Return ""
            Else
                Return RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
            End If
        Catch ex As Exception
            Return ex.Message
        End Try
    End Function
    Private Sub DoAccountUpdateForOffDbDown()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("UserName") = RegAcNo
        jsonObjectnew("getSLiteDb") = ""
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoAccountUpdateForOffDbDown", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
            End If
        End If
    End Sub

    Public Function UploadToFtp(server As String, port As Integer, user As String, pass As String, localFilePath As String, remoteFileName As String) As Boolean
        Try
            Dim request As FtpWebRequest = CType(WebRequest.Create($"ftp://{server}:{port}/{remoteFileName}"), FtpWebRequest)
            request.Method = WebRequestMethods.Ftp.UploadFile
            request.Credentials = New NetworkCredential(user, pass)
            request.UsePassive = True
            request.UseBinary = True
            request.KeepAlive = False

            Dim fileContents As Byte() = File.ReadAllBytes(localFilePath)
            request.ContentLength = fileContents.Length

            Using requestStream As Stream = request.GetRequestStream()
                requestStream.Write(fileContents, 0, fileContents.Length)
            End Using

            Using response As FtpWebResponse = CType(request.GetResponse(), FtpWebResponse)
                Return response.StatusCode = FtpStatusCode.ClosingData
            End Using

        Catch ex As Exception
            Console.WriteLine("FTP Upload Error: " & ex.Message)
            Return False
        End Try
    End Function
    Public Function ZipDatabaseFile(dbPath As String, zipFilePath As String) As Boolean
        Try
            If Not File.Exists(dbPath) Then
                Console.WriteLine("Error: File not found - " & dbPath)
                Return False
            End If

            If File.Exists(zipFilePath) Then File.Delete(zipFilePath)
            Using zipToOpen As FileStream = New FileStream(zipFilePath, FileMode.Create)
                Using archive As New ZipArchive(zipToOpen, ZipArchiveMode.Create)
                    archive.CreateEntryFromFile(dbPath, Path.GetFileName(dbPath)) ' File without extension
                End Using
            End Using
            Console.WriteLine("File zipped successfully.")
            Return True

        Catch ex As Exception
            Console.WriteLine("Error zipping file: " & ex.Message)
            Return False
        End Try

    End Function
    Public Sub SendSqliteFile(dbName As String)
        ' Assuming these are already defined:
        Dim dbPath As String = Application.StartupPath & "\{0}" ' Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "coursedbstd")
        Dim zipName As String = $"db_{RegPhNo}-{RegAcNo}_{dbName}.zip"
        Dim zipPath As String = Application.StartupPath & "\" & zipName '  Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), zipName)

        Try
            Dim uploaded As Boolean = False
            If ZipDatabaseFile(dbPath, zipPath) Then
                uploaded = UploadToFtp(
                HttpPrefix, ' SrvIPAddress,
                21,
                "Administrator",
                sf_SrvPwd,
                zipPath,
                zipName
            )
            End If
            If Not uploaded Then
                'Dim upd_ As String = $"Update TblAccount set getSLiteDb = N'{dbName}' Where UserName = N'{RegAcNo}' and rKey = '{RegKey}'"
                'CreateTBL(upd_)
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("UserName") = RegAcNo
                jsonObjectnew("getSLiteDb") = dbName
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoAccountUpdateForOffDbDown", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                    End If
                End If

            End If

        Catch ex As Exception
            Console.WriteLine("SendSqliteFile Error: " & ex.Message)
        End Try
    End Sub

    Public Function UpdCurrentStock_Stj_StoProc(ByVal Store_ As String, ByVal bCode As String) As Boolean
        Try
            Dim Std As Boolean = False
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("Store") = Store_
            jsonObjectnew("bCode") = bCode
            jsonObjectnew("St_StockAdj") = St_StockAdj.ToString

            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoUpdCurrentStock_Stj", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Std = True
                Else
                    Std = False
                End If
            End If
            Return Std
        Catch __unusedException1__ As Exception

            Return False
        End Try
    End Function

    Public Sub ReadXmlPSetUp(ByVal FName As String)
        Dim fileLoc As String = Application.StartupPath & "\" & FName & ".xml"
        If File.Exists(fileLoc) = True Then
            Dim Docu As XmlReader = New XmlTextReader(fileLoc)
            While (Docu.Read())
                Dim Type_ = Docu.NodeType
                If (Type_ = XmlNodeType.Element) Then
                    If (Docu.Name = "PaperKind") Then
                        Select Case Docu.ReadInnerXml.ToString
                            Case "A3"
                                Paper_Kind = Printing.PaperKind.A3
                            Case "A4"
                                Paper_Kind = Printing.PaperKind.A4
                            Case "A5"
                                Paper_Kind = Printing.PaperKind.A5
                            Case "B4(JIS)"
                                Paper_Kind = Printing.PaperKind.B4JisRotated
                            Case "B5(JIS)"
                                Paper_Kind = Printing.PaperKind.B5JisRotated
                            Case "Legal"
                                Paper_Kind = Printing.PaperKind.Legal
                            Case "Letter"
                                Paper_Kind = Printing.PaperKind.Letter
                            Case "Statement"
                                Paper_Kind = Printing.PaperKind.Statement
                            Case "Tabloid"
                                Paper_Kind = Printing.PaperKind.Tabloid
                            Case Else
                                Paper_Kind = Printing.PaperKind.A4
                        End Select
                        '     MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Landscape") Then
                        If Docu.ReadInnerXml.ToString = "1" Then
                            Paper_Lansc = True
                        Else
                            Paper_Lansc = False
                        End If
                    End If
                    If (Docu.Name = "Left") Then
                        Paper_Left = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                        'MsgBox("Paper Size: " & Docu.ReadInnerXml.ToString)
                    End If
                    If (Docu.Name = "Right") Then
                        Paper_Right = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Top") Then
                        Paper_Top = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                    If (Docu.Name = "Bottom") Then
                        Paper_Bottom = ChangeNumber(Docu.ReadInnerXml.ToString) * 100
                    End If
                End If
            End While
        Else
            Paper_Kind = Printing.PaperKind.A4
            Paper_Lansc = False
            Paper_Left = 50
            Paper_Right = 50
            Paper_Top = 50
            Paper_Bottom = 50
        End If
        '  ReadXml()
    End Sub
    Public Function GetOnlyInt(ByVal k As String) As Integer
        Try
            Dim t As String = ""
            Dim i As Byte = 0
            For i = 1 To Len(CStr(k))
                Select Case Microsoft.VisualBasic.Mid(CStr(k), i, 1)
                    Case "1"
                        t = t & 1
                    Case "2"
                        t = t & 2
                    Case "3"
                        t = t & 3
                    Case "4"
                        t = t & 4
                    Case "5"
                        t = t & 5
                    Case "6"
                        t = t & 6
                    Case "7"
                        t = t & 7
                    Case "8"
                        t = t & 8
                    Case "9"
                        t = t & 9
                    Case "0"
                        t = t & 0
                    Case "."
                        Return CInt(t)
                End Select
            Next i
            Return CInt(t)
        Catch ex As Exception
            Return 0
        End Try
    End Function
End Module
