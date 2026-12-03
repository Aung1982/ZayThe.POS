Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmCashierPwd
    Dim UC_Shop As UCShop = New UCShop
    Public St_ As String
    Public Ctr_ As String
    Public Usr_ As String
    Public Ctr_Amt As Double
    Public loginStd As Boolean

    Private Sub FrmCashierPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        Dim CaNo As String = ""
        If Usr_.Count > 3 Then
            CaNo = Usr_.Substring(Usr_.Count - 3, 3)
        Else
            CaNo = Usr_
        End If
        Dim AcNo As String = ""
        If RegAcNo.Count > 3 Then
            AcNo = RegAcNo.Substring(RegAcNo.Count - 3, 3)
        Else
            AcNo = RegAcNo
        End If
        txtPrDefine.Text = txtDate.Value.Day & "-" & txtDate.Value.Month & "-" & txtDate.Value.Year
        lblVrNo.Text = txtPrDefine.Text & "." & AcNo & "." & Now.TimeOfDay.Seconds & "." & CaNo & "." & "1"
        loginStd = False
        txtPwd.Text = ""
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Login()
    End Sub
    Private _stockSignals As StockSignalClient
    'Private Sub StartStockSignals(ByVal st As String)
    '    Try
    '        If _stockSignals IsNot Nothing Then Return
    '        Me.Cursor = Cursors.WaitCursor
    '        Dim activeStore As String = st
    '        'Dim sqliteConnStr As String = SqLiteconnString
    '        _stockSignals = New StockSignalClient(HttpPrefix, PublicSessionKey,
    '        CStr(RegAcNo),
    '        Sub()
    '            ' Stock Sync - ယခင်အတိုင်း
    '            Dim failedTable As String = FillCopy_SqLite_Stock("TblStock", activeStore)
    '            If Not String.IsNullOrEmpty(failedTable) Then
    '                Throw New InvalidOperationException("Stock sync failed: " & failedTable)
    '            End If
    '        End Sub,
    '                  Sub(title As String, message As String)
    '                      Select Case title
    '                          Case "StoreRename"
    '                              Dim cmd As Newtonsoft.Json.Linq.JObject = Newtonsoft.Json.Linq.JObject.Parse(message)
    '                              SyncLock storeLock
    '                                  StoreRenameCommands.Apply(SqLiteconnString, RegKey, cmd)
    '                                  Dim oldStore As String = CStr(cmd("where")("Store"))
    '                                  If String.Equals(activeStore, oldStore, StringComparison.Ordinal) Then
    '                                      activeStore = CStr(cmd("data")("Store"))
    '                                  End If
    '                              End SyncLock

    '                              ' အခြား title တွေအတွက် Case တွေ ဒီမှာ ဆက်ထည့်ပါ။
    '                      End Select
    '                  End Sub)
    '        'Sub(query As String)
    '        '    ' SQLite Raw Query Execute
    '        '    If query <> "" Then
    '        '        'ဒီနေရာမှာ json data ရောက်လာမယ်
    '        '        'Using con As New SQLiteConnection(SqLiteconnString)
    '        '        '    con.Open()
    '        '        '    Using cmd As New SQLiteCommand(query, con)
    '        '        '        cmd.ExecuteNonQuery()
    '        '        '    End Using
    '        '        'End Using
    '        '    End If
    '        'End Sub)
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    Finally
    '        Me.Cursor = Cursors.Arrow
    '    End Try
    'End Sub
    Private Sub StartStockSignals(ByVal st As String)
        Try
            If _stockSignals IsNot Nothing Then Return
            Me.Cursor = Cursors.WaitCursor
            Dim activeStore As String = st
            'Dim sqliteConnStr As String = SqLiteconnString
            _stockSignals = New StockSignalClient(HttpPrefix, PublicSessionKey,
            CStr(RegAcNo),
            Sub()
                ' Stock Sync - ယခင်အတိုင်း
                Dim failedTable As String = FillCopy_SqLite_Stock("TblStock", activeStore)
                If Not String.IsNullOrEmpty(failedTable) Then
                    Throw New InvalidOperationException("Stock sync failed: " & failedTable)
                End If
            End Sub,
            Sub(query As String)
                If query <> "" Then
                    'ဒီနေရာမှာ json data ရောက်လာမယ်

                    'Using con As New SQLiteConnection(SqLiteconnString)
                    '    con.Open()
                    '    Using cmd As New SQLiteCommand(query, con)
                    '        cmd.ExecuteNonQuery()
                    '    End Using
                    'End Using
                End If
            End Sub)
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub

    Private Sub Login()
        Dim AID As Integer = 0
        AID = loadPermission(Usr_, txtPwd.Text)
        If AID = 0 Then
            MsgBox("Check your internet connection (or) incorrect user name and password!")
            Exit Sub
        End If
        Dim Sq As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = N'" & txtPrDefine.Text & "',StartNum = 0 where rKey = '" & RegKey & "' and Store = N'" & St_ & "';"
        If Intr_Condi = True Then
            Dim str As String = ChkLoginCounter(Ctr_)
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

        Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Cashier and Shop Opening','" & txtDate.Text & "','" & Now.TimeOfDay().ToString() &
            "',N'" & LoginUser & "','" & RegKey & "',N'" & Ctr_ & ", Store: " & St_ & "');"
        Dim Sq_off As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = '" & txtPrDefine.Text & "',StartNum = 0 where  Store = '" & St_ & "';"
        Dim Std As Boolean
        If Intr_Condi = True Then 'Or SrvCloud = "f" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("SqlQuy") = Sq
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteQuery", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Std = True
                Else
                    Std = False
                End If
            End If
        Else
            Std = CreateTBL_Off(Sq_off)
        End If
        If Std = True Then
            UC_Shop.lblStd.BackgroundImage = My.Resources.succcess
            LoginStore = St_
            LoginUser = Usr_
            LoginDate = txtDate.Text
            LoginCounter = Ctr_
            LoginStVrNo = txtPrDefine.Text
            If SqlCopyRun = False And Intr_Condi = True Then
                StartStockSignals(LoginStore)

                SqlCopyRun = True
            ElseIf (SqlCopyRun = True) Then
                StartStockSignals(LoginStore)
            End If
            MsgBox("(" & txtDate.Text & ") ရက်စွဲနှင့် ဆိုင်  (" & St_ & ")  ကို ဖွင့်ပြီးပါပြီ။")
            loginStd = True
            Me.Close()
            Exit Sub
        End If
    End Sub
    'Private Sub Login()
    '    Dim AID As Integer = 0
    '    AID = loadPermission(Usr_, txtPwd.Text)
    '    If AID = 0 Then
    '        MsgBox("Check your internet connection (or) incorrect user name and password!")
    '        Exit Sub
    '    End If
    '    Dim Sq As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = N'" & txtPrDefine.Text & "',StartNum = 0 where rKey = '" & RegKey & "' and Store = N'" & St_ & "';"
    '    If Intr_Condi = True Then
    '        Dim str As String = ChkLoginCounter(Ctr_)
    '        If str = "" Then
    '            Dim d2 As Integer = MessageBox.Show(Ctr_ & " သည် အခြား computer တွင်အသုံးပြုနေသည်၊ ဝင်မရပါ။ ကောင်တာအသစ် သွင်းမည် (Yes)!", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                FrmLGAddCounter.ShowDialog()
    '                UC_Shop.Load_Counter()
    '                MsgBox("Counter အသစ်ထည့်ပြီးပါပြီး ပြန်ဝင်ပါ။")
    '                Me.Close()
    '                Exit Sub
    '            End If
    '        Else
    '            Sq = Sq & str
    '        End If
    '    End If

    '    Sq = Sq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Login Cashier and Shop Opening','" & txtDate.Text & "','" & Now.TimeOfDay().ToString() &
    '        "',N'" & LoginUser & "','" & RegKey & "',N'" & Ctr_ & ", Store: " & St_ & "');"
    '    Dim Sq_off As String = "Update TblStore Set StoreStd = 1,StoreDate = '" & txtDate.Text & "',StartVrNo = '" & txtPrDefine.Text & "',StartNum = 0 where  Store = '" & St_ & "';"
    '    Dim Std As Boolean
    '    If Intr_Condi = True Then 'Or SrvCloud = "f" Then
    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("SqlQuy") = Sq
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteQuery", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                Std = True
    '            Else
    '                Std = False
    '            End If
    '        End If
    '    Else
    '        Std = CreateTBL_Off(Sq_off)
    '    End If
    '    If Std = True Then
    '        UC_Shop.lblStd.BackgroundImage = My.Resources.succcess
    '        LoginStore = St_
    '        LoginUser = Usr_
    '        LoginDate = txtDate.Text
    '        LoginCounter = Ctr_
    '        LoginStVrNo = txtPrDefine.Text
    '        If SqlCopyRun = False And Intr_Condi = True Then
    '            If System.IO.File.Exists(Application.StartupPath & "\Download_stock_for_own.exe") Then
    '                Dim p As Process = Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & RegKey & "£" & PublicSessionKey & "£" & HttpPrefix & "£" & DbName)
    '                'Process.Start(Application.StartupPath & "\Download_stock_for_own.exe", LoginStore & "£" & sf_SrvPwd & "£" & Item_row_limit)
    '                Form1.dwn_DefineStore = 1
    '                Form1.chkDownTimer.Start()
    '            Else
    '                MsgBox("File မစုံပါ။ Excellent နှင့်ဆက်သွယ်ပါ။(Download_stock_for_own.exe သည် openfilelocation တွင်မရှိပါ။")
    '                End
    '            End If
    '            SqlCopyRun = True
    '        ElseIf (SqlCopyRun = True) Then
    '            FrmCPwd.DownForOthStore()
    '        End If
    '        MsgBox("(" & txtDate.Text & ") ရက်စွဲနှင့် ဆိုင်  (" & St_ & ")  ကို ဖွင့်ပြီးပါပြီ။")
    '        loginStd = True
    '        Me.Close()
    '        Exit Sub
    '    End If
    'End Sub

    Private Sub txtQty_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Login()
        End Select
    End Sub
End Class