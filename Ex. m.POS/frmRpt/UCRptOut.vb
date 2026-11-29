Imports System.Drawing.Printing

Imports System.Drawing
Imports EasyXLS
Imports EasyXLS.Constants
Public Class UCRptOut
    Public Shared U As UCRptOut
    Dim UC_BuySale As UCRpt_PS = New UCRpt_PS
    Dim UC_SupCust As UCSupCust = New UCSupCust
    Dim UC_InOut As UCRptInOut = New UCRptInOut
    Dim UC_Balance As UCRptBalance = New UCRptBalance
    Public GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String

    'Dim img_SP As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\sp.png")
    'Dim img_SSP As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\S_sp.png")

    'Dim img_CP As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\py.png")
    'Dim img_SCP As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\S_py.png")

    'Dim img_IO As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\cost.png")
    'Dim img_SIO As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\S_cost.png")

    'Dim img_PL As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\pl.png")
    'Dim img_SPL As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\S_pl.png")

    Dim img_Excl As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\excel.png")
    Dim img_Print As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\printer.png")
    Dim img_PSetting As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Report\PSetting.png")


    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCRptOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnExcel.BackgroundImage = img_Excl
        btnPrint.BackgroundImage = img_Print
        btnPSetting.BackgroundImage = img_PSetting
    End Sub
    Public Sub InClr()
        btnInOut.BackgroundImage = My.Resources.sale_select_empty
        'lblInOut.ForeColor = C_White

        btnProfit.BackgroundImage = My.Resources.sale_select_empty
        'lblProfit.ForeColor = C_White

        btnBuySale.BackgroundImage = My.Resources.sale_select_empty
        'lblSP.ForeColor = C_White

        btnSupCust.BackgroundImage = My.Resources.sale_select_empty
        'lblSC.ForeColor = C_White
    End Sub
    Public Sub LoadIni()
        btnBuySale.BackgroundImage = My.Resources.sale_select
        'lblSP.ForeColor = Sl_Clr
    End Sub

    Private Sub btnBuySale_Click(sender As Object, e As EventArgs) Handles lblSP.Click
        If pb_SP = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        btnBuySale.BackgroundImage = My.Resources.sale_select
        'lblSP.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_BuySale, Form1.Panel_Main)
        UC_BuySale.IniClr()
        UC_BuySale.DoSle = "Sale"
        UC_BuySale.DGVSale.Visible = True
        UC_BuySale.lblTitle.Text = UC_BuySale.btnSale.Text
        UC_BuySale.btnSale.BackColor = Sl_MainLeft
        UC_BuySale.btnSale.ForeColor = Color.White
        UC_BuySale.LoadIni()
        UC_BuySale.AddCombo()
    End Sub

    Private Sub btnSupCust_Click(sender As Object, e As EventArgs) Handles lblSC.Click
        If pb_CS = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        btnSupCust.BackgroundImage = My.Resources.sale_select
        'lblSC.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SupCust, Form1.Panel_Main)
        UC_SupCust.IniClr()
        UC_SupCust.DgvFalse()
        UC_SupCust.DoSle = "Customer"
        UC_SupCust.DgvCust.Visible = True
        UC_SupCust.DgvCust2.Visible = True
        UC_SupCust.lblTitle.Text = UC_SupCust.btnCustomer.Text
        UC_SupCust.btnCustomer.BackColor = Sl_MainLeft
        UC_SupCust.btnCustomer.ForeColor = Color.White
        UC_SupCust.LoadIni()
        'UC_SupCust.LoadCust()
        UC_SupCust.LblVisi(False)
    End Sub

    Private Sub btnProfit_Click(sender As Object, e As EventArgs) Handles lblProfit.Click
        If pb_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        btnProfit.BackgroundImage = My.Resources.sale_select
        'lblProfit.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Balance, Form1.Panel_Main)
        UC_Balance.IniClr()
        UC_Balance.DoSle = "Profit"
        UC_Balance.Std_Visi(False)
        UC_Balance.PnlProfitLoss.Visible = True
        UC_Balance.cboMonth.Visible = True
        UC_Balance.cboYear.Visible = True
        UC_Balance.lblTitle.Text = UC_Balance.btnProfit.Text
        UC_Balance.btnProfit.BackColor = Sl_MainLeft
        UC_Balance.btnProfit.ForeColor = Color.White
        UC_Balance.LoadIni()

    End Sub

    Private Sub btnInOut_Click(sender As Object, e As EventArgs) Handles lblInOut.Click
        If pb_IO = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        btnInOut.BackgroundImage = My.Resources.sale_select
        'lblInOut.ForeColor = Sl_Clr

        Try
            If AboutOut_Table.Rows.Count = 0 Then
                Get_AboutTitleOut()
            End If
        Catch ex As Exception
            Get_AboutTitleOut()
        End Try

        Try
            If About_Table.Rows.Count = 0 Then
                Get_AboutTitle()
            End If
        Catch ex As Exception
            Get_AboutTitle()
        End Try

        UC_InOut.cboAbt.DataSource = About_Table
        UC_InOut.cboAbt.DisplayMember = "Abt"
        UC_InOut.DoSle = "In"

        Form1.UCFormPanel(UC_InOut, Form1.Panel_Main)
        UC_InOut.lblTitle.Text = "အခြားဝင်ငွေ" ' UC_InOut.btnOut.Text
        UC_InOut.LoadIni()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnExcel.Click, lblExcel.Click
        Select Case Do_Dgv
            Case "Sale1"
                Exp_Excel(UCRpt_PS.Dgv_Sale)
            Case "Sale2"
                Exp_Excel(UCRpt_PS.Dgv_SaleBSelling)
            Case "Sale3"
                Exp_Excel(UCRpt_PS.Dgv_Sale2)
            Case "Sale4"
                Exp_Excel(UCRpt_PS.Dgv_Sale3)
            Case "Sale5"
                Exp_Excel(UCRpt_PS.Dgv_Sale4)
            Case "Purchase"
                Exp_Excel(UCRpt_PS.Dgv_Purchase)
            Case "Stock"
                Exp_Excel(UCRpt_PS.Dgv_Stock)

            Case "In", "Out"
                Exp_Excel(UCRptInOut.Dgv_InOut)

            Case "Balance"
                Exp_Excel(UCRptBalance.Dgv_Balance)
            Case "Profit"
                Exp_Excel(UCRptBalance.Dgv_Balance)
            Case "Supplier"
                Exp_Excel(UCSupCust.Dgv_Sup)
                Exp_Excel(UCSupCust.Dgv_Sup2)

            Case "Customer"
                Exp_Excel(UCSupCust.Dgv_Cust)
                Exp_Excel(UCSupCust.Dgv_Cust2)

            Case "SupplierAll", "CustomerAll"
                Exp_Excel(UCSupCust.Dgv_All)
        End Select

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnPrint.Click, lblPrint.Click
        If x_RptPrinter = "" Then
            MsgBox("Print ထုတ်ရန် printer name ရွေးချယ်ထားခြင်းမရှိပါ။")
            Exit Sub
        End If
        Dim PrtLabel As String = ""
        Select Case Do_Dgv
            Case "Sale1"
                PrtLabel = "အရောင်းစာရင်း (Type 1)"
                exam_DGV_1(UCRpt_PS.Dgv_Sale)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "Sale2"
                PrtLabel = "အရောင်းစာရင်း (Sorting)"
                exam_DGV_1(UCRpt_PS.Dgv_SaleBSelling)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
            Case "Sale3"
                PrtLabel = "အရောင်းစာရင်း (Type 2)"
                exam_DGV_1(UCRpt_PS.Dgv_Sale2)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "Sale4"
                PrtLabel = "အရောင်းစာရင်း (Type 3)"
                exam_DGV_1(UCRpt_PS.Dgv_Sale3)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "Sale5"
                PrtLabel = "အရောင်းစာရင်း (Type 4)"
                exam_DGV_1(UCRpt_PS.Dgv_Sale4)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "Purchase"
                PrtLabel = "အဝယ်စာရင်း"
                exam_DGV_1(UCRpt_PS.Dgv_Purchase)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "Stock"
                PrtLabel = "လက်ကျန်စာရင်း"
                exam_DGV_1(UCRpt_PS.Dgv_Stock)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                Exit Sub
            Case "In"
                PrtLabel = "အခြားဝင်ငွေ"
                exam_DGV_1(UCRptInOut.Dgv_InOut)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
            Case "Out"
                PrtLabel = "အသုံးစားရိတ်"
                exam_DGV_1(UCRptInOut.Dgv_InOut)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
            Case "Balance"
                PrtLabel = "စာရင်းချုပ်"
                exam_DGV_1(UCRptBalance.Dgv_Balance)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
            Case "Profit"
                PrtLabel = "အရှုံးအမြတ် " & UCRptBalance.lbl_Profit.Text
                exam_DGV_1(UCRptBalance.Dgv_Balance)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
            Case "Supplier"
                With FrmPrintLeftRight
                    .ShowDialog()
                    If .Left_print = 1 Or .Left_print = 3 Then
                        PrtLabel = "ကုန်သွင်းသူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပစ္စည်း စာရင်း)"
                        exam_DGV_1(UCSupCust.Dgv_Sup)
                        printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                    End If

                    If .Left_print = 2 Or .Left_print = 3 Then
                        PrtLabel = "ကုန်သွင်းသူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပေးငွေ စာရင်း)"
                        exam_DGV_1(UCSupCust.Dgv_Sup2)
                        printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                        Exit Sub
                    End If
                End With
                'Exp_Excel(UCSupCust.Dgv_Sup2)

            Case "Customer"
                With FrmPrintLeftRight
                    .ShowDialog()
                    If .Left_print = 1 Or .Left_print = 3 Then
                        PrtLabel = "ဝယ်သူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (ပစ္စည်းယူ စာရင်း)"
                        exam_DGV_1(UCSupCust.Dgv_Cust)
                        printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                    End If
                    If .Left_print = 2 Or .Left_print = 3 Then
                        'PrtLabel = "ဝယ်သူ စာရင်း (ငွေသွင်း)"
                        PrtLabel = "ဝယ်သူ အမည်၊ " & UCSupCust.Srh_Name.Text & " (သွင်းငွေ စာရင်း)"
                        exam_DGV_1(UCSupCust.Dgv_Cust2)
                        printbonus_1(PrtLabel & ", Date: " & LoginDate, True)
                    End If
                End With
                Exit Sub
                'Exp_Excel(UCSupCust.Dgv_Cust2)

            Case "SupplierAll", "CustomerAll"
                PrtLabel = "အသေးစိတ် အချက်အလက်"
                exam_DGV_1(UCSupCust.Dgv_All)
                printbonus_1(PrtLabel & ", Date: " & LoginDate, False)
                Exit Sub
        End Select
        'printbonus_1(PrtLabel & ", Date: " & LoginDate)
    End Sub
    Public Sub printbonus_1(ByVal Title_ As String, ByVal lp As Boolean)
        Try
            Dim printDoc As New PrintDocument()
            ' Set paper size (A4 dimensions in hundredths of an inch)
            Dim a As New PaperSize("A4", 827, 1169)
            a.PaperName = "A4" ' Replace with Paper_Kind if defined elsewhere
            Dim ps As New PageSettings()
            ps.PaperSize = a
            ps.Landscape = lp ' Paper_Lansc
            ps.Margins = New Margins(50, 50, 50, 50) ' Left, Right, Top, Bottom
            printDoc.DefaultPageSettings = ps
            printDoc.PrinterSettings.PrinterName = x_RptPrinter
            Dim dgvPrinter As New DataGridViewPrinter(DataGridView7, printDoc, Title_)
            'MyPrintPreviewDialog.Document = dgvPrinter.printDocument
            'AddHandler MyPrintPreviewDialog.PrintButtonClicked, Sub(s, args)
            '                                                        DoNewPrint(Title_, Plnscape)
            '                                                    End Sub
            'MyPrintPreviewDialog.ShowDialog()
            dgvPrinter.Print()
        Catch ex As Exception
            MessageBox.Show("Error while printing: " & ex.Message)
        End Try

    End Sub
    Private Sub DoNewPrint(ByVal mp As String, ByVal Plnscape As Boolean)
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

        Dim dgvPrinter As New DataGridViewPrinter(DataGridView7, printDoc, mp)
        AddHandler printDoc.BeginPrint, Sub(sender, e)
                                            dgvPrinter.ResetState()
                                        End Sub
        dgvPrinter.Print()
    End Sub

    'GridPrinter = Nothing
    'If GridPrinter Is Nothing Then
    '    GridPrinter = New DataGridPrinter(Me.DataGridView7)
    'End If
    'With GridPrinter
    '    .HeaderText = Title_ ' "ROOM ITEM(Light Food)"
    '    .HeaderHeightPercent = CInt(4)
    '    .FooterHeightPercent = CInt(4)
    '    .InterSectionSpacingPercent = CInt(1)
    '    .HeaderPen = New Pen(Color.Black)
    '    .FooterPen = New Pen(Color.Black)
    '    .GridPen = New Pen(Color.Black)
    '    'Page Setup
    '    Dim a As New System.Drawing.Printing.PaperSize("A4", 827, 1169)
    '    a.PaperName = Paper_Kind
    '    Dim ps As New PageSettings
    '    ps.PaperSize = a
    '    ps.Landscape = Paper_Lansc
    '    ps.Margins.Top = Paper_Top
    '    ps.Margins.Bottom = Paper_Bottom
    '    ps.Margins.Left = Paper_Left
    '    ps.Margins.Right = Paper_Right
    '    .PrintDocument.DefaultPageSettings = ps
    '    'End Page Set Up
    '    .PrintDocument.PrinterSettings.PrinterName = x_PrinterName
    'End With
    'With Me.PrintPreviewDialog1
    '    'PrintPreviewDialog1.window
    '    .Document = GridPrinter.PrintDocument
    '    If .ShowDialog = DialogResult.OK Then
    '        GridPrinter.Print()
    '    End If
    'End With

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
        'Dim dt As New DataTable
        'ReDim AlignBoday(Dgv.Columns.Count - 1)
        'For j As Integer = 0 To Dgv.Columns.Count - 1
        '    If Dgv.Columns(j).Visible = True Then
        '        dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        '        If Dgv.Columns(j).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight Then
        '            AlignBoday(j) = 1
        '        Else
        '            AlignBoday(j) = 0
        '        End If
        '    End If
        '    'If work_Std(j) = True Then dt.Columns.Add(Dgv.Columns(j).HeaderText, GetType(String))
        'Next

        'For i As Integer = 0 To Dgv.Rows.Count - 1
        '    Dim StRow As DataRow = dt.NewRow()
        '    Dim k As Integer = 0
        '    For j As Integer = 0 To Dgv.Columns.Count - 1
        '        If Dgv.Columns(j).Visible = True Then
        '            StRow(k) = Dgv.Rows(i).Cells(j).Value & " "
        '            k += 1
        '        End If
        '    Next
        '    dt.Rows.Add(StRow)
        'Next

        'With Me.DataGridView7
        '    .DataSource = dt
        '    Dim k As Integer = 0
        '    For j As Integer = 0 To Dgv.Columns.Count - 1
        '        If Dgv.Columns(j).Visible = True Then
        '            .Columns(k).Width = Dgv.Columns(j).Width
        '            k += 1
        '        End If
        '    Next
        'End With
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnPSetting.Click, lblPrintSetting.Click
        FrmPrintSetup.ShowDialog()
    End Sub

End Class
