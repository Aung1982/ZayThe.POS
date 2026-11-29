Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms

Public Class DataGridViewPrinter
    Private dgv As DataGridView
    Public printDocument As PrintDocument
    Private rowIndex As Integer
    Private pageWidth As Integer
    Private pageHeight As Integer
    Private leftMargin As Integer
    Private topMargin As Integer
    Private rowHeight As Integer
    Private title As String
    Private pageNo As Integer

    Public Sub New(dataGridView As DataGridView, printDoc As PrintDocument, title_ As String)
        dgv = dataGridView
        printDocument = printDoc
        title = title_
        pageNo = 1
        rowIndex = 0

        ' Handle events
        AddHandler printDocument.PrintPage, AddressOf PrintPageHandler
    End Sub

    ' This MUST be called in BeginPrint before preview or actual print
    Public Sub ResetState()
        rowIndex = 0
        pageNo = 1
    End Sub

    Public Sub Print()
        ResetState() ' Ensure safety if BeginPrint not handled outside
        printDocument.Print()
    End Sub
    Private Sub PrintPageHandler(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim font As New Font("Pyidaungsu", 9, FontStyle.Regular)

        ' Text formats
        Dim sfLeft As New StringFormat() With {
        .Alignment = StringAlignment.Near,
        .LineAlignment = StringAlignment.Center,
        .Trimming = StringTrimming.Word,
        .FormatFlags = StringFormatFlags.LineLimit
    }

        Dim sfRight As New StringFormat() With {
        .Alignment = StringAlignment.Far,
        .LineAlignment = StringAlignment.Center,
        .Trimming = StringTrimming.Word,
        .FormatFlags = StringFormatFlags.LineLimit
    }

        ' Page setup
        Dim columnWidths As New List(Of Integer)()
        leftMargin = e.MarginBounds.Left
        topMargin = e.MarginBounds.Top
        pageWidth = e.MarginBounds.Width
        pageHeight = e.MarginBounds.Height

        ' Calculate column widths
        Dim totalWidth As Integer = dgv.Columns.Cast(Of DataGridViewColumn).Sum(Function(c) c.Width)
        For Each col As DataGridViewColumn In dgv.Columns
            columnWidths.Add((col.Width / totalWidth) * pageWidth)
        Next

        ' Draw page title
        g.DrawString(title & ", Date: " & DateTime.Now.ToString("MM/dd/yyyy") & ", Page No. " & pageNo, font, Brushes.Black, leftMargin, topMargin)

        ' Draw column headers
        Dim xPos As Integer = leftMargin
        Dim yPos As Integer = topMargin + 30 ' space for title
        rowHeight = 30

        For i As Integer = 0 To dgv.Columns.Count - 1
            Dim textSize As SizeF = g.MeasureString(dgv.Columns(i).HeaderText, font, columnWidths(i))
            rowHeight = Math.Max(rowHeight, CInt(textSize.Height) + 8)
        Next

        For i As Integer = 0 To dgv.Columns.Count - 1
            g.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidths(i), rowHeight)
            g.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(i), rowHeight)
            g.DrawString(dgv.Columns(i).HeaderText & " ", font, Brushes.Black, New RectangleF(xPos, yPos, columnWidths(i), rowHeight), sfLeft)
            xPos += columnWidths(i)
        Next

        yPos += rowHeight

        ' Flag to avoid blank first page
        Dim isFirstDataRowOnPage As Boolean = True

        ' Draw data rows
        While rowIndex < dgv.Rows.Count
            Dim row As DataGridViewRow = dgv.Rows(rowIndex)
            xPos = leftMargin
            rowHeight = 30

            For i As Integer = 0 To dgv.Columns.Count - 1
                Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
                Dim textSize As SizeF = g.MeasureString(cellValue, font, columnWidths(i))
                rowHeight = Math.Max(rowHeight, CInt(textSize.Height) + 8)
            Next

            ' Only trigger page break AFTER printing at least one row per page
            If Not isFirstDataRowOnPage AndAlso yPos + rowHeight > e.MarginBounds.Bottom Then
                e.HasMorePages = True
                pageNo += 1
                Return
            End If

            ' Print row
            For i As Integer = 0 To dgv.Columns.Count - 1
                Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
                Dim format As StringFormat = If(dgv.Columns(i).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight, sfRight, sfLeft)

                ' Example: if you want to apply your Tp() format:
                ' If format is sfRight Then cellValue = Tp(cellValue)

                g.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(i), rowHeight)
                g.DrawString(cellValue & " ", font, Brushes.Black, New RectangleF(xPos, yPos, columnWidths(i), rowHeight), format)
                xPos += columnWidths(i)
            Next

            yPos += rowHeight
            rowIndex += 1
            isFirstDataRowOnPage = False
        End While

        e.HasMorePages = False
    End Sub

    'Private Sub PrintPageHandler(sender As Object, e As PrintPageEventArgs)
    '    Dim g As Graphics = e.Graphics
    '    Dim font As New Font("Pyidaungsu", 9, FontStyle.Regular)

    '    ' Text alignment formats
    '    Dim sfLeft As New StringFormat() With {
    '        .Alignment = StringAlignment.Near,
    '        .LineAlignment = StringAlignment.Center,
    '        .Trimming = StringTrimming.Word,
    '        .FormatFlags = StringFormatFlags.LineLimit
    '    }

    '    Dim sfRight As New StringFormat() With {
    '        .Alignment = StringAlignment.Far,
    '        .LineAlignment = StringAlignment.Center,
    '        .Trimming = StringTrimming.Word,
    '        .FormatFlags = StringFormatFlags.LineLimit
    '    }

    '    ' Page setup
    '    Dim columnWidths As New List(Of Integer)()
    '    leftMargin = e.MarginBounds.Left
    '    topMargin = e.MarginBounds.Top
    '    pageWidth = e.MarginBounds.Width
    '    pageHeight = e.MarginBounds.Height

    '    ' Calculate column widths based on DataGridView proportions
    '    Dim totalWidth As Integer = dgv.Columns.Cast(Of DataGridViewColumn).Sum(Function(c) c.Width)
    '    For Each col As DataGridViewColumn In dgv.Columns
    '        columnWidths.Add((col.Width / totalWidth) * pageWidth)
    '    Next

    '    ' Page title
    '    g.DrawString(title & ", Page No. " & pageNo, font, Brushes.Black, leftMargin, topMargin)

    '    ' Draw column headers
    '    Dim xPos As Integer = leftMargin
    '    Dim yPos As Integer = topMargin + 25
    '    rowHeight = 30
    '    For i As Integer = 0 To dgv.Columns.Count - 1
    '        Dim textSize As SizeF = g.MeasureString(dgv.Columns(i).HeaderText, font, columnWidths(i))
    '        rowHeight = Math.Max(rowHeight, CInt(textSize.Height) + 5)
    '    Next
    '    For i As Integer = 0 To dgv.Columns.Count - 1
    '        g.FillRectangle(Brushes.LightGray, xPos, yPos, columnWidths(i), rowHeight)
    '        g.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(i), rowHeight)
    '        g.DrawString(dgv.Columns(i).HeaderText & " ", font, Brushes.Black, New RectangleF(xPos, yPos, columnWidths(i), rowHeight), sfLeft)
    '        xPos += columnWidths(i)
    '    Next
    '    yPos += rowHeight

    '    ' Draw data rows
    '    While rowIndex < dgv.Rows.Count
    '        Dim row As DataGridViewRow = dgv.Rows(rowIndex)
    '        xPos = leftMargin
    '        rowHeight = 30

    '        For i As Integer = 0 To dgv.Columns.Count - 1
    '            Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
    '            Dim textSize As SizeF = g.MeasureString(cellValue, font, columnWidths(i))
    '            rowHeight = Math.Max(rowHeight, CInt(textSize.Height) + 5)
    '        Next

    '        If yPos + rowHeight > e.MarginBounds.Bottom Then
    '            e.HasMorePages = True
    '            pageNo += 1
    '            Return
    '        End If

    '        For i As Integer = 0 To dgv.Columns.Count - 1
    '            Dim cellValue As String = If(row.Cells(i).Value IsNot Nothing, row.Cells(i).Value.ToString(), "")
    '            Dim format As StringFormat = If(dgv.Columns(i).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight, sfRight, sfLeft)
    '            g.DrawRectangle(Pens.Black, xPos, yPos, columnWidths(i), rowHeight)
    '            g.DrawString(cellValue & " ", font, Brushes.Black, New RectangleF(xPos, yPos, columnWidths(i), rowHeight), format)
    '            xPos += columnWidths(i)
    '        Next

    '        yPos += rowHeight
    '        rowIndex += 1
    '    End While

    '    e.HasMorePages = False
    'End Sub
End Class
