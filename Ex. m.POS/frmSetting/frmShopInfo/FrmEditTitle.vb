Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmEditTitle
    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    txtName.Text = txtName.Text.Trim
    '    txtName.Text = txtName.Text.Replace(vbCrLf, " ")
    '    txtName.Text = txtName.Text.Replace("'", "")
    '    txtName.Text = txtName.Text.Replace("""", "")

    '    If txtName.Text = "" Then
    '        MsgBox("Fill Data Complete!")
    '        Exit Sub
    '    End If
    '    'Dim Rnt As String = "Select DISTINCT  Abt From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 and Abt <> ''"

    '    Dim upd As String = "Update TblBalance Set Abt = N'" & txtName.Text & "' Where Abt = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '    Dim Upd_AID As String = GetString_to_ID("Select Top(1) AID From TblBalance  Where  Abt = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '    If Upd_AID <> 0 Then
    '        MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
    '        Exit Sub
    '    End If
    '    If upd <> "" Then
    '        'If Intr_Condi = True Then TblName = TblName & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '        If CreateTBL(upd) = True Then
    '            txtName.Text = ""
    '            FrmSpEdit.Load_Title() 'Rnt)
    '            txtOName.Text = ""
    '            Me.Close()
    '        End If
    '    End If
    'End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        If txtName.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If
        'Dim Rnt As String = "Select DISTINCT  Abt From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 and Abt <> ''"

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtOName") = txtOName.Text
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdateExpenseTitle", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtName.Text = ""
                FrmSpEdit.Load_Title() 'Rnt)
                txtOName.Text = ""
                Me.Close()
            End If
        End If
    End Sub
    Private Sub FrmEditTitle_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class