Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing.Printing
Imports System.IO
Imports System.Runtime.InteropServices
Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print

Public Class FrmBarcodePrint
    Private JfyPtr As Double = 0
    Dim StatusA5 As Boolean
    Dim StatusA5Pn As Integer
#Region "Declaration"

    'Public dtReport As DataSet1.MySetDataTable = New DataSet1.MySetDataTable()
    'Public dtReport As DataSet1.MyS
    Dim Value As Integer = 0
    Dim RowStateStatus As Boolean = False
    Dim b As BarcodeLib.Barcode = New BarcodeLib.Barcode()
    Dim T As BarcodeLib.TYPE = BarcodeLib.TYPE.UNSPECIFIED

#End Region

#Region "Event"
    Private Sub LoadPrinter()
        cboBtPrinter.Items.Clear()
        cboBtPrinter.Items.Add("")

        cboPrinter.Items.Clear()
        cboPrinter.Items.Add("")
        For Each printer In System.Drawing.Printing.PrinterSettings.InstalledPrinters
            Dim St As String = (printer.ToString)
            cboPrinter.Items.Add(printer)
            cboBtPrinter.Items.Add(printer)
        Next
    End Sub

    Private Sub FrmPrint_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        Button2.BackgroundImage = My.Resources.sale_credit_sale
        Button9.BackgroundImage = My.Resources.sale_credit_sale
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        LoadPrinter()
        cboEncodeType.Text = "Code 93"
        T = BarcodeLib.TYPE.CODE39

        JfyPtr = ChangeNumber(Config_JustifyPrinter) '
        'ReadFromDLL("JustifyPrinter.dll"))
        txtCry.Text = JfyPtr

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf DeleteRItem))
        MenuStrip1.Hide()

        ReadUnit()
        cboBRow.SelectedIndex = 2
        '"C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw"
        Dim bLoc As String = Application.StartupPath & "\Sample2016A.btw"
        'Dim fileLoc As String = Application.StartupPath & "\BkRegConfig.ini"
        Dim fs As FileStream = Nothing
        If (File.Exists(bLoc)) Then
            txtBtLoc.Text = bLoc
        Else
            txtBtLoc.Text = ""
        End If

    End Sub
    Private Sub DeleteRItem()
        MenuStrip1.Hide()
        Try
            If dgvHeader.CurrentRow.Cells(0).Value.ToString <> "" Then
                Dim d2 As Integer = MessageBox.Show("Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    dgvHeader.Rows.Remove(dgvHeader.CurrentRow)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub dgvHeader_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvHeader.MouseClick
        Try
            Dim hitTestInfo As DataGridView.HitTestInfo
            Dim RIndex As Integer = dgvHeader.Rows.GetRowCount(DataGridViewElementStates.Displayed)
            Dim IndexRow As Integer
            If RIndex > 0 Then
                For i As Integer = 0 To RIndex - 1
                    IndexRow = dgvHeader.CurrentRow.Index
                Next
            End If
            If (e.Button = Windows.Forms.MouseButtons.Right) Then
                hitTestInfo = dgvHeader.HitTest(e.X, e.Y)
                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                    MenuStrip1.Location = New Point(e.X, e.Y + 10)
                    MenuStrip1.Show()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub


#End Region

#Region "Utilities Function"

    'Private Sub Fun_CreateDataTable(ByVal Total As Integer)
    '    Try
    '        Dim StrArray(Total) As String
    '        Dim StrName(Total) As String
    '        Dim StrItem(Total) As String
    '        Dim Count As Integer = dgvHeader.RowCount
    '        Dim RowIndex As Integer = 0
    '        For I As Integer = 0 To Count - 1
    '            If dgvHeader.Rows(I).Cells("Qty").Value <> Nothing And dgvHeader.Rows(I).Cells("Qty").Value <> 0 Then
    '                For J As Integer = 0 To dgvHeader.Rows(I).Cells("Qty").Value - 1
    '                    StrArray(RowIndex) = dgvHeader.Rows(I).Cells("Barcode").Value.ToString()
    '                    If (dgvHeader.Rows(I).Cells("OtherValue").Value <> Nothing) Then
    '                        StrName(RowIndex) = dgvHeader.Rows(I).Cells("OtherValue").Value.ToString()
    '                        StrItem(RowIndex) = dgvHeader.Rows(I).Cells("Column1").Value.ToString()
    '                    Else
    '                        StrName(RowIndex) = ""
    '                        StrItem(RowIndex) = ""
    '                    End If
    '                    RowIndex += 1
    '                Next
    '            End If
    '        Next

    '        dtReport.Clear()
    '        dtReport.Rows.Add()
    '        dtReport.Columns("No 9").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 8").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 7").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 6").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 5").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 4").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 3").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 2").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 1").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        Dim Column As Integer = 0
    '        Dim Column2 As Integer = 9
    '        Dim AIndex As Integer = 0
    '        Dim EncodeValue As String = ""
    '        For ArrCount As Integer = 0 To StrArray.Length - 1
    '            Select Case cboEncodeType.Text
    '                Case "Standard 2 of 5"
    '                    T = BarcodeLib.TYPE.Standard2of5
    '                Case "Code 39"
    '                    T = BarcodeLib.TYPE.CODE39
    '                Case "Code 39 Extended"
    '                    T = BarcodeLib.TYPE.CODE39Extended
    '                Case "Code 93"
    '                    T = BarcodeLib.TYPE.CODE93
    '                Case "UPC-A"
    '                    T = BarcodeLib.TYPE.UPCA
    '                Case "UPC-E"
    '                    T = BarcodeLib.TYPE.UPCE
    '                Case "UPC 2 Digit Ext."
    '                    T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_2DIGIT
    '                Case "EAN-13"
    '                    T = BarcodeLib.TYPE.EAN13
    '                Case "UPC 5 Digit Ext."
    '                    T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_5DIGIT
    '                Case "JAN-13"
    '                    T = BarcodeLib.TYPE.JAN13
    '                Case "PostNet"
    '                    T = BarcodeLib.TYPE.PostNet
    '                Case "Codabar"
    '                    T = BarcodeLib.TYPE.Codabar
    '                Case "Bookland/ISBN"
    '                    T = BarcodeLib.TYPE.BOOKLAND
    '                Case "Interleaved 2 of 5"
    '                    T = BarcodeLib.TYPE.Interleaved2of5
    '                Case "ITF-14"
    '                    T = BarcodeLib.TYPE.ITF14
    '                Case "EAN-8"
    '                    T = BarcodeLib.TYPE.EAN8
    '                Case "Code11"
    '                    T = BarcodeLib.TYPE.CODE11
    '                Case "Code128"
    '                    T = BarcodeLib.TYPE.CODE128
    '                Case "Code128 - A"
    '                    T = BarcodeLib.TYPE.CODE128A
    '                Case "Code128 - b"
    '                    T = BarcodeLib.TYPE.CODE128B
    '                Case "Code128 - C"
    '                    T = BarcodeLib.TYPE.CODE128C
    '                Case "LOGMARS"
    '                    T = BarcodeLib.TYPE.LOGMARS
    '                Case "MSI"
    '                    T = BarcodeLib.TYPE.MSI_Mod10
    '                Case "Telepen"
    '                    T = BarcodeLib.TYPE.TELEPEN
    '                Case "FIM"
    '                    T = BarcodeLib.TYPE.FIM
    '            End Select

    '            b.IncludeLabel = True ' chkGenerateLabel.Checked
    '            ' PicBarcode.
    '            PicBarcode.Image = b.Encode(T, StrArray(AIndex), 100, 30)
    '            dtReport.Rows(dtReport.Rows.Count - 1)(Column) = ImageToByte(PicBarcode.Image)
    '            dtReport.Rows(dtReport.Rows.Count - 1)(Column2) = StrName(AIndex)     'Insert Other Value
    '            Column = Column + 1
    '            Column2 = Column2 + 1
    '            If Column = 9 Then
    '                If StrArray.Length <> ArrCount Then
    '                    dtReport.Rows.Add()
    '                    Column = 0
    '                    Column2 = 9
    '                End If
    '            End If
    '            AIndex = AIndex + 1

    '        Next


    '        dgvDetail.DataSource = dtReport
    '        dgvDetail.Columns("No 10").Visible = True
    '        dgvDetail.Columns("No 11").Visible = True
    '        dgvDetail.Columns("No 12").Visible = True
    '        dgvDetail.Columns("No 13").Visible = True
    '        dgvDetail.Columns("No 14").Visible = True
    '        dgvDetail.Columns("No 15").Visible = True
    '        dgvDetail.Columns("No 16").Visible = True
    '        dgvDetail.Columns("No 17").Visible = True
    '        dgvDetail.Columns("No 18").Visible = True
    '        dgvDetail.RowTemplate.Height = 30 + 20
    '        dgvDetail.Columns("No 1").Width = 100 + 20
    '        dgvDetail.Columns("No 2").Width = 100 + 20
    '        dgvDetail.Columns("No 3").Width = 100 + 20
    '        dgvDetail.Columns("No 4").Width = 100 + 20
    '        dgvDetail.Columns("No 5").Width = 100 + 20
    '        dgvDetail.Columns("No 6").Width = 100 + 20
    '        dgvDetail.Columns("No 7").Width = 100 + 20
    '        dgvDetail.Columns("No 8").Width = 100 + 20
    '        dgvDetail.Columns("No 9").Width = 100 + 20

    '        If ((StrArray.Length Mod 9) = 0) Then
    '            dgvDetail.Rows.RemoveAt(dgvDetail.Rows.Count - 1)

    '        End If


    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message & ", (Click Print Button to Print Barcode)!!!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Public Function ImageToByte(ByVal img As Image) As Byte()
        Dim imgStream As MemoryStream = New MemoryStream()
        img.Save(imgStream, System.Drawing.Imaging.ImageFormat.Png)
        imgStream.Close()
        Dim byteArray As Byte() = imgStream.ToArray()
        imgStream.Dispose()
        Return byteArray
    End Function

#End Region

    Private Sub cboEncodeType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEncodeType.SelectedIndexChanged
        Select Case cboEncodeType.Text

            Case "Code 39"
                T = BarcodeLib.TYPE.CODE39
            Case "Code 39 Extended"
                T = BarcodeLib.TYPE.CODE39Extended
            Case "Code 93"
                T = BarcodeLib.TYPE.CODE93
            Case "JAN-13"
                T = BarcodeLib.TYPE.JAN13
            Case "PostNet"
                T = BarcodeLib.TYPE.PostNet
            Case "Codabar"
                T = BarcodeLib.TYPE.Codabar
            Case "Bookland/ISBN"
                T = BarcodeLib.TYPE.BOOKLAND
            Case "Interleaved 2 of 5"
                T = BarcodeLib.TYPE.Interleaved2of5
            Case "ITF-14"
                T = BarcodeLib.TYPE.ITF14
            Case "EAN-8"
                T = BarcodeLib.TYPE.EAN8
            Case "Code11"
                T = BarcodeLib.TYPE.CODE11
            Case "Code128"
                T = BarcodeLib.TYPE.CODE128
            Case "Code128 - A"
                T = BarcodeLib.TYPE.CODE128A
            Case "Code128 - b"
                T = BarcodeLib.TYPE.CODE128B
            Case "Code128 - C"
                T = BarcodeLib.TYPE.CODE128C
            Case "LOGMARS"
                T = BarcodeLib.TYPE.LOGMARS
            Case "MSI"
                T = BarcodeLib.TYPE.MSI_Mod10
            Case "Telepen"
                T = BarcodeLib.TYPE.TELEPEN
            Case "FIM"
                T = BarcodeLib.TYPE.FIM
        End Select
    End Sub
    Private Sub ToPrintBouchar(ByVal rowc As Integer)
        Dim a As New PaperSize("A4 (210 x 148 mm)", 827, 1169) '827 299
        a.Width = 827
        a.Height = 1169
        Dim ps As New PageSettings
        ps.PaperSize = a
        ps.Landscape = False
        ps.Margins.Top = 0
        ps.Margins.Bottom = 0
        ps.Margins.Left = 0
        ps.Margins.Right = 0
        PrintDocument1.DefaultPageSettings = ps
        PrintDocument1.PrinterSettings.PrinterName = cboPrinter.Text ' "Xprinter XP-D4601B"

        StatusA5 = False
        rowc = DataGridView1.RowCount - 2
        Dim lop As Integer = 1
        If rowc > (70) Then
            lop = (rowc \ (70))
            If rowc Mod (70) <> 0 Then
                lop = lop + 1
            End If
        End If
        StatusA5Pn = 0
        For i As Integer = 0 To lop - 1
            If i = lop - 1 Then StatusA5 = True
            StatusA5Pn = i * (70)
            PrintPreviewDialog1.Document = PrintDocument1
            PrintPreviewDialog1.WindowState = FormWindowState.Maximized
            PrintPreviewDialog1.ShowDialog()
        Next
    End Sub
    Private Function GetRoc() As Integer
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then
            For Row As Integer = 0 To dgvHeader.RowCount - 1
                Total += dgvHeader.Rows(Row).Cells("Qty").Value
            Next
        End If
        Return ((Total - 1) / 5) + 1
    End Function
#Region "A4"
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim CountLabel As Integer = 0
        Dim Xx As Double = 0
        Dim Yy As Double = 15 - 3

        Dim Count As Integer
        If StatusA5 = True Then
            Count = DataGridView1.RowCount '- 1
        Else
            Count = StatusA5Pn + (71)
        End If

        '     Total = Total - 1
        Dim StrArray(Count - 2) As String
        Dim StrName(Count - 2) As String
        Dim StrItem(Count - 2) As String
        Dim RowIndex As Integer = 0
        For i As Integer = 1 + StatusA5Pn To Count - 1
            'For I As Integer = 0 To Count - 2
            If DataGridView1.Rows(i - 1).Cells(1).Value.ToString <> Nothing And DataGridView1.Rows(i - 1).Cells(1).Value <> 0 Then
                StrArray(RowIndex) = DataGridView1.Rows(i - 1).Cells(0).Value.ToString()
                If (DataGridView1.Rows(i - 1).Cells(2).Value.ToString <> "") Then
                    StrName(RowIndex) = DataGridView1.Rows(i - 1).Cells(2).Value.ToString()
                    StrItem(RowIndex) = DataGridView1.Rows(i - 1).Cells(3).Value.ToString()
                Else
                    StrName(RowIndex) = ""
                    StrItem(RowIndex) = ""
                End If
                RowIndex += 1
                '    Next
            End If
        Next
        Dim AIndex As Integer = 0
        Dim EncodeValue As String = ""
        For ArrCount As Integer = 0 To Count - 2 'StrArray.Length - 1
            If StrArray(AIndex) <> Nothing Then
                Select Case cboEncodeType.Text
                    Case "Standard 2 of 5"
                        T = BarcodeLib.TYPE.Standard2of5
                    Case "Code 39"
                        T = BarcodeLib.TYPE.CODE39
                    Case "Code 39 Extended"
                        T = BarcodeLib.TYPE.CODE39Extended
                    Case "Code 93"
                        T = BarcodeLib.TYPE.CODE93
                    Case "UPC-A"
                        T = BarcodeLib.TYPE.UPCA
                    Case "UPC-E"
                        T = BarcodeLib.TYPE.UPCE
                    Case "UPC 2 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_2DIGIT
                    Case "EAN-13"
                        T = BarcodeLib.TYPE.EAN13
                    Case "UPC 5 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_5DIGIT
                    Case "JAN-13"
                        T = BarcodeLib.TYPE.JAN13
                    Case "PostNet"
                        T = BarcodeLib.TYPE.PostNet
                    Case "Codabar"
                        T = BarcodeLib.TYPE.Codabar
                    Case "Bookland/ISBN"
                        T = BarcodeLib.TYPE.BOOKLAND
                    Case "Interleaved 2 of 5"
                        T = BarcodeLib.TYPE.Interleaved2of5
                    Case "ITF-14"
                        T = BarcodeLib.TYPE.ITF14
                    Case "EAN-8"
                        T = BarcodeLib.TYPE.EAN8
                    Case "Code11"
                        T = BarcodeLib.TYPE.CODE11
                    Case "Code128"
                        T = BarcodeLib.TYPE.CODE128
                    Case "Code128 - A"
                        T = BarcodeLib.TYPE.CODE128A
                    Case "Code128 - b"
                        T = BarcodeLib.TYPE.CODE128B
                    Case "Code128 - C"
                        T = BarcodeLib.TYPE.CODE128C
                    Case "LOGMARS"
                        T = BarcodeLib.TYPE.LOGMARS
                    Case "MSI"
                        T = BarcodeLib.TYPE.MSI_Mod10
                    Case "Telepen"
                        T = BarcodeLib.TYPE.TELEPEN
                    Case "FIM"
                        T = BarcodeLib.TYPE.FIM
                End Select
                b.IncludeLabel = False
                PicBarcode.Image = b.Encode(T, StrArray(AIndex), 153, 15) '30
                If (CountLabel Mod 5) = 0 Then
                    Xx = 15
                    If CountLabel >= 5 Then Yy = Yy + 75 + 8
                Else
                    If CountLabel = 0 Then
                        Xx = 15
                    Else
                        Xx = Xx + 153 + 9
                    End If
                End If
                '= New Font("Pyidaungsu", 8, FontStyle.Bold)
                e.Graphics.DrawString("Price: " & StrName(AIndex), New Font("Pyidaungsu", 9, FontStyle.Bold), Brushes.Black, Xx - 15 + JfyPtr, Yy - 15) 'StrArray
                e.Graphics.DrawString(StrItem(AIndex), New Font("Pyidaungsu", 9, FontStyle.Regular), Brushes.Black, Xx - 15 + JfyPtr, Yy - 3)
                e.Graphics.DrawString(StrArray(AIndex), New Font("Pyidaungsu", 9, FontStyle.Bold), Brushes.Black, Xx - 15 + JfyPtr, Yy + 26)
                CountLabel = CountLabel + 1
                Dim Ximg As Integer = (PicBarcode.Image.Width / 2) + CInt(Xx)
                e.Graphics.DrawImage(PicBarcode.Image, (CInt(Xx + JfyPtr) - 25), CInt(Yy) + 15) '+ 15)
                AIndex = AIndex + 1
            End If
        Next
    End Sub
#End Region
    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        JfyPtr = ChangeNumber(txtCry.Text)
        Config_JustifyPrinter = JfyPtr
        ConfigUpdate()
        MsgBox("Update Complete")
    End Sub

    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        Select Case e.KeyData
            Case Keys.Enter

                Dim dt As DataTable
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("txtBarcode") = txtBarcode.Text
                jsonObject("LoginStore") = LoginStore
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_2("Purchase/GetBarcodePrint_StockData", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    dt = Nothing
                End If
                If dt.Rows().Count > 0 Then
                    txtName.Text = dt.Rows(0).Item("StockName").ToString
                    txtQty.Text = dt.Rows(0).Item("Qty").ToString
                    txtPrice.Text = dt.Rows(0).Item("SPrice1").ToString
                Else
                    txtName.Text = ""
                    txtQty.Text = ""
                    txtPrice.Text = ""
                    txtBarcode.Text = ""
                End If
        End Select
    End Sub
    Private Sub ADD_DGV()
        Dim j As Integer = dgvHeader.RowCount - 1
        dgvHeader.Rows.Add()
        dgvHeader.Rows(j).Cells(0).Value = txtBarcode.Text
        dgvHeader.Rows(j).Cells(1).Value = ChangeNumber(txtQty.Text)
        dgvHeader.Rows(j).Cells(2).Value = txtPrice.Text
        dgvHeader.Rows(j).Cells(3).Value = txtName.Text
    End Sub

    Private Sub ADD_DGV_Qty(ByVal Qt As Integer, ByVal BCode As String, ByVal Prc As String, ByVal BName As String)
        Dim j As Integer = DataGridView1.RowCount - 1
        For i As Integer = 1 To Qt '- 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(j).Cells(0).Value = BCode ' txtBarcode.Text
            DataGridView1.Rows(j).Cells(1).Value = 1 ' ChangeNumber(txtQty.Text)
            DataGridView1.Rows(j).Cells(2).Value = Prc ' txtPrice.Text
            DataGridView1.Rows(j).Cells(3).Value = BName ' txtName.Text
            j += 1
        Next
    End Sub

    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If ChangeNumber(txtQty.Text) > 0 Then
                    ADD_DGV()
                    txtName.Text = ""
                    txtQty.Text = ""
                    txtPrice.Text = ""
                    txtBarcode.Text = ""
                    txtBarcode.Focus()
                Else
                    MsgBox("Fill Qty!")
                End If
        End Select
    End Sub

    Private Sub ToPrintBoucharXP(ByVal rowc As Integer)
        Dim J_Price As Integer = 0
        If chkPrice.Checked = False Then J_Price = 10
        PicBarcode.Width = bC_bWidth - 6
        PicBarcode.Height = bC_bHeight - 50 + J_Price

        Dim Add_row As Integer = 0
        Dim m_row As Integer = rowc Mod bC_NumRwBcode
        If m_row = 1 Then Add_row = 1
        Dim P_hei As Double = (CInt(rowc / bC_NumRwBcode) + Add_row) * (bC_bHeight + bC_vMrgn) ' 83.3

        Dim P_height As Double = P_hei '- 7.87
        Dim a As New PaperSize("A4 (210 x 148 mm)", bC_LblPWidth, P_height) '827 299
        a.Width = bC_LblPWidth
        a.Height = P_height
        Dim ps As New PageSettings
        ps.PaperSize = a
        ps.Landscape = False
        ps.Margins.Top = 0
        ps.Margins.Bottom = 0
        ps.Margins.Left = 0
        ps.Margins.Right = 0
        PrintDocument2.DefaultPageSettings = ps
        PrintDocument2.PrinterSettings.PrinterName = cboPrinter.Text ' "Xprinter XP-D4601B"
        'PrintDocument2.Print()

        PrintPreviewDialog2.Document = PrintDocument2
        PrintPreviewDialog2.WindowState = FormWindowState.Maximized
        PrintPreviewDialog2.ShowDialog()
        dgvHeader.Rows.Clear()
        DataGridView1.Rows.Clear()
    End Sub
    Private Sub PrintDocument2_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument2.PrintPage

        Dim CountLabel As Integer = 0
        Dim Xx As Double = 0
        Dim Yy As Double = bC_tMrgn '15

        Dim Count As Integer = DataGridView1.RowCount ' ((DataGridView1.RowCount / 3) + 1)

        Dim StrArray(Count - 2) As String
        Dim StrName(Count - 2) As String
        Dim StrItem(Count - 2) As String

        Dim RowIndex As Integer = 0
        For i As Integer = 1 To Count - 1
            If DataGridView1.Rows(i - 1).Cells(1).Value.ToString <> Nothing And DataGridView1.Rows(i - 1).Cells(1).Value <> 0 Then
                StrArray(RowIndex) = DataGridView1.Rows(i - 1).Cells(0).Value.ToString()
                If (DataGridView1.Rows(i - 1).Cells(2).Value.ToString <> "") Then
                    StrName(RowIndex) = DataGridView1.Rows(i - 1).Cells(2).Value.ToString()
                    StrItem(RowIndex) = DataGridView1.Rows(i - 1).Cells(3).Value.ToString()
                Else
                    StrName(RowIndex) = ""
                    StrItem(RowIndex) = ""
                End If
                RowIndex += 1
            End If
        Next
        Dim AIndex As Integer = 0
        Dim EncodeValue As String = ""
        For ArrCount As Integer = 0 To Count - 2
            If StrArray(AIndex) <> Nothing Then
                Select Case cboEncodeType.Text
                    Case "Standard 2 of 5"
                        T = BarcodeLib.TYPE.Standard2of5
                    Case "Code 39"
                        T = BarcodeLib.TYPE.CODE39
                    Case "Code 39 Extended"
                        T = BarcodeLib.TYPE.CODE39Extended
                    Case "Code 93"
                        T = BarcodeLib.TYPE.CODE93
                    Case "UPC-A"
                        T = BarcodeLib.TYPE.UPCA
                    Case "UPC-E"
                        T = BarcodeLib.TYPE.UPCE
                    Case "UPC 2 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_2DIGIT
                    Case "EAN-13"
                        T = BarcodeLib.TYPE.EAN13
                    Case "UPC 5 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_5DIGIT
                    Case "JAN-13"
                        T = BarcodeLib.TYPE.JAN13
                    Case "PostNet"
                        T = BarcodeLib.TYPE.PostNet
                    Case "Codabar"
                        T = BarcodeLib.TYPE.Codabar
                    Case "Bookland/ISBN"
                        T = BarcodeLib.TYPE.BOOKLAND
                    Case "Interleaved 2 of 5"
                        T = BarcodeLib.TYPE.Interleaved2of5
                    Case "ITF-14"
                        T = BarcodeLib.TYPE.ITF14
                    Case "EAN-8"
                        T = BarcodeLib.TYPE.EAN8
                    Case "Code11"
                        T = BarcodeLib.TYPE.CODE11
                    Case "Code128"
                        T = BarcodeLib.TYPE.CODE128
                    Case "Code128 - A"
                        T = BarcodeLib.TYPE.CODE128A
                    Case "Code128 - b"
                        T = BarcodeLib.TYPE.CODE128B
                    Case "Code128 - C"
                        T = BarcodeLib.TYPE.CODE128C
                    Case "LOGMARS"
                        T = BarcodeLib.TYPE.LOGMARS
                    Case "MSI"
                        T = BarcodeLib.TYPE.MSI_Mod10
                    Case "Telepen"
                        T = BarcodeLib.TYPE.TELEPEN
                    Case "FIM"
                        T = BarcodeLib.TYPE.FIM
                End Select
                b.IncludeLabel = False

                Dim J_Price As Integer = 0
                If chkPrice.Checked = False Then J_Price = 10
                PicBarcode.BackgroundImage = b.Encode(T, StrArray(AIndex), bC_bWidth - 6, bC_bHeight - 50 + J_Price) '25) '30
                If (CountLabel Mod bC_NumRwBcode) = 0 Then
                    Xx = bC_lMrgn
                    If CountLabel >= bC_NumRwBcode Then
                        Yy = Yy + bC_bHeight + bC_vMrgn
                        'e.Graphics.DrawLine(Pens.Black, 0, CInt(Yy + bC_bHeight), Xp_w, CInt(Yy + bC_bHeight))
                        'e.Graphics.DrawLine(Pens.Black, 0, CInt(Yy + bC_bHeight + bC_vMrgn), Xp_w, CInt(Yy + bC_bHeight + bC_vMrgn))
                    End If
                Else
                    If CountLabel = 0 Then
                        Xx = bC_lMrgn
                    Else
                        Xx = Xx + bC_bWidth + bC_hMrgn
                    End If
                End If
                If chkPrice.Checked = True Then
                    e.Graphics.DrawString("Price: " & StrName(AIndex), New Font("Pyidaungsu", 8, FontStyle.Bold), Brushes.Black, Xx, Yy) 'StrArray
                End If
                e.Graphics.DrawString(StrItem(AIndex), New Font("Pyidaungsu", 8, FontStyle.Regular), Brushes.Black, Xx, Yy + 10 - J_Price)
                CountLabel = CountLabel + 1
                e.Graphics.DrawImage(PicBarcode.BackgroundImage, (CInt(Xx) + 2), CInt(Yy) + 25 - J_Price, CInt(bC_bWidth) - 6, CInt(bC_bHeight) - 50 + J_Price)
                e.Graphics.DrawString(StrArray(AIndex), New Font("Pyidaungsu", 8, FontStyle.Bold), Brushes.Black, Xx, Yy + 50)
                AIndex = AIndex + 1
            End If
        Next
    End Sub
    Private Function GetRocXp() As Integer
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then

            For Row As Integer = 0 To dgvHeader.RowCount - 1
                Total += dgvHeader.Rows(Row).Cells("Qty").Value
            Next
        End If
        Return Total
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If cboPrinter.Text = "" Then
            MsgBox("Select printer name!")
            Exit Sub
        End If
        bC_LblPWidth = ChangeNumber(txtPWidth.Text)
        bC_NumRwBcode = ChangeNumber(txtNumBcode.Text)
        bC_bWidth = ChangeNumber(txtBWidth.Text)
        bC_bHeight = ChangeNumber(txtBHeight.Text)
        bC_tMrgn = ChangeNumber(txtPTopMgrn.Text)
        bC_lMrgn = ChangeNumber(txtPLMgrn.Text)
        bC_hMrgn = ChangeNumber(txtHSpc.Text)
        bC_vMrgn = ChangeNumber(txtVSpc.Text)

        DataGridView1.Rows.Clear()
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then
            For Row As Integer = 0 To dgvHeader.RowCount - 2
                ADD_DGV_Qty(ChangeNumber(dgvHeader.Rows(Row).Cells("Qty").Value.ToString), dgvHeader.Rows(Row).Cells(0).Value.ToString, dgvHeader.Rows(Row).Cells(2).Value.ToString, dgvHeader.Rows(Row).Cells(3).Value.ToString)
            Next
        End If
        ToPrintBoucharXP(GetRocXp())
        dgvHeader.Rows.Clear()
        DataGridView1.Rows.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboPrinter.Text = "" Then
            MsgBox("Select printer name!")
            Exit Sub
        End If
        DataGridView1.Rows.Clear()
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then
            For Row As Integer = 0 To dgvHeader.RowCount - 2
                ADD_DGV_Qty(ChangeNumber(dgvHeader.Rows(Row).Cells("Qty").Value.ToString), dgvHeader.Rows(Row).Cells(0).Value.ToString, dgvHeader.Rows(Row).Cells(2).Value.ToString, dgvHeader.Rows(Row).Cells(3).Value.ToString)
            Next
        End If
        ToPrintBouchar(GetRoc())
        dgvHeader.Rows.Clear()
        DataGridView1.Rows.Clear()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        Me.dgvHeader.Rows.Clear()
        'dtReport.Clear()
        PicBarcode.Image = Nothing
        cboEncodeType.Text = "Code 39"
        b.ForeColor = Color.Black
        b.BackColor = Color.White
        dgvDetail.DataSource = Nothing ' dtReport
        T = BarcodeLib.TYPE.CODE39
    End Sub

    Private Sub ReadUnit()
        txtPWidth.Text = bC_LblPWidth
        txtNumBcode.Text = bC_NumRwBcode
        txtBWidth.Text = bC_bWidth
        txtBHeight.Text = bC_bHeight
        txtPTopMgrn.Text = bC_tMrgn
        txtPLMgrn.Text = bC_lMrgn
        txtHSpc.Text = bC_hMrgn
        txtVSpc.Text = bC_vMrgn

        txtBbWidth.Text = bT_bWidth
        txtMaxBc.Text = bT_MxBc
    End Sub

    Private Sub FrmBarcodePrint_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        bC_LblPWidth = ChangeNumber(txtPWidth.Text)
        bC_NumRwBcode = ChangeNumber(txtNumBcode.Text)
        bC_bWidth = ChangeNumber(txtBWidth.Text)
        bC_bHeight = ChangeNumber(txtBHeight.Text)
        bC_tMrgn = ChangeNumber(txtPTopMgrn.Text)
        bC_lMrgn = ChangeNumber(txtPLMgrn.Text)
        bC_hMrgn = ChangeNumber(txtHSpc.Text)
        bC_vMrgn = ChangeNumber(txtVSpc.Text)
        bT_bWidth = ChangeNumber(txtBbWidth.Text)
        bT_MxBc = ChangeNumber(txtMaxBc.Text)
        ConfigUpdate()
    End Sub
    Private Function MeasureStringLgn(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font) As String
        If StrSize <= 0 Then
            Return ""
        End If
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
        Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        Dim g As Graphics = txtBbWidth.CreateGraphics()
        stringSize = g.MeasureString(Str, stringFont, stringWidth)
        If stringSize.Width <= StrSize Then
            Return Str
        Else
            While stringSize.Width > StrSize
                strNew = Mid(Str, 1, Str.Count - gk)
                stringSize = g.MeasureString(strNew, stringFont, stringWidth)
                gk += 1
            End While
        End If
        Return strNew
    End Function
    Private Sub Prt_Bartender()
        Try
            If dgvHeader.Rows.Count > 1 Then
                Dim BRow As Integer = ChangeNumber(cboBRow.Text)
                Using btEngine As New Engine(True)
                    btEngine.Start()
                    Dim btFormat As LabelFormatDocument = btEngine.Documents.Open(txtBtLoc.Text) '"C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw")
                    Dim messages As Messages = Nothing
                    Dim messageString As String = ""
                    Dim result As Result
                    If cboBtPrinter.SelectedItem IsNot Nothing Then
                        btFormat.PrintSetup.PrinterName = cboBtPrinter.SelectedItem.ToString()
                    End If
                    'btFormat.PrintSetup.IdenticalCopiesOfLabel = 3
                    Dim RowIndex As Integer = 0
                    For i As Integer = 0 To dgvHeader.RowCount - 2
                        If dgvHeader.Rows(i).Cells(1).Value.ToString <> Nothing And dgvHeader.Rows(i).Cells(1).Value > 0 Then
                            With dgvHeader.Rows(i)
                                Dim bCode As String = .Cells(0).Value
                                If bCode.Count <= 9 Then
                                    Dim StkName As String = MeasureStringLgn(.Cells(3).Value.ToString, bT_bWidth - 20, Ft9)
                                    btFormat.SubStrings("BCode").Value = bCode '.Cells(0).Value
                                    If chkPrice.Checked = True Then
                                        btFormat.SubStrings("Price").Value = "Price: " & .Cells(2).Value
                                    Else
                                        btFormat.SubStrings("Price").Value = ""
                                    End If
                                    btFormat.SubStrings("StkName").Value = StkName ' .Cells(3).Value
                                    Dim tpQty As Integer = ChangeNumber(.Cells(1).Value.ToString)
                                    If ChkBtLabel.Checked = True And BRow > 1 Then
                                        Dim ad_2 As Integer = tpQty Mod BRow '3
                                        Select Case ad_2
                                            Case 1
                                                tpQty += 2
                                            Case 2
                                                tpQty += 1
                                        End Select
                                        btFormat.PrintSetup.IdenticalCopiesOfLabel = tpQty
                                    Else
                                        btFormat.PrintSetup.IdenticalCopiesOfLabel = tpQty
                                    End If

                                    result = btFormat.Print("PrintJob1")
                                End If
                            End With
                        End If
                    Next
                    btFormat.Close(SaveOptions.DoNotSaveChanges)
                    btEngine.Stop(SaveOptions.SaveChanges)
                End Using
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboBtPrinter.Text = "" Then
            MsgBox("Select Printer!")
            Exit Sub
        End If
        If txtBtLoc.Text = "" Then
            MsgBox("Select Tamplate!")
            Exit Sub
        End If

        bT_bWidth = ChangeNumber(txtBbWidth.Text)
        bT_MxBc = ChangeNumber(txtMaxBc.Text)
        If bT_MxBc < 1 Then
            MsgBox("Invalid Max Barcode Character!")
            Exit Sub
        End If
        Dim fs As FileStream = Nothing
        If (File.Exists(txtBtLoc.Text)) Then

        Else
            MsgBox("Invalid Tamplate path!")
            Exit Sub
        End If

        Prt_Bartender()
        dgvHeader.Rows.Clear()
        DataGridView1.Rows.Clear()
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        OpenFileDialog1.Filter = "Bartender files(*.btw)|*.btw"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            txtBtLoc.Text = OpenFileDialog1.FileName.ToString
        End If
    End Sub

    Private Sub GroupBox8_Enter(sender As Object, e As EventArgs) Handles GroupBox8.Enter

    End Sub
End Class
