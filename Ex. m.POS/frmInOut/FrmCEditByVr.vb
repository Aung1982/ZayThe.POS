Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.General.Render.Decode

Public Class FrmCEditByVr
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        Dim caid_ As Integer = ChangeNumber(CAID.Text)
        Dim tAmt As Double = ChangeNumber(txtTotal.Text)
        Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
        Dim OrgPAmt As Double = ChangeNumber(txtOrgPaidAmt.Text)
        If (tAmt < pAmt) Then
            MsgBox("ကျသင့်ငွေထက် ပေးငွေကများနေသည်၊ ပြင်မရပါ။")
            Exit Sub
        End If
        If txtVr.Text <> "" And caid_ > 0 Then
            Dim STime As String = Now.TimeOfDay().ToString()
            Dim VNo As String = txtVr.Text
            Dim Abt As String = "ဘောက်ချာလိုက် ပေးငွေပြင်ခြင်း"
            '  Dim M_ As String = ""
            'String RegKey = Data.GetProperty("RegKey").GetString();
            '    Decimal diff = Data.GetProperty("diff").GetDecimal();
            '    String LoginDate = Data.GetProperty("LoginDate").GetString();
            '    String VNo = Data.GetProperty("VNo").GetString();
            '    String caid_ = Data.GetProperty("caid_").GetString();
            '    String Abt = Data.GetProperty("Abt").GetString();
            '    String LoginStore = Data.GetProperty("LoginStore").GetString();
            '    String LoginCounter = Data.GetProperty("LoginCounter").GetString();
            '    String LoginUser = Data.GetProperty("LoginUser").GetString();
            '    String pAmt = Data.GetProperty("pAmt").GetString();
            '    String Ctr_Section_AID = Data.GetProperty("Ctr_Section_AID").GetString(); 
            Dim diff As Decimal = pAmt - OrgPAmt
            Dim jON As New JObject()
            jON("RegKey") = RegKey
            jON("diff") = diff
            jON("LoginDate") = LoginDate
            jON("VNo") = VNo
            jON("caid_") = caid_
            jON("Abt") = Abt
            jON("LoginStore") = LoginStore
            jON("LoginCounter") = LoginCounter
            jON("LoginUser") = LoginUser
            jON("pAmt") = pAmt.ToString
            jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
            Dim jsonSend As String = jON.ToString()
            Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoCEditByVr", jsonSend)
            If rspDict.ContainsKey("message") Then
                If rspDict("std") = 0 Then
                    'Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.CID = '" & caid_ & "'"
                    'Uc_InAmt.ReportSell_2(Sq & " and S.IDate BETWEEN '" & FrmFindInAmt.txtSDate.Text & "' AND '" & , & "'")
                    Uc_InAmt.FindInOutRecord(FrmFindInAmt.txtSDate.Text, FrmFindInAmt.txtEDate.Text, caid_, "", "")
                Else
                    MsgBox(rspDict("message").ToString())
                End If
            End If
            Me.Close()
        Else
            MsgBox("အချက်အလက်မပြည့်စုံပါ။")
        End If
    End Sub

    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
    '    Dim caid_ As Integer = ChangeNumber(CAID.Text)
    '    Dim tAmt As Double = ChangeNumber(txtTotal.Text)
    '    Dim pAmt As Double = ChangeNumber(txtPaidAmt.Text)
    '    Dim OrgPAmt As Double = ChangeNumber(txtOrgPaidAmt.Text)
    '    If (tAmt < pAmt) Then
    '        MsgBox("ကျသင့်ငွေထက် ပေးငွေကများနေသည်၊ ပြင်မရပါ။")
    '        Exit Sub
    '    End If
    '    If txtVr.Text <> "" And caid_ > 0 Then
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim VNo As String = txtVr.Text
    '        Dim Abt As String = "ဘောက်ချာလိုက် ပေးငွေပြင်ခြင်း"
    '        Dim M_ As String = ""

    '        Select Case pAmt - OrgPAmt
    '            Case 0
    '            Case > 0
    '                M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '                M_ = M_ & LoginDate & "',N'" & VNo & "','" & pAmt - OrgPAmt & "','0','0','0','0','0','0','" & caid_ & "',N'" & Abt & "',N'','0','0',N'" & LoginStore & "','0','7','" & RegKey & "','" & STime & "');"
    '                M_ = M_ & InOut_Qry(pAmt - OrgPAmt, 0, VNo & ", " & Abt, "", "CASH", "", STime)
    '            Case < 0
    '                M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '                M_ = M_ & LoginDate & "',N'" & VNo & "','" & pAmt - OrgPAmt & "','0','0','0','0','0','0','" & caid_ & "',N'" & Abt & "',N'','0','0',N'" & LoginStore & "','0','7','" & RegKey & "','" & STime & "');"
    '                M_ = M_ & InOut_Qry(0, (OrgPAmt - pAmt), VNo & ", " & Abt, "", "CASH", "", STime)
    '        End Select
    '        M_ = M_ & "UPDATE TblSale SET VrPaid =  '" & pAmt & "' WHERE AID  IN "
    '        M_ = M_ & "(SELECT TOP(1) AID FROM TblSale  WHERE IDate = '" & txtSDt.Text & "' and VNo = N'" & txtVr.Text
    '        M_ = M_ & "' and CID = '" & CAID.Text & "' and rKey = '" & RegKey & "' ORDER BY AID ASC);"

    '        If CreateTBL(M_) = True Then
    '            Dim Sq As String = " Where S.rKey = '" & RegKey & "' and S.CID = '" & caid_ & "'"
    '            Uc_InAmt.ReportSell_2(Sq & " and S.IDate BETWEEN '" & FrmFindInAmt.txtSDate.Text & "' AND '" & FrmFindInAmt.txtEDate.Text & "'")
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
        txtCName.Text = ""
        txtPaidAmt.Text = ""
        txtPhNo.Text = ""
        txtOrgPaidAmt.Text = ""
        txtSStore.Text = ""
        txtTotal.Text = ""
        txtVr.Text = ""

    End Sub

    Private Sub FrmCPaidByVr_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub
End Class