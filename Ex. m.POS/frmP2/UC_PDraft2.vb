
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UC_PDraft2
    Public Shared U As UC_PDraft2
    Dim UC_Purchase As UC_P2 = New UC_P2
    Public Shared Dgv_Draft As DataGridView
    Public Shared Dgv_All As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    'Public Sub CallDraft()
    '    Try
    '        '         M_ = M_ & "INSERT INTO TblPSaveDraft (IDate,VrNo,Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2,SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station,Time,SID,SelectedCurrency,rKey,"
    '        ' M_ = M_ & "PkSale1,PkSale2,PkSale3,PkSale4,PackingSize,CrStd,Total,SName) values ('"

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(SID) As S_AID,Max(SelectedCurrency) As Cury,Max(SName) As SName," '(Select Top(1) SName From TblSProfile As D Where D.AID = Max(S.SID)  and rKey = '" & RegKey & "') As SName,"
    '        da = New SqlDataAdapter("SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (BPrice - BDis)) as total,Sum(Qty) As Qt FROM TblPSaveDraft As S Where S.rKey = '" &
    '                                RegKey & "' and Station = N'" & LoginStore & "' group by VrNo", conn)
    '        da.Fill(ds, "E")
    '        With DGV_AllList
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 9
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "VrNo"
    '                .Columns(2).DataPropertyName = "Dt"
    '                .Columns(3).DataPropertyName = "Tim"
    '                .Columns(4).DataPropertyName = "Qt"
    '                .Columns(5).DataPropertyName = "total"
    '                .Columns(6).DataPropertyName = "SName"
    '                .Columns(7).DataPropertyName = "S_AID"
    '                .Columns(7).Visible = False
    '                .Columns(8).DataPropertyName = "Cury"
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '    End Try
    'End Sub
    Public Sub GetCallDraft()
        Try

            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(SID) As S_AID,Max(SelectedCurrency) As Cury,Max(SName) As SName," '(Select Top(1) SName From TblSProfile As D Where D.AID = Max(S.SID)  and rKey = '" & RegKey & "') As SName,"
            'da = New SqlDataAdapter("SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (BPrice - BDis)) as total,Sum(Qty) As Qt FROM TblPSaveDraft As S Where S.rKey = '" &
            '                        RegKey & "' and Station = N'" & LoginStore & "' group by VrNo", conn)
            'da.Fill(ds, "E")

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetCallDraft", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            With DGV_AllList
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "VrNo"
                    .Columns(2).DataPropertyName = "Dt"
                    .Columns(3).DataPropertyName = "Tim"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "total"
                    .Columns(6).DataPropertyName = "SName"
                    .Columns(7).DataPropertyName = "S_AID"
                    .Columns(7).Visible = False
                    .Columns(8).DataPropertyName = "Cury"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_AllList.MouseClick
        Try
            If DGV_AllList.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_AllList.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_AllList.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_AllList.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 90)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub LoadIni()
        GetCallDraft()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        Dgv_Draft = Me.DGV_AllList
        Dgv_All = Me.DetailsDgv
        cboType.SelectedIndex = 0
        PictureBox4.Visible = False
        cboSearch.Visible = False
        Dgv_Draft.Visible = True
        Dgv_All.Visible = False

        btnSale.BackColor = Sl_MainLeft
        btnSale.ForeColor = Color.White

        GetPSaveDraftName()
        UC_POut2.U.Do_Dgv = "All"

        If x_VrInPoint = True Then
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N2"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N0"

            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub GetPSaveDraftName()
        'Dim ds As New DataSet
        'ds = New DataSet()
        'Dim da As SqlDataAdapter
        'da = New SqlDataAdapter("Select DISTINCT SName From TblPSaveDraft Where SName != '' and Station = N'" & LoginStore & "' and rKey = '" & RegKey & "'", conn)
        'da.Fill(ds, "A")
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetPSaveDraftName", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Dim R As DataRow = dt.NewRow
            R("SName") = ""
            dt.Rows.InsertAt(R, 0)
            cboSearch.DataSource = dt
            cboSearch.DisplayMember = "SName"
        Catch ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Public Sub IniClr()
        btnSale.BackColor = Color.White
        btnSale.ForeColor = Color.Black

        btnPurchase.BackColor = Color.White
        btnPurchase.ForeColor = Color.Black

        Dgv_Draft.Visible = False
        Dgv_All.Visible = False
    End Sub

    'Try
    '    Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '    If d2 = 6 Then
    '        If CreateTBL("DELETE From TblPSaveDraft Where VrNo = N'" & DGV_AllList.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
    '            DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
    '            MsgBox("Delete Complete")
    '        Else
    '            MsgBox("Delete Fail!")
    '        End If
    '    Else
    '        Exit Sub
    '    End If
    'Catch ex As Exception
    'End Try
    Private Sub Dele()
        MenuStrip1.Hide()
        Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            Try
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("VrNo") = DGV_AllList.CurrentRow.Cells(1).Value.ToString()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("LoginDate") = LoginDate
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/DeleteDraft", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                        MsgBox("Delete Complete")
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If

    End Sub

    Private Sub DGPurchase_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        If DGV_AllList.CurrentRow.Cells(1).Value.ToString <> "" Then
            Form1.UCFormPanel(UC_Purchase, Form1.Panel_Main)
            UC_Purchase.LoadIni()
            UC_Purchase.CallSaveDraft(DGV_AllList.CurrentRow.Cells(1).Value.ToString, DGV_AllList.CurrentRow.Cells(8).Value.ToString)
            UC_POut2.U.OthClick(True)
            UC_POut2.U.InClr()

            UC_POut2.btn_Purchase.BackgroundImage = My.Resources.sale_select
            UC_POut2.Pnl_PDraft.Visible = False
            UC_POut2.btn_Option.Visible = True
        End If
    End Sub

    Private Sub UC_PDraft2_Load(sender As Object, e As EventArgs) Handles Me.Load
        DGV_AllList.Location = New Point(1, 134)
        DGV_AllList.Width = 1091
        DGV_AllList.Height = 478

        DetailsDgv.Location = New Point(1, 134)
        DetailsDgv.Width = 1091
        DetailsDgv.Height = 478

        DesignDGV(DGV_AllList)
        DesignDGV(DetailsDgv)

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
    Private Sub btnSale_Click(sender As Object, e As EventArgs) Handles btnSale.Click
        IniClr()
        PictureBox4.Visible = False
        cboSearch.Visible = False
        Dgv_Draft.Visible = True
        Dgv_All.Visible = False

        btnSale.BackColor = Sl_MainLeft
        btnSale.ForeColor = Color.White
        UC_POut2.U.Do_Dgv = "All"
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        IniClr()
        PictureBox4.Visible = True
        cboSearch.Visible = True
        Dgv_Draft.Visible = False
        Dgv_All.Visible = True
        btnPurchase.BackColor = Sl_MainLeft
        btnPurchase.ForeColor = Color.White
        UC_POut2.U.Do_Dgv = "Details"
    End Sub

    Private Sub BtnFind_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If cboSearch.Text = "" Then
            LoadAllDraft(" Where rKey = '" & RegKey & "' and Station = N'" & LoginStore & "'")
        Else
            LoadAllDraft(" Where rKey = '" & RegKey & "' and SName = N'" & cboSearch.Text & "' and Station = N'" & LoginStore & "'")
        End If
    End Sub
    Public Sub LoadAllDraft(ByVal nSq As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("cboSearch") = cboSearch.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/GetCallDraftByAllItem", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If

            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter("SELECT Barcode,StockName,Qty,UName,BPrice,(Qty * (BPrice - BDis)) as total,Qty,SName,(BDis * Qty) as tDis FROM TblPSaveDraft As S " & nSq & " Order by AID", conn)
            'da.Fill(ds, "E")
            Dgv_All.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    Dgv_All.Rows.Add()
                    With Dgv_All.Rows(j)
                        .Cells(0).Value = j + 1
                        .Cells(1).Value = dt.Rows(j).Item("Barcode")
                        .Cells(2).Value = dt.Rows(j).Item("StockName")
                        .Cells(3).Value = dt.Rows(j).Item("Qty")
                        .Cells(4).Value = dt.Rows(j).Item("UName")
                        .Cells(5).Value = dt.Rows(j).Item("BPrice")
                        .Cells(6).Value = dt.Rows(j).Item("tDis")
                        .Cells(7).Value = dt.Rows(j).Item("total")
                        .Cells(8).Value = dt.Rows(j).Item("SName")
                    End With
                Next
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        If cboType.Text = "ခဏသိမ်းစာရင်း" Then
            GetCallDraft()
            IniClr()
            PictureBox4.Visible = False
            cboSearch.Visible = False
            Dgv_Draft.Visible = True
            Dgv_All.Visible = False

            btnSale.BackColor = Sl_MainLeft
            btnSale.ForeColor = Color.White
            UC_POut2.U.Do_Dgv = "All"
        Else
            IniClr()
            PictureBox4.Visible = True
            cboSearch.Visible = True
            Dgv_Draft.Visible = False
            Dgv_All.Visible = True
            btnPurchase.BackColor = Sl_MainLeft
            btnPurchase.ForeColor = Color.White
            UC_POut2.U.Do_Dgv = "Details"
        End If
    End Sub
End Class

