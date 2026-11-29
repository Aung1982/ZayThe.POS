Imports Newtonsoft.Json.Linq

Public Class FrmCPaidByVr
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        txtRemark.Text = txtRemark.Text.Trim
        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
        txtRemark.Text = txtRemark.Text.Replace("'", "")
        txtRemark.Text = txtRemark.Text.Replace("""", "")
        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        If cboStation.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtCash.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        If (tAmt - pAmt) < Amt Then
            MsgBox("ကျန်ငွေထက် ပေးငွေကများနေသည်၊ ငွေပေးချေမရပါ။")
            Exit Sub
        End If
        If txtVr.Text <> "" And caid_ > 0 Then
            Dim SvStore As String = cboStation.Text
            Dim VNo As String = txtVr.Text
            '=====================
            Dim jON As New JObject()
            jON("RegKey") = RegKey
            jON("txtDate") = txtDate.Text
            jON("VNo") = VNo
            jON("Amt") = Amt.ToString
            jON("caid_") = caid_.ToString
            jON("Abt") = "By Vr Cash"
            jON("txtRemark") = txtRemark.Text
            jON("SvStore") = SvStore
            jON("txtSDt") = txtSDt.Text
            jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
            jON("LoginDate") = LoginDate.ToString
            jON("LoginCounter") = LoginCounter
            jON("LoginUser") = LoginUser
            Dim jsonSend As String = jON.ToString()
            Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoCPaidByVr", jsonSend)
            If rspDict.ContainsKey("message") Then
                If rspDict("std") = 0 Then
                    Uc_InAmt.FindInOutRecord(FrmFindInAmt.txtSDate.Text, FrmFindInAmt.txtEDate.Text, caid_, "", "")
                    Me.Close()
                Else
                    MsgBox(rspDict("message").ToString())
                End If
            End If
        Else
            MsgBox("Invalid Edit!")
        End If
    End Sub
    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
    '    txtRemark.Text = txtRemark.Text.Trim
    '    txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '    txtRemark.Text = txtRemark.Text.Replace("'", "")
    '    txtRemark.Text = txtRemark.Text.Replace("""", "")
    '    Dim caid_ As Integer = ChangeNumber(CAID.Text)
    '    If cboStation.Text = "" Then
    '        MsgBox("Select Store!")
    '        Exit Sub
    '    End If
    '    Dim Amt As Double = ChangeNumber(txtCash.Text)
    '    Dim tAmt As Double = ChangeNumber(txtTotal.Text)
    '    Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
    '    If (tAmt - pAmt) < Amt Then
    '        MsgBox("ကျန်ငွေထက် ပေးငွေကများနေသည်၊ ငွေပေးချေမရပါ။")
    '        Exit Sub
    '    End If
    '    If txtVr.Text <> "" And caid_ > 0 Then
    '        Dim SvStore As String = cboStation.Text
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim VNo As String = txtVr.Text
    '        Dim Abt As String = "By Vr Cash"
    '        Dim M_ As String = ""
    '        M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '        M_ = M_ & txtDate.Text & "',N'" & VNo & "','" & Amt & "','0','0','0','0','0','0','" & caid_ & "',N'" & Abt & "',N'" & txtRemark.Text & "','0','0',N'" & SvStore & "','0','7','" & RegKey & "','" & STime & "');"

    '        M_ = M_ & "UPDATE TblSale SET VrPaid = VrPaid + '" & Amt & "' WHERE AID  IN "
    '        M_ = M_ & "(SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text
    '        M_ = M_ & "' and CID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"
    '        M_ = M_ & InOut_Qry(Amt, 0, VNo & ", " & Abt, txtRemark.Text, "CASH", "", STime)

    '        If CreateTBL(M_) = True Then
    '            Uc_InAmt.FindInOutRecord(FrmFindInAmt.txtSDate.Text, FrmFindInAmt.txtEDate.Text, caid_, "", "")
    '            Me.Close()
    '        Else
    '            MsgBox("Fail!")
    '            Me.Close()
    '        End If
    '    Else
    '        MsgBox("Invalid Edit!")
    '    End If
    'End Sub
    Private Sub FrmInEditAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
    Private Sub txtClrs()
        txtAddress.Text = ""
        txtCash.Text = ""
        txtCName.Text = ""
        txtPaidAmt.Text = ""
        txtPhNo.Text = ""
        txtRAmt.Text = ""
        txtRemark.Text = ""
        txtSStore.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""

    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub
End Class