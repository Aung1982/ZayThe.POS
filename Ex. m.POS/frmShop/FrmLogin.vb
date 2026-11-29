Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Public Class FrmLogin
    Private myProcess As Process
    Private myProcess_B As Process
    Private Sub KillPrvExe()
        Try
            Dim listProc() As System.Diagnostics.Process
            listProc = System.Diagnostics.Process.GetProcessesByName("Download_stock_for_own")
            If listProc.Length > 0 Then
                myProcess.WaitForExit(10000)
                If Not myProcess.HasExited Then
                    myProcess.Kill()
                End If
                Threading.Thread.Sleep(1)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtUName_TextChanged(sender As Object, e As EventArgs) Handles txtUName.TextChanged
        If (txtUName.Text = "Enter Account No. . . .") Then
            txtUName.ForeColor = Color.Silver
            txtUName.Font = Ft9
        Else
            txtUName.ForeColor = Color.Black
            txtUName.Font = Ft11b
        End If
    End Sub

    Private Sub txtUName_MouseDown(sender As Object, e As MouseEventArgs) Handles txtUName.MouseDown
        If txtUName.Text = "Enter Account No. . . ." Then
            txtUName.Text = ""
        End If
    End Sub
    Private Sub txtPwd_TextChanged(sender As Object, e As EventArgs) Handles txtPwd.TextChanged
        If (txtPwd.Text = "Password . . .") Then
            txtPwd.ForeColor = Color.Silver
            txtPwd.Font = Ft11
        Else
            txtPwd.ForeColor = Color.Black
            txtPwd.Font = Ft11b
        End If
    End Sub

    Private Sub txtPwd_MouseDown(sender As Object, e As MouseEventArgs) Handles txtPwd.MouseDown
        If txtPwd.Text = "Password . . ." Then
            txtPwd.Text = ""
        End If
    End Sub
    Private Sub offLogIn()
        Dim LoginAA As String = txtUName.Text.Substring(0, 2)
        Dim ESql As String = "Select  AID,UserName,Pwd,RegPhNo1,RegPhNo2,LoginType From TblAccount Where UserName = '" & txtUName.Text & "' and Pwd = '" & txtPwd.Text & "'"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(ESql, con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            RegAcNo = txtUName.Text
            RegPhNo = ds.Tables("E").Rows(0).Item("RegPhNo1").ToString
            RegPhNo2 = ds.Tables("E").Rows(0).Item("RegPhNo2").ToString
            txtPwd.Text = ""
            Form1.Show()
            Me.Hide()
        Else
            MsgBox("Wrong User Name or Password!")
        End If
    End Sub
    'Replace only the existing LoginDo() method in the login form.
    'Private Sub LoginDo()
    '    lblFocus.Focus()
    '    If txtUName.Text = "" Or txtUName.Text = "Enter Account No. . . ." Then
    '        MsgBox("Fill User Name!")
    '        Exit Sub
    '    End If

    '    If txtPwd.Text = "" Or txtPwd.Text = "Password . . ." Then
    '        MsgBox("Fill User Password!")
    '        Exit Sub
    '    End If

    '    If Intr_Condi = False Then
    '        ClearApiSession()
    '        offLogIn()
    '        Exit Sub
    '    End If

    '    Dim loginComplete As Boolean = False
    '    Try
    '        Dim GuidString As String = GetLocalMachineId()
    '        ' Preserve the existing credential representation used by TblAccount.
    '        Dim uname As String = txtUName.Text.Replace("/", "^")
    '        Dim pwd As String = txtPwd.Text.Replace("/", "^")
    '        If pwd = "" Then
    '            MsgBox("Invalid pwd!")
    '            txtPwd.Focus()
    '            Exit Sub
    '        End If

    '        Dim api As ApiResult
    '        If UsesSessionApi() Then
    '            ' New TharPosApi: returns the dynamic key and a one-row account table.
    '            api = LoginApiSession(uname, pwd, x_VrIn3inRemark)
    '        Else
    '            ' Explicitly known legacy POS host: retain the old endpoint.
    '            LogoutApiSession()
    '            Dim jsonObject As New JObject()
    '            jsonObject("RegKey") = RegKey
    '            jsonObject("uname") = uname
    '            jsonObject("pwd") = pwd
    '            jsonObject("IsDeliRmk") = x_VrIn3inRemark
    '            api = PostJsonToApi_2("Updated/getLogin_79_2", jsonObject.ToString())
    '        End If
    '        If Not api.Success Then
    '            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '            Exit Sub
    '        End If

    '        Dim dt As DataTable = api.Table
    '        If dt Is Nothing OrElse dt.Rows.Count = 0 Then
    '            MsgBox("Wrong User Name or Password!")
    '            Exit Sub
    '        End If

    '        Dim row As DataRow = dt.Rows(0)
    '        Store_AccLogin = row("PrttStore").ToString()

    '        ' Keep the existing device and OTP validation.
    '        If Convert.ToInt32(row("LogInStd_79")) = 1 Then
    '            If GuidString <> row("Mac").ToString() Then
    '                Dim d2 As Integer = MessageBox.Show(txtUName.Text & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ လက်ရှိ Computer တွင်သုံးမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 <> 6 Then Exit Sub

    '                With FrmOTP
    '                    .OTP_Mail = ""
    '                    If RegMail <> "" Then
    '                        Dim d As Integer = MessageBox.Show("Ph. No. (" & RegPhNo & ") သို့ OTP Code ပို့ရန်အတွက် (Yes) ကိုနိပ်ပါ, eMail (" & RegMail & ") ပို့ရန်အတွက် (No) ကိုနိပ်ပါ!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                        If d <> 6 Then .OTP_Mail = RegMail
    '                    End If
    '                    .type_Otp = "login"
    '                    .lblRegPhNo.Text = RegPhNo
    '                    .ShowDialog()
    '                    If .VerifyStd = False Then Exit Sub
    '                End With
    '            End If
    '        End If

    '        Dim Blc_Amt As Double = Convert.ToDouble(row("Blc"))
    '        If x_VrIn3inRemark Then
    '            x_VrIn3inRemarkStr = row("DeliRmk").ToString()
    '        End If
    '        LoginBalance = Blc_Amt
    '        If Blc_Amt < 0 Then
    '            MsgBox("ငွေလက်ကျန် မလုံလောက်ပါ, ငွေဖြည့်ပါ")
    '            ' Stay on the login form; Finally revokes the unfinished session.
    '            Exit Sub
    '        End If

    '        Dim UpdMac As String = ",Mac = N'" & GuidString.Replace("'", "''") & "'"
    '        Dim LogAID As Integer = Convert.ToInt32(row("AID"))

    '        'Download SQLite Data after successful authentication
    '        'If Module_Api.UsesSessionApi() Then
    '        '    Try
    '        '        Module_Api.SyncSplashToSQLite(SqLiteconnString)
    '        '    Catch ex As Exception
    '        '        Module_Api.LogoutApiSession()
    '        '        MessageBox.Show("Download Data Error: " & ex.Message, "Synchronization Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '        '        Exit Sub
    '        '    End Try
    '        'End If

    '        Dim jObj As New JObject()
    '        jObj("RegKey") = RegKey
    '        Dim api_Acc As ApiResult = PostJsonToApi_2("Updated/getAccount", jObj.ToString())
    '        If Not api_Acc.Success Then
    '            MsgBox("Error: " & api_Acc.Message & " (Code: " & api_Acc.ErrorCode & ")")
    '            Exit Sub
    '        End If


    '        Dim dt_Acc As DataTable = api_Acc.Table
    '        If dt_Acc Is Nothing Then
    '            MsgBox("Unable to load account list!")
    '            Exit Sub
    '        End If

    '        ' Equivalent account list without Substring or array index errors.
    '        Dim otherAccounts As New System.Collections.Generic.List(Of String)()
    '        For Each accountRow As DataRow In dt_Acc.Rows
    '            Dim accountName As String = accountRow("UserName").ToString()
    '            If accountName <> txtUName.Text Then
    '                otherAccounts.Add(accountName)
    '            End If
    '        Next
    '        Oth_AccountNo = otherAccounts.ToArray()

    '        ' Preserve the existing final account login update.
    '        Dim jON As New JObject()
    '        jON("rkey") = RegKey
    '        jON("UpdMac") = UpdMac
    '        jON("RegPhNo") = RegPhNo
    '        jON("RegPhNo2") = RegPhNo2
    '        jON("Using_SF_Version") = Using_SF_Version
    '        jON("Device") = "Pc"
    '        jON("AID") = LogAID.ToString()
    '        jON("LoginDate") = LoginDate.ToString()
    '        jON("txtUName") = txtUName.Text

    '        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoAccountLogin", jON.ToString())
    '        If Not rspDict.ContainsKey("std") Then
    '            Exit Sub
    '        End If
    '        If Convert.ToInt32(rspDict("std")) <> 0 Then
    '            If rspDict.ContainsKey("message") Then
    '                MsgBox(rspDict("message").ToString())
    '            Else
    '                MsgBox("Login failed!")
    '            End If
    '            Exit Sub
    '        End If

    '        If Intr_Condi = True Then KillPrvExe()
    '        SaveUserNameAndpwd()
    '        RegAcNo = txtUName.Text
    '        OffLineSale_have = 1
    '        txtPwd.Text = ""
    '        Form1.Show()
    '        Me.Hide()
    '        loginComplete = True
    '    Catch ex As Exception
    '        MsgBox("Login Error: " & ex.Message)
    '    Finally
    '        ' OTP cancelled, insufficient balance, API error, etc.
    '        ' Never keep the key from an incomplete login.
    '        If Not loginComplete Then LogoutApiSession()
    '    End Try
    'End Sub

    Private Sub LoginDo()
        lblFocus.Focus()
        If txtUName.Text = "" Or txtUName.Text = "Enter Account No. . . ." Then
            MsgBox("Fill User Name!")
            Exit Sub
        End If

        If txtPwd.Text = "" Or txtPwd.Text = "Password . . ." Then
            MsgBox("Fill User Password!")
            Exit Sub
        End If

        If Intr_Condi = False Then
            offLogIn()
            Exit Sub
        Else
            Dim GuidString As String = GetLocalMachineId()
            Dim uname As String = txtUName.Text.Replace("/", "^")
            Dim pwd As String = txtPwd.Text.Replace("/", "^")
            If pwd = "" Then
                MsgBox("Invalid pwd!")
                txtPwd.Focus()
                Exit Sub
            End If

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("uname") = uname
            jsonObject("pwd") = pwd
            jsonObject("IsDeliRmk") = x_VrIn3inRemark
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/getLogin_79_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            If dt.Rows.Count > 0 Then
                Store_AccLogin = dt.Rows(0).Item("PrttStore").ToString
                If dt.Rows(0).Item("LogInStd_79") = 1 Then
                    If GuidString <> dt.Rows(0).Item("Mac").ToString Then
                        Dim d2 As Integer = MessageBox.Show(txtUName.Text & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ လက်ရှိ Computer တွင်သုံးမည် Press(Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            With FrmOTP
                                .OTP_Mail = ""
                                If RegMail <> "" Then
                                    Dim d As Integer = MessageBox.Show("Ph. No. (" & RegPhNo & ") သို့ OTP Code ပို့ရန်အတွက် (Yes) ကိုနိပ်ပါ, eMail (" & RegMail & ") ပို့ရန်အတွက် (No) ကိုနိပ်ပါ!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                    If d <> 6 Then
                                        .OTP_Mail = RegMail
                                    End If
                                End If
                                .type_Otp = "login"
                                .lblRegPhNo.Text = RegPhNo
                                .ShowDialog()
                                If .VerifyStd = False Then
                                    Exit Sub
                                End If
                            End With
                        Else
                            Exit Sub
                        End If
                    End If
                End If
                Dim Blc_Amt As Double = dt.Rows(0).Item("Blc")
                If x_VrIn3inRemark Then
                    x_VrIn3inRemarkStr = dt.Rows(0).Item("DeliRmk").ToString
                End If
                LoginBalance = Blc_Amt
                If Blc_Amt < 0 Then
                    MsgBox("ငွေလက်ကျန် မလုံလောက်ပါ, ငွေဖြည့်ပါ")
                    End
                End If
                Dim UpdMac As String = ",Mac = N'" & GuidString & "'"
                Dim LogAID As Integer = dt.Rows(0).Item("AID").ToString()


                Dim dt_Acc As DataTable
                Dim jObj As New JObject()
                jObj("RegKey") = RegKey
                Dim jSend As String = jObj.ToString()
                Dim api_Acc As ApiResult = PostJsonToApi_2("Updated/getAccount", jSend)
                If api_Acc.Success Then
                    dt_Acc = api_Acc.Table
                Else
                    MsgBox("Error: " & api_Acc.Message & " (Code: " & api_Acc.ErrorCode & ")")
                    dt_Acc = Nothing
                End If

                'Dim Qry_Acc As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getAccount/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
                'Dim dt_Acc As DataTable = Api_DtTable(Qry_Acc)
                Dim k As Integer = 0
                For i As Integer = 0 To dt_Acc.Rows.Count - 1
                    Dim LoginAdm As String = dt_Acc.Rows(i).Item("UserName").ToString.Substring(0, 2)
                    If dt_Acc.Rows(i).Item("UserName").ToString <> txtUName.Text Then
                        k += 1
                    End If
                Next
                ReDim Oth_AccountNo(k - 1)
                Dim x As Integer = 0
                For i As Integer = 0 To dt_Acc.Rows.Count - 1
                    Dim LoginAdm As String = dt_Acc.Rows(i).Item("UserName").ToString.Substring(0, 2)
                    If dt_Acc.Rows(i).Item("UserName").ToString <> txtUName.Text And x <= k Then 'ChkLoginAdmin(LoginAdm) = False And
                        Oth_AccountNo(x) = dt_Acc.Rows(i).Item("UserName").ToString
                        x += 1
                    End If
                Next
                '================
                'Dim Log_Std As Boolean = True
                Dim jON As New JObject()
                jON("rkey") = RegKey
                jON("UpdMac") = UpdMac
                jON("RegPhNo") = RegPhNo
                jON("RegPhNo2") = RegPhNo2
                jON("Using_SF_Version") = Using_SF_Version
                jON("Device") = "Pc"
                jON("AID") = LogAID.ToString
                jON("LoginDate") = LoginDate.ToString
                jON("txtUName") = txtUName.Text
                Dim jsonSend As String = jON.ToString()
                Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoAccountLogin", jsonSend)
                If rspDict.ContainsKey("message") Then
                    If rspDict("std") = 0 Then
                        If Intr_Condi = True Then KillPrvExe()
                        SaveUserNameAndpwd()
                        RegAcNo = txtUName.Text
                        OffLineSale_have = 1
                        txtPwd.Text = ""
                        Form1.Show()
                        Me.Hide()
                    Else
                        MsgBox(rspDict("message").ToString())
                    End If
                End If

            Else
                MsgBox("Wrong User Name or Password!")
            End If
        End If
    End Sub
    Private Function GetBanary(ByVal Str As String) As String
        Dim Temp As String = ""
        Dim txtBuilder As New System.Text.StringBuilder
        For Each Character As Byte In System.Text.ASCIIEncoding.ASCII.GetBytes(Str)
            txtBuilder.Append(Convert.ToString(Character, 2).PadLeft(8, "0"))
            txtBuilder.Append(" ")
        Next
        Temp = txtBuilder.ToString.Substring(0, txtBuilder.ToString.Length - 0)
        Return Temp
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoginDo()
    End Sub

    Private Sub FrmLogin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        End
    End Sub

    Private Sub txtPwd_GotFocus(sender As Object, e As EventArgs) Handles txtPwd.GotFocus
        txtPwd.Text = ""
        txtPwd.PasswordChar = "*"
    End Sub

    Private Sub txtPwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                LoginDo()
        End Select
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If Intr_Condi = False Then
            MsgBox("no internet connection!")
            Exit Sub
        End If
        FrmChangeAccPwd.ShowDialog()
    End Sub


    Private Sub FrmLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        lblRegPhNo.Text = "Please call to register your shop
 " & Ln_PhNo
        LoadUserNameAndpwd()
        LoginDate = Today.Date
    End Sub
    Private Sub SaveUserNameAndpwd()
        Dim sv As Integer = 0
        If chkPwdSav.Checked = True Then sv = 1
        Dim q_ As String = "Update TblConfig Set Valx = '" & sv & "' Where Title = 'SaveUPwd';" &
         "Update TblConfig Set Valx = '" & txtUName.Text & "' Where Title = 'UserName';" &
           "Update TblConfig Set Valx = '" & txtPwd.Text & "' Where Title = 'Password';"
        CreateTBL_Off(q_)
    End Sub
    Private Sub LoadUserNameAndpwd()
        Dim svPwd As Integer = GetString_to_ID_off("Select Valx From TblConfig Where Title = 'SaveUPwd' LIMIT 1")
        Dim uName As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'UserName' LIMIT 1")
        Dim Pwd As String = GetID_to_String_off("Select Valx From TblConfig Where Title = 'Password' LIMIT 1")

        If svPwd = 1 Then
            chkPwdSav.Checked = True
        Else
            chkPwdSav.Checked = False
        End If
        If uName <> "" Then txtUName.Text = uName
        If Pwd <> "" Then txtPwd.Text = Pwd
    End Sub
End Class