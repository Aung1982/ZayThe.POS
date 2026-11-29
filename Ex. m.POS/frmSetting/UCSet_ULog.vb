Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCSet_ULog
    Public Shared U As UCSet_ULog
    Public Shared Dgv_Acc As DataGridView
    Public Shared Dgv_Ctr As DataGridView
    Public Shared Dgv_Bank As DataGridView
    Public Shared Dgv_CtrOut As DataGridView
    Public Shared DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        LoadBankAcc()
        DgvLog.Visible = False
        DgvBank.Visible = False
        DgvCtrOut.Visible = False
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Take Offline Counter", Nothing, New EventHandler(AddressOf EdPerm))
        MenuStrip1.Hide()
        Dgv_Bank = Me.DgvBank
        Dgv_Ctr = Me.DgvCounter
        If x_VrInPoint = True Then
            Dgv_Bank.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_Bank.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_Ctr.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Ctr.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Ctr.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Ctr.Columns(10).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Bank.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_Bank.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_Ctr.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Ctr.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Ctr.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Ctr.Columns(10).DefaultCellStyle.Format = "N0"
        End If
        cboType.SelectedIndex = 0
        DoSle = "Counter"
        Load_Counter()
        Dgv_CtrOut = Me.DgvCtrOut
        Dgv_Acc = Me.DgvLog
        Dgv_Ctr.Visible = True
        Dgv_Acc.Visible = False
        cboBankAcc.Visible = True
        cboCtrFind.Visible = True
        Dgv_Bank.Visible = False
        Dgv_CtrOut.Visible = False
        ForCtrOut(True)
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
    End Sub
    Private Sub EdPerm()
        MenuStrip1.Hide()
        Try
            If DgvCtrOut.CurrentRow.Cells(1).Value.ToString = LoginCounter Then
                MsgBox(" ဒီ computer သည် " & LoginCounter & " နှင့် ဝင်ထားသည် Offline လုပ်မရပါ။")
                Exit Sub
            End If
            If DgvCtrOut.CurrentRow.Cells(4).Value.ToString <> "" And DgvCtrOut.CurrentRow.Cells(5).Value.ToString = "1" Then
                Dim d2 As Integer = MessageBox.Show(DgvCtrOut.CurrentRow.Cells(5).Value.ToString & " Take Offline?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    '    String RegKey = Data.GetProperty("rkey").GetString();
                    'String AID = Data.GetProperty("AID").GetString();
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("rkey") = RegKey
                    jsonObjectnew("AID") = DgvCtrOut.CurrentRow.Cells(4).Value.ToString
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoLogoutCounter", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            ReportCtrOut()
                        End If
                    End If
                    'If CreateTBL("Update TblCounter Set LogInStd = '0' Where AID = '" & DgvCtrOut.CurrentRow.Cells(4).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
                    '    ReportCtrOut()
                    'End If
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportCtrOut()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim BName As String = "CASE WHEN LogInStd = 1 then N'Online' Else N'Offline' End As  Status,"
    '        Dim S_Qry As String = "Select " & BName & "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter,AID,Mac,LogInStd From TblCounter Where rKey = '" & RegKey & "'"
    '        da = New SqlDataAdapter(S_Qry, conn) '" & v1 & "
    '        da.Fill(ds, "E")
    '        With DgvCtrOut
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Counter"
    '                .Columns(2).DataPropertyName = "Status"
    '                .Columns(3).DataPropertyName = "Mac"
    '                .Columns(4).DataPropertyName = "AID"
    '                .Columns(5).DataPropertyName = "LogInStd"
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub ReportCtrOut()
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetCounterInOut", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With DgvCtrOut
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Counter"
                    .Columns(2).DataPropertyName = "Status"
                    .Columns(3).DataPropertyName = "Mac"
                    .Columns(4).DataPropertyName = "AID"
                    .Columns(5).DataPropertyName = "LogInStd"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvCtrOut.MouseClick
        Try
            If DgvCtrOut.Rows.Count > 1 Then
                If DgvCtrOut.CurrentRow.Cells(5).Value.ToString = "0" Then
                    MsgBox("Can't take offline!")
                    Exit Sub
                End If
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvCtrOut.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvCtrOut.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvCtrOut.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X + DgvCtrOut.Location.X, e.Y + 160)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub LoadBankAcc()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select AccNo From TblBankAcc", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select AccNo From TblBankAcc", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("AccNo") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBankAcc.DataSource = ds.Tables("A")
        cboBankAcc.DisplayMember = "AccNo"
    End Sub

    Private Sub UCSet_ULog_Load(sender As Object, e As EventArgs) Handles Me.Load

        DesignDGV(DgvCounter)
        DesignDGV(DgvLog)
        DesignDGV(DgvBank)
        DesignDGV(DgvCtrOut)

        Dgv_CtrOut = Me.DgvCtrOut
        Dgv_Bank = Me.DgvBank
        cboBankAcc.Visible = True
        cboCtrFind.Visible = True
        Dgv_Bank.Visible = False
        Dgv_CtrOut.Visible = False

        Dgv_Bank.Location = New Point(1, 134)
        Dgv_Bank.Width = 1091
        Dgv_Bank.Height = 478

        Dgv_Acc = Me.DgvLog
        Dgv_Acc.Visible = False
        Dgv_Acc.Location = New Point(1, 134)
        Dgv_Acc.Width = 1091
        Dgv_Acc.Height = 478

        Dgv_Ctr = Me.DgvCounter
        Dgv_Ctr.Location = New Point(1, 134)
        Dgv_Ctr.Width = 1091
        Dgv_Ctr.Height = 478

        Dgv_CtrOut.Location = New Point(1, 134)
        Dgv_CtrOut.Width = 1091
        Dgv_CtrOut.Height = 478
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
             .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Select Case DoSle
            Case "Log"
                'Dim st As String = ""
                'If cboBankAcc.Text <> "" Then st = " and Action = N'" & cboBankAcc.Text & "'"
                'ReportSellByDate(" Where Date BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & st)
                GetLogInOut(txtSDate.Text, txtEDate.Text, cboBankAcc.Text)
            Case "Counter"
                Dim m_ As String = ""
                Select Case cboCtrFind.Text
                    Case "ဆိုင်/ဆိုင်ခွဲ"
                        m_ = " and Store = N'" & cboBankAcc.Text & "'"
                    Case "ကောင်တာ"
                        m_ = " and CtrName = N'" & cboBankAcc.Text & "'"
                    Case "အသုံးပြုသူ"
                        m_ = " and CasName = N'" & cboBankAcc.Text & "'"
                End Select
                ReportCtr(txtSDate.Text, txtEDate.Text, m_)'" Where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & m_)
            Case "Bank"
                Dim Bk As String = ""
                If cboBankAcc.Text <> "" Then
                    Bk = " and CashType = N'" & cboBankAcc.Text & "'"
                End If
                If cboStore.Text <> "" Then
                    Bk = Bk & " and Store = N'" & cboStore.Text & "'"
                End If
                ReportBank(txtSDate.Text, txtEDate.Text, Bk)
                'ReportBank(" Where IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & Bk)
        End Select
    End Sub
    'Public Sub ReportBank(ByVal v1 As String)
    '    Try

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim BName As String = "ISNULL((Select Top(1) BName From TblBankAcc As S Where S.AccNo = D.CashType),'') As BName,"
    '        Dim S_Qry As String = "Select " & BName & "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,CashType,InAmt,OutAmt,AID,Abt,Remark,Store From TblBalance As D " & v1 & " and CashType != 'CASH' Order By AID"
    '        da = New SqlDataAdapter(S_Qry, conn) '" & v1 & "
    '        da.Fill(ds, "E")
    '        With Dgv_Bank
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 10
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "BName"
    '                .Columns(3).DataPropertyName = "CashType"
    '                .Columns(4).DataPropertyName = "InAmt"
    '                .Columns(5).DataPropertyName = "OutAmt"
    '                .Columns(6).DataPropertyName = "Store"
    '                .Columns(7).DataPropertyName = "Abt"
    '                .Columns(8).DataPropertyName = "Remark"
    '                .Columns(9).DataPropertyName = "AID"

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(InAmt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
    '                R("CashType") = "Total"
    '                R("InAmt") = r1
    '                R("OutAmt") = r2
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")

    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub ReportBank(ByVal d1 As String, ByVal d2 As String, ByVal ad As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtSDate") = d1
            jsonObject("txtEDate") = d2
            jsonObject("adding") = ad
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetBankRecord", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Bank
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "BName"
                    .Columns(3).DataPropertyName = "CashType"
                    .Columns(4).DataPropertyName = "InAmt"
                    .Columns(5).DataPropertyName = "OutAmt"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Abt"
                    .Columns(8).DataPropertyName = "Remark"
                    .Columns(9).DataPropertyName = "AID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    R("CashType") = "Total"
                    R("InAmt") = r1
                    R("OutAmt") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportCtr(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        'TblCounterInOut AID, IDate, CtrName, CasName, Store, InAmt, OutAmt, Abt, Remark, rKey, LoginTime, LogoutTime, CashType, SOpStd, OpAmt, ExtAmt, VrNo ,Ctr_Section_AID
    '        Dim A1 As String = "(Select Top(1) IDate From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As IDate,"
    '        Dim A2 As String = "(Select Top(1) LoginTime From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID  and LoginTime IS NOT NULL and LoginTime !='') As LoginTime,"
    '        Dim A3 As String = "(Select Top(1) LogoutTime From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID  and LogoutTime IS NOT NULL and LogoutTime !='') As LogoutTime,"
    '        Dim A4 As String = "(Select Top(1) Store From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As Store,"
    '        Dim A5 As String = "(Select Top(1) CtrName From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As CtrName,"
    '        Dim A6 As String = "(Select Top(1) CasName From TblCounterInOut As D Where D.rKey = S.rKey and D.Ctr_Section_AID = S.Ctr_Section_AID) As CasName,"

    '        Dim qy As String = "Select " & A1 & A2 & A3 & A4 & A5 & A6 & "ROW_NUMBER() OVER(ORDER BY Ctr_Section_AID ASC) AS Row,Sum(InAmt) As InAmt,SUM(OutAmt) As OutAmt,"
    '        qy = qy & "SUM(OpAmt) As OpAmt,SUM(ExtAmt) as BlAmt,Ctr_Section_AID From TblCounterInOut As S " & v1 & " and Ctr_Section_AID IS NOT NULL and SOpStd IS NOT NULL  Group By Ctr_Section_AID,rKey"
    '        'Dim S_Qry As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,CtrName,CasName,Store,OpAmt,InAmt,OutAmt,BlAmt,LoginTime,LogoutTime,AID From TblCtrBlc " & v1 & " Order By AID"
    '        da = New SqlDataAdapter(qy, conn) '" & v1 & "
    '        da.Fill(ds, "E")
    '        With Dgv_Ctr
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 12
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "LoginTime"
    '                .Columns(3).DataPropertyName = "LogoutTime"
    '                .Columns(4).DataPropertyName = "Store"
    '                .Columns(5).DataPropertyName = "CtrName"
    '                .Columns(6).DataPropertyName = "CasName"
    '                .Columns(7).DataPropertyName = "OpAmt"
    '                .Columns(8).DataPropertyName = "InAmt"
    '                .Columns(9).DataPropertyName = "OutAmt"
    '                .Columns(10).DataPropertyName = "BlAmt"
    '                .Columns(11).DataPropertyName = "Ctr_Section_AID"

    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub ReportCtr(ByVal d1 As String, ByVal d2 As String, ByVal ad As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtSDate") = d1
            jsonObject("txtEDate") = d2
            jsonObject("adding") = ad
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetCounterRecord", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Ctr
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 12
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "LoginTime"
                    .Columns(3).DataPropertyName = "LogoutTime"
                    .Columns(4).DataPropertyName = "Store"
                    .Columns(5).DataPropertyName = "CtrName"
                    .Columns(6).DataPropertyName = "CasName"
                    .Columns(7).DataPropertyName = "OpAmt"
                    .Columns(8).DataPropertyName = "InAmt"
                    .Columns(9).DataPropertyName = "OutAmt"
                    .Columns(10).DataPropertyName = "BlAmt"
                    .Columns(11).DataPropertyName = "Ctr_Section_AID"

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Action,Date,DTime,Remark,Usr from TblLog " & v1 & " Order By AID DESC"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Acc
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "Date"
    '                .Columns(2).DataPropertyName = "DTime"
    '                .Columns(3).DataPropertyName = "Action"
    '                .Columns(4).DataPropertyName = "Usr"
    '                .Columns(5).DataPropertyName = "Remark"
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub GetLogInOut(ByVal dt1 As String, ByVal dt2 As String, ByVal Action As String)
        Try
            'Dim st As String = ""
            'If cboBankAcc.Text <> "" Then st = " and Action = N'" & cboBankAcc.Text & "'"
            'ReportSellByDate(" Where Date BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "' and rKey = '" & RegKey & "'" & st)
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtSDate") = dt1
            jsonObject("txtEDate") = dt2
            jsonObject("Action") = Action
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetLogInOut", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Acc
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "Date"
                    .Columns(2).DataPropertyName = "DTime"
                    .Columns(3).DataPropertyName = "Action"
                    .Columns(4).DataPropertyName = "Usr"
                    .Columns(5).DataPropertyName = "Remark"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cboCtrFind_DropDownClosed(sender As Object, e As EventArgs) Handles cboCtrFind.DropDownClosed
        Select Case cboCtrFind.Text
            Case "ဆိုင်/ဆိုင်ခွဲ"
                cboBankAcc.DataSource = Store_Table
                cboBankAcc.DisplayMember = "Store"
            Case "ကောင်တာ"
                Load_Counter()
            Case "အသုံးပြုသူ"
                Load_User()
        End Select
    End Sub
    Private Sub Load_Counter()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Counter From TblCounter", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Counter From TblCounter", con_off)
            da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("Counter") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBankAcc.DataSource = ds.Tables("A")
        cboBankAcc.DisplayMember = "Counter"
    End Sub
    Private Sub Load_User()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UserName From TblLogin", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UserName From TblLogin", con_off)
        da.Fill(ds, "A")
        'End If
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UserName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboBankAcc.DataSource = ds.Tables("A")
        cboBankAcc.DisplayMember = "UserName"
    End Sub

    Private Sub ForCtrOut(ByVal std As Boolean)
        txtSDate.Visible = std
        txtEDate.Visible = std
        PicrSDate.Visible = std
        PicrEDate.Visible = std
        PictureBox4.Visible = std
    End Sub
    Public Sub Get_LogTitle()
        'Dim qry As String = "Select DISTINCT Action From TblLog Where  rKey = '" + RegKey + "' and Action <>''"
        'Dim dt As DataTable
        'Dim da As SqlDataAdapter
        'Dim ds As New DataSet
        'da = New SqlDataAdapter(qry, conn)
        'da.Fill(ds, "E")
        'dt = ds.Tables("E")
        Dim dt As DataTable
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_2("Setting/GetLogTitle", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            dt = Nothing
        End If

        Dim R As DataRow = dt.NewRow
        R("Action") = ""
        dt.Rows.InsertAt(R, 0)
        cboBankAcc.DataSource = dt
        cboBankAcc.DisplayMember = "Action"
    End Sub
    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        Select Case cboType.Text
            Case "ကောင်တာငွေစာရင်း"
                DoSle = "Counter"
                Load_Counter()
                Dgv_Ctr.Visible = True
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = True
                cboCtrFind.Visible = True
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = False
                cboStore.Visible = False
                ForCtrOut(True)
            Case "အသုံးပြုသူမှတ်တမ်း"
                DoSle = "Log"
                Load_User()
                Get_LogTitle()
                cboStore.Visible = False
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = True
                cboBankAcc.Visible = True
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = False
                ForCtrOut(True)
            Case "ဘဏ်ငွေအဝင်/အထွက်"
                LoadBankAcc()
                DoSle = "Bank"
                cboStore.Visible = True
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = True
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = True
                Dgv_CtrOut.Visible = False
                ForCtrOut(True)
            Case "ကောင်တာ logout"
                ReportCtrOut()
                DoSle = "CounterOut"
                cboStore.Visible = False
                Dgv_Ctr.Visible = False
                Dgv_Acc.Visible = False
                cboBankAcc.Visible = False
                cboCtrFind.Visible = False
                Dgv_Bank.Visible = False
                Dgv_CtrOut.Visible = True
                ForCtrOut(False)
        End Select
    End Sub
End Class
