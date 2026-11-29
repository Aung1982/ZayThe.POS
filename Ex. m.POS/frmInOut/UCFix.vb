Imports System.Data.Entity.Core.Common.EntitySql
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Management
Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core.Spreadsheet

Public Class UCFix
    Public Shared U As UCFix
    Public Shared Dgv_Fix As DataGridView
    Public Shared txt_total As Label
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Store From TblStore", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
        da.Fill(ds, "A")
        'End If

        cboStation.DataSource = ds.Tables("A")
        cboStation.DisplayMember = "Store"
        'cboStation.SelectedIndex = 0

        cboStation.Text = LoginStore
        txt_total.Text = "0"
        txtClrs()

        If x_VrInPoint = True Then
            Dgv_Fix.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Fix.Columns(6).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub UCFix_Load(sender As Object, e As EventArgs) Handles Me.Load

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DEPRECIATION ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()
        DesignDGV(DgvFix)
        Dgv_Fix = Me.DgvFix

        AddHandler Dgv_Fix.MouseClick, AddressOf DataGridView1_MouseClick
        txt_total = Me.lblTotal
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
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey,AID from TbFixedAccess As S " & v1 & " Order By AID"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv_Fix
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "Store"
    '                .Columns(3).DataPropertyName = "Title"
    '                .Columns(4).DataPropertyName = "PrdMonth"
    '                .Columns(5).DataPropertyName = "LstDate"
    '                .Columns(6).DataPropertyName = "Amount"
    '                .Columns(7).DataPropertyName = "Remark"
    '                .Columns(8).DataPropertyName = "AID"
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Amount)", "")
    '                R("Title") = "Total"
    '                R("Amount") = r1
    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                txt_total.Text = CStr(r1)
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub FindFixedRecord(ByVal Store As String, ByVal sDate As String, ByVal eDate As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("sDate") = sDate
            jsonObject("eDate") = eDate
            jsonObject("Store") = Store
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_2("InOut/GetIO_FixedRecord", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Fix
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Store"
                    .Columns(3).DataPropertyName = "Title"
                    .Columns(4).DataPropertyName = "PrdMonth"
                    .Columns(5).DataPropertyName = "LstDate"
                    .Columns(6).DataPropertyName = "Amount"
                    .Columns(7).DataPropertyName = "Remark"
                    .Columns(8).DataPropertyName = "AID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Amount)", "")
                    R("Title") = "Total"
                    R("Amount") = r1
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    txt_total.Text = CStr(r1)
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
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Fix.MouseClick
        Try
            If Dgv_Fix.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Fix.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Fix.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Fix.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 150)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Amt As Double = ChangeNumber(Dgv_Fix.CurrentRow.Cells(6).Value.ToString)
            Dim Store As String = Dgv_Fix.CurrentRow.Cells(2).Value.ToString
            Dim IDate As String = Dgv_Fix.CurrentRow.Cells(1).Value.ToString
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then

                'String RegKey = Data.GetProperty("RegKey").GetString();
                'String  AID = Data.GetProperty("AID").GetString();           
                'Decimal Amt = Data.GetProperty("Amt").GetDecimal();
                'String LoginDate = Data.GetProperty("LoginDate").GetString();
                'String LoginCounter = Data.GetProperty("LoginCounter").GetString();
                'String LoginUser = Data.GetProperty("LoginUser").GetString();
                'String LoginStore = Data.GetProperty("LoginStore").GetString();
                'String CboAbt = Data.GetProperty("CboAbt").GetString();
                'String Ctr_Section_AID = Data.GetProperty("Ctr_Section_AID").GetString();
                'String VNo = Data.GetProperty("VNo").GetString();
                'String IDate = Data.GetProperty("IDate").GetString();
                'String Store = Data.GetProperty("Store").GetString();

                Dim jON As New JObject()
                jON("RegKey") = RegKey
                jON("AID") = Dgv_Fix.CurrentRow.Cells(8).Value.ToString
                jON("Amt") = Convert.ToDecimal(Amt)
                jON("LoginDate") = LoginDate.ToString
                jON("LoginCounter") = LoginCounter
                jON("LoginUser") = LoginUser
                jON("LoginStore") = LoginStore
                jON("CboAbt") = Dgv_Fix.CurrentRow.Cells(3).Value.ToString
                jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
                jON("VNo") = ""
                jON("IDate") = IDate
                jON("Store") = Store
                Dim jsonSend As String = jON.ToString()
                Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoDeleteFixedAmt", jsonSend)
                If rspDict.ContainsKey("message") Then
                    If rspDict("std") = 0 Then
                        Dgv_Fix.Rows.Remove(Dgv_Fix.CurrentRow)
                        MsgBox("Delete Complete!")
                    Else
                        MsgBox(rspDict("message").ToString())
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    'Private Sub DelInAmt()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim Amt As Double = ChangeNumber(Dgv_Fix.CurrentRow.Cells(6).Value.ToString)
    '        Dim Store As String = Dgv_Fix.CurrentRow.Cells(2).Value.ToString
    '        Dim IDate As String = Dgv_Fix.CurrentRow.Cells(1).Value.ToString
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim Del As String = "Delete From TbFixedAccess Where AID = '" & Dgv_Fix.CurrentRow.Cells(8).Value.ToString & "' and rKey = '" & RegKey & "';"
    '            Dim STime As String = Now.TimeOfDay().ToString()
    '            Dim Sqlite_Qry As String = InOut_Qry(Amt, 0, Dgv_Fix.CurrentRow.Cells(3).Value.ToString, "ပုံသေကုန်ကျစားရိတ်" & "ဖျက်ခြင်းမှ", "CASH", "", STime)
    '            Del = Del & "Delete From TblBalance Where rKey = '" & RegKey & "' and InOutType = 8 and VNo = 'Depreciation' and Abt =N'ပုံသေကုန်ကျစားရိတ်' and Store = N'" & Store & "' and OutAmt = '" & Amt & "' and IDate = '" & IDate & "';"
    '            Del = Del & Sqlite_Qry
    '            If CreateTBL(Del) = True Then
    '                Dgv_Fix.Rows.Remove(Dgv_Fix.CurrentRow)
    '                MsgBox("Delete Complete!")
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
    '    txtRemark.Text = txtRemark.Text.Trim
    '    txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '    txtRemark.Text = txtRemark.Text.Replace("'", "")
    '    txtRemark.Text = txtRemark.Text.Replace("""", "")
    '    If cboStation.Text = "" Then
    '        MsgBox("Select Store!")
    '        Exit Sub
    '    End If
    '    Dim Amt As Double = ChangeNumber(txtAmt.Text)
    '    Dim PerMonth As Integer = ChangeNumber(txtPerMonth.Text)
    '    If Amt <= 0 Then
    '        MsgBox("ငွေ Amount မှားနေသည်။")
    '        Exit Sub
    '    End If
    '    If PerMonth <= 0 Then
    '        MsgBox("သက်တမ်း မှားနေသည်။")
    '        Exit Sub
    '    End If
    '    Dim STime As String = Now.TimeOfDay().ToString()
    '    Dim Dt As Date = txtSDate.Value
    '    Dim EDate As Date = Dt.AddMonths(PerMonth)
    '    EDate = EDate.AddDays(-1)
    '    Dim NetAmt As Double = Amt / PerMonth
    '    Dim M_ As String = ""
    '    M_ = M_ & "INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
    '    M_ = M_ & txtSDate.Text & "',N'" & cboStation.Text & "',N'Depreciation','" & PerMonth & "','" & EDate.Date & "','" & Amt & "','" & NetAmt & "',N'" & txtRemark.Text & "','" & RegKey & "');"

    '    M_ = M_ & "INSERT INTO TblBalance (IDate,VNo,InAmt,OutAmt,InAmtC,OutAmtC,DisAmt,DisAmtC,SAID,CAID,Abt,Remark,CrAID,CrRate,Store,Edit_Std,InOutType,rKey,sTime) values ('"
    '    M_ = M_ & txtSDate.Text & "',N'Depreciation','0','" & Amt & "','0','0','0','0','0','0',N'ပုံသေကုန်ကျစားရိတ်',N'" & txtRemark.Text & "','0','0',N'" & cboStation.Text & "','0','8','" & RegKey & "','" & STime & "');"

    '    Dim Sqlite_Q As String = InOut_Qry(0, Amt, "ပုံသေကုန်ကျစားရိတ်", txtRemark.Text, "CASH", "", STime)
    '    Dim Qrt_ As String = ""
    '    'Shop Balance မှ နုတ် မနုတ် စဉ်းစားရန်
    '    If CreateTBL(M_ & Sqlite_Q) = True Then
    '        'Dim Sq As String = " Where rKey = '" & RegKey & "' and Store = N'" & cboStation.Text & "'"
    '        'ReportSellByDate(Sq & " and IDate = '" & txtDate.Text & "'")
    '        FindFixedRecord(cboStation.Text, txtSDate.Text, txtEDate.Text)
    '        txtClrs()
    '    Else
    '        MsgBox("Fail!")
    '    End If
    'End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        txtRemark.Text = txtRemark.Text.Trim
        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
        txtRemark.Text = txtRemark.Text.Replace("'", "")
        txtRemark.Text = txtRemark.Text.Replace("""", "")
        If cboStation.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        Dim Amt As Double = ChangeNumber(txtAmt.Text)
        Dim PerMonth As Integer = ChangeNumber(txtPerMonth.Text)
        If Amt <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        Dim STime As String = Now.TimeOfDay().ToString()
        Dim Dt As Date = txtSDate.Value
        Dim EDate As Date = Dt.AddMonths(PerMonth)
        EDate = EDate.AddDays(-1)
        Dim NetAmt As Double = Amt / PerMonth
        '===========================================
        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("txtSDate") = txtSDate.Text
        jON("cboStation") = cboStation.Text
        jON("PerMonth") = PerMonth.ToString()
        jON("EDate") = EDate.ToString()
        jON("Amt") = Amt.ToString()
        jON("NetAmt") = NetAmt.ToString()
        jON("txtRemark") = txtRemark.Text
        jON("LoginDate") = LoginDate.ToString()
        jON("LoginCounter") = LoginCounter
        jON("LoginUser") = LoginUser
        jON("LoginStore") = LoginStore
        jON("Ctr_Section_AID") = Ctr_Section_AID.ToString
        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("InOut/DoInsertFixed", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                FindFixedRecord(cboStation.Text, txtSDate.Text, txtEDate.Text)
                txtClrs()
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub

    Private Sub txtClrs()
        txtPerMonth.Text = "1"
        txtAmt.Text = "0"
        txtRemark.Text = ""
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frmFindFix.ShowDialog()
    End Sub

End Class
