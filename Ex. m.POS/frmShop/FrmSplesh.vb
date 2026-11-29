Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.NetworkInformation
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class FrmSplesh
    Dim RegStd As Boolean
    Dim Adapters As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
    Dim NetworkBW As New NetworkBandwidth
    Private CurrentNetworkInterface As NetworkInterface

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If Intr_Condi = True Then
            If RegStd = True Then
                FrmLogin.Show()
                Me.Hide()
            Else
                End
            End If
            'Else
            '    LogInOffline()
            ' ဒီနေရာ ပြန်စစ်ရန်
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        LoadNetConn()
        BackgroundWorker1.ReportProgress(10)
        If IsConnectedToInternet() = False Then
            Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
            Select Case result
                Case DialogResult.Yes
                    Intr_Condi = False
                    BackgroundWorker1.ReportProgress(100)
                    Exit Sub
                Case DialogResult.No
                    End
            End Select
        End If

        Intr_Condi = True
        BackgroundWorker1.ReportProgress(35)
        If RegKey = "" Or DbName = "" Or RegPhNo = "" Or RegPhNo2 = "" Then
            Dim r_ph As String = ""
            With FrmOTP
                BackgroundWorker1.ReportProgress(40)
                FrmRegOTP.ShowDialog()
                .type_Otp = "new"
                r_ph = FrmRegOTP.txtRegPhNo.Text
                .lblRegPhNo.Text = r_ph
                .ShowDialog()
                BackgroundWorker1.ReportProgress(45)
                If .VerifyStd = False Then
                    RegStd = False
                    MsgBox("Fill new register!")
                    Exit Sub
                Else
                    RegStd = True
                End If
                BackgroundWorker1.ReportProgress(100)
                MsgBox("မှတ်ပုံတင်ပြီးဖြစ်ပါသည်။ Software ပြန်ဖွင့်ပေးပါ။")
                End
            End With
        Else
            BackgroundWorker1.ReportProgress(45)
            Upd_PhNoGet(RegKey)
        End If
        BackgroundWorker1.ReportProgress(50)
        Dload_Sqlite()
        RegStd = True
        BackgroundWorker1.ReportProgress(100)
    End Sub
    'Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
    '    LoadNetConn()
    '    BackgroundWorker1.ReportProgress(10)
    '    If IsConnectedToInternet() = False Then
    '        Dim result As DialogResult = MessageBox.Show("Internet မရပါ Offline database ဖြင့်အသုံးပြုမည် (Yes), ထွက်မည် (No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Error)
    '        Select Case result
    '            Case DialogResult.Yes
    '                Intr_Condi = False
    '                'SrvCloud = "c"
    '                BackgroundWorker1.ReportProgress(100)
    '                Exit Sub
    '            Case DialogResult.No
    '                End
    '        End Select
    '    End If

    '    Intr_Condi = True
    '    BackgroundWorker1.ReportProgress(35)
    '    If RegKey = "" Or DbName = "" Or RegPhNo = "" Or RegPhNo2 = "" Then
    '        Dim r_ph As String = ""
    '        With FrmOTP
    '            BackgroundWorker1.ReportProgress(40)
    '            FrmRegOTP.ShowDialog()
    '            .type_Otp = "new"
    '            r_ph = FrmRegOTP.txtRegPhNo.Text
    '            .lblRegPhNo.Text = r_ph
    '            .ShowDialog()
    '            BackgroundWorker1.ReportProgress(45)
    '            If .VerifyStd = False Then
    '                RegStd = False
    '                MsgBox("Fill new register!")
    '                Exit Sub
    '            Else
    '                RegStd = True
    '                'NewReg(r_ph)
    '            End If
    '            BackgroundWorker1.ReportProgress(100)
    '            MsgBox("မှတ်ပုံတင်ပြီးဖြစ်ပါသည်။ Software ပြန်ဖွင့်ပေးပါ။")
    '            End
    '        End With
    '    Else
    '        BackgroundWorker1.ReportProgress(45)
    '        Upd_PhNoGet(RegKey)
    '        If sf_version <> sf_versionNew Then
    '            Upd_BCode_Format()
    '            Dim result As DialogResult = MessageBox.Show("Excellent mPOS version. " & sf_versionNew & " Update လုပ်မည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '            Select Case result
    '                Case DialogResult.OK
    '                    'DoRNotes()
    '                    CreateTBL_Off("Delete From TblOffSale2")
    '                    Dim q_ As String = "Update TblConfig Set Valx = '" & sf_versionNew & "' Where Title = 'sf_version';"
    '                    CreateTBL_Off(q_)
    '                    'Dim l_app As String = "ftp://" & SrvAddress.Trim & ":21" & sf_url & "£" & sf_details & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd
    '                    'If System.IO.File.Exists(Application.StartupPath & "\ZayThe.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\ZayThe.POS.Updater.exe", l_app)
    '                    End
    '            End Select
    '        Else
    '            If sf_additionalfile <> sf_additionalfileNew Then
    '                '   Do it
    '                Dim result As DialogResult = MessageBox.Show("Excellent mPOS သီးခြားလိုအပ်သော file များ Download ချမည်။", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
    '                Select Case result
    '                    Case DialogResult.OK
    '                        CreateTBL_Off("Update TblConfig Set Valx = '" & sf_additionalfileNew & "' Where Valx ='sf_additionalfile';")
    '                        'Dim l_app As String = "ftp://" & SrvAddress.Trim & ":21" & sf_additionalfileNew & "£" & sf_additionalfileNew & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd
    '                        'If System.IO.File.Exists(Application.StartupPath & "\ZayThe.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\ZayThe.POS.Updater.exe", l_app)
    '                        End
    '                End Select
    '            End If
    '        End If
    '    End If
    '    BackgroundWorker1.ReportProgress(50)
    '    Dload_Sqlite()
    '    RegStd = True
    '    BackgroundWorker1.ReportProgress(100)
    'End Sub
    Private Sub Upd_BCode_Format()
        bC_LblPWidth = 405
        bC_NumRwBcode = 3
        bC_bWidth = 126
        bC_bHeight = 75
        bC_tMrgn = 15
        bC_lMrgn = 8
        bC_hMrgn = 13
        bC_vMrgn = 10
        x_ComPort = 8
        x_BuadRate = 9600
        ConfigUpdate()
        GetConfig()
    End Sub
    Private Sub Upd_PhNoGet(ByVal rKey As String)
        Try
            isQtyByCloud = False
            isShowLocalQty = True
            Dim Qry_Login As String = "https://zaythe.shop/api/ControlRpt/getLoginCtrlData/" & RegKey
            Dim dt As DataTable = Api_DtTable(Qry_Login)
            If dt.Rows.Count > 0 Then
                With dt
                    For i As Integer = 0 To .Rows.Count - 1
                        If i = 0 Then
                            RegPhNo = .Rows(0).Item("CName").ToString()
                            RegPhNo2 = .Rows(0).Item("gData").ToString()
                            'HostApi = .Rows(0).Item("d1").ToString()
                            HttpPrefix = .Rows(0).Item("d1").ToString() 'Api Route
                            sf_SrvPwd = .Rows(0).Item("d2").ToString()
                            RegMail = .Rows(0).Item("d3").ToString
                            Ho_AnnounceByShop = .Rows(0).Item("d4").ToString
                        End If

                        If i = 1 Then
                            Ho_Information = .Rows(1).Item("CName").ToString()
                            Ho_BankAcc = .Rows(1).Item("gData").ToString()
                            Ln_PhNo = .Rows(1).Item("d1").ToString()
                            Ho_Bonus = .Rows(1).Item("d2").ToString()
                        End If

                        If i = 2 Then
                            'sf_additionalfileNew = .Rows(2).Item("d3").ToString
                            ' sf_versionNew = .Rows(2).Item("CName").ToString()
                            Dim vr As String = .Rows(2).Item("gData").ToString()
                            Dim App_D() As String = vr.Split("£")
                            sf_details = App_D(0)
                            sf_url = .Rows(2).Item("d1").ToString()
                            'sf_versionNew = .Rows(2).Item("d2").ToString 'Std Version 1.0.1.0 မှာ ဒါသုံးရန်
                            Item_row_limit = ChangeNumber(.Rows(2).Item("d5").ToString)
                        End If
                        'If i > 2 Then
                        '    Db_Youtbue(.Rows(i).Item("CName").ToString(), .Rows(i).Item("gData").ToString())
                        'End If
                        If (i = 35) Then
                            isPcMDLoad = .Rows(35).Item("gData")
                            If .Rows(i).Item("d3") = 0 Then
                                isShowLocalQty = False
                            Else
                                isShowLocalQty = True
                            End If
                            If .Rows(i).Item("d4") = 0 Then
                                isQtyByCloud = False
                            Else
                                isQtyByCloud = True
                            End If
                        End If
                        If (i = 37) Then
                            Banner_Img = .Rows(i).Item("CName").ToString()  '"Eseller PC 19.7.2025.jpg" "150.95.91.165"
                            'sf_SrvPwd = .Rows(i).Item("gData").ToString() 'ftp pwd
                            Banner_Link = .Rows(i).Item("d1").ToString()
                            '  SrvIPAddress
                            'SrvPassword = .Rows(i).Item("d2").ToString() 'Database password dt.Rows(i).Item("d2").ToString()
                        End If
                    Next
                End With
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
            End
        End Try
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        Select Case e.ProgressPercentage
            Case 10
                lblStatus.Text = "Checking internet access....."
            Case 45
                lblStatus.Text = "Getting database connection...."
            Case > 55
                lblStatus.Text = "Data transferring cloud to local pc (" & e.ProgressPercentage & " %)"
        End Select
    End Sub
    'Private Sub SqliteToMainInsert()
    '    Try
    '        Dim dt_s As DataTable
    '        Dim Qry_Ctr As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/Get_SpleshData/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
    '        dt_s = Api_DtTable(Qry_Ctr)
    '        'http://150.95.90.71:8090/api/SpleshData/Get_SpleshData/357.85.87.03/fYFQCFMCnOH(3.7.3.7.5)20-79-25.FOH/rU_Rcbf272551_221835/mPosReg7081
    '        'If dt_s.Rows.Count > 0 Then
    '        Dim totalRows As Integer = dt_s.Rows.Count
    '        If totalRows = 0 Then Exit Sub
    '        Dim dl As String = "Delete From   TblAppSett;" +
    '            "Delete From   TblLogin;" +
    '          "Delete From     TblStore;" +
    '           "Delete From    TblCounter;" +
    '           "Delete From    TblBankAcc;" +
    '           "Delete From    TblSaleInSP;" +
    '             "Delete From  TblAccount;" +
    '            "Delete From   TblTopup;" +
    '            "Delete From   TblServices;" +
    '             "Delete From  TblCatg;" +
    '          "Delete From     TblCurrency;" +
    '          "Delete From     TblUnit;" +
    '          "Delete From     TblCProfile;" +
    '            "Delete From   TblSProfile;"
    '        If CreateTBL_Off(dl) = False Then Exit Sub
    '        Dim sb As New StringBuilder()
    '        Dim batchSize As Integer = 1000
    '        Dim lastProgress As Integer = 55
    '        BackgroundWorker1.ReportProgress(55)
    '        Using cn As New SQLiteConnection(con_off)
    '            cn.Open()
    '            Using tran As SQLiteTransaction = cn.BeginTransaction()
    '                Using cmd As SQLiteCommand = cn.CreateCommand()
    '                    cmd.Transaction = tran
    '                    For j As Integer = 0 To totalRows - 1
    '                        Dim row As DataRow = dt_s.Rows(j)
    '                        If row("sData").ToString() <> "" AndAlso
    '                               row("sColumns").ToString() <> "" Then
    '                            Dim cl As String = row("sColumns").ToString()
    '                            Dim dat As String = row("sData").ToString().Replace("¢", "'")
    '                            sb.Append(cl)
    '                            sb.Append(dat)
    '                            sb.AppendLine(";")
    '                        End If
    '                        ' Execute every 1000 rows

    '                        If (j + 1) Mod batchSize = 0 Then
    '                            If sb.Length > 0 Then
    '                                cmd.CommandText = sb.ToString()
    '                                cmd.ExecuteNonQuery()
    '                                sb.Clear()
    '                            End If
    '                        End If
    '                        ' Real progress 55 -> 95
    '                        Dim progress As Integer = 55 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 40))
    '                        If progress > lastProgress Then
    '                            lastProgress = progress
    '                            BackgroundWorker1.ReportProgress(progress)
    '                        End If
    '                    Next
    '                    ' Execute remaining rows
    '                    If sb.Length > 0 Then
    '                        cmd.CommandText = sb.ToString()
    '                        cmd.ExecuteNonQuery()
    '                        sb.Clear()
    '                    End If
    '                End Using
    '                '30,000 rows completed
    '                tran.Commit()
    '            End Using
    '        End Using
    '        'End If

    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub SqliteToMainInsert()
        Try
            Dim apiKey As ApiResult = StartupApiSession() ' အသစ်ထည့်ထား  get seasion Key
            If Not apiKey.Success Then
                MsgBox("Check your internet connection! " & apiKey.Message)
                Exit Sub
            End If
            '=================
            'Try
            '    Dim json As String = Await Get_SpleshData_JsonAsync(DbName, RegKey)
            '    'JSON Data ရရှိပြီ
            'Catch ex As Exception
            '    MessageBox.Show(ex.Message)
            'End Try
            '==================
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim dt_s As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/Get_SpleshData", jsonToSend)
            If api.Success Then
                dt_s = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_s = Nothing
            End If
            Dim totalRows As Integer = dt_s.Rows.Count
            If totalRows = 0 Then Exit Sub
            Dim dl As String = "Delete From   TblAppSett;" +
                "Delete From   TblLogin;" +
              "Delete From     TblStore;" +
               "Delete From    TblCounter;" +
               "Delete From    TblBankAcc;" +
               "Delete From    TblSaleInSP;" +
                 "Delete From  TblAccount;" +
                "Delete From   TblTopup;" +
                "Delete From   TblServices;" +
                 "Delete From  TblCatg;" +
              "Delete From     TblCurrency;" +
              "Delete From     TblUnit;" +
              "Delete From     TblCProfile;" +
                "Delete From   TblSProfile;"
            If CreateTBL_Off(dl) = False Then Exit Sub
            Dim sb As New StringBuilder()
            Dim batchSize As Integer = 1000
            Dim lastProgress As Integer = 55
            BackgroundWorker1.ReportProgress(55)
            Using cn As New SQLiteConnection(con_off)
                cn.Open()
                Using tran As SQLiteTransaction = cn.BeginTransaction()
                    Using cmd As SQLiteCommand = cn.CreateCommand()
                        cmd.Transaction = tran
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
                            ' Execute every 1000 rows

                            If (j + 1) Mod batchSize = 0 Then
                                If sb.Length > 0 Then
                                    cmd.CommandText = sb.ToString()
                                    cmd.ExecuteNonQuery()
                                    sb.Clear()
                                End If
                            End If
                            ' Real progress 55 -> 95
                            Dim progress As Integer = 55 + CInt(Math.Floor(((j + 1) / CDbl(totalRows)) * 40))
                            If progress > lastProgress Then
                                lastProgress = progress
                                BackgroundWorker1.ReportProgress(progress)
                            End If
                        Next
                        ' Execute remaining rows
                        If sb.Length > 0 Then
                            cmd.CommandText = sb.ToString()
                            cmd.ExecuteNonQuery()
                            sb.Clear()
                        End If
                    End Using
                    '30,000 rows completed
                    tran.Commit()
                End Using
            End Using
            'End If

        Catch ex As Exception

        End Try
    End Sub

    Public Sub Dload_Sqlite()
        'wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
        'wSrvPassword = KeyHide(SrvPassword).Replace("/", "£") ' Route တွေ မှာ pwd ဖြုတ်ရန်
        wDbName = KeyHide(DbName).Replace("/", "£")
        'HttpPrefix = SrvIPAddress
        'HttpPrefix = "http://" & SrvIPAddress & ":8065"
        'SrvIPAddress = SrvAddress.Replace("-", ".")
        'HttpPrefix = "https://localhost:44392"
        'https://tharapi.zaythe.shop
        BackgroundWorker1.ReportProgress(45)
        Dim p As Integer = 45

        SqliteToMainInsert()

        BackgroundWorker1.ReportProgress(95)
        'GetInfoBanner()
        BackgroundWorker1.ReportProgress(100)
    End Sub
    'Private Sub GetInfoBanner()
    '    'ftpServerPwd = ""
    '    Dim Path_ As String = Application.StartupPath & "\InfoBanner"
    '    Try
    '        If Not Directory.Exists(Path_) Then
    '            Directory.CreateDirectory(Path_)
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Openfilelocation ကို full permission ပေးဖို့လိုပါသည်။ Excellent ကို ဆက်သွယ်ပါ။")
    '    End Try
    '    Try
    '        Dim host As String = "" ' "ftp://" & SrvAddress.Trim & ":21/" & Banner_Img '"Eseller PC 19.7.2025.jpg" "150.95.91.165"
    '        If Not File.Exists(Path_ & "\" & Banner_Img) Then
    '            'Download
    '            Dim ftpwebrequest As FtpWebRequest = DirectCast(WebRequest.Create(host), FtpWebRequest)
    '            ftpwebrequest.Credentials = New NetworkCredential("Administrator", sf_SrvPwd) '
    '            ftpwebrequest.Method = WebRequestMethods.Ftp.DownloadFile
    '            ftpwebrequest.Timeout = "100000"
    '            Dim ftpwebres As FtpWebResponse = CType(ftpwebrequest.GetResponse(), FtpWebResponse)
    '            Dim ftpstream As Stream = ftpwebres.GetResponseStream()
    '            BackgroundWorker1.ReportProgress(50)

    '            Dim ftpfilestream As FileStream = File.Create(Path_ & "\" & Banner_Img)
    '            Dim buff(1024) As Byte
    '            Dim bytesread As Integer = 0
    '            While True
    '                bytesread = ftpstream.Read(buff, 0, buff.Length)
    '                If (bytesread = 0) Then Exit While
    '                ftpfilestream.Write(buff, 0, bytesread)
    '            End While
    '            ftpfilestream.Close()
    '            'End
    '        End If
    '    Catch ex As Exception
    '        MsgBox("Banner image download error. " & ex.Message)
    '    End Try
    'End Sub

    Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Using_SF_Version = lblSfVersion.Text
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("")
            System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo("")

            lblStatus.Text = "initializing....."
            SrvLogin = False
            create_sqlite_database()
            Chk_SqliteDb()

            CreateConfig()
                GetConfig_Reg()
            GetConfig()
            Try
                Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
                If str = "" Then
                    Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','0');"
                    CreateTBL_Off(d)
                End If
            Catch ex As Exception

            End Try


            Ho_AnnounceByShop = ""
            RegStd = False
            BackgroundWorker1.RunWorkerAsync()

        Catch Ex As Exception
            MsgBox("Er:" & Ex.Message)
        End Try
    End Sub

    'Private Sub FrmSplesh_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    Try
    '        Using_SF_Version = lblSfVersion.Text
    '        System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo("")
    '        System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo("")

    '        lblStatus.Text = "initializing....."
    '        SrvLogin = False
    '        create_sqlite_database()
    '        Chk_SqliteDb()
    '        Dim Get_AppData = ChkOwner()
    '        If Get_AppData = "" Then
    '            CreateConfig()
    '            GetConfig_Reg()
    '            GetConfig()
    '            'If DbName = "" Or SrvAddress = "" Then 'Or SrvPassword = ""
    '            '    FrmSFType.ShowDialog()
    '            'Else
    '            '    If SrvCloud = "f" Then
    '            '        Me.Hide()
    '            '        LoadOffReg()
    '            '        Exit Sub
    '            '    End If
    '            'End If

    '        End If
    '        Try
    '            Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
    '            If str = "" Then
    '                Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','0');"
    '                CreateTBL_Off(d)
    '            End If
    '        Catch ex As Exception

    '        End Try
    '        'sf_version = lblsf_version.Text
    '        Ho_AnnounceByShop = ""
    '        If Get_AppData = "" Then
    '            RegStd = False
    '            BackgroundWorker1.RunWorkerAsync()
    '        Else
    '            If IsConnectedToInternet() = False Then
    '                MsgBox("Internet မရပါ၊")
    '                End
    '            End If
    '            Intr_Condi = True
    '            Dim AppData() As String = Get_AppData.Split("£")
    '            RegKey = AppData(0).Trim
    '            DbName = AppData(1).Trim

    '            'SrvAddress = AppData(2).Trim
    '            'SrvPassword = AppData(3).Trim
    '            RegPhNo = AppData(4).Trim
    '            RegPhNo2 = AppData(5).Trim
    '            wDbName = KeyHide(wDbName).Replace("/", "£")
    '            If RegKey = "" Or DbName = "" Or RegPhNo = "" Then
    '                MsgBox("Invalid User!")
    '                Exit Sub
    '            Else
    '                LoadNetConn()
    '                'SrvPassword = ""
    '                Upd_PhNoGet(RegKey)
    '                'If SrvPassword = "" Then
    '                '    MsgBox("Cloud Server နှင့် ချိတ်ဆက်မရပါ၊ Internet ကို စစ်ဆေးပါ။")
    '                '    End
    '                'End If
    '                'conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
    '                SrvLogin = True
    '                Dload_Sqlite()
    '                RegAcNo = "Ex HO Acc"
    '                Form1.Show()
    '                Me.Visible = False
    '                Me.Hide()
    '                Form1.BringToFront()
    '            End If
    '        End If

    '    Catch Ex As Exception
    '        MsgBox("Er:" & Ex.Message)
    '    End Try
    'End Sub

    Private Sub LoadNetConn()
        LoadNicComboBox()
        GetInter_Div()
        BandwidthUpdateTimer.Start()
    End Sub

    Public Sub NewUsr()
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoNewUsr", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Dim Sq_lite As String = "Delete From TblSSaveDraft;"
                CreateTBL_Off(Sq_lite)
                FrmNewUsing.ShowDialog()
            End If

            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub
    'Public Sub NewUsr()
    '    Dim M_ As String = ""
    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
    '    M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,SalePPrice,CashType,St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj)"
    '    M_ = M_ & " values ('','2','0','0','0','0','0','0','" & RegKey & "','0','0') End;"

    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
    '    M_ = M_ & " WHERE rKey= '" & RegKey & "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'ကောင်တာ ၁','" & RegKey & "') End;"

    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
    '    M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'Main Store','" & RegKey & "') End;"

    '    Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
    '    ad = ad + "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_Record_BPrice,pr_EditStkAdj,ps_Order"

    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
    '    M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
    '    M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
    '    M_ = M_ & "p_Setting,ps_rePrint,ps_EdSale," + ad + ") values (N'"
    '    M_ = M_ & "Admin" & "',N'1',N'PC','','0','" & RegKey & "','1','1','1','1','"
    '    M_ = M_ & "1','1','1','1','1','1','1','"
    '    M_ = M_ & "1','1','1','1','1','1','"
    '    M_ = M_ & "1','1','1','1','1','1','1','1','"
    '    M_ = M_ & "1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1','1') End;"
    '    If CreateTBL(M_) = True Then
    '        Dim Sq_lite As String = "Delete From TblSSaveDraft;"
    '        CreateTBL_Off(Sq_lite)
    '        FrmNewUsing.ShowDialog()
    '    Else
    '        End
    '    End If
    '    ' '   ps_edSale = dt.Rows(0).Item("ps_EdSale")
    'End Sub

    Private Sub LoadNicComboBox()
        Adapters = NetworkInterface.GetAllNetworkInterfaces
        Dim NetInterfaceFilter As NetworkInterfaceType() = {NetworkInterfaceType.Ethernet, NetworkInterfaceType.Ppp, NetworkInterfaceType.Wireless80211}
        NICComboBox.Items.Clear()
        For Each nic As NetworkInterface In NetworkBW.GetNetInteface
            NICComboBox.Items.Add(nic)
        Next
    End Sub
    Private Function GetInter_Div() As Boolean
        For i As Integer = 0 To NICComboBox.Items.Count - 1
            If BandwidthPerSec_Check(NICComboBox.Items(i).GetIPv4Statistics) = True Then
                CurrentNetworkInterface = NICComboBox.Items(i)
                'Exit For
                Return True
            End If
        Next
        Return False
    End Function
    Private Function BandwidthPerSec_Check(ByVal NStatus As IPv4InterfaceStatistics) As Boolean
        Try
            Static LastUpload As Long = NStatus.BytesSent
            Static LastDownload As Long = NStatus.BytesReceived
            Dim Up = NStatus.BytesSent - LastUpload
            Dim Down = NStatus.BytesReceived - LastDownload
            If Down > 0 And Up > 0 Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub BandwidthPerSec(ByVal NStatus As IPv4InterfaceStatistics)
        Try
            Static LastUpload As Long = NStatus.BytesSent
            Static LastDownload As Long = NStatus.BytesReceived
            Dim Up = NStatus.BytesSent - LastUpload
            Dim Down = NStatus.BytesReceived - LastDownload
            Dim GetDta_1() As String = BytesConverter(If(Down < 0, 0, Down), True)
            Dim lbl1 As String = GetDta_1(0)
            Dim lbl2 As String = GetDta_1(1)
            Dim GetDta_2() As String = BytesConverter(If(Up < 0, 0, Up), False)
            Dim lbl3 As String = GetDta_2(0)
            lblNet.Text = lbl2 & lbl1 & "/s, Upload: " & lbl3 & "/s"
            If lbl2 <> "" Then
                lblNet.ForeColor = Color.Red
            Else
                lblNet.ForeColor = Color.Black
            End If
            LastUpload = NStatus.BytesSent
            LastDownload = NStatus.BytesReceived
        Catch ex As Exception

        End Try
    End Sub
    Public Function BytesConverter(ByVal bytes As Long, ByVal lowStd As Boolean) As Array
        Dim Rtn() As String
        ReDim Rtn(1)
        Dim KB As Long = 1024
        Dim MB As Long = KB * KB
        Dim GB As Long = KB * KB * KB
        Dim TB As Long = KB * KB * KB * KB
        Rtn(0) = "0 Bytes"
        Rtn(1) = ""
        Dim Str As String = ""
        Select Case bytes
            Case Is <= KB
                Rtn(0) = bytes & " Bytes"
            Case Is > TB
                Rtn(0) = (bytes / KB / KB / KB / KB).ToString("0.00") & " TB"
            Case Is > GB
                Rtn(0) = (bytes / KB / KB / KB).ToString("0.00") & " GB"
            Case Is > MB
                Rtn(0) = (bytes / KB / KB).ToString("0.00") & " MB"
            Case Is > KB
                If lowStd = True Then
                    If (bytes / KB) < 512 Then Rtn(1) = "Internet connection Is poor. Download: "
                End If
                Rtn(0) = Str & (bytes / KB).ToString("0.00") & " KB"
        End Select
        Return Rtn
    End Function
    Private Sub BandwidthUpdateTimer_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BandwidthUpdateTimer.Tick
        If IsNothing(CurrentNetworkInterface) = False Then
            BandwidthPerSec(CurrentNetworkInterface.GetIPv4Statistics)
        End If
    End Sub

    Public Function GetSrvConn() As String
        ServicePointManager.Expect100Continue = True
        ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
        Dim tClient As WebClient = New WebClient
        Dim dl As String = "https://fs13n4.sendspace.com/dl/8e961edcb35f8dd16558800758ac2ac8/618537cd66669c4b/654fyq/ExConn.dll"
        Dim Str = tClient.DownloadData("https://drive.google.com/uc?export=download&id=14XrXUllKXLLQKm7ZEsKURkrqYLVjtxBr") ' tClient.DownloadData(url)
        Dim get_ As String = Encoding.UTF8.GetString(Str)
        'https://drive.google.com/file/d/14XrXUllKXLLQKm7ZEsKURkrqYLVjtxBr/view?usp=drive_link
        Return get_
    End Function

End Class