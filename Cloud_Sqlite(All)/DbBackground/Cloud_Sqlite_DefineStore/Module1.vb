Imports System.IO
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json

Module Module1
    Public wSrvAddress As String
    Public wSrvPassword As String
    Public wDbName As String

    Public RegKey As String
    Public SrvAddress As String
    Public SrvIPAddress As String
    Public SrvPassword As String
    Public DbName As String
    Public RegPhNo As String
    Public RegPhNo2 As String
    'Public RegAcNo As String
    Public PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)
    Public Function DeCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Function EnCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Encrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function
    Public Sub LoadRegXml()
        GetConfig()

        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
        'RegKey = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegKey").Value)
        'DbName = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("DbName ").Value)
        'SrvAddress = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value)
        'SrvPassword = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvPassword").Value)
        'RegPhNo = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo").Value)
        'RegPhNo2 = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo2").Value)
    End Sub

    Public Sub LoadRegDemoXml()
        GetConfig()
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\RegDemoConfig.ini")
        'RegKey = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegKey").Value)
        'DbName = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("DbName ").Value)
        'SrvAddress = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value)
        'SrvPassword = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvPassword").Value)
    End Sub

    Public Sub GetConfig()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "RegKey" Then RegKey = DeCer(.Item("Valx"))
                    If .Item("Title") = "DbName" Then DbName = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvAddress" Then SrvAddress = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvPassword" Then SrvPassword = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo" Then RegPhNo = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo2" Then RegPhNo2 = DeCer(.Item("Valx"))
                End With
            Next
        End If
    End Sub
    Public Function CreateTBL_OffNonRtn(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            'MsgBox("SqLite Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function
    Public Function CreateTBL(ByVal v1 As String, ByVal conn As SqlConnection) As Boolean
        Dim cmd As SqlCommand
        Try
            cmd = New SqlCommand(v1, conn)
            If conn.State = ConnectionState.Closed Then conn.Open()
            cmd.ExecuteNonQuery()
            If conn.State = ConnectionState.Open Then conn.Close()
            Return True
        Catch ex As Exception
            If conn.State = ConnectionState.Open Then conn.Close()
            Return False
        End Try
    End Function
    Public Function GetString_to_ID_off(ByVal v1 As String) As Integer
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function GetID_to_String_off(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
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
    Public Function KeyHide(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Dim chr As String = Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            Select Case chr
                Case "A"
                    t = t & "n"
                Case "B"
                    t = t & "o"
                Case "C"
                    t = t & "p"
                Case "D"
                    t = t & "q"
                Case "E"
                    t = t & "r"
                Case "F"
                    t = t & "s"
                Case "G"
                    t = t & "t"
                Case "H"
                    t = t & "u"
                Case "I"
                    t = t & "v"
                Case "J"
                    t = t & "w"
                Case "K"
                    t = t & "x"
                Case "L"
                    t = t & "y"
                Case "M"
                    t = t & "z"
                Case "N"
                    t = t & "a"
                Case "O"
                    t = t & "b"
                Case "P"
                    t = t & "c"
                Case "Q"
                    t = t & "d"
                Case "R"
                    t = t & "e"
                Case "S"
                    t = t & "f"
                Case "T"
                    t = t & "g"
                Case "U"
                    t = t & "h"
                Case "V"
                    t = t & "i"
                Case "W"
                    t = t & "j"
                Case "X"
                    t = t & "k"
                Case "Y"
                    t = t & "l"
                Case "Z"
                    t = t & "m"
                    'Small character
                Case "a"
                    t = t & "F"
                Case "b"
                    t = t & "E"
                Case "c"
                    t = t & "D"
                Case "d"
                    t = t & "C"
                Case "e"
                    t = t & "B"
                Case "f"
                    t = t & "A"
                Case "g"
                    t = t & "L"
                Case "h"
                    t = t & "K"
                Case "i"
                    t = t & "J"
                Case "j"
                    t = t & "I"
                Case "k"
                    t = t & "H"
                Case "l"
                    t = t & "G"
                Case "m"
                    t = t & "R"
                Case "n"
                    t = t & "Q"
                Case "o"
                    t = t & "P"
                Case "p"
                    t = t & "O"
                Case "q"
                    t = t & "N"
                Case "r"
                    t = t & "M"
                Case "s"
                    t = t & "Z"
                Case "t"
                    t = t & "Y"
                Case "u"
                    t = t & "X"
                Case "v"
                    t = t & "W"
                Case "w"
                    t = t & "V"
                Case "x"
                    t = t & "U"
                Case "y"
                    t = t & "T"
                Case "z"
                    t = t & "S"
                    'end
                Case "0"
                    t = t & "7"
                Case "1"
                    t = t & "3"
                Case "2"
                    t = t & "2"
                Case "3"
                    t = t & "1"
                Case "4"
                    t = t & "6"
                Case "5"
                    t = t & "5"
                Case "6"
                    t = t & "4"
                Case "7"
                    t = t & "0"
                Case "8"
                    t = t & "9"
                Case "9"
                    t = t & "8"
                Case " "
                    t = t & "*"
                Case Else
                    t = t & chr
            End Select
        Next i
        Return t
    End Function
End Module
