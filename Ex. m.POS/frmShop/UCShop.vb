Imports System.ComponentModel
Imports System.Data.SQLite
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports Newtonsoft.Json.Linq

Public Class UCShop
    Public Shared U As UCShop
    Public Shared lblStd As Panel
    Public Shared cbo_Ctr As ComboBox
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Public Shared Ctr_Closing As DataTable = New DataTable()
    Dim lan_FillDetails, lan_NotPrtAdmin, lan_InvOffUsed, lan_UsedOthCom, lan_PressLogin, lan_CloudToLocal, lan_OfftoCloud As String

    Private Declare Function ShowWindow Lib "user32" (ByVal hWnd As System.IntPtr, ByVal nCmdShow As Long) As Long
    Private Const SW_RESTORE = 9
    Public Shared OffSaleTimer As Timer

    ' Form ထဲမှာ ထည့်ပါ
    Private _checkingConnection As Boolean = False
    Private _isOnline As Boolean = False
    Public Sub loadIni()
        If isPcMDLoad = 1 Then
            LinkLabel2.Visible = True
        Else
            LinkLabel2.Visible = False
        End If
        lblRegPhNo.Text = Ln_PhNo
        txtAncByShop.Text = Ho_AnnounceByShop.Replace(vbCrLf, " ")

        lan_FillDetails = "အချက်အလက်ပြည့်စုံစွာထည့်ပါ"
        lan_NotPrtAdmin = "အသုံးပြုသူအမည်၊ Admin ဖြင့်အသုံးပြုမရပါ။"
        lan_InvOffUsed = "Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။"
        lan_UsedOthCom = " သည် အခြား computer တွင်အသုံးပြုနေသည်။"
        lan_PressLogin = "အချက်များဖြည့်ပြီး Login ကိုနိပ်ပါ"
        lan_CloudToLocal = "Cloud database မှ data များကို local database သို့ ထည့်မည်(synchronizing)"
        lan_OfftoCloud = "Excellent Multi POS (offline) data များကို mPOS cloud database သို့ ပြောင်းမည်။"
        OffSaleTimer = Me.Timer1
        AddHandler OffSaleTimer.Tick, AddressOf Timer1_TickAsync
        btnOfftoOn.Visible = False

        'If SrvCloud = "f" Then
        '    LoginBalance = 0
        '    lblAccAmt.Visible = False
        '    lblExpAmt.Visible = False
        '    Label10.Visible = False
        '    lblurlShop.Visible = False
        '    PicWeb.Visible = False
        'Else
        If Intr_Condi = True Then
            Off_to_On_Sale_Check()
        End If
        Load_User()

        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        lblStd = Me.Panel2
        cbo_Ctr = Me.cboCounter
        AddHandler cbo_Ctr.TextChanged, AddressOf cboCounter_TextChanged
        Load_Counter()
        lblShopName.Text = x_ShpName
        lblOther.Text = x_Shpinfo
        lblAcNo.Text = RegAcNo
        lblExpAmt.Text = Tp(LoginBalance)

        If LoginBalance < 1000 Then
            lblExpAmt.ForeColor = Color.Red
        Else
            lblExpAmt.ForeColor = Color.FromArgb(255, 102, 0)
        End If

        If LoginStore = "" Or LoginUser = "" Or LoginCounter = "" Then
            lblStd.BackgroundImage = My.Resources.down_empty
            Button4.Visible = True
            cboStore.Enabled = True
            cboCounter.Enabled = True
            CboUName.Enabled = True
        Else
            lblStd.BackgroundImage = My.Resources.succcess
            cboStore.Text = LoginStore
            CboUName.Text = LoginUser
            cbo_Ctr.Text = LoginCounter
            Button4.Visible = False
            cboStore.Enabled = False
            cboCounter.Enabled = False
            CboUName.Enabled = False
        End If
        txtSDate.Enabled = False
    End Sub

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub Load_Counter()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Counter From TblCounter Where Counter <> ''", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Counter From TblCounter Where Counter <> ''", con_off)
        da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Counter") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cbo_Ctr.DataSource = ds.Tables("A")
        cbo_Ctr.DisplayMember = "Counter"
    End Sub
    Private Sub Load_User()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UserName From TblLogin  Where UserName <> ''", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UserName From TblLogin  Where UserName <> ''", con_off)
        da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UserName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        CboUName.DataSource = ds.Tables("A")
        CboUName.DisplayMember = "UserName"
    End Sub
    '==================
    'Private Async Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
    '    If _checkingConnection Then Return
    '    _checkingConnection = True
    '    Try
    '        Dim host As String = SrvAddress
    '        If String.IsNullOrWhiteSpace(host) Then host = "www.google.com"
    '        ' 443 ကို မိမိ POS API သုံးနေတဲ့ port နဲ့ ကိုက်အောင် ပြောင်းပါ
    '        _isOnline = Await CanConnectAsync(host.Trim(), 443, 3000)
    '        ' ဥပမာ - ကိုယ့် Form မှာ status label ရှိရင်
    '        ' lblNetStatus.Text = If(_isOnline, "Online", "Offline")
    '    Finally
    '        _checkingConnection = False
    '    End Try
    'End Sub

    'Private Async Function CanConnectAsync(host As String,
    '                                   port As Integer,
    '                                   timeoutMs As Integer) As Task(Of Boolean)
    '    If Not NetworkInterface.GetIsNetworkAvailable() Then Return False
    '    Using client As New TcpClient()
    '        Dim connectTask As Task(Of Boolean) = TryConnectAsync(client, host, port)
    '        Dim finished As Task = Await Task.WhenAny(connectTask, Task.Delay(timeoutMs))
    '        If finished Is connectTask Then Return Await connectTask
    '        ' Timeout ရောက်ရင် Using က client ကို ပိတ်ပေးမယ်
    '        Return False
    '    End Using
    'End Function

    'Private Async Function TryConnectAsync(client As TcpClient,
    '                                   host As String,
    '                                   port As Integer) As Task(Of Boolean)
    '    Try
    '        Await client.ConnectAsync(host, port).ConfigureAwait(False)
    '        Return True
    '    Catch ex As SocketException
    '        Return False
    '    Catch ex As ObjectDisposedException
    '        ' Timeout ကြောင့် client ပိတ်လိုက်တဲ့အခါ
    '        Return False
    '    Catch ex As ArgumentException
    '        Return False
    '    End Try
    'End Function
    '===========================
    Private Async Function Timer1_TickAsync(ByVal sender As Object, ByVal e As System.EventArgs) As Task 'Handles Timer1.Tick
        If SrvLogin = False Then
            If Intr_Condi = False Then
                Exit Function
            End If
        End If
        '====================
        If _checkingConnection Then Return
        _checkingConnection = True
        Try
            Dim isOnline As Boolean = Await IsConnectedToInternetAsync()
            If Me.IsDisposed OrElse Me.Disposing Then Return
            If isOnline Then
                Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale  LIMIT 1") 'Where VrNo IS NOT NULL
                If Chk > 0 Then
                    If BackgroundWorker1.IsBusy = False Then
                        BackgroundWorker1.RunWorkerAsync()
                        ' Else
                        '    MsgBox("Busy")
                    End If
                Else
                    OffLineSale_have = 1
                    OffSaleTimer.Stop()
                    lblOfflineSale.Text = ""
                End If
                '    btnConnection.BackgroundImage = My.Resources.connect
                '    If Not chk_Down Then CkDownToLocal()
                'Else
                '    btnConnection.BackgroundImage = My.Resources.connect_no
            End If
        Finally
            _checkingConnection = False
        End Try

        'If _checkingConnection Then Return
        '_checkingConnection = True
        'Try
        '    Dim host As String = SrvIPAddress
        '    If String.IsNullOrWhiteSpace(host) Then host = "www.google.com"
        '    ' 443 ကို မိမိ POS API သုံးနေတဲ့ port နဲ့ ကိုက်အောင် ပြောင်းပါ
        '    _isOnline = Await CanConnectAsync(host.Trim(), 443, 3000)
        '    ' ဥပမာ - ကိုယ့် Form မှာ status label ရှိရင်
        '    ' lblNetStatus.Text = If(_isOnline, "Online", "Offline")
        'Finally
        '    _checkingConnection = False
        'End Try
        '===============
        'If IsConnectedToInternet() = True Then
        'If _checkingConnection Then
        '    '   Dim O_ As String = GetID_to_String("sELECT Top(1) AID From TblStockUpd")
        '    Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale  LIMIT 1") 'Where VrNo IS NOT NULL
        '    If Chk > 0 Then
        '        If BackgroundWorker1.IsBusy = False Then
        '            BackgroundWorker1.RunWorkerAsync()
        '            ' Else
        '            '    MsgBox("Busy")
        '        End If
        '    Else
        '        OffLineSale_have = 1
        '        OffSaleTimer.Stop()
        '        lblOfflineSale.Text = ""
        '    End If
        'End If
    End Function
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OffSaleTimer.Stop()
        OfflineSaleOnline()
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Form1.lblNet.Text = ""
        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
        If Chk > 0 Then
            OffSaleTimer.Start()
        Else
            OffLineSale_have = 1
        End If
    End Sub
    Private Sub Off_to_On_Sale_Check()
        If IsConnectedToInternet() = True Then
            Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale LIMIT 1")
            If Chk <> 0 Then
                OffSaleTimer.Start()
                lblOfflineSale.Text = "Offline sale ရှိပါသည်။"
            Else
                lblOfflineSale.Text = ""
            End If
        End If
    End Sub
    Private Function Prv_ClosingAmtAsync() As DataTable
        If Intr_Condi = True Then
            'Dim da1 As SqlDataAdapter
            'Dim ds1 As New DataSet
            'da1 = New SqlDataAdapter("SELECT CtrName,CtrAmt,AID FROM dbo.GetCounterAmt('" & RegKey & "')", conn)
            'da1.Fill(ds1, "F")
            'If ds1.Tables("F").Rows().Count > 0 Then
            '    Return ds1.Tables("F")
            'Else
            '    Return Nothing
            'End If
            '===============
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor

            Dim api As ApiResult = PostJsonToApi_2("Shop/getCounterBalance", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                Return api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Return Nothing
            End If
            '===============
        Else
            Dim da1 As SQLiteDataAdapter
            Dim ds1 As New DataSet
            Dim Ad1 As String = "IFNULL((Select  IFNULL(D.ExtAmt,0) From TblCounterInOut As D Where D.CtrName = S.Counter and SOpStd = '1' Order By AID DESC LIMIT 1),0) as CtrAmt,"
            Dim Ad2 As String = "IFNULL((Select AID From TblCounterInOut As D Where D.CtrName = S.Counter  Order By AID DESC LIMIT 1),0) as AID"
            Dim Sq_ As String = "Select S.Counter as CtrName," & Ad1 & Ad2 & " from TblCounter As S"
            da1 = New SQLiteDataAdapter(Sq_, con_off)
            da1.Fill(ds1, "F")
            If ds1.Tables("F").Rows().Count > 0 Then
                Return ds1.Tables("F")
            Else
                Return Nothing
            End If
        End If
    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboStore.Text = "" Or CboUName.Text = "" Or cboCounter.Text = "" Then
            MsgBox(lan_FillDetails)
            Exit Sub
        End If
        If Intr_Condi = True Then
            If St_BackDateSale = 0 Then
                OnlineCLogin()
            Else
                OnlineCLoginNotOpening()
            End If
        Else
            OfflineCLogin()
        End If
        Form1.BtnExit.Text = "ဆိုင်ပိတ်ရန်"
    End Sub

    Private Sub OnlineCLoginNotOpening()
        isStockAdjFinish = False
        Dim SrvDate As String = ""
        Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        '======================
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = cboStore.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_2("Shop/DoShopLoginNotOpening", jsonToSend)
        Dim Dt As DataTable
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            Dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Dt = Nothing
        End If
        '======================
        'Dim St_Sql As String = "Select Top(1)  StoreDate,ISNULL(StartVrNo,0) As StartVrNo,FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" & RegKey &
        '    "' and Store = N'" & cboStore.Text & "' and StoreDate =  '" + Today.Date + "'"
        'Dim ds As New DataSet
        'Dim da As SqlDataAdapter
        'da = New SqlDataAdapter(St_Sql, conn)
        'da.Fill(ds, "E")
        If Dt.Rows.Count > 0 Then
            Dim Adjday_ As Integer = Dt.Rows(0).Item("AdjDay")
            Dim curDay As Integer = Today.Day
            If (Adjday_ = curDay) Then isStockAdjFinish = True
            LoginStVrNo = ChangeNumber(Dt.Rows(0).Item("StartVrNo").ToString) + 1
            SrvDate = Dt.Rows(0).Item("FormattedDateTime").ToString
        Else

            '======================
            Dim Jo As New JObject()
            Jo("RegKey") = RegKey
            Jo("Store") = cboStore.Text
            Dim Jts As String = Jo.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api_2 As ApiResult = PostJsonToApi_2("Shop/DoShopLoginNotOpening_2", Jts)
            Dim Dt_2 As DataTable
            Me.Cursor = Cursors.Arrow
            If api_2.Success Then
                Dt_2 = api_2.Table
            Else
                MsgBox("Error: " & api_2.Message & " (Code: " & api_2.ErrorCode & ")")
                Dt_2 = Nothing
            End If
            '======================
            'Dim Get_() As String
            'Get_ = GetString_to_2Val("Select Top(1) FORMAT(GETDATE(), 'yyyy-MM-dd') AS FormattedDateTime,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" &
            '                         RegKey & "' and Store = N'" & cboStore.Text & "'")
            Dim Adjday_ As Integer = CInt(Dt_2.Rows(0).Item("AdjDay").ToString)
            Dim curDay As Integer = Today.Day
            If (Adjday_ = curDay) Then isStockAdjFinish = True
            SrvDate = Dt_2.Rows(0).Item("FormattedDateTime").ToString
            If SrvDate <> "" Then
                '===================
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("SrvDate") = SrvDate
                jsonObjectnew("Store") = cboStore.Text
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteLogin", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        LoginStVrNo = 1
                    Else
                        MsgBox(responseDictnew("message").ToString())
                        Exit Sub
                    End If
                End If

            Else
                MsgBox("Invalid  store!")
                Exit Sub
            End If
        End If
        With FrmCPwd
            txtSDate.Text = SrvDate ' Today.Date
            LoginDate = SrvDate 'Today.Date ' ds.Tables("E").Rows(0).Item("StoreDate")
            .St_ = cboStore.Text
            .Ctr_ = cbo_Ctr.Text
            .Usr_ = CboUName.Text
            .Ctr_Amt = OAmt
            .ShowDialog()
            txtSDate.Text = SrvDate ' Today.Date
            Form1.lblShop.Text = cboStore.Text
            'If SrvCloud = "f" Then SetSrtName()
            If .loginStd = True Then
                CtAmtSet()
                UpdOpenIng()
                Button4.Visible = False
            End If
        End With
    End Sub
    Private Sub OnlineCLogin()
        isStockAdjFinish = False
        Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        '======================
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Store") = cboStore.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_2("Shop/DoShopLogin", jsonToSend)
        Dim Dt As DataTable
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            Dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Dt = Nothing
        End If
        '======================
        'Dim St_Sql As String = "Select Top(1)  ISNULL(StoreStd,0) As StoreStd,StoreDate,ISNULL(StartVrNo,'') As StartVrNo,ISNULL(AdjDay,0) as AdjDay From TblStore where rKey = '" & RegKey &
        '    "' and Store = N'" & cboStore.Text & "'"
        'Dim ds As New DataSet
        'Dim da As SqlDataAdapter
        'da = New SqlDataAdapter(St_Sql, conn)
        'da.Fill(ds, "E")
        If Dt.Rows.Count > 0 Then
            Dim Adjday_ As Integer = Dt.Rows(0).Item("AdjDay")
            Dim curDay As Integer = Today.Day
            If (Adjday_ = curDay) Then isStockAdjFinish = True 'Or Adjday_ = 0
            If Dt.Rows(0).Item("StoreStd") = 0 Then
                With FrmCashierPwd
                    .St_ = cboStore.Text
                    .Ctr_ = cbo_Ctr.Text
                    .Usr_ = CboUName.Text
                    .Ctr_Amt = OAmt
                    .ShowDialog()
                    Form1.lblShop.Text = cboStore.Text
                    txtSDate.Text = LoginDate
                    'If SrvCloud = "f" Then SetSrtName()
                    If .loginStd = True Then
                        CtAmtSet()
                        UpdOpenIng()
                        Button4.Visible = False
                        cboStore.Enabled = False
                        cboCounter.Enabled = False
                        CboUName.Enabled = False
                    End If
                End With
            Else
                With FrmCPwd
                    txtSDate.Text = LoginDate
                    LoginDate = Dt.Rows(0).Item("StoreDate")
                    LoginStVrNo = Dt.Rows(0).Item("StartVrNo").ToString
                    .St_ = cboStore.Text
                    .Ctr_ = cbo_Ctr.Text
                    .Usr_ = CboUName.Text
                    .Ctr_Amt = OAmt
                    .ShowDialog()

                    'Dim updSt As String = "Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = N'" + cboStore.Text + "';"
                    CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + cboStore.Text + "';")
                    txtSDate.Text = LoginDate
                    Form1.lblShop.Text = cboStore.Text
                    'If SrvCloud = "f" Then SetSrtName()
                    If .loginStd = True Then
                        CtAmtSet()
                        UpdOpenIng()
                        Button4.Visible = False
                        cboStore.Enabled = False
                        cboCounter.Enabled = False
                        CboUName.Enabled = False
                    End If
                End With
            End If
        Else
            MsgBox("Invalid pwd or Empty store!")
        End If
    End Sub
    'Private Sub SetSrtName()
    '    Dim Ins_1 As String = ""
    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SqlDataAdapter
    '    da = New SqlDataAdapter("Select StockName,Barcode,Store From TblStock Where Store = N'" & LoginStore & "'", conn)
    '    da.Fill(ds, "A")
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
    '            With ds.Tables("A").Rows(i)
    '                Ins_1 = Ins_1 & "Update TblStock set SrtSName = N'" & MMWords(.Item("StockName").ToString) & "' Where Barcode = N'" & .Item("Barcode").ToString & "' and Store = N'" & .Item("Store").ToString & "';"
    '            End With
    '            If (i / 500) = 0 Then
    '                CreateTBL(Ins_1)
    '                Ins_1 = ""
    '            End If
    '        Next
    '        If Ins_1 <> "" Then
    '            CreateTBL(Ins_1)
    '        End If
    '    End If
    'End Sub
    Private Sub UpdOpenIng()
        For i As Integer = 0 To Ctr_Closing.Rows.Count - 1
            With Ctr_Closing.Rows(i)
                If .Item("CtrName").ToString = cbo_Ctr.Text Then
                    .Item("CtrAmt") = ChangeNumber(txtOpAmt.Text)
                End If
            End With
        Next
    End Sub
    Private Sub OfflineCLogin()
        Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
        Dim St_Sql As String = "Select  IFNULL(StoreStd,0) As StoreStd,StoreDate,IFNULL(StartVrNo,'') As StartVrNo From TblStore where  Store = '" & cboStore.Text & "' LIMIT 1"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(St_Sql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            If ds.Tables("E").Rows(0).Item("StoreStd") = 0 Then
                With FrmCashierPwd
                    .St_ = cboStore.Text
                    .Ctr_ = cbo_Ctr.Text
                    .Usr_ = CboUName.Text
                    .Ctr_Amt = OAmt
                    .ShowDialog()
                    Form1.lblShop.Text = cboStore.Text
                    txtSDate.Text = LoginDate
                    If .loginStd = True Then
                        CtAmtSet()
                    End If
                End With
            Else
                With FrmCPwd
                    txtSDate.Text = LoginDate
                    LoginDate = ds.Tables("E").Rows(0).Item("StoreDate")
                    LoginStVrNo = ds.Tables("E").Rows(0).Item("StartVrNo").ToString
                    .St_ = cboStore.Text
                    .Ctr_ = cbo_Ctr.Text
                    .Usr_ = CboUName.Text
                    .Ctr_Amt = OAmt
                    .ShowDialog()
                    txtSDate.Text = LoginDate
                    Form1.lblShop.Text = cboStore.Text
                    If .loginStd = True Then
                        CtAmtSet()
                        'logoUpd()
                    End If
                End With
            End If
        Else
            MsgBox("Empty store!")
        End If
    End Sub

    Private Sub CtAmtSet()
        If Intr_Condi = True Then
            Dim Abt As String = "ကောင်တာစာရင်းဖွင့်ငွေ"
            Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
            'Dim M_ As String = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark,CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('"
            'M_ = M_ & LoginDate & "',N'" & cbo_Ctr.Text & "',N'" & CboUName.Text & "',N'" & LoginStore & "','0','0',N'" & Abt & "','" & TimeOfDay() & "','','','CASH','" & RegKey & "','1','" & OAmt & "','0','" & Ctr_Section_AID & "');"
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("LoginDate") = LoginDate.ToString
            jsonObjectnew("cbo_Ctr") = cbo_Ctr.Text
            jsonObjectnew("CboUName") = CboUName.Text
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("Abt") = Abt
            jsonObjectnew("OAmt") = OAmt.ToString
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoShopInSetCtrAmt", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    CreateTBL_Off("Delete From TblCounterInOut;")
                Else
                    MsgBox("Faill Counter opening!")
                End If
            End If

            'If CreateTBL(M_) = True Then
            '            CreateTBL_Off("Delete From TblCounterInOut;")
            '        Else
            '            MsgBox("Faill Counter opening!")
            '        End If
        Else
            Dim Abt As String = "ကောင်တာစာရင်းဖွင့်ငွေ"
            Dim OAmt As Double = ChangeNumber(txtOpAmt.Text)
            Dim M_ As String = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark,CashType,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('"
            M_ = M_ & LoginDate & "','" & cbo_Ctr.Text & "','" & CboUName.Text & "','" & LoginStore & "','0','0','" & Abt & "','" & TimeOfDay() & "','','','CASH','1','" & OAmt & "','0','" & Ctr_Section_AID & "');"
            Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2) values ('" & Today.Date & "',""" & M_ & """,'')"
            'Dim offQy As String = InOut_OffSale(InAmt_, 0, "ကုန်ရောင်း vr. no. " & P_Vr(0), "Offline Sale", CashType, P_Vr(3))
            If CreateTBL_Off(M_) = True Then
                CreateTBL_Off(SqLiteSave)
            Else
                MsgBox("Faill Counter opening!")
            End If
        End If
    End Sub
    Private Sub UCShop_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        'btnDataTran.BackgroundImage = My.Resources.sale_credit_sale
        'If SrvCloud = "f" Then
        '    lblurlShop.Text = ""
        'Else
        If Intr_Condi = True Then
            'Dim w_ As String = HostApi.Replace("api", "")
            'lblurlShop.Text = w_ & "shop/" & RegKey
        End If
        'End If
        Ctr_Closing = Prv_ClosingAmtAsync()
    End Sub
    Public Sub Relogin()
        Ctr_Closing = Prv_ClosingAmtAsync()
    End Sub

    Declare Auto Function FindWindow Lib "User32.dll" (ByVal lpClassName As String, ByVal lpWindowName As String) As IntPtr
    Declare Auto Function SetForegroundWindow Lib "User32.dll" (ByVal Hwnd As IntPtr) As Long
    Declare Auto Function FindWindowEx Lib "User32.dll" (ByVal hwndParent As IntPtr, ByVal hwndChildAfter As IntPtr, ByVal lpszClass As String, ByVal lpszWindow As String) As IntPtr
    Declare Auto Function SetWindowPos Lib "User32.dll" (ByVal hWnd As Long, ByVal hWndInsertAfter As Long, ByVal X As Long, ByVal Y As Long, ByVal cx As Long, ByVal cy As Long, ByVal wFlags As Long)
    Const HWND_TOPMOST = -1
    Const HWND_NOTOPMOST = -2
    Const SWP_NOSIZE = &H1
    Const SWP_NOMOVE = &H2
    Const SWP_NOACTIVATE = &H10
    Const SWP_SHOWWINDOW = &H40

    Declare Auto Function ShowWindow Lib "User32.dll" (handle As IntPtr, nCmdShow As Integer) As Boolean
    Declare Auto Function IsIconic Lib "User32.dll" (handle As IntPtr) As Boolean

    ' Method 1
    Private Sub StartOrShowProcess(ByVal strProcessName As String)
        Try
            Dim handle As IntPtr
            Dim proc As Process() = Process.GetProcessesByName(strProcessName)
            If proc.Count > 0 Then
                For Each procP As Process In proc
                    handle = procP.MainWindowHandle
                    ' Do we have handle and minimized or not minimized?
                    If handle <> 0 Then
                        ShowWindow(handle, 9)
                        SetForegroundWindow(handle)
                    End If

                Next
            Else 'Not running or started...
                ''   Process.Start(Application.StartupPath & "\ZayThe.POS.Updater.exe", l_app)
                Process.Start(Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe", RegAcNo)
            End If

        Catch ex As Exception
            'Handle your error...
        End Try
    End Sub

    Private Sub btnChat_Click(sender As Object, e As EventArgs)

        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
            If ChkLoginUserStd() <> "" Then
                MsgBox(LoginUser & lan_UsedOthCom)
                Exit Sub
            End If
        End If

        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
            End
        End If
        Dim path_ As String = Application.StartupPath & "\LiveChatClient\Live Chat - Client.exe"
        If File.Exists(path_) Then
            StartOrShowProcess("Live Chat - Client")
        Else
            MsgBox("Live Chat ကို အသုံးပြု၍ မရနိုင်ပါ။")
        End If
    End Sub

    'Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnDataTran.Click
    '    Dim d2 As Integer = MessageBox.Show(lan_OfftoCloud, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '    If d2 = 6 Then
    '        If LoginStore = "" Then
    '            MessageBox.Show(lan_PressLogin, "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            Exit Sub
    '        End If
    '        'Set Admin Pwd
    '        With FrmOwnerPwd
    '            .ShowDialog()
    '            If .OwnerPwd = True Then
    '                FrmSelectDataTransfer.ShowDialog()
    '            Else
    '                MsgBox("Wrong owner password!")
    '            End If
    '        End With
    '    End If
    'End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim d2 As Integer = MessageBox.Show("Manual update လုပ်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            'Dim l_app As String = "ftp://" & SrvAddress.Trim & ":21" & sf_url & "£" & sf_details & "£" & sf_versionNew & "£" & sf_SrvUName & "£" & sf_SrvPwd
            'If System.IO.File.Exists(Application.StartupPath & "\ZayThe.POS.Updater.exe") Then Process.Start(Application.StartupPath & "\ZayThe.POS.Updater.exe", l_app)
            End
        End If
    End Sub

    Private Sub cboCounter_TextChanged(sender As Object, e As EventArgs) 'Handles cboCounter.TextChanged
        For i As Integer = 0 To Ctr_Closing.Rows.Count - 1
            With Ctr_Closing.Rows(i)
                If .Item("CtrName").ToString = cbo_Ctr.Text Then
                    txtOpAmt.Text = .Item("CtrAmt")
                    Ctr_Section_AID = .Item("AID")
                End If
            End With
        Next
    End Sub
    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim str1 As String = lblurlShop.Text
        ' String.Copy(str1)
        Clipboard.SetText(str1)
    End Sub

    Private Sub lblurlShop_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblurlShop.LinkClicked
    End Sub

    Private Sub btnOfftoOn_Click(sender As Object, e As EventArgs) Handles btnOfftoOn.Click
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox(lan_InvOffUsed)
                Exit Sub
            End If
        End If
        If LoginStore = "" Then
            MessageBox.Show(lan_PressLogin, "Must Do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
    End Sub

    Private Sub UCShop_Leave(sender As Object, e As EventArgs) Handles Me.Leave

    End Sub
End Class
