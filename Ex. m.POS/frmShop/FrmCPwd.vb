Imports Newtonsoft.Json.Linq

Public Class FrmCPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public Ctr_ As String
    Public Usr_ As String
    Public Ctr_Amt As Double
    Public loginStd As Boolean

    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtPwd.Text = "" Then
                    MsgBox("Password?")
                    Exit Sub
                End If
                Dim AID As Integer = 0
                AID = loadPermission(Usr_, txtPwd.Text)
                If AID = 0 Then
                    MsgBox("Check your internet connection (or) incorrect user name and password!")
                    Exit Sub
                End If
                '==================================================
                Dim GuidString As String = GetLocalMachineId()
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("UsrName") = Usr_
                jsonObjectnew("Pwd") = txtPwd.Text
                jsonObjectnew("GuidString") = GuidString
                jsonObjectnew("CounterName") = Ctr_
                Dim Sq As String = ""
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoLoginUserStd", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    'MsgBox(responseDictnew("message").ToString())
                    If responseDictnew("std") = 0 Then
                        Sq = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Cashier','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" &
                            LoginUser & "','" & RegKey & "',N'" & Ctr_ & "');"
                        If St_BackDateSale = 1 Then
                            Sq = Sq & "Update TblStore Set StoreDate = '" + Today.Date + "',StartNum = '0' Where  rKey = '" + RegKey + "' and Store = N'" + St_ + "';"
                        End If
                        '===================
                        If Intr_Condi = True Then
                            Dim str As String = responseDictnew("qry").ToString() ' ChkLoginCounter(Ctr_)
                            If str = "" Then
                                Dim d2 As Integer = MessageBox.Show(Ctr_ & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ ဝင်မရပါ။ ကောင်တာအသစ် သွင်းမည် (Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                                If d2 = 6 Then
                                    FrmLGAddCounter.ShowDialog()
                                    UC_Shop.Load_Counter()
                                    MsgBox("Counter အသစ်ထည့်ပြီးပါပြီး ပြန်ဝင်ပါ။")
                                    Me.Close()
                                    Exit Sub
                                End If
                            Else
                                Sq = Sq & str
                            End If
                        End If
                        '==================
                    Else
                        MsgBox(responseDictnew("message").ToString())
                        Exit Sub
                    End If
                End If
                '==================================================
                Dim Log_Std As Boolean = True
                If Intr_Condi = True Then
                    Dim jON As New JObject()
                    jON("SqlQuy") = Sq
                    Dim jsonSend As String = jON.ToString()
                    Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteQuery", jsonSend)
                    If rspDict.ContainsKey("message") Then
                        If rspDict("std") = 0 Then
                            Log_Std = True
                        Else
                            Log_Std = False
                        End If
                    End If
                    'Log_Std = CreateTBL(Sq)
                End If

                If Log_Std = True Then
                    UC_Shop.lblStd.BackgroundImage = My.Resources.succcess
                    LoginStore = St_
                    LoginUser = Usr_
                    LoginCounter = Ctr_
                    loginStd = True
                    If SqlCopyRun = False And Intr_Condi = True Then
                        If System.IO.File.Exists(Application.StartupPath & "\Download_stock_for_own.exe") Then
                            Dim p As Process = Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & RegKey & "£" & PublicSessionKey & "£" & HttpPrefix & "£" & DbName)
                            'Dim p As Process = Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
                            Form1.dwn_DefineStore = 1
                        Else
                            MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။(Download_stock_for_own.exe သည် openfilelocation တွင်မရှိပါ။")
                            End
                        End If
                        SqlCopyRun = True
                        Form1.chkDownTimer.Start()
                    ElseIf (SqlCopyRun = True) Then
                        DownForOthStore()
                    End If
                Else
                    MsgBox("Login Fail")
                    loginStd = False
                End If
                Me.Close()
        End Select
    End Sub

    Public Sub DownForOthStore()
        Dim dwn_ As Boolean = True
        Try
            Dim pName As String = "Download_stock_for_own"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    dwn_ = True
                    Exit Sub
                End If
            Next p
            dwn_ = False
        Catch ex As Exception
        End Try

        If dwn_ = False Then
            If System.IO.File.Exists(Application.StartupPath & "\Download_stock_for_own.exe") Then
                Dim p As Process = Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & RegKey & "£" & PublicSessionKey & "£" & HttpPrefix & "£" & DbName)
                'Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
            Else
                MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။(Download_stock_for_own.exe သည် openfilelocation တွင်မရှိပါ။")
                End
            End If
        Else
            MsgBox("ယခင် login ဝင်ထားသော ဆိုင် အတွက် Stock များ Download ချလို့ မပြီးသေးပါ။ ယခုဆိုင်အတွက် Download ချ၍ မရပါ။")
        End If

    End Sub
    Private Sub FrmCPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        loginStd = False
        txtPwd.Text = ""
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If Intr_Condi = False Then
            MsgBox("no internet connection!")
            Exit Sub
        End If
        FrmChangeChrPwd.UsrName_ = Usr_
        FrmChangeChrPwd.ShowDialog()
    End Sub
End Class