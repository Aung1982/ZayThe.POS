Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Public Class UCSDrfTranf
    Public Shared U As UCSDrfTranf
    Dim UC_Sale As UCSale = New UCSale
    Public Shared Dgv_Draft As DataGridView
    Public Shared Dgv_All As DataGridView

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    'Public Sub CallDraft(ByVal odType As String, ByVal ShrCName As String)
    '    Try

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim S_SName As String = "ISNULL(Max(OdType),0) As OdType,Max(Time) As Tim,Max(IDate) As Dt,Max(CID) As S_AID,Max(CName) As CName,"
    '        Dim Sq As String = "SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (Price - ((Discount * Price) / 100))) as total,"
    '        Sq = Sq & "Sum(Qty) As Qt FROM TblSSaveDraft As S Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "' and OdType ='" &
    '            odType & "'" & ShrCName & "  group by VrNo"
    '        da = New SqlDataAdapter(Sq, conn)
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
    '                .Columns(6).DataPropertyName = "CName"
    '                .Columns(7).DataPropertyName = "S_AID"
    '                .Columns(8).DataPropertyName = "OdType"
    '                .Columns(7).Visible = False
    '                .Columns(8).Visible = False
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '            End If
    '        End With
    '    Catch ex As Exception
    '    End Try
    'End Sub

    Public Sub CallDraft(ByVal odType As String, ByVal ShrCName As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("odType") = odType
            jsonObject("CName") = ShrCName
            'HttpPrefix = "https://localhost:44392"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetCallDraft", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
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
                    .Columns(6).DataPropertyName = "CName"
                    .Columns(7).DataPropertyName = "S_AID"
                    .Columns(8).DataPropertyName = "OdType"
                    .Columns(7).Visible = False
                    .Columns(8).Visible = False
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
                        MenuStrip1.Location = New Point(e.X, e.Y + 110)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub LoadIni()

        Dgv_Draft = Me.DGV_AllList
        Dgv_All = Me.DetailsDgv
        cboType.SelectedIndex = 0
        CallDraft("0", "")
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        Dgv_Draft.Visible = True
        Dgv_All.Visible = False

        btnSale.BackColor = Sl_MainLeft
        btnSale.ForeColor = Color.White

        LoadName()
        UCSaleOut.U.Do_Dgv = "All"

        If x_VrInPoint = True Then
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N2"

            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            Dgv_All.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_All.Columns(7).DefaultCellStyle.Format = "N0"

            Dgv_Draft.Columns(5).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Public Sub LoadName()
        Try
            'Dim ds As New DataSet
            'ds = New DataSet()
            'Dim da As SqlDataAdapter
            'da = New SqlDataAdapter("Select DISTINCT CName From TblSSaveDraft Where CName !='' and rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'", conn)
            'da.Fill(ds, "A")
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetCustomerFromDraft", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            Dim R As DataRow = dt.NewRow
            R("CName") = ""
            dt.Rows.InsertAt(R, 0)
            cboSearch.DataSource = dt
            cboSearch.DisplayMember = "CName"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Public Sub IniClr()
        btnSale.BackColor = Color.White
        btnSale.ForeColor = Color.Black

        btnPurchase.BackColor = Color.White
        btnPurchase.ForeColor = Color.Black

        Dgv_Draft.Visible = False
        Dgv_All.Visible = False
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim od_t As String = DGV_AllList.CurrentRow.Cells(8).Value.ToString
                'If od_t = 1 Then
                '    If (Delete_Order(DGV_AllList.CurrentRow.Cells(1).Value.ToString)) Then
                '        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                '        MsgBox("Delete Complete")
                '    Else
                '        MsgBox("Delete Fail!")
                '    End If
                'Else
                '    If CreateTBL("DELETE From TblSSaveDraft Where VrNo = N'" & DGV_AllList.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
                '        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                '        MsgBox("Delete Complete")
                '    Else
                '        MsgBox("Delete Fail!")
                '    End If
                'End If
                '==========================
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("rkey") = RegKey
                jsonObjectnew("Val") = od_t
                jsonObjectnew("vno") = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                jsonObjectnew("LoginDate") = LoginDate.ToString
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/UCDraft_Delete", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dgv_Draft.Rows.Remove(Dgv_Draft.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            Else
                Exit Sub
            End If
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub Dele()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim od_t As String = DGV_AllList.CurrentRow.Cells(8).Value.ToString
    '            If od_t = 1 Then
    '                If (Delete_Order(DGV_AllList.CurrentRow.Cells(1).Value.ToString)) Then
    '                    DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
    '                    MsgBox("Delete Complete")
    '                Else
    '                    MsgBox("Delete Fail!")
    '                End If
    '            Else
    '                If CreateTBL("DELETE From TblSSaveDraft Where VrNo = N'" & DGV_AllList.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
    '                    DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
    '                    MsgBox("Delete Complete")
    '                Else
    '                    MsgBox("Delete Fail!")
    '                End If
    '            End If

    '        Else
    '            Exit Sub
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    'Private Function Delete_Order(ByVal Val As String) As Boolean
    '    Dim std As Boolean = False
    '    Dim M_ As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    Dim Sqlite_Qry As String = ""
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter("SELECT * FROM TblSSaveDraft As S Where VrNo = N'" & Val & "' and rKey = '" & RegKey & "'", conn)
    '    da.Fill(ds, "E")
    '    If ds.Tables("E").Rows().Count > 0 Then
    '        For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '            With ds.Tables("E").Rows(j)
    '                StUpdSqLiteOth = StUpdSqLiteOth & "UPDATE TblStock SET Qty=Qty + '" & .Item("Qty") & "' WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString &
    '          "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "');"
    '                M_ = M_ & "UPDATE TblStock SET Qty= Qty + '" & .Item("Qty") & "' WHERE Barcode = N'" & .Item("BCode").ToString & "' and Store = N'" & .Item("Store").ToString &
    '                        "' and rKey = '" & RegKey & "';"
    '                Sqlite_Qry = Sqlite_Qry & "UPDATE TblStock SET Qty=Qty + '" & .Item("Qty") & "' WHERE UPPER(Barcode) = UPPER('" & .Item("BCode").ToString &
    '                        "') and UPPER(Store) = UPPER('" & .Item("Store").ToString & "');"
    '            End With
    '        Next
    '    End If

    '    M_ = M_ & "DELETE From TblSSaveDraft Where VrNo = N'" & Val & "' and rKey = '" & RegKey & "';"
    '    If Intr_Condi = True And StUpdSqLiteOth <> "" Then M_ = M_ & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '    If M_ <> "" Then
    '        If CreateTBL(M_) = True Then
    '            If Sqlite_Qry <> "" And SrvCloud = "c" Then CreateTBL_Off(Sqlite_Qry)
    '            std = True
    '        End If
    '    End If
    '    Return std
    'End Function

    Private Sub DGPurchase_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            Dim dNo As String = DGV_AllList.CurrentRow.Cells(1).Value.ToString
            Dim cName As String = DGV_AllList.CurrentRow.Cells(6).Value.ToString
            Dim od_t As String = DGV_AllList.CurrentRow.Cells(8).Value.ToString
            Dim Cid_ As String = DGV_AllList.CurrentRow.Cells(7).Value.ToString
            If dNo <> "" Then
                Form1.UCFormPanel(UC_Sale, Form1.Panel_Main)
                If UC_Sale.LoadSaleSetting() Then
                    UC_Sale.CallSaveDraft(dNo, od_t, Cid_)
                    UCSaleOut.U.OthClick(True)
                    UCSaleOut.U.InClr()
                    UCSaleOut.U.btnsale.BackgroundImage = My.Resources.sale_select
                    UCSaleOut.U.btnOption.Visible = True
                    UCSaleOut.U.PicExLogo.Visible = True
                    UCSaleOut.U.lblExRate.Visible = True
                    UCSaleOut.U.PnlSaveDraft.Visible = False
                Else
                    MsgBox("Internet connection ပြန်စစ်ပါ။")
                End If
            End If
        Catch ex As Exception
            MsgBox("Internet connection ပြန်စစ်ပါ။ " & ex.Message)
        End Try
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
        Dgv_Draft.Visible = True
        Dgv_All.Visible = False

        btnSale.BackColor = Sl_MainLeft
        btnSale.ForeColor = Color.White
        UCSaleOut.U.Do_Dgv = "All"
    End Sub
    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles btnPurchase.Click
        IniClr()
        Dgv_Draft.Visible = False
        Dgv_All.Visible = True
        btnPurchase.BackColor = Sl_MainLeft
        btnPurchase.ForeColor = Color.White
        UCSaleOut.U.Do_Dgv = "Details"
    End Sub

    'Public Sub LoadAllDraft(ByVal nSq As String)
    '    Try

    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim tp As String = "CASE WHEN ISNULL(OdType,0) = 0 THEN N'ခဏသိမ်း' ELSE N'အော်ဒါကောက်' END As tp,"
    '        da = New SqlDataAdapter("SELECT " & tp & "BCode,StockName,DpyQty,UName,DpyPrice,Price,Discount,Qty,Total,CName FROM TblSSaveDraft As S " & nSq & " and Store = N'" & LoginStore & "'  Order by VrNo", conn)
    '        da.Fill(ds, "E")
    '        Dgv_All.Rows.Clear()
    '        If ds.Tables("E").Rows().Count > 0 Then
    '            For j As Integer = 0 To ds.Tables("E").Rows().Count - 1
    '                Dgv_All.Rows.Add()
    '                With Dgv_All.Rows(j)
    '                    .Cells(0).Value = j + 1 'BCode,StockName,DpyQty,UName,DpyPrice,Price,Discount,Qty,Total,CName
    '                    .Cells(1).Value = ds.Tables("E").Rows(j).Item("BCode")
    '                    .Cells(2).Value = ds.Tables("E").Rows(j).Item("StockName")
    '                    .Cells(3).Value = ds.Tables("E").Rows(j).Item("DpyQty")
    '                    .Cells(4).Value = ds.Tables("E").Rows(j).Item("UName")
    '                    .Cells(5).Value = ds.Tables("E").Rows(j).Item("DpyPrice")
    '                    Dim DRate As Double = ((ds.Tables("E").Rows(j).Item("Price") * ChangeNumber(ds.Tables("E").Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
    '                    .Cells(6).Value = DRate * ds.Tables("E").Rows(j).Item("Qty")
    '                    .Cells(7).Value = ds.Tables("E").Rows(j).Item("Total") - (DRate * ds.Tables("E").Rows(j).Item("Qty"))
    '                    .Cells(8).Value = ds.Tables("E").Rows(j).Item("CName")
    '                    .Cells(9).Value = ds.Tables("E").Rows(j).Item("tp")
    '                End With
    '            Next
    '        End If
    '    Catch ex As Exception
    '    End Try
    'End Sub

    Public Sub LoadAllDraft(ByVal CName As String)
        Try

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("LoginStore") = LoginStore
            jsonObject("CName") = CName
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetAllDraft", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim tp As String = "CASE WHEN ISNULL(OdType,0) = 0 THEN N'ခဏသိမ်း' ELSE N'အော်ဒါကောက်' END As tp,"
            'da = New SqlDataAdapter("SELECT " & tp & "BCode,StockName,DpyQty,UName,DpyPrice,Price,Discount,Qty,Total,CName FROM TblSSaveDraft As S " & nSq & " and Store = N'" & LoginStore & "'  Order by VrNo", conn)
            'da.Fill(ds, "E")
            Dgv_All.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    Dgv_All.Rows.Add()
                    With Dgv_All.Rows(j)
                        .Cells(0).Value = j + 1 'BCode,StockName,DpyQty,UName,DpyPrice,Price,Discount,Qty,Total,CName
                        .Cells(1).Value = dt.Rows(j).Item("BCode")
                        .Cells(2).Value = dt.Rows(j).Item("StockName")
                        .Cells(3).Value = dt.Rows(j).Item("DpyQty")
                        .Cells(4).Value = dt.Rows(j).Item("UName")
                        .Cells(5).Value = dt.Rows(j).Item("DpyPrice")
                        Dim DRate As Double = ((dt.Rows(j).Item("Price") * ChangeNumber(dt.Rows(j).Item("Discount").ToString)) / 100) 'Item("Discount")
                        .Cells(6).Value = DRate * dt.Rows(j).Item("Qty")
                        .Cells(7).Value = dt.Rows(j).Item("Total") - (DRate * dt.Rows(j).Item("Qty"))
                        .Cells(8).Value = dt.Rows(j).Item("CName")
                        .Cells(9).Value = dt.Rows(j).Item("tp")
                    End With
                Next
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub BtnFind_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        Select Case cboType.Text
            Case "ခဏသိမ်းစာရင်း"
                If cboSearch.Text = "" Then
                    CallDraft("0", "")
                Else
                    CallDraft("0", cboSearch.Text) '" and CName = N'" & cboSearch.Text & "'")
                End If
            Case "အော်ဒါကောက်စာရင်း"
                If cboSearch.Text = "" Then
                    CallDraft("1", "")
                Else
                    CallDraft("1", cboSearch.Text) ' " and CName = N'" & cboSearch.Text & "'")
                End If

            Case "အသေးစိတ်"
                If cboSearch.Text = "" Then
                    LoadAllDraft("") '" Where rKey = '" & RegKey & "' and Store = N'" & LoginStore & "'")
                Else
                    LoadAllDraft(cboSearch.Text) '" Where rKey = '" & RegKey & "' and CName = N'" & cboSearch.Text & "' and Store = N'" & LoginStore & "'")
                End If
        End Select
    End Sub

    Private Sub cboType_DropDownClosed(sender As Object, e As EventArgs) Handles cboType.DropDownClosed
        Select Case cboType.Text
            Case "ခဏသိမ်းစာရင်း"
                IniClr()
                Dgv_Draft.Visible = True
                Dgv_All.Visible = False

                btnSale.BackColor = Sl_MainLeft
                btnSale.ForeColor = Color.White
                UCSaleOut.U.Do_Dgv = "All"
            Case "အော်ဒါကောက်စာရင်း"
                IniClr()
                Dgv_Draft.Visible = True
                Dgv_All.Visible = False

                btnSale.BackColor = Sl_MainLeft
                btnSale.ForeColor = Color.White
                UCSaleOut.U.Do_Dgv = "All"
            Case "အသေးစိတ်"
                IniClr()
                Dgv_Draft.Visible = False
                Dgv_All.Visible = True
                btnPurchase.BackColor = Sl_MainLeft
                btnPurchase.ForeColor = Color.White
                UCSaleOut.U.Do_Dgv = "Details"
        End Select
    End Sub
End Class


