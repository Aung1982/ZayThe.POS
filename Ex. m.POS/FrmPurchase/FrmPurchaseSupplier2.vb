Imports Newtonsoft.Json.Linq
Imports Spire.Pdf

Public Class FrmPurchaseSupplier2
    Private _toolTip As New ToolTip()
    Dim UC_Purchase As UC_P2 = New UC_P2
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        _toolTip.SetToolTip(txtCash, "F1 (Purchase Not Print),F2 (Purchase and Print),")
        _toolTip.SetToolTip(txtSCName, "ENTER (Set Supplier).")
    End Sub

    Private Sub FrmPurchaseSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        ToolTpLoad()
        lblCur.Text = txtCurStd.Text
        If txtCurStd.Text <> "" Then
            lblCur.Visible = True
            txtRemC.Visible = True
        Else
            lblCur.Visible = False
            txtRemC.Visible = False
        End If
        txtRemKs.Text = "0"
        txtRemC.Text = "0"
        txtAddress.Text = ""
        txtPhNo.Text = ""
        txtSCName.Text = ""
        txtCash.Text = ""

        'If SrvCloud = "c" Then
        'chkPrvAmt.Visible = Intr_Condi
        'Else
        '    chkPrvAmt.Visible = True
        'End If
        loadSupplier()
        'If Intr_Condi = True Then
        CashLabelStd()
        'End If

        If St_BankCash = 1 Then
            lblBank.Visible = True
            cboBankAcc.Visible = True
            txtBankName.Visible = True
            'txtCash.Enabled = False
            Me.Height = 751
            chkPrint.Location = New Point(59, 659)
            PicrEDate.Location = New Point(80, 648)
            Button1.Location = New Point(129, 641)
            chkPrvAmt.Location = New Point(57, 694)
        Else
            lblBank.Visible = False
            cboBankAcc.Visible = False
            txtBankName.Visible = False

            Me.Height = 694
            chkPrint.Location = New Point(59, 598)
            PicrEDate.Location = New Point(80, 587)
            Button1.Location = New Point(129, 580)
            chkPrvAmt.Location = New Point(57, 633)
        End If
        txtCash.Enabled = True
    End Sub
    Private Sub FrmPurchaseCash_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtCurStd.Text = ""
    End Sub
    Private Sub chkPrvAmt_CheckedChanged(sender As Object, e As EventArgs) Handles chkPrvAmt.CheckedChanged
        'If Intr_Condi = True Then
        CashLabelStd()
        'End If
    End Sub

    Private Sub CashLabelStd()
        Calculate()
        Dim PrvAmt_ As Double = Tp(ChangeNumber(txtRemKs.Text))
        If txtCurStd.Text <> "" Then
            PrvAmt_ = Tp(ChangeNumber(txtRemC.Text))
        End If
        Dim NetTotal_ As Double = Tp(ChangeNumber(txtTotal.Text))
        Dim Cash_ As Double = Tp(ChangeNumber(txtCash.Text))
        Dim TotalRemain As Double = NetTotal_ + PrvAmt_
        Dim CalTotal As Double = 0
        If chkPrvAmt.Checked = True Then
            CalTotal = NetTotal_ + PrvAmt_
        Else
            CalTotal = NetTotal_
        End If
        txtTotal.Text = CalTotal
        If CalTotal > Cash_ Then
            'lbl_Cash.Text = "စရံငွေ"
            'lbl_Rem.Text = "ကျန်ငွေ"
            txtRemain.Text = CalTotal - Cash_
        Else
            'lbl_Cash.Text = "ပေးချေငွေ"
            'lbl_Rem.Text = "ကြိုတင်ငွေ"
            txtRemain.Text = Cash_ - CalTotal
        End If
        If (TotalRemain) > Cash_ Then
            txtTotalRemain.Text = Tp((TotalRemain) - Cash_)
            lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
        Else
            txtTotalRemain.Text = Tp(Cash_ - (TotalRemain))
            lblTotalRemain.Text = "စုစုပေါင်းကြိုတင်ငွေ"
        End If
    End Sub

    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.F1 'Keys.F4,
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာမထုတ်ပါ Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then

                    Dim CorB As String = "CASH"
                    If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
                    Cash(CorB, False)
                End If
            Case Keys.F2 'Keys.F4,
                Dim d2 As Integer = MessageBox.Show("အဝယ်စာရင်းသွင်းမည် / အဝယ်ဘောက်ချာထုတ်မည် Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim CorB As String = "CASH"
                    If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
                    Cash(CorB, True)
                End If

        End Select
    End Sub
    Private Sub Cash(ByVal CashTp As String, ByVal prt_ As Boolean)
        'Dim S_AID As Integer = ChangeNumber(SID.Text)
        If UC_P2.CustID < 1 Then
            MsgBox("Select Customer!")
            Exit Sub
        End If
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)

        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        If CashTp <> "CASH" Then
            Cash_ = ChangeNumber(txtTotal.Text)
            txtCash.Text = Cash_
            CashLabelStd()
        End If
        'New Adding 
        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)
        Dim CrdCheck As Integer = UC_P2.CustID 'ChangeNumber(SID.Text)
        Dim InAmt As Double = PayAmt_

        Dim PCur As Boolean = UC_P2.Chk_PurByCury.Checked
        Dim S_Total As Double = ChangeNumber(txtSubTotal.Text)

        Dim T_Amt As Double = 0 'ChangeNumber(txtTax.Text)
        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtRemKs.Text)
        Dim Prv_AmtF As Double = ChangeNumber(txtRemC.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)

        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = ""
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = Vr_Footer_Crd_Rem 'lbl_Rem.Text & " "
        Lbl_P(7) = "ယခင်ကျန်ငွေ" & " "
        Lbl_P(8) = lblTotalRemain.Text & " "
        Lbl_P(9) = ""


        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(S_Total)
        Lbl_Dta(1) = Tp(D_Amt)
        Lbl_Dta(2) = Tp(T_Amt)
        Lbl_Dta(3) = Tp(Srv_Amt)
        Lbl_Dta(4) = Tp(TotalAmt)
        Lbl_Dta(5) = Tp(PayAmt_)
        Lbl_Dta(6) = Tp(RemainAmt)
        If chkPrvAmt.Checked = True Then
            If Prv_AmtF > 0 Then
                Lbl_Dta(7) = Tp(Prv_Amt) & " Ks, " & Tp(Prv_AmtF) & " " & txtCurStd.Text
            Else
                Lbl_Dta(7) = Tp(Prv_Amt) ' & " Ks"
            End If
        Else
            Lbl_Dta(7) = ""
        End If
        Lbl_Dta(8) = Tp(TotalRemain)
        Lbl_Dta(9) = ""

        Dim V_lbl() As String
        ReDim V_lbl(9)
        V_lbl(0) = txtSCName.Text 'CName
        V_lbl(1) = txtAddress.Text
        V_lbl(2) = txtPhNo.Text
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = LoginUser
        V_lbl(6) = ""
        V_lbl(7) = "0"
        V_lbl(8) = ""
        'End
        UC_P2.U.SaveToPurchase(UC_P2.CustID, Cash_, CashTp, txtSCName.Text, prt_, Lbl_P, Lbl_Dta, V_lbl)
        'UC_P2.U.SaveToPurchase(UC_P2.CustID, Cash_, txtSCName.Text, ChangeNumber(txtRemain.Text), CashTp, txtSCName.Text, prt_, Lbl_P, Lbl_Dta, V_lbl)
        Me.Close()
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged ', txtDiscount.TextChanged
        CashLabelStd()
    End Sub


    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim CorB As String = "CASH"
        If cboBankAcc.Text <> "" And St_BankCash = 1 Then CorB = cboBankAcc.Text
        Cash(CorB, chkPrint.Checked)
    End Sub
    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                .Item("BDis") = d_s
                .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                .Item("SPD1") = d_s * (.Item("Qty"))
            End With
        Next
        UC_Purchase.AddingToDgv()
        Calculate()

    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisPKeyDown()
        End Select
    End Sub
    Private Sub DisPKeyDown()
        Dim Discount_ As Double = 0
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        Dim Total As Double = SubTotal_ - Discount_
        For i As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
            With UC_P2.dt_Src.Rows(i)
                Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                .Item("BDis") = d_s
                .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                .Item("SPD1") = d_s * (.Item("Qty"))
            End With
        Next
        UC_Purchase.AddingToDgv()
        Calculate()
    End Sub
    Private Sub Calculate()
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        txtDiscount.Text = Discount_
        Dim Total As Double = SubTotal_ - Discount_
        UC_P2.lbl_Total.Text = Tp(Total)
        txtTotal.Text = Total
        txtDisP.Text = DisRate
        'txtRemain.Text
        ' CashLabelStd()

        Dim PrvAmt_ As Double = Tp(ChangeNumber(txtRemKs.Text))
        If txtCurStd.Text <> "" Then
            PrvAmt_ = Tp(ChangeNumber(txtRemC.Text))
        End If
        Dim NetTotal_ As Double = Tp(ChangeNumber(txtTotal.Text))
        Dim Cash_ As Double = Tp(ChangeNumber(txtCash.Text))
        Dim TotalRemain As Double = NetTotal_ + PrvAmt_
        Dim CalTotal As Double = 0
        If chkPrvAmt.Checked = True Then
            CalTotal = NetTotal_ + PrvAmt_
        Else
            CalTotal = NetTotal_
        End If

        If CalTotal > Cash_ Then
            txtRemain.Text = CalTotal - Cash_
        Else
            txtRemain.Text = Cash_ - CalTotal
        End If
        If (TotalRemain) > Cash_ Then
            txtTotalRemain.Text = Tp((TotalRemain) - Cash_)
            lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
        Else
            txtTotalRemain.Text = Tp(Cash_ - (TotalRemain))
            lblTotalRemain.Text = "စုစုပေါင်းကြိုတင်ငွေ"
        End If
    End Sub
    Private Sub loadSupplier()
        txtSCName.Text = ""
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("AID") = UC_P2.CustID.ToString()
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetSupplierAIDByOne", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt.Rows().Count > 0 Then
                txtRemKs.Text = Tp(dt.Rows(0).Item("Amt"))
                If txtCurStd.Text <> "" Then
                    txtRemC.Text = Tp(dt.Rows(0).Item("FrAmt"))
                End If
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                txtSCName.Text = dt.Rows(0).Item("SName").ToString
            Else
                txtRemKs.Text = "0"
                txtRemC.Text = "0"
                txtAddress.Text = ""
                txtPhNo.Text = ""
                txtSCName.Text = ""
            End If
        Catch ex As Exception
            txtRemKs.Text = "0"
            txtRemC.Text = "0"
            txtAddress.Text = ""
            txtPhNo.Text = ""
        End Try
    End Sub

    'Private Sub loadSupplier()
    '    txtSCName.Text = ""
    '    Try
    '        Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) "
    '        Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt,"
    '        Q1 = Q1 & "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) "
    '        Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt"
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter("Select Top(1)  SName,PhNo,Address,AID," & Q1 & " From TblSProfile As S Where AID = N'" & UC_P2.CustID & "'", conn)
    '        da.Fill(ds, "A")
    '        If ds.Tables("A").Rows().Count > 0 Then
    '            txtRemKs.Text = Tp(ds.Tables("A").Rows(0).Item("Amt"))
    '            If txtCurStd.Text <> "" Then
    '                txtRemC.Text = Tp(ds.Tables("A").Rows(0).Item("FrAmt")) ' Tp(rows(0).Item("FrAmt").ToString)
    '            End If
    '            txtAddress.Text = ds.Tables("A").Rows(0).Item("Address").ToString
    '            txtPhNo.Text = ds.Tables("A").Rows(0).Item("PhNo").ToString
    '            txtSCName.Text = ds.Tables("A").Rows(0).Item("SName").ToString
    '        Else
    '            txtRemKs.Text = "0"
    '            txtRemC.Text = "0"
    '            txtAddress.Text = ""
    '            txtPhNo.Text = ""
    '            txtSCName.Text = ""
    '        End If
    '    Catch ex As Exception
    '        txtRemKs.Text = "0"
    '        txtRemC.Text = "0"
    '        txtAddress.Text = ""
    '        txtPhNo.Text = ""
    '    End Try
    'End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub
    Private Sub cboBankAcc_TextChanged(sender As Object, e As EventArgs) Handles cboBankAcc.TextChanged
        If cboBankAcc.Text <> "" Then
            txtCash.Enabled = False
            txtCash.Text = "0" ' txtTotal.Text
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
End Class