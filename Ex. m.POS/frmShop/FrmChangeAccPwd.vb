Imports Newtonsoft.Json.Linq

Public Class FrmChangeAccPwd
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtAcName.Text = "" Then
            MsgBox("Fill user name!")
            Exit Sub
        End If
        If txtOldPwd.Text = "" Or txtNewPwd.Text = "" Then
            MsgBox("Fill Password!")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtOldPwd") = txtOldPwd.Text
        jsonObjectnew("txtNewPwd") = txtNewPwd.Text
        jsonObjectnew("txtAcName") = txtAcName.Text
        jsonObjectnew("LoginDate") = LoginDate.ToString
        jsonObjectnew("LoginUser") = LoginUser
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoChangeAccPwd", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            MsgBox(responseDictnew("message").ToString())
            If responseDictnew("std") = 0 Then
                Me.Close()
            End If
        End If
    End Sub
    'Dim ChkOld As Integer = GetString_to_ID("Select Top(1) AID From TblAccount Where UserName = N'" & txtAcName.Text & "' and Pwd = N'" &
    '                                        txtOldPwd.Text & "' and rKey = '" & RegKey & "'")
    'If ChkOld > 0 Then
    '    Dim M_ As String = "Update TblAccount Set Pwd = N'" & txtNewPwd.Text & "' Where AID = '" & ChkOld & "' and rKey = '" & RegKey & "';"
    '    Dim log_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Change Account Pwd','" & LoginDate & "','" &
    '        Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey &
    '        "',N'UserName: " & txtAcName.Text & "');"

    '    If CreateTBL(M_ & log_) = True Then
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
        txtAcName.Text = ""
        txtNewPwd.Text = ""
        txtOldPwd.Text = ""
    End Sub
End Class