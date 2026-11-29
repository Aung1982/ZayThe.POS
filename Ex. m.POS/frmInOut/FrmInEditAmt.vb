Imports System.Data.Entity.Core.Common.EntitySql
Imports Newtonsoft.Json.Linq

Public Class FrmInEditAmt
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
    '    txtRemark.Text = txtRemark.Text.Trim
    '    txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '    txtRemark.Text = txtRemark.Text.Replace("'", "")
    '    txtRemark.Text = txtRemark.Text.Replace("""", "")
    '    If AID.Text <> "" Then
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim Amt As Double = ChangeNumber(txtCash.Text)
    '        Dim OutAmt As Double = ChangeNumber(txtOutAmt.Text)
    '        Dim Disc As Double = ChangeNumber(txtDisc.Text)
    '        Dim DefAmt As Double = ChangeNumber(txtOrgAmt.Text) - Amt

    '        Dim M_ As String = ""
    '        If (OutAmt > 0) Then
    '            DefAmt = ChangeNumber(txtOrgAmt.Text) - OutAmt
    '            If DefAmt > 0 Then
    '                M_ = M_ & InOut_Qry(DefAmt, 0, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
    '            Else
    '                M_ = M_ & InOut_Qry(0, (-1 * DefAmt), CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
    '            End If
    '        Else
    '            If DefAmt > 0 Then
    '                M_ = M_ & InOut_Qry(0, DefAmt, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
    '            Else
    '                M_ = M_ & InOut_Qry((-1 * DefAmt), 0, CboAbt.Text, "ဝင်ငွေပြင်ဆင်ခြင်းမှ", "CASH", "", STime)
    '            End If
    '        End If

    '            If Uc_InAmt.DoSle = "Customer" Then
    '                M_ = M_ & "Update TblBalance Set InAmt = '" & Amt & "',DisAmt = '" & Disc & "',OutAmt='" & OutAmt & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
    '                M_ = M_ & "',IDate = '" & txtDate.Text & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"
    '            Else
    '                M_ = M_ & "Update TblBalance Set InAmt = '" & Amt & "',DisAmt = '" & Disc & "',OutAmt='" & OutAmt & "',Abt = N'" & CboAbt.Text & "',Remark = N'" & txtRemark.Text & "',Store = N'" & cboStation.Text
    '                M_ = M_ & "',IDate = '" & txtDate.Text & "' Where rKey = '" & RegKey & "' and AID = '" & AID.Text & "';"
    '            End If

    '        Dim aid_ As Integer = ChangeNumber(CAID.Text)
    '            Dim VNo As String = txtVrNo.Text
    '            If DefAmt > 0 Then
    '            If txtByVr.Text = "By Vr Cash" And aid_ > 0 And VNo <> "" Then
    '                M_ = M_ & ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" & VNo 'IDate = '" & txtSDt.Text & "' and
    '                M_ = M_ & "' and CID = '" & aid_ & "' and rKey = '" & RegKey & "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid + '" & DefAmt & "';"
    '            End If
    '        Else

    '            If txtByVr.Text = "By Vr Cash" And aid_ > 0 And VNo <> "" Then
    '                    M_ = M_ & ";With cte as (Select Case Top(1) AID FROM TblSale WHERE  VNo = N'" & VNo 'IDate = '" & txtSDt.Text & "' and
    '                    M_ = M_ & "' and CID = '" & aid_ & "' and rKey = '" & RegKey & "' ORDER BY AID DESC) Update cte SET VrPaid = VrPaid - '" & DefAmt & "';"
    '                End If
    '            End If

    '            If CreateTBL(M_) = True Then
    '            '    Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
    '            'If aid_ > 0 Then
    '            '    Sq = Sq & " and S.CAID = '" & aid_ & "'"
    '            'End If
    '            'Uc_InAmt.FindInAmtRcd(Sq & " and S.IDate BETWEEN '" & FrmFindInAmt.txtSDate.Text & "' AND '" &
    '            '                      FrmFindInAmt.txtEDate.Text & "' and S.InOutType = 7")
    '            Uc_InAmt.FindInRecord(FrmFindInAmt.txtSDate.Text, FrmFindInAmt.txtEDate.Text, cboStation.Text, "", False, aid_)

    '            Me.Close()
    '            Else
    '                MsgBox("Fail!")
    '                Me.Close()
    '            End If
    '        Else
    '            MsgBox("Invalid Edit!")
    '    End If
    'End Sub
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        txtRemark.Text = txtRemark.Text.Trim
        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
        txtRemark.Text = txtRemark.Text.Replace("'", "")
        txtRemark.Text = txtRemark.Text.Replace("""", "")
        If AID.Text <> "" Then
            'Dim STime As String = Now.TimeOfDay().ToString()
            Dim Amt As Double = ChangeNumber(txtCash.Text)
            Dim OutAmt As Double = ChangeNumber(txtOutAmt.Text)
            Dim Disc As Double = ChangeNumber(txtDisc.Text)
            Dim DefAmt As Double = ChangeNumber(txtOrgAmt.Text) - Amt
            Dim aid_ As Integer = ChangeNumber(AID.Text) 'CAID.Text)
            Dim VNo As String = txtVrNo.Text
            '====================
            'String RegKey = Data.GetProperty("RegKey").GetString();
            '    bool isCustomer = Data.GetProperty("isCustomer").GetBoolean();
            '    Decimal OutAmt = Data.GetProperty("OutAmt").GetDecimal();
            '    Decimal DefAmt = Data.GetProperty("DefAmt").GetDecimal();
            '    Int aid_ = Data.GetProperty("aid_").GetUInt16();
            '    String VNo = Data.GetProperty("VNo").GetString();
            '    String CboAbt = Data.GetProperty("CboAbt").GetString();
            '    String txtByVr = Data.GetProperty("txtByVr").GetString();
            '    String LoginDate = Data.GetProperty("LoginDate").GetString();
            '    String LoginCounter = Data.GetProperty("LoginCounter").GetString();
            '    String LoginUser = Data.GetProperty("LoginUser").GetString();
            '    String LoginStore = Data.GetProperty("LoginStore").GetString();
            '    String Ctr_Section_AID = Data.GetProperty("Ctr_Section_AID").GetString();
            '    Decimal Amt = Data.GetProperty("Amt").GetDecimal();
            '    Decimal Disc = Data.GetProperty("Disc").GetDecimal();
            '    String txtRemark = Data.GetProperty("txtRemark").GetString();
            '    String txtDate = Data.GetProperty("txtDate").GetString();
            '    String cboStation = Data.GetProperty("cboStation").GetString();
            Dim isCustomer As Boolean = False
            If Uc_InAmt.DoSle = "Customer" Then isCustomer = True
            Dim jON As New JObject()
            jON("RegKey") = RegKey
            jON("isCustomer") = isCustomer
            jON("OutAmt") = Convert.ToDecimal(OutAmt)
            jON("DefAmt") = Convert.ToDecimal(DefAmt)
            jON("aid_") = aid_
            jON("CAID") = CInt(ChangeNumber(CAID.Text)) 'CAID.Text)
            jON("VNo") = VNo
            jON("CboAbt") = CboAbt.Text
            jON("txtByVr") = txtByVr.Text
            jON("LoginDate") = LoginDate.ToString
            jON("LoginCounter") = LoginCounter
            jON("LoginUser") = LoginUser
            jON("LoginStore") = LoginStore
            jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
            jON("Amt") = Convert.ToDecimal(Amt)
            jON("Disc") = Convert.ToDecimal(Disc)
            jON("txtRemark") = txtRemark.Text
            jON("txtDate") = txtDate.Text
            jON("cboStation") = cboStation.Text
            Dim jsonSend As String = jON.ToString()
            Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoInEditAmt", jsonSend)
            If rspDict.ContainsKey("message") Then
                If rspDict("std") = 0 Then
                    Uc_InAmt.FindInRecord(FrmFindInAmt.txtSDate.Text, FrmFindInAmt.txtEDate.Text, cboStation.Text, "", False, aid_)
                Else
                    MsgBox(rspDict("message").ToString())
                End If
            End If
            Me.Close()
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub
    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
        If About_Table.Rows.Count = 0 Then
            Get_AboutTitle()
        End If
        CboAbt.DataSource = About_Table
        CboAbt.DisplayMember = "Abt"
    End Sub
End Class