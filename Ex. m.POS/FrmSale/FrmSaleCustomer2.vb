Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmSaleCustomer2

    Dim UC_Sale As UCSale = New UCSale
    Dim UC_ShopClose As UCCloseShop = New UCCloseShop
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private CTown As String
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtCash, "F1 (Sale Not Print),F2 (Sale and Print),Esc (ဘောက်ချာကြိုထုတ်).")
        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount).")
        _toolTip.SetToolTip(txtSCName, "ENTER (Set Customer).")
    End Sub

    Private Sub CashLabelStd()
        Calculate()
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        Dim PrvAmt As Double = ChangeNumber(txtPrvReamin.Text)
        Dim TotalRemain As Double = NetTotal_ + PrvAmt
        Dim CalTotal As Double = 0
        If chkPrvAmt.Checked = True Then
            CalTotal = NetTotal_ + PrvAmt
        Else
            CalTotal = NetTotal_
        End If
        txtTotal.Text = CalTotal
        If CalTotal > Cash_ Then
            lblCash.Text = "စရံငွေ"
            lblRem.Text = "ယခုကျန်ငွေ"
            txtRemain.Text = CalTotal - Cash_
        Else
            lblCash.Text = "ပေးချေငွေ"
            lblRem.Text = "ကြိုတင်ငွေ"
            txtRemain.Text = Cash_ - CalTotal
        End If
        If (TotalRemain) > Cash_ Then
            txtTotalRemain.Text = (TotalRemain) - Cash_
            lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
        Else
            txtTotalRemain.Text = Cash_ - (TotalRemain)
            lblTotalRemain.Text = "စုစုပေါင်းကြိုတင်ငွေ"
        End If
        'End If
    End Sub
    Private Sub CashLabelStd_off()
        Dim PrvAmt_ As Double = ChangeNumber(txtPrvReamin.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        lblCash.Text = "ပေးချေငွေ"
        lblRem.Text = "အမ်းငွေ"
        txtTotalRemain.Text = "0"
        txtPrvReamin.Text = "0"
        txtLimit.Text = "0"
        If Cash_ <= NetTotal_ Then
            txtRemain.Text = NetTotal_ - Cash_
        Else
            txtRemain.Text = 0
        End If
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged ', txtDiscount.TextChanged 'txtTax.TextChanged,
        Dim Tax_ As Double = 0
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = SubTotal_ + Tax_ - Discount_
        txtTotal.Text = Total
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub
    Private Sub CID_TextChanged(sender As Object, e As EventArgs)
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub

    Private Sub SaveToPurchase(ByVal prt As Boolean, ByVal CashTp As String, ByVal isPrePrint As Boolean)
        If UCSale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)

        If Intr_Condi = True Then
            Dim BStr As String = ""
            Dim QStr As String = ""
            Dim SStr As String = ""
            Dim fruitGroups = UCSale.dt_Src.AsEnumerable().GroupBy(Function(row) New With {Key .BCode = row.Field(Of String)("BCode")})
            For Each grp In fruitGroups
                If grp.First().Field(Of String)("BCode").ToString <> "" Then
                    BStr = BStr & grp.First().Field(Of String)("BCode").ToString & "|"
                    QStr = QStr & grp.Sum(Function(row) row.Field(Of Double)("Qty")) & "|"
                    SStr = SStr & LoginStore & "|"
                End If
            Next
            If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
            If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
            If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)

            '###########
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("BStr") = BStr
            jsonObjectnew("QStr") = QStr
            jsonObjectnew("SStr") = SStr
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/CheckQtyForSale", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                Dim Str As String = responseDictnew("message").ToString()
                If Str <> "" Then
                    If St_StockQtyNoSale = 0 Then
                        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                        Exit Sub
                    Else
                        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        Select Case result
                            Case DialogResult.Yes
                            Case DialogResult.No
                                Exit Sub
                        End Select
                    End If
                End If
            End If
        End If
        'Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
        'If Str <> "" Then
        '    If St_StockQtyNoSale = 0 Then
        '        MsgBox("အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
        '        Exit Sub
        '    Else
        '        Dim result As DialogResult = MessageBox.Show("stock လက်ကျန်မရှိပဲ အနုတ် (-)ဖြင့်ရောင်းလျင် စာရင်းချုပ်နှင့် အရှုံးအမြတ် မမှန်နိုင်ပါ။ ရောင်းမည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        '        Select Case result
        '            Case DialogResult.Yes
        '            Case DialogResult.No
        '                Exit Sub
        '        End Select
        '    End If
        'End If



        Dim L_Amt As Double = ChangeNumber(txtLimit.Text)
        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)
        Dim CrdCheck As Integer = UCSale.CustID
        Dim InAmt As Double = PayAmt_

        Dim S_Total As Double = ChangeNumber(txtSubTotal.Text)
        Dim T_Amt As Double = 0 'ChangeNumber(txtTax.Text)
        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtPrvReamin.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)

        If L_Amt > 0 Then
            If TotalRemain > L_Amt Then
                MsgBox("သတ်မှတ်ငွေ Amount ထက်ကျော်လွန်နေသဖြင့် အကြွေးရောင်းမရပါ။")
                Exit Sub
            End If
        End If

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal ' lblSubTotal.Text
        Lbl_P(1) = Vr_Footer_Dis 'lblDisc.Text
        Lbl_P(2) = "" 'lblTax.Text
        Lbl_P(3) = "" ' lblServices.Text
        Lbl_P(4) = Vr_Footer_Total ' lblTotal.Text
        Lbl_P(5) = Vr_Footer_Crd_Cash ' lblCash.Text
        Lbl_P(6) = Vr_Footer_Crd_Rem 'lblRem.Text & " " 'Vr_Footer_Crd_Rem
        Lbl_P(7) = "ယခင်ကျန်ငွေ" & " "
        Lbl_P(8) = lblTotalRemain.Text & " "
        Lbl_P(9) = ""

        Dim PrvShow As String = ""
        If chkPrvAmt.Checked = True And Prv_Amt > 0 Then
            PrvShow = Tp(Prv_Amt)
        End If
        '  IniFileConfig.SetKeyValue("CONFIG", "x_VrInPoint", x_VrInPoint) '
        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(S_Total)
        Lbl_Dta(1) = Tp(D_Amt)
        Lbl_Dta(2) = Tp(T_Amt)
        Lbl_Dta(3) = Tp(Srv_Amt)
        Lbl_Dta(4) = Tp(TotalAmt)
        Lbl_Dta(5) = Tp(PayAmt_)
        Lbl_Dta(6) = Tp(RemainAmt)
        Lbl_Dta(7) = PrvShow 'Tp(Prv_Amt)
        Lbl_Dta(8) = Tp(TotalRemain)
        Lbl_Dta(9) = ""

        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = txtSCName.Text
        V_lbl(1) = txtAddress.Text 'Address
        V_lbl(2) = txtPhNo.Text 'Ph No.
        V_lbl(3) = "" ' UCSale.U.GetVrNo ' txtVNo.Text
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson
        V_lbl(6) = "Qty: " & UCSale.U.lbl_TotalQty.Text
        V_lbl(7) = "0"
        V_lbl(8) = CTown

        If CashTp <> "CASH" Then
            InAmt = TotalAmt
        End If
        Me.Close()

        If isPrePrint = True Then
            UC_Sale.PrePrint(Lbl_P, Lbl_Dta, V_lbl, 0, InAmt, prt, x_CrPrintPreview, CashTp)
        Else
            UC_Sale.SaveSale(Lbl_P, Lbl_Dta, V_lbl, CrdCheck, InAmt, prt, x_CrPrintPreview, CashTp) ', Selected_SalePerson) ', D_Amt)
        End If

    End Sub

    Private Sub FrmSaleCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        If IsConnectedToInternet() = False And Intr_Condi = True Then
            Dim result As DialogResult = MessageBox.Show("internet connection မရှိပါ/ ပြန်လည်ချိတ်ဆက်ပါ။ Logout လုပ်ပြီး Oflline အရောင်းသုံးမည် Press(Yes), Internet ရသည်အထိစောင့်နေမည် Press(No)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Yes
                    Intr_Condi = False
                    UC_ShopClose.Close_ShopFunction()
                Case DialogResult.No
                    Exit Sub
            End Select
        End If
        txtSCName.Text = ""
        LoadCustomer()
        ToolTpLoad()

        txtBankName.Text = ""
        cboBankAcc.Text = ""
        'UCSaleOut.SetBank = True And 
        txtCash.Enabled = True
        If St_BankCash = 1 Then
            lblBank.Visible = True
            cboBankAcc.Visible = True
            txtBankName.Visible = True
            'txtCash.Enabled = False
            Me.Height = 751
            chkPrint.Location = New Point(66, 657)
            PicrEDate.Location = New Point(87, 646)
            Button1.Location = New Point(136, 639)
            chkPrvAmt.Location = New Point(64, 692)
        Else
            lblBank.Visible = False
            cboBankAcc.Visible = False
            txtBankName.Visible = False

            Me.Height = 694
            chkPrint.Location = New Point(66, 598)
            PicrEDate.Location = New Point(87, 587)
            Button1.Location = New Point(136, 580)
            chkPrvAmt.Location = New Point(64, 633)
        End If


        txtSubTotal.Text = ChangeNumber(txtSubTotal.Text)
        'If SrvCloud = "c" Then
        chkPrvAmt.Visible = Intr_Condi
        'Else
        '    chkPrvAmt.Visible = True
        'End If
        If Intr_Condi = True Then
            CashLabelStd()
        End If
    End Sub

    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        isDiscountKDownAmt = Discount_
        ' If Discount_ > 0 Then
        UCSale.DoDisEnter = True
        Dim Total As Double = SubTotal_ - Discount_
        UCSale.tx_Total.Text = Tp(Total)
        txtTotal.Text = Total
        Dim DisRate As Double = (100 * Discount_) / SubTotal_
        txtDisP.Text = Tp(DisRate)
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub
    Private Sub Calculate()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        txtDiscount.Text = Discount_
        Dim Total As Double = SubTotal_ - Discount_
        UCSale.tx_Total.Text = Tp(Total)
        txtTotal.Text = Total
        txtDisP.Text = DisRate
    End Sub
    Private Sub txtDisP_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DispKeyDown()
        End Select
    End Sub
    Private Sub DispKeyDown()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = 0
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        UCSale.DoDisEnter = True
        Discount_ = (SubTotal_ * DisRate) / 100
        txtDiscount.Text = Discount_
        Dim Total As Double = SubTotal_ - Discount_
        UCSale.tx_Total.Text = Tp(Total)
        txtTotal.Text = Total
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        If Intr_Condi = True Then
            CashLabelStd()
        Else
            CashLabelStd_off()
        End If
    End Sub
    Private Sub cboBankAcc_TextChanged(sender As Object, e As EventArgs) Handles cboBankAcc.TextChanged
        If cboBankAcc.Text <> "" Then
            txtCash.Enabled = False
            txtCash.Text = "0"
            'If SrvCloud = "f" Then
            '    txtBankName.Text = GetID_to_String("Select Top(1) BName From TblBankAcc Where AccNo = N'" & cboBankAcc.Text & "'")
            'Else
            txtBankName.Text = GetID_to_String_off("Select BName From TblBankAcc Where AccNo = '" & cboBankAcc.Text & "' LIMIT 1")
            'End If
        Else
            txtCash.Enabled = True
            txtCash.Text = "0"
            txtBankName.Text = ""
        End If
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim CorB As String = "CASH"
        If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
        If x_VrIn3inRemark Then
            FrmVrInDeliRemark.ShowDialog()
        End If
        SaveToPurchase(chkPrint.Checked, CorB, False)
    End Sub
    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                Dim CorB As String = "CASH"
                If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
                SaveToPurchase(False, CorB, False)
            Case Keys.F2
                Dim CorB As String = "CASH"
                If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
                SaveToPurchase(True, CorB, False)
            Case Keys.Escape
                SaveToPurchase(True, "", True)
        End Select
    End Sub
    Private Sub chkPrvAmt_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrvAmt.CheckedChanged
        If Intr_Condi = True Then
            CashLabelStd()
        End If
    End Sub

    Private Sub LoadCustomer()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("AID") = UCSale.CustID
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/GetCustomerProfileInSale", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'Dim Stq As String = " +  ISNULL(S.OAmt,0)"
            'Dim Q1 As String = "((ISNULL((Select  Sum(((Price -  ISNULL(Discount,0)) *  Qty)) As Amt from TblSale As D where D.CID = S.AID  and rKey = '" & RegKey & "' Group By D.CID),0)" & Stq & ") "
            'Q1 = Q1 & " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID  and rKey = '" & RegKey & "' Group By D1.CAID),0)) As Amt"
            'Dim ds As New DataSet
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select Top(1) AID,CName,PhNo,Address," & Q1 & ",ISNULL(limitAmt,0) as limitAmt,ISNULL(Town,'') as Town From TblCProfile AS S Where AID = '" & UCSale.CustID & "' and rKey = '" & RegKey & "'", conn)
            'da.Fill(ds, "E")
            If dt.Rows.Count > 0 Then
                txtSCName.Text = dt.Rows(0).Item("CName").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                txtPrvReamin.Text = Tp(dt.Rows(0).Item("Amt"))
                txtLimit.Text = dt.Rows(0).Item("limitAmt").ToString
                CTown = dt.Rows(0).Item("Town").ToString
            Else
                txtPrvReamin.Text = "0"
                txtAddress.Text = ""
                txtPhNo.Text = ""
                txtLimit.Text = "0"
                CTown = ""
                MsgBox("Customer not registed!")
                Me.Close()
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub
End Class