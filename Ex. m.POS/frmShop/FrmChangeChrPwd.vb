Imports Newtonsoft.Json.Linq

Public Class FrmChangeChrPwd
    Public UsrName_ As String
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtOldPwd.Text = "" Or txtNewPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtOldPwd") = txtOldPwd.Text
        jsonObjectnew("txtNewPwd") = txtNewPwd.Text
        jsonObjectnew("UsrName") = UsrName_
        jsonObjectnew("LoginDate") = LoginDate.ToString
        jsonObjectnew("LoginUser") = LoginUser
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoChangeChrPwd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            MsgBox(responseDictnew("message").ToString())
            If responseDictnew("std") = 0 Then
                Me.Close()
            End If
        End If
    End Sub
    'Dim Sq_ As String = "Select AID  from TblLogin Where UserName = N'" & UsrName_ & "'  and PWD = N'" & txtOldPwd.Text & "' and rKey = '" & RegKey & "'"
    'Dim ChkOld As Integer = GetString_to_ID(Sq_)
    'If ChkOld > 0 Then
    '    Dim M_ As String = "Update TblLogin Set PWD = N'" & txtNewPwd.Text & "' Where AID = '" & ChkOld & "' and rKey = '" & RegKey & "';"
    '    If CreateTBL(M_) = True Then
    '        MsgBox("Update Complete!")
    '        Me.Close()
    '    Else
    '        MsgBox("Update fail!")
    '    End If
    'Else
    '    MsgBox("Wrong old password!")
    'End If



    Private Sub FrmChangeAccPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        txtNewPwd.Text = ""
        txtOldPwd.Text = ""
    End Sub
End Class