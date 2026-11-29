Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Drawing.Printing

Public Class UCRtnOut
    Dim UC_Edit As UCRtnEdit = New UCRtnEdit
    Dim UC_PRtn As UCPRtn = New UCPRtn
    Dim UC_SRtn As UCSRtn = New UCSRtn
    Dim UC_RRcd As UCRtnRcd = New UCRtnRcd
    Public Shared U As UCRtnOut

    'Dim img_Edit As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\edit.png")
    'Dim img_SEdit As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\S_edit.png")
    'Dim img_SRtn As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\srtn.png")
    'Dim img_SSRtn As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\S_srtn.png")
    'Dim img_PRtn As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\prtn.png")
    'Dim img_SPRtn As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\S_prtn.png")
    'Dim img_Rcd As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\rcd.png")
    'Dim img_SRcd As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Return\S_rcd.png")

    Private GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String

    Dim img_Excl As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\excel.png")
    Dim img_Print As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\printer.png")
    Dim img_PSetting As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\PSetting.png")

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        btnPRtn.BackgroundImage = My.Resources.sale_select_empty
        'lblPRtn.ForeColor = C_White

        btnRtnRcd.BackgroundImage = My.Resources.sale_select_empty
        'lblRcd.ForeColor = C_White

        btnEdit.BackgroundImage = My.Resources.sale_select_empty
        'lblEdit.ForeColor = C_White

        btnSRtn.BackgroundImage = My.Resources.sale_select_empty
        'lblSRtn.ForeColor = C_White
    End Sub
    Public Sub LoadIni()
        btnEdit.BackgroundImage = My.Resources.sale_select
        'lblEdit.ForeColor = Sl_Clr

        btnExcel.BackgroundImage = img_Excl
        btnPrint.BackgroundImage = img_Print
        btnPSetting.BackgroundImage = img_PSetting
        V_Std(False)
        LoadUnit()
        LoadCatg()
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Catg From TblCatg", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Catg From TblCatg", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmEditStock.CboItCatg.DataSource = ds.Tables("A")
        FrmEditStock.CboItCatg.DisplayMember = "Catg"
    End Sub
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UName From TblUnit Where Std <> 'Pk'", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UName From TblUnit Where Std <> 'Pk'", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmEditStock.cboUnit.DataSource = ds.Tables("A")
        FrmEditStock.cboUnit.DisplayMember = "UName"
        LoadUnitPk()
    End Sub
    Private Sub LoadUnitPk()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select UName From TblUnit Where Std = 'Pk'", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UName From TblUnit Where Std = 'Pk'", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmEditStock.cboUnitPk.DataSource = ds.Tables("A")
        FrmEditStock.cboUnitPk.DisplayMember = "UName"
    End Sub
    Private Sub UCRtnOut_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles lblEdit.Click
        V_Std(False)
        'If pr_Edit = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        InClr()
        btnEdit.BackgroundImage = My.Resources.sale_select
        'lblEdit.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Edit, Form1.Panel_Main)
        UC_Edit.LoadIni()

        'UC_Edit.IniClr()
        'UC_Edit.Action = "other"
        'UC_Edit.btnCust.BackColor = Sl_MainLeft
        'UC_Edit.btnCust.ForeColor = Color.White
    End Sub

    Private Sub btnPRtn_Click(sender As Object, e As EventArgs) Handles lblSRtn.Click
        V_Std(False)
        If pr_Sale = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        btnSRtn.BackgroundImage = My.Resources.sale_select
        'lblSRtn.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SRtn, Form1.Panel_Main)
        UC_SRtn.LoadIni()
    End Sub

    Private Sub btnSRtn_Click(sender As Object, e As EventArgs) Handles lblPRtn.Click
        V_Std(False)
        If pr_Purchase = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        btnPRtn.BackgroundImage = My.Resources.sale_select
        'lblPRtn.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_PRtn, Form1.Panel_Main)
        UC_PRtn.LoadIni()
    End Sub

    Private Sub btnRtnRcd_Click(sender As Object, e As EventArgs) Handles lblRcd.Click
        If pr_Record = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        V_Std(True)
        InClr()
        btnRtnRcd.BackgroundImage = My.Resources.sale_select
        'lblRcd.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_RRcd, Form1.Panel_Main)
        UC_RRcd.LoadIni()
    End Sub

    Private Sub btnPSetting_Click(sender As Object, e As EventArgs) Handles btnPSetting.Click, lblPrintSetting.Click
        FrmPrintSetup.ShowDialog()
    End Sub

    'Public Sub printbonus_1(ByVal Title_ As String)
    '    GridPrinter = Nothing
    '    If GridPrinter Is Nothing Then
    '        GridPrinter = New DataGridPrinter(Me.DataGridView7)
    '    End If
    '    With GridPrinter
    '        .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
    '        .HeaderHeightPercent = CInt(4)
    '        .FooterHeightPercent = CInt(4)
    '        .InterSectionSpacingPercent = CInt(1)
    '        .HeaderPen = New Pen(Color.Black)
    '        .FooterPen = New Pen(Color.Black)
    '        .GridPen = New Pen(Color.Black)
    '        'Page Setup
    '        Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
    '        a.PaperName = Paper_Kind
    '        Dim ps As New PageSettings
    '        ps.PaperSize = a
    '        ps.Landscape = Paper_Lansc
    '        ps.Margins.Top = Paper_Top
    '        ps.Margins.Bottom = Paper_Bottom
    '        ps.Margins.Left = Paper_Left
    '        ps.Margins.Right = Paper_Right
    '        .PrintDocument.DefaultPageSettings = ps
    '        'End Page Set Up
    '        .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
    '    End With
    '    With Me.PrintPreviewDialog1
    '        'PrintPreviewDialog1.window
    '        .Document = GridPrinter.PrintDocument
    '        If .ShowDialog = DialogResult.OK Then
    '            GridPrinter.Print()
    '        End If
    '    End With
    'End Sub
    'Public Sub exam_DGV_1(ByVal Dgv As DataGridView) ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
    '    Dim dt As New DataTable
    '    ReDim AlignBoday(Dgv.Columns.Count - 1)
    '    For j As Integer = 0 To Dgv.Columns.Count - 1
    '        If Dgv.Columns(j).Visible = True Then
    '            dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
    '            If Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
    '                AlignBoday(j) = 1
    '            Else
    '                AlignBoday(j) = 0
    '            End If
    '        End If
    '        'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
    '    Next

    '    For i As Integer = 0 To Dgv.Rows.Count - 1
    '        Dim StRow As DataRow = dt.NewRow()
    '        Dim k As Integer = 0
    '        For j As Integer = 0 To Dgv.Columns.Count - 1
    '            If Dgv.Columns(j).Visible = True Then
    '                StRow(k) = Dgv.Rows(i).Cells(j).Value & " "
    '                k += 1
    '            End If
    '        Next
    '        dt.Rows.Add(StRow)
    '    Next

    '    With Me.DataGridView7
    '        .DataSource = dt
    '        Dim k As Integer = 0
    '        For j As Integer = 0 To Dgv.Columns.Count - 1
    '            If Dgv.Columns(j).Visible = True Then
    '                .Columns(k).Width = Dgv.Columns(j).Width
    '                k += 1
    '            End If
    '        Next
    '    End With
    'End Sub
    Private Sub Exp_Excel(ByVal Dgv As DataGridView)
        'ExplorereVisible()
        Dim SD As New SaveFileDialog()
        SD.Filter = "Excel (*.xlsx)|*.xlsx"
        If SD.ShowDialog() = DialogResult.OK Then
            If SD.FileName <> "" Then

                Dim TemPDgv As New DataGridView
                Dim PrCount As Integer = 0
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        PrCount += 1
                    End If
                Next

                Dim Clm As Integer = 0
                TemPDgv.ColumnCount = PrCount  ' Dgv.Columns.Count
                For i As Integer = 0 To Dgv.Columns.Count - 1
                    If Dgv.Columns(i).Visible = True Then
                        TemPDgv.Columns(Clm).HeaderText = Dgv.Columns(i).HeaderText
                        Clm += 1
                    End If
                Next

                For cc As Integer = 0 To Dgv.Rows.Count - 1
                    Dim AddClm As Integer = 0
                    TemPDgv.Rows.Add()
                    For j As Integer = 0 To Dgv.Columns.Count - 1
                        If Dgv.Columns(j).Visible = True Then
                            'If IsDate(Dgv.Rows(cc).Cells(j).Value) = True Then
                            '    TemPDgv.Rows(cc).Cells(AddClm).Value = CDate(Dgv.Rows(cc).Cells(j).Value).ToShortDateString
                            'Else
                            TemPDgv.Rows(cc).Cells(AddClm).Value = Dgv.Rows(cc).Cells(j).Value
                            'End If
                            AddClm += 1
                        End If
                    Next
                    'End If
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.ShowDialog()

            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnExcel.Click, lblExcel.Click
        If UCRtnRcd.Sr_Type = "အရေအတွက်ညှိခြင်း" Then
            Exp_Excel(UCRtnRcd.Dgv_RptStkAdj)
        Else
            Exp_Excel(UCRtnRcd.Dgv_Rpt)
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPrint.Click, lblPrint.Click
        If UCRtnRcd.Sr_Type = "အရေအတွက်ညှိခြင်း" Then
            exam_DGV_1(UCRtnRcd.Dgv_RptStkAdj)
            printbonus_1(UCRtnRcd.Sr_Type & ", Date: " & LoginDate, False)
        Else
            exam_DGV_1(UCRtnRcd.Dgv_Rpt)
            printbonus_1(UCRtnRcd.Sr_Type & ", Date: " & LoginDate, True)
        End If

    End Sub
    Public Sub printbonus_1(ByVal Title_ As String, ByVal Plnscape As Boolean)
        Dim printDoc As New PrintDocument()
        With printDoc

            Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
            a.PaperName = Paper_Kind
            Dim ps As New PageSettings
            ps.PaperSize = a
            ps.Landscape = Plnscape
            ps.Margins.Top = 50 ' Paper_Top
            ps.Margins.Bottom = 30 'Paper_Bottom
            ps.Margins.Left = 50 ' Paper_Left
            ps.Margins.Right = 50 ' Paper_Right
            .DefaultPageSettings = ps

            .PrinterSettings.PrinterName = x_RptPrinter
        End With
        Dim dgvPrinter As New DataGridViewPrinter(DataGridView7, printDoc, Title_)
        dgvPrinter.Print()

    End Sub
    Public Sub exam_DGV_1(ByVal Dgv As DataGridView) ' ByVal lst() As Integer, ByVal work_Std() As Boolean)
        Dim dt As New DataTable
        ReDim AlignBoday(Dgv.Columns.Count - 1)
        For j As Integer = 0 To Dgv.Columns.Count - 1
            If Dgv.Columns(j).Visible = True Then
                If Dgv.Columns(j).HeaderText <> "အရေအတွက်" Then
                    dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
                Else
                    dt.Columns.Add("Qty", GetType(String))
                End If

                If Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
                    AlignBoday(j) = 1
                Else
                    AlignBoday(j) = 0
                End If
            End If
            'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 1
            Dim StRow As DataRow = dt.NewRow()
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    StRow(k) = Dgv.Rows(i).Cells(j).Value & " "
                    k += 1
                End If
            Next
            dt.Rows.Add(StRow)
        Next

        With Me.DataGridView7
            .DataSource = dt
            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            Dim k As Integer = 0
            For j As Integer = 0 To Dgv.Columns.Count - 1
                If Dgv.Columns(j).Visible = True Then
                    .Columns(k).Width = Dgv.Columns(j).Width
                    .Columns(k).DefaultCellStyle.Alignment = Dgv.Columns(j).DefaultCellStyle.Alignment
                    k += 1
                End If
            Next
        End With
    End Sub
    Private Sub V_Std(ByVal s As Boolean)
        lblExcel.Visible = s
        lblPrint.Visible = s
        lblPrintSetting.Visible = s

        btnExcel.Visible = s
        btnPrint.Visible = s
        btnPSetting.Visible = s
    End Sub
End Class
