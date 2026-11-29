Imports Newtonsoft.Json.Linq

Public Class FrmNewUserAcc
    Dim UC_UsrAcc As UCSet_USrAcc = New UCSet_USrAcc
    'Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
    '    If txtName.Text = "" Or txtPwd.Text = "" Then
    '        MsgBox("Fill Data!")
    '        Exit Sub
    '    End If
    '    Dim M_ As String = ""
    '    If AID.Text = "" Then
    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblAccount"
    '        M_ = M_ & " WHERE UserName = N'" & txtName.Text & "') BEGIN INSERT INTO TblAccount (UserName,Pwd,LoginType,Mac,LogInStd_79,rKey) values (N'"
    '        M_ = M_ & txtName.Text & "',N'" & txtPwd.Text & "','PC','','0','" & RegKey & "') End;"
    '    Else
    '        M_ = "Update TblAccount Set UserName = N'" & txtName.Text & "',Pwd = N'" & txtPwd.Text & "' Where AID = '" & AID.Text & "';"
    '    End If
    '    'Dim log_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Change Account Pwd','" & LoginDate & "','" &
    '    '        Now.TimeOfDay().ToString() & "',N'" & LoginUser & "',N'" & RegAcNo & "','" & RegKey &
    '    '        "',N'UserName: " & txtName.Text & "');"

    '    If CreateTBL(M_) = True Then
    '        txtName.Text = ""
    '        txtPwd.Text = ""
    '        AID.Text = ""
    '        UC_UsrAcc.ReportSellByDate()
    '        If AID.Text <> "" Then
    '            Me.Close()
    '        End If
    '    End If
    'End Sub
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        If txtName.Text = "" Or txtPwd.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If
        'Dim M_ As String = ""
        'If AID.Text = "" Then
        '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblAccount"
        '    M_ = M_ & " WHERE UserName = N'" & txtName.Text & "') BEGIN INSERT INTO TblAccount (UserName,Pwd,LoginType,Mac,LogInStd_79,rKey) values (N'"
        '    M_ = M_ & txtName.Text & "',N'" & txtPwd.Text & "','PC','','0','" & RegKey & "') End;"
        'Else
        '    M_ = "Update TblAccount Set UserName = N'" & txtName.Text & "',Pwd = N'" & txtPwd.Text & "' Where AID = '" & AID.Text & "';"
        'End If
        ''Dim log_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Change Account Pwd','" & LoginDate & "','" &
        ''        Now.TimeOfDay().ToString() & "',N'" & LoginUser & "',N'" & RegAcNo & "','" & RegKey &
        ''        "',N'UserName: " & txtName.Text & "');"

        'If CreateTBL(M_) = True Then
        '    txtName.Text = ""
        '    txtPwd.Text = ""
        '    AID.Text = ""
        '    UC_UsrAcc.ReportSellByDate()
        '    If AID.Text <> "" Then
        '        Me.Close()
        '    End If
        'End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtPwd") = txtPwd.Text
        jsonObjectnew("LoginDate") = LoginDate.ToString()
        jsonObjectnew("LoginUser") = LoginUser
        jsonObjectnew("RegAcNo") = RegAcNo

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/CreateAccount", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtName.Text = ""
                txtPwd.Text = ""
                AID.Text = ""
                UC_UsrAcc.ReportSellByDate()
                If AID.Text <> "" Then
                    Me.Close()
                End If
            End If
        End If

    End Sub
    Private Sub FrmNewUserAcc_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button16.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class