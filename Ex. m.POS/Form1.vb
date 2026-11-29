Imports System.Data.SqlClient
Imports System.IO
Imports System.Net.NetworkInformation
Imports System.Net.Sockets
Imports Newtonsoft.Json.Linq

Public Class Form1
    Dim UC_Purchase As UC_P2 = New UC_P2
    Dim UC_PurchaseOut As UC_POut2 = New UC_POut2
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_SettingOut As UCSettingOutLine = New UCSettingOutLine
    Dim UC_SetAdding As UCSet_Shop = New UCSet_Shop
    Dim UC_RtnOut As UCRtnOut = New UCRtnOut
    Dim UC_RtnEdit As UCRtnEdit = New UCRtnEdit
    Dim UC_RptOut As UCRptOut = New UCRptOut
    Dim UC_RptPSale As UCRpt_PS = New UCRpt_PS
    Dim UC_IOIn As UCOthIn = New UCOthIn
    Dim UC_IOUnder As UCIOOut = New UCIOOut
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    Dim UC_ShopClose As UCCloseShop = New UCCloseShop
    'Dim UC_Bonus As UCBonus = New UCBonus

    Public Loading_DfStore As Boolean
    Dim img_Home As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Home.png")
    Dim img_Sale As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Sale.png")
    Dim img_Purcahse As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Purchase.png")
    Dim img_PRtn As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\edit.png")
    Dim img_InOut As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\InOut.png")
    Dim img_Report As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Report.png")
    Dim img_Setting As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Setting.png")
    Dim img_Exit As Image = Image.FromFile(Application.StartupPath & "\xData\xAppImg\Deshboard\Exit.png")

    Dim chk_Down As Boolean
    Public dwn_DefineStore As Integer
    Public chkDownTimer As Timer
    Private Delegate Sub UICallback()

    Private _checkingConnection As Boolean = False
    'Private _isOnline As Boolean = False
    'Dim DoOfflineToOnline As Boolean
    Public Sub UCFormPanel(ByVal v1 As Object, ByVal pnl As Panel)
        If pnl.Controls.Count > 0 Then
            pnl.Controls.RemoveAt(0)
        End If
        pnl.Controls.Clear()
        Dim UC As UserControl = TryCast(v1, UserControl)
        UC.Dock = DockStyle.Fill
        UC.AutoSize = True

        pnl.Controls.Add(UC)
        UC.Show()
    End Sub
    Public Function Ctrl_Check(ByVal pnl As Panel, ByVal pnlName As String) As Boolean
        If pnl.Controls.Count > 0 Then
            If pnl.Controls(0).Name = pnlName Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If
        'Else
        If LoginStore = "" Then 'And LoginAdmin = False
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        'If LoginAdmin = True Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                Exit Sub
            End If
            'If ChkLoginUserStd() = False Then
            '    MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            '    Exit Sub
            'End If
        End If
        'End If
        If Std_Currency <> "" Then
            Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
            Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnPurchase.BackColor = Sl_MainLeft
        UCFormPanel(UC_Purchase, Panel_Main)
        UCFormPanel(UC_PurchaseOut, Panel_Out)
        UC_PurchaseOut.OthClick(True)
        UC_Purchase.LoadIni()
        UC_PurchaseOut.InClr()
        UC_PurchaseOut.IniLoad()
        UC_PurchaseOut.btnPurchase.BackgroundImage = My.Resources.sale_select
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        'LoadNoti()
        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If
        'Else
        If LoginStore = "" Then 'And LoginAdmin = False
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Intr_Condi = True And SrvLogin = False Then
            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                Exit Sub
            End If
            'If ChkLoginUserStd() = False Then
            '    MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
            '    Exit Sub
            'End If
        End If
        'End If
        If Std_Currency <> "" Then
            Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
            Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
        End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnSale.BackColor = Sl_MainLeft
        UC_SaleOut.InClr()
        UC_SaleOut.LoadIni()
        UCFormPanel(UC_Sale, Panel_Main)
        UCFormPanel(UC_SaleOut, Panel_Out)
        UC_SaleOut.OthClick(True)
        UC_SaleOut.PnlSaveDraft.Visible = False
        UC_Sale.LoadSaleSetting()
    End Sub
    Public Sub SetClr()
        btnHome.BackColor = N_Clr
        'btnSale.BackColor = N_Clr
        'btnPurchase.BackColor = N_Clr
        btnReturn.BackColor = N_Clr
        btnBalance.BackColor = N_Clr
        btnInOut.BackColor = N_Clr
        BtnSetting.BackColor = N_Clr
        BtnExit.BackColor = N_Clr
        'btnBonus.BackColor = N_Clr
        'If LoginAdmin = True Then
        '    btnSale.BackColor = Color.FromArgb(153, 153, 153)
        '    btnPurchase.BackColor = Color.FromArgb(153, 153, 153)
        'Else
        btnSale.BackColor = N_Clr
        btnPurchase.BackColor = N_Clr
        'End If

    End Sub
    Private Sub BtnImage()
        btnHome.Image = img_Home
        btnSale.Image = img_Sale
        btnPurchase.Image = img_Purcahse
        btnReturn.Image = img_PRtn ' img_Return
        btnBalance.Image = img_Report
        btnInOut.Image = img_InOut
        BtnSetting.Image = img_Setting
        BtnExit.Image = img_Exit
    End Sub
    Private Function ChkData_Purchase() As Boolean

        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmPurchaseDraftPName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If
                    UC_P2.U.SaveDraft(CName)
                    Return True
                Case DialogResult.No
                    UC_P2.dt_Src.Rows.Clear()
                    UC_P2.Dgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function
    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmSaleSdraftCName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If

                    UC_Sale.SaveDraft(CName, 0, 0)
                    Return True
                Case DialogResult.No
                    UCSale.dt_Src.Rows.Clear()
                    UCSale.SDgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function

    Private Sub AddDtRow()
        Dim tableStyle As DataTable = New DataTable()
        Dim idColumn As DataColumn = New DataColumn("ID", GetType(Integer))
        tableStyle.Columns.Add(idColumn)
        About_Table = tableStyle
        AboutOut_Table = tableStyle
        'Sup_Table = tableStyle
    End Sub
    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        chkDownTimer = Me.Timer1
        AddHandler chkDownTimer.Tick, AddressOf Timer1_Tick
        Await LoadIniAsync()
    End Sub

    ' Form ထဲမှာ ကြေညာပါ။ ရှိပြီးသားဆိုရင် ထပ်ထည့်စရာ မလိုပါ။
    Private Async Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If _checkingConnection Then Return
        _checkingConnection = True
        Try
            Dim isOnline As Boolean = Await IsConnectedToInternetAsync()
            If Me.IsDisposed OrElse Me.Disposing Then Return
            If isOnline Then
                btnConnection.BackgroundImage = My.Resources.connect
                If Not chk_Down Then CkDownToLocal()
            Else
                btnConnection.BackgroundImage = My.Resources.connect_no
            End If
        Finally
            _checkingConnection = False
        End Try
    End Sub

    Private Async Function LoadIniAsync() As Task
        GetConfig()
        dwn_DefineStore = 0
        chk_Down = False
        Loading_DfStore = False
        'lblConnection.Visible = False
        Me.Cursor = Cursors.WaitCursor

        If _checkingConnection Then Return
        _checkingConnection = True
        Try
            Dim isOnline As Boolean = Await IsConnectedToInternetAsync()
            If Me.IsDisposed OrElse Me.Disposing Then Return
            If isOnline Then
                btnConnection.BackgroundImage = My.Resources.connect
                If Not chk_Down Then CkDownToLocal()
            Else
                btnConnection.BackgroundImage = My.Resources.connect_no
            End If
        Finally
            _checkingConnection = False
        End Try

        'If IsConnectedToInternet() = True Then
        '    btnConnection.BackgroundImage = My.Resources.connect
        '    'If chk_Down = False Then CkDownToLocal()
        'Else
        '    btnConnection.BackgroundImage = My.Resources.connect_no
        'End If

        'lblSfVr.Text = "version " & sf_version
        BtnImage()
        SetClr()

        VrLanCheck()
        ReadXmlPSetUp("PageSetup")
        GetPrinters(FrmSelectVrSetup.cboPrinterName)

        lblShop.Text = ""
        CreateDGV_2(7)
        CreateDGV(8)
        lblNet.Text = ""
        'If SrvCloud = "f" Then
        '    GetAppSetting()
        'Else
        GetAppSetting_Off()
        'End If
        AllStoreLoad()

        FrmFindInAmt.cboCust.DataSource = AllLoadCust()
        FrmFindInAmt.cboCust.DisplayMember = "CName"

        FrmFindOutAmt.cboSup.DataSource = AllLoadSupplier()
        FrmFindOutAmt.cboSup.DisplayMember = "SName"

        'If SrvCloud = "f" Then
        '    lblHalder.ForeColor = Color.White
        '    lblHalder.Text = "Excellent Offline POS"
        '    If Std_Currency <> "" Then
        '        Currency_Rate = GetString_to_Double("Select Top(1) Amt From TblCurrency Order by AID DESC")
        '        Currency_AID = GetString_to_ID("Select Top(1) AID From TblCurrency Order by AID DESC")
        '    End If
        'Else
        AddDtRow()
        If Std_Currency <> "" Then
            Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
            Currency_AID = GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")
        End If
        If Intr_Condi = False Then
            lblHalder.Text = "Excellent POS (OFFLINE)"
            lblHalder.ForeColor = Color.Gray
        Else
            lblHalder.Text = "Excellent POS"
            lblHalder.ForeColor = Color.White
        End If
        'End If

        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        UCSaleOut.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"

        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        'UC_ShopOut.Ini()
        UC_Shop.loadIni()
        btnHome.BackColor = Sl_MainLeft
        A4img_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\A4Logo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\A4Logo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            A4img_vr = System.Drawing.Image.FromStream(fs)
            A4img_vrStd = True
            fs.Close()
        End If
        '
        A5img_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\A5Logo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\A5Logo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            A5img_vr = System.Drawing.Image.FromStream(fs)
            A5img_vrStd = True
            fs.Close()
        End If

        Slipimg_vrStd = False
        If File.Exists(Application.StartupPath & "\xData\SlipLogo.jpg") Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(Application.StartupPath & "\xData\SlipLogo.jpg", IO.FileMode.Open, IO.FileAccess.Read)
            Slipimg_vr = System.Drawing.Image.FromStream(fs)
            Slipimg_vrStd = True
            fs.Close()
        End If
        btnSale.BackColor = Color.FromArgb(102, 102, 102)
        btnPurchase.BackColor = Color.FromArgb(102, 102, 102)
        'End If
        PictureBox3.BackgroundImage = My.Resources.staff
        Selected_SalePerson = ""
        lblSalerName.Text = "ဝန်ထမ်းရွေးချယ်ရန်"
        'Timer1.Start()
        UC_POut2.AddCtrlStd = False
        UCSale.AddCtrlStd = False
        Me.Cursor = Cursors.Arrow

        'Get_Customer()
    End Function

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles BtnSetting.Click
        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If
        '    If p_Setting = 0 Then
        '        MsgBox("Not Allowed!")
        '        Exit Sub
        '    End If
        'Else
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If SrvLogin = False Then
            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                Exit Sub
            End If
        End If

        If LoginStore = "" Then 'And LoginAdmin = False
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        'End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()

        BtnSetting.BackColor = Sl_MainLeft
        If p_Set_Info = 1 Then
            UCFormPanel(UC_SetAdding, Panel_Main)
        End If
        UCFormPanel(UC_SettingOut, Panel_Out)
        UC_SetAdding.LoadIni()
        UC_SettingOut.InClr()
        UC_SettingOut.loadIni()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles BtnExit.Click
        'If SrvCloud = "f" Then
        'Else
        '    If LoginAdmin = True Then
        '        CreateTBL("Update TblAccount Set LogInStd = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';")
        '        End
        '    End If
        'End If
        If LoginStore = "" And Intr_Condi = True Then
            'CreateTBL("Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';")
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("LoginDate") = LoginDate.ToString
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoLogoutAccount", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                End If
            End If
            LogoutApiSession()
            Application.Exit()
            'End
        End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        BtnExit.BackColor = Sl_MainLeft
        UCFormPanel(UC_ShopClose, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        If Intr_Condi = True Then
            UC_ShopClose.btnDay.BackColor = Sl_MainLeft
            UC_ShopClose.btnDay.ForeColor = Color.White
        Else
            UC_ShopClose.btnSection.BackColor = Sl_MainLeft
            UC_ShopClose.btnSection.ForeColor = Color.White
        End If
        UC_ShopClose.loadIni()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnReturn.Click
        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If
        '    If p_Return = 0 Then
        '        MsgBox("Not Allowed!")
        '        Exit Sub
        '    End If
        'Else
        If LoginStore = "" Then 'And LoginAdmin = False
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt) 'RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                Exit Sub
            End If
        End If
        'End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()

        'If pr_Edit = 1 Then
        btnReturn.BackColor = Sl_MainLeft
        UCFormPanel(UC_RtnEdit, Panel_Main)
        UC_RtnEdit.LoadIni()

        UCFormPanel(UC_RtnOut, Panel_Out)
        UC_RtnOut.InClr()
        UC_RtnOut.LoadIni()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnBalance.Click

        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If
        'Else
        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If
            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                Exit Sub
            End If
        End If
        If LoginStore = "" Then 'And LoginAdmin = False 
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        'End If
        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub
        SetClr()
        btnBalance.BackColor = Sl_MainLeft

        If pb_SP = 1 Then 'Or LoginAdmin = True
            UCFormPanel(UC_RptPSale, Panel_Main)
            UC_RptPSale.IniClr()
            UC_RptPSale.btnSale.BackColor = Sl_MainLeft
            UC_RptPSale.btnSale.ForeColor = Color.White
            UC_RptPSale.AddCombo()
            UC_RptPSale.LoadIni()
            UC_RptPSale.DGVSale.Visible = True
            UC_RptPSale.DoSle = "Sale"
            UC_RptPSale.cboSType.Visible = True
            UC_RptPSale.cboSType.SelectedIndex = 0
        Else
            MsgBox("Not Allowed!")
        End If

        UCFormPanel(UC_RptOut, Panel_Out)
        UC_RptOut.InClr()
        UC_RptOut.LoadIni()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnInOut.Click
        'If SrvCloud = "f" Then
        '    If LoginStore = "" Then
        '        MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '        Exit Sub
        '    End If

        '    If p_InOut = 0 Then
        '        MsgBox("Not Allowed!")
        '        Exit Sub
        '    End If
        'Else
        If LoginStore = "" Then 'And LoginAdmin = False
            MessageBox.Show("အသုံးပြုရန်အတွက် (ဆိုင်) တွင်အချက်အလက်များဖြည့်သွင်းပြီး Save ကိုနိပ်ပါ", "Must do", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If SrvLogin = False Then
            If Intr_Condi = False Then
                MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
                Exit Sub
            End If

            If IsConnectedToInternet() = False Then
                Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                Select Case result
                    Case DialogResult.Yes
                        Intr_Condi = False
                        UC_ShopClose.Close_ShopFunction()
                    Case DialogResult.No
                        Exit Sub
                End Select
            End If
            Dim ChkInt As String = ChkLoginUserStd()
            If ChkInt <> "" Then
                MsgBox(ChkInt)
                Exit Sub
            End If
        End If
        'End If

        If ChkData_Purchase() = False Then Exit Sub
        If ChkData_Sale() = False Then Exit Sub

        SetClr()
        If pio_In = 1 Then 'Or LoginAdmin = True
            btnInOut.BackColor = Sl_MainLeft
            UCFormPanel(UC_IOIn, Panel_Main)
            UC_IOIn.LoadIni()
            UC_IOIn.cboName.DataSource = AllLoadCust()
            UC_IOIn.cboName.DisplayMember = "CName"
            UC_IOIn.DoSle = "Customer"
            UC_IOIn.txtDis.Text = "0"
            UC_IOIn.txtDis.Enabled = True
        End If

        UCFormPanel(UC_IOUnder, Panel_Out)
        UC_IOUnder.InClr()
        UC_IOUnder.LoadIni()
    End Sub
    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        If LoginStore <> "" Then
            If ChkData_Purchase() = False Then Exit Sub
            If ChkData_Sale() = False Then Exit Sub
        End If
        SetClr()
        btnHome.BackColor = Sl_MainLeft
        UCFormPanel(UC_Shop, Panel_Main)
        UCFormPanel(UC_ShopOut, Panel_Out)
        UC_Shop.loadIni()

    End Sub
    'Private Async Sub chk()
    '    If _checkingConnection Then Return
    '    _checkingConnection = True
    '    Try
    '        Dim host As String = SrvIPAddress
    '        If String.IsNullOrWhiteSpace(host) Then host = "www.google.com"
    '        ' 443 ကို မိမိ POS API သုံးနေတဲ့ port နဲ့ ကိုက်အောင် ပြောင်းပါ
    '        _isOnline = Await CanConnectAsync(host.Trim(), 443, 3000)
    '        ' ဥပမာ - ကိုယ့် Form မှာ status label ရှိရင်
    '        ' lblNetStatus.Text = If(_isOnline, "Online", "Offline")
    '    Finally
    '        _checkingConnection = False
    '    End Try
    'End Sub


    'Private Sub Timer1_Tick(sender As Object, e As EventArgs) 'Handles Timer1.Tick
    '    chk()
    '    'If IsConnectedToInternet() = True Then
    '    If _checkingConnection Then
    '        btnConnection.BackgroundImage = My.Resources.connect
    '        If chk_Down = False Then CkDownToLocal()
    '    Else
    '        btnConnection.BackgroundImage = My.Resources.connect_no
    '    End If
    'End Sub

    Private Async Function CanConnectAsync(host As String,
                                       port As Integer,
                                       timeoutMs As Integer) As Task(Of Boolean)
        If Not NetworkInterface.GetIsNetworkAvailable() Then Return False
        Using client As New TcpClient()
            Dim connectTask As Task(Of Boolean) = TryConnectAsync(client, host, port)
            Dim finished As Task = Await Task.WhenAny(connectTask, Task.Delay(timeoutMs))
            If finished Is connectTask Then Return Await connectTask
            ' Timeout ရောက်ရင် Using က client ကို ပိတ်ပေးမယ်
            Return False
        End Using
    End Function

    Private Async Function TryConnectAsync(client As TcpClient,
                                       host As String,
                                       port As Integer) As Task(Of Boolean)
        Try
            Await client.ConnectAsync(host, port).ConfigureAwait(False)
            Return True
        Catch ex As SocketException
            Return False
        Catch ex As ObjectDisposedException
            ' Timeout ကြောင့် client ပိတ်လိုက်တဲ့အခါ
            Return False
        Catch ex As ArgumentException
            Return False
        End Try
    End Function

    'Private Sub bgWorker_DoWork(sender As Object, e As DoWorkEventArgs) Handles bgWorker.DoWork
    '    Loading_DfStore = True
    '    SqLite_IniCopy()
    'End Sub
    ''Define Store
    'Public Sub SqLite_IniCopy()
    '    Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", RegKey, conn, LoginStore)
    '    If RtnStr <> "" Then
    '        RtnStr = FillCopy_SqLite_Stock_Sp("TblStock", RegKey, conn, LoginStore)
    '        If RtnStr <> "" Then
    '            FillCopy_SqLite_Stock("TblStock", RegKey, conn, LoginStore)
    '        End If
    '    End If
    'End Sub
    'Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
    '    Dim qySql As String = ""
    '    If st <> "" Then
    '        qySql = " and Store = N'" & st & "'"
    '    End If
    '    Try
    '        '>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
    '        Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,"
    '        QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,"
    '        QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
    '        QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,"
    '        QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,"
    '        QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,"
    '        'QQ = QQ + "0 As Price,"
    '        QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "' Order By AID DESC),0) As Price,"
    '        QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "'  Order By AID DESC),0) As FPrice,"
    '        'QQ = QQ + "0 As FPrice,"
    '        QQ = QQ + "DSP1,DSP2,DSP3,DSP4,ISNULL(PkUName,'') as PkUName"
    '        Dim str As String = "Select  " + QQ + " From TblStock As S Where rKey = '" & rkey & "'" + qySql
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter(str, conn_)
    '        da.Fill(ds, "A")
    '        Dim dt As DataTable = ds.Tables("A")
    '        Dim DelSq As String = "Delete From " & TblName '& qylite
    '        If CreateTBL_Off(DelSq) = True Then
    '            If dt.Rows.Count > 0 Then
    '                Dim ClmName As String = ""
    '                Dim Clm_Count As Integer = dt.Columns.Count - 1
    '                For i As Integer = 0 To Clm_Count
    '                    ClmName = ClmName & dt.Columns(i).ColumnName
    '                    If i <> Clm_Count Then
    '                        ClmName = ClmName & ","
    '                    End If
    '                Next
    '                ClmName = ClmName & ",SrtSName"
    '                Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
    '                For k As Integer = 0 To dt.Rows.Count - 1
    '                    Dim Add_Dta As String = "("
    '                    For j As Integer = 0 To Clm_Count
    '                        With dt
    '                            If j = Clm_Count Then
    '                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
    '                            Else
    '                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
    '                            End If
    '                        End With
    '                    Next
    '                    If k = dt.Rows.Count - 1 Then
    '                        Add_Dta = Add_Dta & ");"
    '                    Else
    '                        Add_Dta = Add_Dta & "),"
    '                    End If
    '                    Ins_1 = Ins_1 & Add_Dta
    '                Next
    '                CreateTBL_Off(Ins_1)
    '            Else
    '                CreateTBL_Off(DelSq)
    '            End If
    '        End If
    '        Return ""
    '    Catch Ex As Exception
    '        Return TblName
    '    End Try
    'End Function
    'Public Function FillCopy_SqLite_Stock_Sp(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
    '    Dim qylite As String = " Where Store = '" & st & "'"
    '    Dim qySql As String = " and Store = N'" & st & "'"
    '    'exec Get_Stock 700,1,'',N'Main Store'
    '    Try
    '        Dim rCount As Integer = GetString_to_ID("Select Count(AID) From TblStock Where rKey = '" & rkey & "'" + qySql)
    '        Dim pg As Integer = rCount \ 2000
    '        Dim ck As Double = rCount Mod 2000
    '        If ck > 0 Then pg += 1
    '        For g As Integer = 0 To pg - 1
    '            Dim sql_cmnd As SqlCommand = New SqlCommand("Get_Stock", conn_)
    '            sql_cmnd.CommandType = CommandType.StoredProcedure
    '            sql_cmnd.Parameters.AddWithValue("@pagesize", SqlDbType.Int).Value = 2000
    '            sql_cmnd.Parameters.AddWithValue("@pagenum", SqlDbType.Int).Value = g + 1
    '            sql_cmnd.Parameters.AddWithValue("@rky", SqlDbType.NVarChar).Value = rkey
    '            sql_cmnd.Parameters.AddWithValue("@stro", SqlDbType.NVarChar).Value = st
    '            Dim sa As New SqlDataAdapter(sql_cmnd)

    '            Dim ds As New DataSet
    '            ds = New DataSet()
    '            Dim da As SqlDataAdapter
    '            da = New SqlDataAdapter(sql_cmnd)
    '            da.Fill(ds, "A")
    '            Dim dt As DataTable = ds.Tables("A")
    '            If dt.Rows.Count > 0 Then
    '                CreateTBL_Off("Delete From " & TblName & qylite)
    '                Dim ClmName As String = ""
    '                Dim Clm_Count As Integer = dt.Columns.Count - 1
    '                For i As Integer = 0 To Clm_Count
    '                    ClmName = ClmName & dt.Columns(i).ColumnName
    '                    If i <> Clm_Count Then
    '                        ClmName = ClmName & ","
    '                    End If
    '                Next
    '                Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
    '                For k As Integer = 0 To dt.Rows.Count - 1
    '                    Dim Add_Dta As String = "("
    '                    For j As Integer = 0 To Clm_Count
    '                        With dt
    '                            If j = Clm_Count Then
    '                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
    '                            Else
    '                                Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
    '                            End If
    '                        End With
    '                    Next
    '                    If k = dt.Rows.Count - 1 Then
    '                        Add_Dta = Add_Dta & ");"
    '                    Else
    '                        Add_Dta = Add_Dta & "),"
    '                    End If
    '                    Ins_1 = Ins_1 & Add_Dta
    '                Next
    '                CreateTBL_Off(Ins_1)
    '            Else
    '                CreateTBL_Off("Delete From " & TblName & qylite)
    '            End If
    '        Next
    '        Return ""
    '    Catch Ex As Exception
    '        Return TblName
    '    End Try
    'End Function
    'Private Sub bgWorker_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bgWorker.RunWorkerCompleted
    '    Loading_DfStore = False
    '    lblDfStore.Text = ""
    'End Sub

    Private Sub CkDownToLocal()
        Dim dwn_ As Boolean = True
        Try
            Dim pName As String = "Download_stock_for_own"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    btnDownload.BackgroundImage = My.Resources.download_data
                    dwn_ = True
                    Exit Sub
                End If
            Next p
            dwn_ = False
            If dwn_DefineStore = 1 Then dwn_DefineStore = 2
        Catch ex As Exception
        End Try

        If dwn_ = False Then
            chk_Down = True
            btnDownload.BackgroundImage = My.Resources.down_empty
            If dwn_DefineStore = 2 Then
                If System.IO.File.Exists(Application.StartupPath & "\DbBackground.exe") Then Process.Start(Application.StartupPath & "\DbBackground.exe", RegAcNo)
            End If
        End If

    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click, lblSalerName.Click
        'St_SaleInSP = 1 Then
        FrmSelectSalePerson.ShowDialog()
        If Selected_SalePerson = "" Then
            PictureBox3.BackgroundImage = My.Resources.staff
            lblSalerName.Text = "ဝန်ထမ်းရွေးချယ်ရန်"
        Else
            lblSalerName.Text = Selected_SalePerson
            PictureBox3.BackgroundImage = My.Resources.staff2
        End If
    End Sub

    'Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    '    Me.WindowState = FormWindowState.Minimized
    'End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Me.WindowState = FormWindowState.Minimized
    End Sub

End Class
