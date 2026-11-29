Imports System.Collections
Imports System.ComponentModel
Imports System.Windows.Forms
Imports System.Data
Imports System.IO
Imports Microsoft.Office.Interop.Excel

Imports System.Runtime.InteropServices
' For COMException
Imports System.Reflection
' For Missing.Value and BindingFlags
Imports System.Diagnostics
' to ensure EXCEL process is really killed
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Collections.ObjectModel

Public Class FrmExportToExcelProgrss
    Public File_Name As String
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        '    Dim exp As New export2Excel() '= New export2Excel()
        ExportToExcel_(Cls_Global.dgv, File_Name, "Base", Nothing, Nothing)
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
        lblProgrssStd.Text = "Processing....." & ProgressBar1.Value.ToString() & "%"
    End Sub


    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        MsgBox("Complete!")
        Me.Close()
    End Sub

    Private Sub FrmExportToExcelProgrss_Load(sender As Object, e As EventArgs) Handles Me.Load
        BackgroundWorker1.RunWorkerAsync()
    End Sub

#Region "InstanceFields"
    'Instance Fields
    ' public delegate void ProgressHandler(object sender, ProgressEventArgs e);
    'public event ProgressHandler prg;
    Private dv As DataGridView
    Private styleHeader As Style
    Private styleRows As Style
    Private styleColumnHeadings As Style
    Private EXL As Microsoft.Office.Interop.Excel.Application
    Private workbook As Workbook
    Private sheets As Sheets
    Private worksheet As Worksheet
    'private string[,] myTemplateValues;
    Private position As Integer
#End Region

#Region "Constructor"
    'Constructs a new export2Excel object. The user must
    'call the createExcelDocument method once a valid export2Excel
    'object has been instantiated
    Public Sub ExportToExcel_x(dv As DataGridView, path As String, sheetName As String)
        Try
            Me.dv = dv
            EXL = New Microsoft.Office.Interop.Excel.Application()
            Dim indexOfsheetName As Integer
            If File.Exists(path) Then
                workbook = EXL.Workbooks.Open(path, 0, False, 5, "", "",
                        False, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", True, False, 0,
                        True, False, False)
                sheets = workbook.Sheets
                indexOfsheetName = -1
                For i As Integer = 1 To sheets.Count
                    worksheet = DirectCast(sheets.Item(i), Worksheet)
                    If worksheet.Name.ToString().Equals(sheetName) Then
                        indexOfsheetName = i
                        Dim myAllRange As Microsoft.Office.Interop.Excel.Range = worksheet.Cells
                        myAllRange.[Select]()
                        myAllRange.CurrentRegion.[Select]()
                        'myAllRange.NumberFormat = "@"
                        myAllRange.ClearContents()
                    End If
                Next
                If indexOfsheetName = -1 Then
                    Dim sh As Worksheet = DirectCast(workbook.Sheets.Add(Type.Missing, DirectCast(sheets.Item(sheets.Count), Worksheet), Type.Missing, Type.Missing), Worksheet)
                    sh.Name = sheetName
                End If
            Else
                workbook = EXL.Workbooks.Add(XlWBATemplate.xlWBATWorksheet)
                sheets = workbook.Sheets
                worksheet = DirectCast(sheets.Item(1), Worksheet)
                worksheet.Name = sheetName
            End If

            sheets = workbook.Sheets
            indexOfsheetName = -1
            For i As Integer = 1 To sheets.Count
                worksheet = DirectCast(sheets.Item(i), Worksheet)
                If worksheet.Name.ToString().Equals(sheetName) Then
                    indexOfsheetName = i
                End If
            Next

            worksheet = DirectCast(sheets.Item(indexOfsheetName), Worksheet)
            SetUpStyles()
            fillWorksheet_WithDataView(Nothing, Nothing)

            Try
                workbook.Close(True, path, Type.Missing)
                EXL.UserControl = False
                EXL.Quit()
                EXL = Nothing
            Catch cex As COMException
                MessageBox.Show("User closed Excel manually, so we don't have to do that")
            Catch ex As Exception
                MessageBox.Show("Error " + ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error " + ex.Message)
        End Try
    End Sub

    Public Sub ExportToExcel_(dv As DataGridView, path As String, sheetName As String, headerName As String, SubHeaderName As String)

        Try
            Me.dv = dv
            EXL = New Microsoft.Office.Interop.Excel.Application()
            Dim indexOfsheetName As Integer
            If File.Exists(path) Then
                workbook = EXL.Workbooks.Open(path, 0, False, 5, "", "",
                        False, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", True, False, 0,
                        True, False, False)
                sheets = workbook.Sheets
                indexOfsheetName = -1
                For i As Integer = 1 To sheets.Count
                    worksheet = DirectCast(sheets.Item(i), Worksheet)
                    If worksheet.Name.ToString().Equals(sheetName) Then
                        indexOfsheetName = i
                        Dim myAllRange As Microsoft.Office.Interop.Excel.Range = worksheet.Cells
                        myAllRange.[Select]()
                        myAllRange.CurrentRegion.[Select]()
                        myAllRange.ClearContents()
                    End If
                Next
                If indexOfsheetName = -1 Then
                    Dim sh As Worksheet = DirectCast(workbook.Sheets.Add(Type.Missing, DirectCast(sheets.Item(sheets.Count), Worksheet), Type.Missing, Type.Missing), Worksheet)
                    sh.Name = sheetName
                End If
            Else
                workbook = EXL.Workbooks.Add(XlWBATemplate.xlWBATWorksheet)
                sheets = workbook.Sheets
                worksheet = DirectCast(sheets.Item(1), Worksheet)
                worksheet.Name = sheetName
            End If
            sheets = workbook.Sheets
            indexOfsheetName = -1
            For i As Integer = 1 To sheets.Count
                worksheet = DirectCast(sheets.Item(i), Worksheet)
                If worksheet.Name.ToString().Equals(sheetName) Then
                    indexOfsheetName = i
                End If
            Next
            worksheet = DirectCast(sheets.Item(indexOfsheetName), Worksheet)
            SetUpStyles()
            fillWorksheet_WithDataView(headerName, SubHeaderName)
            Try
                workbook.Close(True, path, Type.Missing)
                EXL.UserControl = False
                EXL.Quit()
                EXL = Nothing
            Catch cex As COMException
                MessageBox.Show("User closed Excel manually, so we don't have to do that")
            Catch ex As Exception
                MessageBox.Show("Error " + ex.Message)
            End Try
        Catch ex As Exception
            MessageBox.Show("Error " + ex.Message)
        End Try
    End Sub

#End Region

#Region "EXCEL : ExportToExcel"

#End Region

#Region "STEP 1 : Create Column & Row Workbook Cell Rendering Styles"

    Private Sub SetUpStyles()

        ' Style styleColumnHeadings
        Try

            styleHeader = workbook.Styles("styleHeader")
            ' Style doesn't exist yet.
        Catch
            styleHeader = workbook.Styles.Add("styleHeader", Type.Missing)
            styleHeader.Font.Name = "Pyidaungsu" ' "ZawGyi-One"
            styleHeader.Font.Size = 9 '12
            styleHeader.Font.Bold = True
            styleHeader.Font.Color = 0
            styleHeader.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter
        End Try
        Try

            styleColumnHeadings = workbook.Styles("styleColumnHeadings")
            ' Style doesn't exist yet.
        Catch
            styleColumnHeadings = workbook.Styles.Add("styleColumnHeadings", Type.Missing)
            styleColumnHeadings.Font.Name = "Pyidaungsu" '"ZawGyi-One"
            styleColumnHeadings.Font.Size = 9 '10
            styleColumnHeadings.Font.Bold = True
            styleColumnHeadings.Font.Color = 0
            styleColumnHeadings.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter
            'styleColumnHeadings.Font.Color = (255 >> 16) | (255 >> 8) | 255;
            styleColumnHeadings.Interior.Color = (155 << 16) Or (187 << 8) Or 89
            styleColumnHeadings.Interior.Pattern = Microsoft.Office.Interop.Excel.XlPattern.xlPatternSolid
        End Try

        ' Style styleRows
        Try
            styleRows = workbook.Styles("styleRows")
            ' Style doesn't exist yet.
        Catch
            styleRows = workbook.Styles.Add("styleRows", Type.Missing)
            styleRows.Font.Name = "Pyidaungsu" ' "ZawGyi-One"
            'styleRows.Font.Color = (0 << 16) | (0 << 8) | 0;
            'styleRows.Interior.Color = (192 << 16) | (192 << 8) | 192;
            'styleRows.Interior.Pattern = Microsoft.Office.Interop.Excel.XlPattern.xlPatternSolid;
            styleRows.Font.Size = 9 '12
        End Try
    End Sub
#End Region

#Region "STEP 2 : Fill Worksheet With DataView"
    'Fills an Excel worksheet with the values contained in the DataView
    'parameter
    Private Sub fillWorksheet_WithDataView(headerName As [String], SubHeaderName As String)
        position = 0

        Dim row As Integer = 1

        If headerName IsNot Nothing Then
            worksheet.Cells(row, 1) = headerName
            Dim range As Range = worksheet.get_Range(worksheet.Cells(row, 1), worksheet.Cells(row, dv.Columns.Count + 1))
            range.Merge(True)
            range.Style = styleHeader.Name
            range.HorizontalAlignment = XlHAlign.xlHAlignCenter
            range.EntireRow.Font.Bold = False
            row += 1
        End If
        If SubHeaderName IsNot Nothing Then
            worksheet.Cells(row, 1) = headerName
            Dim range As Range = worksheet.get_Range(worksheet.Cells(row, 1), worksheet.Cells(row, dv.Columns.Count + 1))
            range.Merge(True)
            range.Style = styleHeader.Name
            range.HorizontalAlignment = XlHAlign.xlHAlignCenter
            range.EntireRow.Font.Bold = False
            row += 1
        End If

        'Add DataView Columns To Worksheet
        Dim col As Integer = 1

        Dim columns As New Collection(Of Integer)()

        ' Loop thought the columns
        ' fillExcelCell(worksheet, row, 1, "စဥ္", styleColumnHeadings.Name);
        For i As Integer = 0 To dv.Columns.Count - 1
            If dv.Columns(i).Visible = True Then fillExcelCell(worksheet, row, System.Math.Max(System.Threading.Interlocked.Increment(col), col - 1), dv.Columns(i).HeaderText, styleColumnHeadings.Name)
        Next

        'Add DataView Rows To Worksheet
        row = If(row = 2, 3, 2)
        col = 1
        For i As Integer = 0 To dv.Rows.Count - 1
            fillExcelCell(worksheet, row, 1, (i + 1).ToString(), styleRows.Name)
            For j As Integer = 0 To dv.Columns.Count - 1
                If dv.Columns(j).Visible = True Then fillExcelCell(worksheet, row, System.Math.Max(System.Threading.Interlocked.Increment(col), col - 1), If(dv.Rows(i).Cells(j).Value Is Nothing, "", dv.Rows(i).Cells(j).Value.ToString()), styleRows.Name)
            Next
            col = 1
            row += 1
            position = (100 / dv.Rows.Count) * row + 2
            Dim Pc As Integer = (i * 100) / (dv.Rows.Count - 1)
            If Pc <= 100 Then BackgroundWorker1.ReportProgress(Pc)
        Next
    End Sub
#End Region

    Private Function checkId(column As [String]) As Boolean
        'Match match = Regex.Match(column, @"id4|empid", RegexOptions.IgnoreCase);
        Return column = "empid" OrElse column = "leaveid"
    End Function


#Region "STEP 3 : Fill Individual Cell and Render Using Predefined Style"

    Private Sub fillExcelCell(worksheet As Worksheet, row As Integer, col As Integer, Value As [Object], StyleName As String)
        Dim rng As Range = DirectCast(worksheet.Cells(row, col), Range)
        rng.Style = StyleName
        Try
            Dim val As [String]() = Value.ToString().Split(New Char() {"/"c}, 2)
            If val.Length > 0 Then
                Throw New Exception()
            End If

            Dim tempdate As DateTime = Convert.ToDateTime(Value)
            Dim culture As New CultureInfo("en-US")
            rng.NumberFormat = "dd/MM/yyyy"
            worksheet.Cells(row, col) = tempdate.ToString("MM/dd/yyyy")
            rng.HorizontalAlignment = XlHAlign.xlHAlignRight

        Catch
            ' rng.Style = "Text"
            'rng.NumberFormat =
            'worksheet.Cells(row, col) =
            worksheet.Cells(row, col).NumberFormat = "@"
            worksheet.Cells(row, col) = Value.ToString()
        End Try
        '   rng.Style = "Text"
        rng.Columns.EntireColumn.AutoFit()
        rng.Borders.Weight = XlBorderWeight.xlThin
        rng.Borders.LineStyle = XlLineStyle.xlContinuous
        rng.Borders.ColorIndex = XlColorIndex.xlColorIndexAutomatic
    End Sub
#End Region
End Class