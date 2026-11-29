Imports System.IO
Imports System.Data.OleDb
Imports Spire.Xls
Imports System.Drawing.Printing
Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class UC_POut2
    Dim UC_SupByOne As UC_PSup2 = New UC_PSup2
    Dim UC_Draft As UC_PDraft2 = New UC_PDraft2
    Dim UC_Pr2 As UC_P2 = New UC_P2
    Public Shared U As UC_POut2
    Public Shared lbl_SubTotal, lbl_Purchase, lbl_Draft, lbl_Sup As Label

    Public Shared btn_Option, btn_Draft, btn_Supplier, btn_Purchase As PictureBox
    Public Shared Pnl_PDraft As Panel

    Private _toolTip As New ToolTip()

    Dim img_Excl As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Purchase\excel.png")

    Dim img_Print As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\printer.png")
    Dim img_PSetting As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\PSetting.png")

    Private GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String
    Public Shared AddCtrlStd As Boolean
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCPurchaseOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        '   picExcl.BackgroundImage = img_Excl
        lbl_SubTotal = Me.lblSubTotal
        btn_Option = Me.btnOption
        Pnl_PDraft = Me.PnlPDraft

        btn_Draft = Me.btnDraft
        btn_Supplier = Me.btnSupplier
        btn_Purchase = Me.btnPurchase

        lbl_Purchase = Me.lblPurchase
        lbl_Draft = Me.lblDraft
        lbl_Sup = Me.lblSup

        btnExcel.BackgroundImage = img_Excl
        btnPrint.BackgroundImage = img_Print
        btnPSetting.BackgroundImage = img_PSetting
    End Sub
    Public Sub InClr()
        btn_Draft.BackgroundImage = My.Resources.sale_select_empty
        btn_Supplier.BackgroundImage = My.Resources.sale_select_empty
        btn_Purchase.BackgroundImage = My.Resources.sale_select_empty
    End Sub
    Public Sub IniLoad()
        CtrlAdd()
        If Std_Currency = "" Then
            ' lblExlbl.Visible = False
            lblExRate.Visible = False
            PicExLogo.Visible = False
        Else
            '    lblExlbl.Visible = True
            lblExRate.Visible = True
            PicExLogo.Visible = True
            lblExRate.Text = (Currency_Rate) & " Ks"
            Dim Path_ As String = Application.StartupPath & "\xData\xCurrency\" & Std_Currency & ".png"
            If File.Exists(Path_) Then
                PicExLogo.BackgroundImage = System.Drawing.Image.FromFile(Path_)
            End If
        End If

        Pnl_PDraft.Visible = False
        btn_Option.Visible = True
    End Sub

    Public Sub CtrlAdd()
        If AddCtrlStd = False Then
            AddCtrlStd = True

            AddHandler btn_Draft.Click, AddressOf btnDraft_Click
            AddHandler btn_Supplier.Click, AddressOf btnSupplier_Click
            AddHandler btn_Purchase.Click, AddressOf lblPurchase_Click
            AddHandler btn_Option.Click, AddressOf btnOption_Click

            AddHandler lbl_Draft.Click, AddressOf btnDraft_Click
            AddHandler lbl_Sup.Click, AddressOf btnSupplier_Click
            AddHandler lbl_Purchase.Click, AddressOf lblPurchase_Click
        End If
    End Sub
    Public Sub CtrlRemove()
        If AddCtrlStd = True Then
            AddCtrlStd = False
            RemoveHandler btn_Draft.Click, AddressOf btnDraft_Click
            RemoveHandler btn_Supplier.Click, AddressOf btnSupplier_Click
            RemoveHandler btn_Purchase.Click, AddressOf lblPurchase_Click
            RemoveHandler btn_Option.Click, AddressOf btnOption_Click

            RemoveHandler lbl_Draft.Click, AddressOf btnDraft_Click
            RemoveHandler lbl_Sup.Click, AddressOf btnSupplier_Click
            RemoveHandler lbl_Purchase.Click, AddressOf lblPurchase_Click
        End If
    End Sub
    Private Sub btnOption_Click(sender As Object, e As EventArgs) ' Handles btnOption.Click
        FrmPurchaseOption.ShowDialog()
    End Sub
    'Private Sub chkBankSale_CheckedChanged(sender As Object, e As EventArgs) Handles chkBankSale.CheckedChanged
    '    SetBank = chkBankSale.Checked
    'End Sub
    Private Sub btnDraft_Click(sender As Object, e As EventArgs) 'Handles lblDraft.Click
        If pp_Draft = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btn_Draft.BackgroundImage = My.Resources.sale_select
        'lblDraft.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Draft, Form1.Panel_Main)
        UC_Draft.LoadIni()
        btn_Option.Visible = False
        '$$$
        UC_Draft.IniClr()
        UC_Draft.btnSale.BackColor = Sl_MainLeft
        UC_Draft.btnSale.ForeColor = Color.White
        UC_Draft.Dgv_Draft.Visible = True
        '$$$
        OthClick(False)
        PnlPDraft.Visible = True
        '  PnlPurchase.Visible = False
    End Sub

    Private Sub btnSupplier_Click(sender As Object, e As EventArgs) 'Handles lblSup.Click
        If pp_Supplier = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btn_Option.Visible = False
        btn_Supplier.BackgroundImage = My.Resources.sale_select
        'lblSup.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SupByOne, Form1.Panel_Main)
        OthClick(False)
        UC_SupByOne.LoadIni()

        UC_SupByOne.CboSName.DataSource = AllLoadSupplier()
        UC_SupByOne.CboSName.DisplayMember = "SName"

        Pnl_PDraft.Visible = False
        'PnlPurchase.Visible = False
    End Sub

    Public Sub OthClick(ByVal std As Boolean)
        'lblExlbl.Visible = std
        lblExRate.Visible = std
        PicExLogo.Visible = std

    End Sub
    Public Function ChkData_Purchase() As Boolean
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmPurchaseDraftPName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If
                    UC_P2.U.SaveDraft(CName)
                    Return True
                Case DialogResult.No
                    UC_P2.dt_Src.Rows.Clear()
                    UC_P2.Dgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function

    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = (Currency_Rate) & " Ks"
    End Sub

    Private Sub btnPSetting_Click(sender As Object, e As EventArgs) Handles btnPSetting.Click, lblPrintSetting.Click
        FrmPrintSetup.ShowDialog()
    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click, lblPrint.Click
        Dim PrtLabel As String = ""
        Select Case Do_Dgv
            Case "All"
                PrtLabel = "ခဏသိမ်းစာရင်း"
                exam_DGV_1(UC_PDraft2.Dgv_Draft)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
            Case "Details"
                PrtLabel = "ခဏသိမ်းအသေးစိတ်စာရင်း"
                exam_DGV_1(UC_PDraft2.Dgv_All)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
        End Select
    End Sub
    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click, lblExcel.Click
        Select Case Do_Dgv
            Case "All"
                Exp_Excel(UC_PDraft2.Dgv_Draft)
            Case "Details"
                Exp_Excel(UC_PDraft2.Dgv_All)
        End Select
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
            ps.Margins.Bottom = 50 'Paper_Bottom
            ps.Margins.Left = 50 ' Paper_Left
            ps.Margins.Right = 30 ' Paper_Right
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

    Private Sub Exp_Excel(ByVal Dgv As DataGridView)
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
                            TemPDgv.Rows(cc).Cells(AddClm).Value = Dgv.Rows(cc).Cells(j).Value
                            AddClm += 1
                        End If
                    Next
                Next

                Cls_Global.dgv = TemPDgv
                FrmExportToExcelProgrss.File_Name = SD.FileName
                FrmExportToExcelProgrss.ShowDialog()

            End If
        End If
    End Sub



    Private Sub lblPurchase_Click(sender As Object, e As EventArgs) 'Handles lblPurchase.Click
        If ChkData_Purchase() = False Then Exit Sub
        btn_Option.Visible = True
        InClr()
        btn_Purchase.BackgroundImage = My.Resources.sale_select
        'lblPurchase.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Pr2, Form1.Panel_Main)
        UC_Pr2.LoadIni()
        OthClick(True)
        Pnl_PDraft.Visible = False
    End Sub

    Private Sub UC_POut2_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        CtrlRemove()
    End Sub

    Private Sub UCSaleFuel_Enter(sender As Object, e As EventArgs) Handles Me.Enter
        If AddCtrlStd = False Then
            CtrlAdd()
        End If
    End Sub
End Class
