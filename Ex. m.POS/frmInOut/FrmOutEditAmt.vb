Imports Newtonsoft.Json.Linq

Public Class FrmOutEditAmt
    Dim Uc_InAmt As UCOthOut = New UCOthOut
    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    txtRemark.Text = txtRemark.Text.Trim
    '    txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '    txtRemark.Text = txtRemark.Text.Replace("'", "")
    '    txtRemark.Text = txtRemark.Text.Replace("""", "")
    '    If AID.Text <> "" Then
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim Amt As Double = ChangeNumber(txtCash.Text)
    '        Dim Disc As Double = ChangeNumber(txtDisc.Text)
    '        Dim AmtC As Double = ChangeNumber(txtCashC.Text)
    '        Dim DiscC As Double = ChangeNumber(txtDiscC.Text)
    '        Dim DefAmt As Double = 0
    '        Dim Cur As Integer = ChangeNumber(CrAID.Text)
    '        Dim lbl As String = "by ks"
    '        If Cur = 0 Then
    '            DefAmt = ChangeNumber(txtOrgAmt.Text) - Amt
    '        Else
    '            DefAmt = (ChangeNumber(txtOrgAmtC.Text) - AmtC) * Currency_Rate
    '            lbl = "by " & Std_Currency
    '        End If

    '        Dim M_ As String = ""
    '        If Uc_InAmt.DoSle = "Supplier" Then
    '            M_ = M_ & "Update TblBalance Set OutAmt = '" & Amt & "',DisAmt = '" & Disc & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
    '            M_ = M_ & "',OutAmtC = '" & AmtC & "',DisAmtC = '" & DiscC & "',IDate = '" & txtDate.Text
    '            M_ = M_ & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"
    '        Else
    '            M_ = M_ & "Update TblBalance Set OutAmt = '" & Amt & "',DisAmt = '" & Disc & "',Abt = N'" & CboAbt.Text & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
    '            M_ = M_ & "',OutAmtC = '" & AmtC & "',DisAmtC = '" & DiscC & "',IDate = '" & txtDate.Text
    '            M_ = M_ & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"
    '        End If

    '        If DefAmt > 0 Then
    '            M_ = M_ & InOut_Qry(DefAmt, 0, CboAbt.Text, "ထွက်ငွေပြင်ဆင်ခြင်းမှ " & lbl, "CASH", "", STime)
    '        Else
    '            M_ = M_ & InOut_Qry(0, (-1 * DefAmt), CboAbt.Text, "ထွက်ငွေပြင်ဆင်ခြင်းမှ " & lbl, "CASH", "", STime)
    '        End If

    '        If CreateTBL(M_) = True Then
    '            'Dim Sq As String = " Where rKey = '" & RegKey & "'"
    '            'If CAID.Text <> "" Then Sq = Sq & " and S.SAID = '" & CAID.Text & "'"
    '            'Uc_InAmt.FindOutAmtRcd(Sq & " and S.IDate BETWEEN '" & FrmFindOutAmt.txtSDate.Text & "' AND '" &
    '            '                       FrmFindOutAmt.txtEDate.Text & "'  and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)")

    '            Dim oQry As String = " and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
    '            Uc_InAmt.FindIO_OutRecord(cboStation.Text, FrmFindOutAmt.txtSDate.Text, FrmFindOutAmt.txtEDate.Text, "", oQry, CAID.Text, False)

    '            Me.Close()
    '        Else
    '            MsgBox("Fail!")
    '            Me.Close()
    '        End If
    '    Else
    '        MsgBox("Invalid Edit!")
    '    End If
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtRemark.Text = txtRemark.Text.Trim
        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
        txtRemark.Text = txtRemark.Text.Replace("'", "")
        txtRemark.Text = txtRemark.Text.Replace("""", "")
        If AID.Text <> "" Then
            'Dim STime As String = Now.TimeOfDay().ToString()
            Dim Amt As Double = ChangeNumber(txtCash.Text)
            Dim Disc As Double = ChangeNumber(txtDisc.Text)
            Dim AmtC As Double = ChangeNumber(txtCashC.Text)
            Dim DiscC As Double = ChangeNumber(txtDiscC.Text)
            Dim DefAmt As Double = 0
            Dim Cur As Integer = ChangeNumber(CrAID.Text)
            Dim lbl As String = "by ks"
            If Cur = 0 Then
                DefAmt = ChangeNumber(txtOrgAmt.Text) - Amt
            Else
                DefAmt = (ChangeNumber(txtOrgAmtC.Text) - AmtC) * Currency_Rate
                lbl = "by " & Std_Currency
            End If

            Dim isSupplier As Boolean = False
            If Uc_InAmt.DoSle = "Supplier" Then isSupplier = True
            Dim jON As New JObject()
            jON("RegKey") = RegKey
            jON("isSupplier") = isSupplier
            jON("DefAmt") = Convert.ToDecimal(DefAmt)
            jON("Amt") = Convert.ToDecimal(Amt)
            jON("Disc") = Convert.ToDecimal(Disc)
            jON("txtRemark") = txtRemark.Text
            jON("cboStation") = cboStation.Text
            jON("AID") = AID.Text
            jON("txtDate") = txtDate.Text
            jON("AmtC") = Convert.ToDecimal(AmtC)
            jON("DiscC") = Convert.ToDecimal(DiscC)
            jON("CboAbt") = CboAbt.Text
            jON("lbl") = lbl
            jON("LoginDate") = LoginDate.ToString
            jON("LoginCounter") = LoginCounter
            jON("LoginUser") = LoginUser
            jON("LoginStore") = LoginStore
            jON("VNo") = ""
            jON("Ctr_Section_AID") = Ctr_Section_AID.ToString

            Dim jsonSend As String = jON.ToString()
            Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoOutEditAmt", jsonSend)
            If rspDict.ContainsKey("message") Then
                If rspDict("std") = 0 Then
                    Dim oQry As String = "Refind" '" and (InOutType = 5 or InOutType = 3) and (OutAmt <> 0  or OutAmtC <> 0)"
                    Uc_InAmt.FindIO_OutRecord(cboStation.Text, FrmFindOutAmt.txtSDate.Text, FrmFindOutAmt.txtEDate.Text, "", oQry, CAID.Text, False)
                Else
                    MsgBox(rspDict("message").ToString())
                End If
                Me.Close()
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub
    Private Sub FrmOutEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        If AboutOut_Table.Rows.Count = 0 Then
            Get_AboutTitleOut()
        End If
        CboAbt.DataSource = AboutOut_Table
        CboAbt.DisplayMember = "Abt"
    End Sub
End Class