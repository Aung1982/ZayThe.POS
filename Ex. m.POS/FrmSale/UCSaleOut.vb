Imports System.Drawing.Printing
Imports System.IO
Public Class UCSaleOut
    Public Shared U As UCSaleOut
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCSDrfTranf = New UCSDrfTranf
    Dim UC_Reprint As UCSReprint = New UCSReprint
    Private _toolTip As New ToolTip()

    Dim img_Printer As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Sale\printer.png")

    Dim img_Excl As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\excel.png")
    Dim img_Print As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\printer.png")
    Dim img_PSetting As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\PSetting.png")

    Private GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        '_toolTip.SetToolTip(lbl_Discount, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        '_toolTip.SetToolTip(lbl_DisP, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub UCSaleOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        'lbl_SubTotal = Me.lblSubTotal
        'lbl_Discount = Me.txtDiscount
        'lbl_DisP = Me.txtDisP

        btnExcel.BackgroundImage = img_Excl
        btnPrint.BackgroundImage = img_Print
        btnPSetting.BackgroundImage = img_PSetting

        'AddHandler lbl_Discount.KeyDown, AddressOf txtBarCode_MouseDown
        'AddHandler lbl_DisP.KeyDown, AddressOf txtBarCode_MouseDown
        ToolTpLoad()
        'If St_BankCash = 1 Then
        '    SetBank = chkBankSale.Checked
        'Else
        '    SetBank = False
        'End If
    End Sub

    Public Sub InClr()
        btnsale.BackgroundImage = My.Resources.sale_select_empty
        btnDraft.BackgroundImage = My.Resources.sale_select_empty
        'btnTransfer.BackgroundImage = img_Tran
        btnReprint.BackgroundImage = My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        If Std_Currency = "" Then
            'lblExlbl.Visible = False
            lblExRate.Visible = False
            PicExLogo.Visible = False
        Else
            'lblExlbl.Visible = True
            lblExRate.Visible = True
            PicExLogo.Visible = True
            lblExRate.Text = CStr(Currency_Rate) & " Ks"
            Dim Path_ As String = Application.StartupPath & "\xData\xCurrency\" & Std_Currency & ".png"
            If File.Exists(Path_) Then
                PicExLogo.BackgroundImage = System.Drawing.Image.FromFile(Path_)
            End If
        End If
        btnsale.BackgroundImage = My.Resources.sale_select

        btnOption.Visible = True
    End Sub
    Private Sub btnsale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        If Intr_Condi = True Then
            If ps_Sale = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        btnOption.Visible = True
        btnsale.BackgroundImage = My.Resources.sale_select
        'lblSale.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Sale, Form1.Panel_Main)
        UC_Sale.LoadSaleSetting()
        OthClick(True)
        'PnlTran.Visible = False
        PnlSaveDraft.Visible = False
    End Sub

    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmSaleSdraftCName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If
                    UC_Sale.SaveDraft(CName, 0, 0)
                    Return True
                Case DialogResult.No
                    UCSale.dt_Src.Rows.Clear()
                    UCSale.SDgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles lblDraft.Click
        If ps_Draft = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        btnOption.Visible = False
        btnDraft.BackgroundImage = My.Resources.sale_select
        Form1.UCFormPanel(UC_SaleDraft, Form1.Panel_Main)
        UC_SaleDraft.LoadIni()
        UC_SaleDraft.IniClr()
        UC_SaleDraft.btnSale.BackColor = Sl_MainLeft
        UC_SaleDraft.btnSale.ForeColor = Color.White
        UC_SaleDraft.Dgv_Draft.Visible = True
        OthClick(False)
        PnlSaveDraft.Visible = True
    End Sub
    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub


    Public Sub OthClick(ByVal std As Boolean)
        'PnlTran.Visible = std
        'PnlSale.Visible = std
        PnlSaveDraft.Visible = std
    End Sub
    Private Sub reLoad()
        OthClick(True)
        InClr()
        btnsale.BackgroundImage = My.Resources.sale_select

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles lblReprint.Click
        If ps_rePrint = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        btnOption.Visible = False
        btnReprint.BackgroundImage = My.Resources.sale_select
        'lblReprint.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Reprint, Form1.Panel_Main)
        UC_Reprint.LoadIni()
        OthClick(False)
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnPSetting.Click, lblPrintSetting.Click
        FrmPrintSetup.ShowDialog()
    End Sub
    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click, lblExcel.Click
        Select Case Do_Dgv
            Case "All"
                Exp_Excel(UCSDrfTranf.Dgv_Draft)
            Case "Details"
                Exp_Excel(UCSDrfTranf.Dgv_All)
        End Select
    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click, lblPrint.Click
        Dim PrtLabel As String = ""
        Select Case Do_Dgv
            Case "All"
                PrtLabel = "ခဏသိမ်းစာရင်း"
                exam_DGV_1(UCSDrfTranf.Dgv_Draft)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
            Case "Details"
                PrtLabel = "ခဏသိမ်းအသေးစိတ်စာရင်း"
                exam_DGV_1(UCSDrfTranf.Dgv_All)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
        End Select
        'printbonus_1(PrtLabel & ", Date: " & LoginDate)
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

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        FrmSaleOption.ShowDialog()
    End Sub
End Class
