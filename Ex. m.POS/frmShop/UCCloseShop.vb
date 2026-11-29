Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCCloseShop
    Public Shared U As UCCloseShop
    Dim UC_Shop As UCShop = New UCShop
    Dim UC_ShopOut As UCShopOut = New UCShopOut
    Public Shared btn_Day As Button
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub

    Public Sub IniClr()
        btn_Day.BackColor = Color.White
        btn_Day.ForeColor = Color.Black
        btnSection.BackColor = Color.White
        btnSection.ForeColor = Color.Black
    End Sub
    Public Sub loadIni()
        btn_Day = Me.btnDay
        AddHandler btn_Day.Click, AddressOf btnDay_Click
        If St_BackDateSale = 0 Then
            btnCloseShop.Visible = True
        Else
            btnCloseShop.Visible = False
        End If
        If Intr_Condi = True Then
            PnlSection.Visible = False
            PnlDay.Visible = True
            btnDay.Enabled = True
        Else
            PnlSection.Visible = True
            PnlDay.Visible = False
            btnDay.Enabled = False
        End If
        IniClr()
        Label25.Text = "အဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"
        Label18.Text = "ကုန်သွင်းသူသို့ ပေးငွေ (" & Std_Currency & ")"
        Label10.Text = "အခြားထွက်ငွေပေါင်း (" & Std_Currency & ")"
        Label27.Text = "စုစုပေါင်း ထွက်ငွေ (" & Std_Currency & ")"
        Label14.Text = "အကြွေးအဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"

        lblShopDate.Text = LoginDate.Date
        lblShop.Text = LoginStore
        lblCounter.Text = LoginCounter
        lblCashire.Text = LoginUser

        LogOut_Cal()

        If St_BankCash = 1 Then
            lblInBank.Visible = True
            lblInBank.Visible = True
            txtInBank.Visible = True
            txtOutBank.Visible = True
        Else
            lblInBank.Visible = False
            lblInBank.Visible = False
            txtInBank.Visible = False
            txtOutBank.Visible = False
        End If
        If Std_Currency <> "" Then
            Label14.Visible = True
            txtPAmtCreditC.Visible = True
            Label25.Visible = True
            txtPAmtC.Visible = True
            Label18.Visible = True
            txtSupOutC.Visible = True
            Label10.Visible = True
            txtOthOutC.Visible = True
            Label27.Visible = True
            txtTotalOutC.Visible = True
            '$$$ 
            Label25.Text = "အဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"
            Label14.Text = "အကြွေးအဝယ်ပစ္စည်း တန်ဘိုး (" & Std_Currency & ")"
            Label18.Text = "ကုန်သွင်းသူသို့ ပေးငွေ(" & Std_Currency & ")"
            Label10.Text = "အခြားထွက်ငွေပေါင်း (" & Std_Currency & ")"
            Label27.Text = "စုစုပေါင်း ထွက်ငွေ(" & Std_Currency & ")"
            '$$$$
        Else
            Label14.Visible = False
            txtPAmtCreditC.Visible = False
            Label25.Visible = False
            txtPAmtC.Visible = False
            Label18.Visible = False
            txtSupOutC.Visible = False
            Label10.Visible = False
            txtOthOutC.Visible = False
            Label27.Visible = False
            txtTotalOutC.Visible = False
        End If
        If LoginUser = "Admin" Then
            p_SC_IO = 1
        End If
        If p_SC_IO = 1 Then
            btnDay.BackColor = Sl_MainLeft
            btnDay.ForeColor = Color.White
            btnDay.Enabled = True
            PnlDay.Visible = True
            If Intr_Condi = True Then
                LoadBalance()
            End If
        Else
            IniClr()
            btnSection.BackColor = Sl_MainLeft
            btnSection.ForeColor = Color.White
            btnDay.Enabled = False
            PnlDay.Visible = False
            PnlSection.Visible = True
        End If
        If LoginUser = "Admin" Then
            btnDay.Enabled = True
        End If

        Dim Chk As Integer = GetString_to_ID_off("Select  AID From TblOffSale Where VrNo IS NOT NULL  LIMIT 1")
        If Chk > 0 Then
            Me.Cursor = Cursors.WaitCursor
            If BackgroundWorker1.IsBusy = False Then BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        OfflineSaleOnline()
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub LogOut_Cal()

        Try
            Dim Op_Amt As Double = 0
            Dim In_Amt As Double = 0
            Dim Out_Amt As Double = 0
            Dim In_Bank As Double = 0
            Dim Out_Bank As Double = 0
            If Intr_Condi = True Then
                '======================
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("LoginCounter") = LoginCounter
                jsonObject("LoginStore") = LoginStore
                jsonObject("LoginDate") = LoginDate.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim api As ApiResult = PostJsonToApi_2("Shop/DoCalculationLogout", jsonToSend)
                Dim Dt As DataTable
                Me.Cursor = Cursors.Arrow
                If api.Success Then
                    Dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    'Dt = Nothing
                End If
                '======================
                'Dim add1 As String = " and SOpStd = '1' and IDate = '" & LoginDate.ToShortDateString & "' and CtrName = N'" & LoginCounter & "' and  Store = N'" & LoginStore & "'"
                'Dim ssq As String = "Select ISNULL(InAmt,0) as InAmt,ISNULL(OutAmt,0) as OutAmt,ISNULL(OpAmt,0) as OpAmt,CashType From TblCounterInOut Where rKey = '" & RegKey & "'" & add1
                'Dim da1 As SqlDataAdapter
                'Dim ds1 As New DataSet
                'da1 = New SqlDataAdapter(ssq, conn)
                'da1.Fill(ds1, "F")

                If Dt.Rows().Count > 0 Then
                    For i As Integer = 0 To Dt.Rows().Count - 1
                        If Dt.Rows(i).Item("OpAmt") <> 0 Then
                            Op_Amt = Dt.Rows(i).Item("OpAmt")
                        End If
                        In_Amt += Dt.Rows(i).Item("InAmt")
                        Out_Amt += Dt.Rows(i).Item("OutAmt")
                        If Dt.Rows(i).Item("CashType").ToString <> "CASH" Then
                            In_Bank += Dt.Rows(i).Item("InAmt")
                            Out_Bank += Dt.Rows(i).Item("OutAmt")
                        End If
                    Next
                End If
            Else
                Dim add1 As String = " Where SOpStd = '1' and IDate = '" & LoginDate.ToShortDateString & "' and CtrName = '" & LoginCounter & "' and  Store = '" & LoginStore & "'"
                Dim ssq As String = "Select IFNULL(InAmt,0) as InAmt,IFNULL(OutAmt,0) as OutAmt,IFNULL(OpAmt,0) as OpAmt,CashType From TblCounterInOut " & add1
                Dim da1 As SQLiteDataAdapter
                Dim ds1 As New DataSet
                da1 = New SQLiteDataAdapter(ssq, con_off)
                da1.Fill(ds1, "F")
                If ds1.Tables("F").Rows().Count > 0 Then
                    For i As Integer = 0 To ds1.Tables("F").Rows().Count - 1
                        If ds1.Tables("F").Rows(i).Item("OpAmt") <> 0 Then
                            Op_Amt = ds1.Tables("F").Rows(i).Item("OpAmt")
                        End If
                        In_Amt += ds1.Tables("F").Rows(i).Item("InAmt")
                        Out_Amt += ds1.Tables("F").Rows(i).Item("OutAmt")
                        If ds1.Tables("F").Rows(i).Item("CashType").ToString <> "CASH" Then
                            In_Bank += ds1.Tables("F").Rows(i).Item("InAmt")
                            Out_Bank += ds1.Tables("F").Rows(i).Item("OutAmt")
                        End If
                    Next
                End If
            End If

            txtInBank.Text = Tp(In_Bank)
            txtOutBank.Text = Tp(Out_Bank)

            txtOpening.Text = Tp(Op_Amt)
            txtInAmt.Text = Tp(In_Amt)
            txtOutAmt.Text = Tp(Out_Amt)
            Dim Blc As Double = (Op_Amt + (In_Amt - In_Bank)) - (Out_Amt - Out_Bank)
            txtBalance.Text = Tp(Blc)
            lblTotal.Text = Tp(Blc)
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnCloseShop.Click
    '    UCShop.U.Timer1.Stop()

    '    If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
    '        Intr_Condi = False
    '    End If
    '    If LoginStore = "" Then
    '        MsgBox("ကောင်တာဝင်ရောက်ထားခြင်းမရှိပါ။ Logout မှထွက်ပါ။")
    '        Exit Sub
    '    End If
    '    Dim sr As String = "ဆိုင်ပိတ်ရန်ကိုနှိပ်မည်ဆိုပါက ကောင်တာတွင်ဖေါ်ပြထားသောငွေများ '0' ဖြစ်သွားပါမည်။ သဘောတူပါသလား"
    '    Dim d2 As Integer = MessageBox.Show(sr, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '    If d2 <> 6 Then
    '        Exit Sub
    '    End If

    '    Me.Cursor = Cursors.WaitCursor
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Dim Ct_msg As String = ""

    '        Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
    '        Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
    '        Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Close Shop','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" &
    '            LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
    '        Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"
    '        Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" & LoginCounter &
    '            "' and SOpStd = '1';"
    '        Sq = Sq & "Update TblStore Set StoreStd = 0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
    '        Dim ShpOpStd As Integer = GetString_to_ID("Select Top(1) StoreStd From TblStore Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")

    '        Process_Kill()
    '        If ShpOpStd = 1 Then
    '            If isStockAdjFinish = False Then
    '                FrmCloseShopProgress.ShowDialog()
    '            End If
    '            Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
    '        Else
    '            MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
    '        End If
    '        Sq = Sq & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 48, GETDATE()) and rKey = '" & RegKey & "';"
    '        If CreateTBL(Sq) = True Then
    '            LoginStore = ""
    '            LoginUser = ""
    '            LoginCounter = ""
    '            CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")
    '            If Ct_msg <> "" Then
    '                MsgBox(Ct_msg)
    '            End If
    '            Me.Cursor = Cursors.Arrow
    '            End
    '        End If
    '    Else
    '        Off_logout()
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnCloseShop.Click
        UCShop.U.Timer1.Stop()

        If IsConnectedToInternet() = False And Intr_Condi = True Then
            Intr_Condi = False
        End If

        If LoginStore = "" Then
            MsgBox("ကောင်တာဝင်ရောက်ထားခြင်းမရှိပါ။ Logout မှထွက်ပါ။")
            Exit Sub
        End If
        Dim sr As String = "ဆိုင်ပိတ်ရန်ကိုနှိပ်မည်ဆိုပါက ကောင်တာတွင်ဖေါ်ပြထားသောငွေများ '0' ဖြစ်သွားပါမည်။ သဘောတူပါသလား"
        Dim d2 As Integer = MessageBox.Show(sr, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 <> 6 Then
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        If Intr_Condi = True Then
            Dim Ct_msg As String = ""
            Dim ShpOpStd As Integer = 0
            Dim jsonObject As New JObject()
            jsonObject("rkey") = RegKey
            jsonObject("Store") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("Shop/getStoreStd", jsonToSend)
            Dim Dt As DataTable
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                Dt = api.Table
                ShpOpStd = Dt.Rows(0).Item("StoreStd")
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                'Dt = Nothing
            End If
            '======================
            Process_Kill()
            If ShpOpStd = 1 Then
                If isStockAdjFinish = False Then
                    FrmCloseShopProgress.ShowDialog()
                End If
                Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
            Else
                MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
            End If
            'Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
            'Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
            'Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Close Shop','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" &
            '    LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
            'Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"
            'Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" & LoginCounter &
            '    "' and SOpStd = '1';"
            'Sq = Sq & "Update TblStore Set StoreStd = 0 where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "';"
            'Sq = Sq & "Delete From TblNoti WHERE SysDate < DATEADD(hour, - 48, GETDATE()) and rKey = '" & RegKey & "';"
            '=====================
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString
            jsonObjectnew("LoginDate") = LoginDate.ToString
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoLogout", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    LoginStore = ""
                    LoginUser = ""
                    LoginCounter = ""
                    CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")
                    If Ct_msg <> "" Then
                        MsgBox(Ct_msg)
                    End If
                    LogoutApiSession()
                    Application.Exit()
                    Me.Cursor = Cursors.Arrow
                    'End
                Else
                    MsgBox(responseDictnew("message").ToString())
                    Exit Sub
                End If
            End If

            '=====================
            'If CreateTBL(Sq) = True Then
            '    LoginStore = ""
            '    LoginUser = ""
            '    LoginCounter = ""
            '    CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")
            '    If Ct_msg <> "" Then
            '        MsgBox(Ct_msg)
            '    End If
            '    Me.Cursor = Cursors.Arrow
            '    End
            'End If
        Else
            Off_logout()
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Off_logout()
        Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"
        Dim Sq As String = ""
        Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where  Store = '" & LoginStore & "' and SOpStd = '1';"
        Dim ShpOpStd As Integer = GetString_to_ID_off("Select StoreStd From TblStore Where Store = '" & LoginStore & "' LIMIT 1")
        If ShpOpStd = 1 Then
            Sq = Sq & "Update TblStore Set StoreStd = 0 where  Store = '" & LoginStore & "';"
            Ct_msg = Ct_msg & " (" & LoginStore & ") ဆိုင်ပိတ်ပြီး ဖြစ်ပါသည်။"
        Else
            MsgBox("(" & LoginStore & ") ဆိုင်ပိတ်ပြီးထားပြီး ဖြစ်ပါသည်။ ဆိုင်ပိတ်ရန်မလိုပါ")
        End If
        If Sq = "" Then
            End
        End If
        If CreateTBL_Off(Sq) = True Then
            If Ct_msg <> "" Then
                MsgBox(Ct_msg)
            End If
            Me.Cursor = Cursors.Arrow
            End
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Function CtrBlc(ByVal std As Integer, ByVal amt As Double) As String 'ByVal inTime As String
        Dim M_ As String = ""
        Dim Abt As String = "ကောင်တာစာရင်းပိတ်ငွေ"
        If Intr_Condi = True Then
            M_ = M_ & "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark,CashType,rKey,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('"
            M_ = M_ & LoginDate & "',N'" & LoginCounter & "',N'" & LoginUser & "',N'" & LoginStore & "','0','0',N'" & Abt & "','','" & TimeOfDay() & "','','CASH','" & RegKey & "','" & std & "','0','" & amt & "','" & Ctr_Section_AID & "');"
        Else
            M_ = M_ & "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,LoginTime,LogoutTime,Remark,CashType,SOpStd,OpAmt,ExtAmt,Ctr_Section_AID) values ('"
            M_ = M_ & LoginDate & "','" & LoginCounter & "','" & LoginUser & "','" & LoginStore & "','0','0','" & Abt & "','','" & TimeOfDay() & "','','CASH','" & std & "','0','" & amt & "','" & Ctr_Section_AID & "');"

            Dim SqLiteSave As String = "INSERT INTO TblOffSale (IDate,SvData,SvData2) values ('" & Today.Date & "',""" & M_ & """,'')"
            CreateTBL_Off(SqLiteSave)
        End If
        Return M_
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogOut.Click
        UCShop.U.Timer1.Stop()
        Close_ShopFunction()
    End Sub
    Public Sub Close_ShopFunction()
        Me.Cursor = Cursors.WaitCursor
        Dim CtrBlcAmt As Double = ChangeNumber(txtBalance.Text)
        If IsConnectedToInternet() = False And Intr_Condi = True Then
            Intr_Condi = False
        End If
        If LoginStore = "" Then
            LogoutApiSession()
            Application.Exit()
            'End
        End If

        'If Intr_Condi = True Or SrvCloud = "f" Then
        '    Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
        '    If Intr_Condi = True And btnCloseShop.Visible = False Then
        '        If isStockAdjFinish = False Then
        '            Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" &
        '                LoginCounter & "' and SOpStd = '1';" ' Close Shop
        '        Else
        '            Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
        '                "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
        '        End If
        '    Else
        '        Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
        '            "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
        '    End If
        '    Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
        '    Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Logout Counter','" & LoginDate & "','" & TimeOfDay() & "',N'" &
        '        LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
        'Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"

        Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"
            '=============DoClose_ShopFunction
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
        jsonObjectnew("LoginUser") = LoginUser
        jsonObjectnew("isVisible") = btnCloseShop.Visible
        jsonObjectnew("isStockAdjFinish") = isStockAdjFinish
            jsonObjectnew("LoginDate") = LoginDate.ToString
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("LoginStore") = LoginStore
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString
        jsonObjectnew("CtrBlcAmt") = CtrBlcAmt.ToString
        jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoClose_ShopFunction", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    If isStockAdjFinish = False Then
                        FrmCloseShopProgress.ShowDialog()
                    End If
                    CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")
                    If Ct_msg <> "" Then
                        MsgBox(Ct_msg)
                    End If
                    Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If d2 = 6 Then
                        Process_Kill()
                    Me.Cursor = Cursors.Arrow
                    LogoutApiSession()
                    Application.Exit()
                    'End
                Else
                        ShopOp()
                    End If
                Else
                    MsgBox(responseDictnew("message").ToString())
                    Exit Sub
                End If
            End If
        ''=================
        'If CreateTBL(Sq) = True Then
        '    If isStockAdjFinish = False Then
        '        FrmCloseShopProgress.ShowDialog()
        '    End If
        '    CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")
        '    If Ct_msg <> "" Then
        '        MsgBox(Ct_msg)
        '    End If
        '    Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        '    If d2 = 6 Then
        '        Process_Kill()
        '        Me.Cursor = Cursors.Arrow
        '        End
        '    Else
        '        ShopOp()
        '    End If
        'End If
        'Else
        '    Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes) or ကောင်တာမှထွက်မည် (No)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        '    If d2 = 6 Then
        '        Me.Cursor = Cursors.Arrow
        '        End
        '    Else
        '        Dim off_Qrl As String = "Update TblCounterInOut Set SOpStd = '0' Where  Store = '" & LoginStore & "' and CtrName = '" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt)
        '        CreateTBL_Off(off_Qrl)
        '        ShopOp()
        '    End If
        'End If
        Me.Cursor = Cursors.Arrow
    End Sub
    'Public Sub Close_ShopFunction()
    '    Me.Cursor = Cursors.WaitCursor
    '    Dim CtrBlcAmt As Double = ChangeNumber(txtBalance.Text)
    '    If IsConnectedToInternet() = False And SrvCloud = "c" And Intr_Condi = True Then
    '        Intr_Condi = False
    '    End If
    '    If LoginStore = "" Then
    '        End
    '    End If

    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Dim Sq As String = "Update TblLogin Set LogInStd = 0 where rKey = '" & RegKey & "' and UserName = N'" & LoginUser & "';"
    '        If Intr_Condi = True And btnCloseShop.Visible = False Then
    '            If isStockAdjFinish = False Then
    '                Sq = Sq & CtrBlc(0, 0) & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and CtrName = N'" &
    '                    LoginCounter & "' and SOpStd = '1';" ' Close Shop
    '            Else
    '                Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
    '                    "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
    '            End If
    '        Else
    '            Sq = Sq & "Update TblCounterInOut Set SOpStd = '0' Where rKey = '" & RegKey & "' and Store = N'" & LoginStore &
    '                "' and CtrName = N'" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt) 'Exit
    '        End If
    '        Dim Ct_msg As String = "(" & LoginCounter & ") မှထွက်ပြီးဖြစ်ပါသည်။"

    '        Sq = Sq & "Update TblAccount Set LogInStd_79 = '0' Where UserName = N'" & RegAcNo & "' and rKey = '" & RegKey & "';"
    '        Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Logout Counter','" & LoginDate & "','" & TimeOfDay() & "',N'" &
    '            LoginUser & "','" & RegKey & "',N'" & LoginCounter & ", " & LoginStore & "');"
    '        Sq = Sq & "Update TblCounter Set LogInStd ='0' Where Counter = N'" & LoginCounter & "' and rKey = '" & RegKey & "';"

    '        If CreateTBL(Sq) = True Then
    '            If isStockAdjFinish = False Then
    '                FrmCloseShopProgress.ShowDialog()
    '            End If
    '            CreateTBL_Off("Update TblStore Set StoreDate = '" + LoginDate + "' Where Store = '" + LoginStore + "';")

    '            If Ct_msg <> "" Then
    '                MsgBox(Ct_msg)
    '            End If
    '            Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
    '            If d2 = 6 Then
    '                Process_Kill()
    '                Me.Cursor = Cursors.Arrow
    '                End
    '            Else
    '                ShopOp()
    '            End If
    '        End If
    '    Else
    '        Dim d2 As Integer = MessageBox.Show("Excellent POS မှထွက်မည် (Yes) or ကောင်တာမှထွက်မည် (No)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Me.Cursor = Cursors.Arrow
    '            End
    '        Else
    '            Dim off_Qrl As String = "Update TblCounterInOut Set SOpStd = '0' Where  Store = '" & LoginStore & "' and CtrName = '" & LoginCounter & "' and SOpStd = '1';" & CtrBlc(1, CtrBlcAmt)
    '            CreateTBL_Off(off_Qrl)
    '            ShopOp()
    '        End If
    '    End If
    '    Me.Cursor = Cursors.Arrow
    'End Sub
    Private Sub ShopOp()
        Form1.btnHome.BackColor = Sl_MainLeft
        Form1.lblShop.Text = ""
        LoginStore = ""
        LoginUser = ""
        LoginCounter = ""
        UC_Shop.lblStd.BackgroundImage = My.Resources.down_empty
        Form1.SetClr()
        Form1.UCFormPanel(UC_Shop, Form1.Panel_Main)
        Form1.UCFormPanel(UC_ShopOut, Form1.Panel_Out)
        UC_Shop.loadIni()
        UC_Shop.Relogin()
    End Sub



    Private Sub btnDay_Click(sender As Object, e As EventArgs) 'Handles btnDay.Click
        IniClr()
        btn_Day.BackColor = Sl_MainLeft
        btn_Day.ForeColor = Color.White
        PnlSection.Visible = False
        PnlDay.Visible = True
    End Sub

    Private Sub btnSection_Click(sender As Object, e As EventArgs) Handles btnSection.Click
        IniClr()
        btnSection.BackColor = Sl_MainLeft
        btnSection.ForeColor = Color.White
        PnlSection.Visible = True
        PnlDay.Visible = False
    End Sub
    Private Sub LoadBalance()
        Dim Dt1 As String = " and IDate = '" & LoginDate.Date & "'"
        Dim Dt2 As String = " and RDate = '" & LoginDate.Date & "'"
        Dim C_Std As String = "None"
        If Std_Currency <> "" Then C_Std = Std_Currency
        RptBalance()
    End Sub
    Public Sub RptBalance()
        Try
            'Dim d_ As String = LoginDate.Date
            'Dim dt_str As String = d_.Replace("/", "^")
            'dt_str = dt_str.Replace("+", "§")
            'Dim s_ As String = LoginStore.Replace("/", "^")
            's_ = s_.Replace("+", "§")
            Dim dTable As DataTable
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/ClosingShopRptBalance_logout/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & s_ & "/" & dt_str
            'dTable = Api_DtTable(url_)


            'Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            jsonObject("IDate") = LoginDate.ToString()

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/ClosingShopRptBalance_logout", jsonToSend)
            If api.Success Then
                dTable = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dTable = Nothing
            End If

            Dim InTotal As Double = 0
            Dim SupOut As Double = 0
            Dim SupOutC As Double = 0
            Dim OthOut As Double = 0
            Dim OthOutC As Double = 0
            If dTable.Rows.Count > 0 Then
                Dim tCrdSale As Double = (dTable.Rows(0)("CrdSAmt"))
                txtIn1.Text = Tp((dTable.Rows(0)("SAmt")) - tCrdSale)
                txtIn2.Text = Tp((dTable.Rows(0)("CrdSAmt")))
                Dim tSale As Double = (dTable.Rows(0)("SAmt"))
                Dim bkSale As Double = (dTable.Rows(0)("BkSAmt"))
                txtIn3.Text = Tp(bkSale)
                txtIn4.Text = Tp((tSale - (bkSale + tCrdSale)))

                txtIn6.Text = Tp(tSale)
                Dim CustGet As Double = (dTable.Rows(0)("CustIn").ToString)
                txtIn7.Text = Tp(CustGet) 'CustIn

                Dim PayCust As Double = (dTable.Rows(0)("CustOut").ToString)
                txtCustOut.Text = Tp(PayCust) 'CustOut
                OthOut = Tp((dTable.Rows(0)("OAmt")))
                If Std_Currency <> "" Then
                    OthOutC = Tp((dTable.Rows(0)("OAmtC")))
                End If
                txtIn8.Text = Tp((dTable.Rows(0)("IAmt")))
                InTotal += (dTable.Rows(0)("IAmt"))

                InTotal += (dTable.Rows(0)("SAmt")) - (dTable.Rows(0)("CrdSAmt"))
                InTotal += CustGet
                txtIn9.Text = Tp(InTotal)

                Dim PurAmt As Double = (dTable.Rows(0)("PAmt"))
                Dim Bkpur As Double = (dTable.Rows(0)("bkPAmt"))
                Dim PurAmtCrd As Double = (dTable.Rows(0)("CrdPAmt"))

                txtPAmtCash.Text = Tp(PurAmt - PurAmtCrd)
                txtPAmtCredit.Text = Tp(PurAmtCrd)
                txtPAmtBank.Text = Tp(Bkpur)
                txtPAmt.Text = Tp(PurAmt)

                Dim PurAmtC As Double = (dTable.Rows(0)("PAmtF"))
                Dim PurAmtCrdC As Double = (dTable.Rows(0)("CrdPAmtF"))

                SupOut = (dTable.Rows(0)("SupOut")) 'SupOut
                If Std_Currency <> "" Then
                    SupOutC = (dTable.Rows(0)("SupOutC")) 'SupOutC
                End If

                txtSupOut.Text = Tp(SupOut)
                txtOthOut.Text = Tp(OthOut)

                txtPAmtC.Text = Tp(PurAmtC)
                txtPAmtCreditC.Text = Tp(PurAmtCrdC)
                txtSupOutC.Text = Tp(SupOutC)
                txtTotalOutC.Text = Tp(OthOutC)

                txtTotalOut.Text = Tp((PurAmt - PurAmtCrd) + SupOut + OthOut + PayCust)
                txtTotalOutC.Text = Tp((PurAmtC - PurAmtCrdC) + SupOutC + OthOutC)
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub UCCloseShop_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnCloseShop.BackgroundImage = My.Resources.sale_credit_sale
        btnLogOut.BackgroundImage = My.Resources.sale_credit_sale
    End Sub

    Private Sub Process_Kill()
        Try
            Dim pName As String = "Download_stock_for_own"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    p.WaitForExit(10000)
                    If Not p.HasExited Then
                        p.Kill()
                    End If
                    Threading.Thread.Sleep(1)
                    Exit Sub
                End If
            Next p

        Catch ex As Exception

        End Try

        Try
            Dim pName As String = "DbBackground"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    p.WaitForExit(10000)
                    If Not p.HasExited Then
                        p.Kill()
                    End If
                    Threading.Thread.Sleep(1)
                    Exit Sub
                End If
            Next p

        Catch ex As Exception

        End Try

    End Sub
End Class
