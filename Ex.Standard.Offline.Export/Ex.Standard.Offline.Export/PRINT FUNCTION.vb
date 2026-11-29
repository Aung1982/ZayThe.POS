Imports Excel = Microsoft.Office.Interop.Excel
Module PRINT_FUNCTION
    Public BillType As Boolean
    Dim objApp As Excel.Application
    Dim objBook As Excel._Workbook
    Public Sub DGTOEXEL(ByVal DGView1 As DataGridView, ByVal About1 As String, ByVal About2 As String, ByVal About3 As String)
        Try
            ' Start Excel
            Dim objApp As New Excel.Application
            Dim objBook As Excel.Workbook = objApp.Workbooks.Add()
            Dim objSheet As Excel.Worksheet = CType(objBook.Worksheets(1), Excel.Worksheet)

            ' Gather visible columns
            Dim visibleCols As New List(Of Integer)
            For i As Integer = 0 To DGView1.ColumnCount - 1
                If DGView1.Columns(i).Visible Then
                    visibleCols.Add(i)
                End If
            Next

            Dim dataCols As Integer = visibleCols.Count
            Dim dataRows As Integer = DGView1.RowCount
            Dim totalRows As Integer = dataRows + 4

            ' Use 0-based array in VB.NET
            Dim saRet(totalRows - 1, dataCols - 1) As Object

            ' Fill header rows
            saRet(0, 0) = About1
            saRet(1, 0) = About2
            saRet(2, 0) = About3

            ' Fill column headers in row 4
            For j As Integer = 0 To visibleCols.Count - 1
                Dim colIdx As Integer = visibleCols(j)
                saRet(3, j) = DGView1.Columns(colIdx).HeaderText
            Next

            ' Fill data rows starting at row 5
            For i As Integer = 0 To dataRows - 1
                For j As Integer = 0 To visibleCols.Count - 1
                    Dim colIdx As Integer = visibleCols(j)
                    Dim cellValue = DGView1.Rows(i).Cells(colIdx).Value
                    saRet(i + 4, j) = If(IsDBNull(cellValue) OrElse cellValue Is Nothing, "", cellValue.ToString())
                Next
            Next

            ' Convert to 1-based array for Excel
            Dim oneBasedArray As Object(,) = ArrayToOneBased(saRet)

            ' Write to Excel
            Dim startCell As Excel.Range = objSheet.Range("A1")
            Dim writeRange As Excel.Range = startCell.Resize(totalRows, dataCols)
            writeRange.Value = oneBasedArray

            ' Styling
            writeRange.Font.Name = "Pyidaungsu"
            writeRange.Font.Size = 8
            writeRange.WrapText = True

            ' Merge header cells
            If dataCols > 1 Then
                Dim lastColLetter As String = GetExcelColumnName(dataCols)
                objSheet.Range("A1:" & lastColLetter & "1").Merge()
                objSheet.Range("A1").Font.Size = 14
                objSheet.Range("A1").Font.Bold = True

                objSheet.Range("A2:" & lastColLetter & "2").Merge()
                objSheet.Range("A2").Font.Size = 12
                objSheet.Range("A2").Font.Bold = True

                objSheet.Range("A3:" & lastColLetter & "3").Merge()
                objSheet.Range("A3").Font.Size = 10
                objSheet.Range("A3").Font.Bold = True
            Else
                ' Single column: no merge
                objSheet.Range("A1").Font.Size = 14
                objSheet.Range("A1").Font.Bold = True
                objSheet.Range("A2").Font.Size = 12
                objSheet.Range("A2").Font.Bold = True
                objSheet.Range("A3").Font.Size = 10
                objSheet.Range("A3").Font.Bold = True
            End If

            ' Column header styling
            objSheet.Rows(4).Font.Bold = True
            objSheet.Rows(4).Font.Size = 10

            objSheet.Columns.AutoFit()

            ' Show Excel
            objApp.Visible = True
            objApp.UserControl = True

            ' Cleanup
            GC.Collect()
            GC.WaitForPendingFinalizers()

        Catch ex As Exception
            MsgBox("Error exporting to Excel: " & ex.Message)
        End Try
    End Sub
    Private Function ArrayToOneBased(zeroBased As Object(,)) As Object(,)
        Dim rows As Integer = zeroBased.GetLength(0)
        Dim cols As Integer = zeroBased.GetLength(1)
        Dim result(rows, cols) As Object
        For i = 0 To rows - 1
            For j = 0 To cols - 1
                result(i + 1, j + 1) = zeroBased(i, j)
            Next
        Next
        Return result
    End Function

    Private Function GetExcelColumnName(ByVal columnNumber As Integer) As String
        Dim dividend As Integer = columnNumber
        Dim columnName As String = String.Empty
        Dim modulo As Integer

        While dividend > 0
            modulo = (dividend - 1) Mod 26
            columnName = Chr(65 + modulo) & columnName
            dividend = (dividend - modulo) \ 26
        End While

        Return columnName
    End Function

    Private Function Ra(ByVal v1 As Integer) As String
        Dim t As String = ""
        Select Case v1
            Case 1
                t = "A"
            Case 2
                t = "B"
            Case 3
                t = "C"
            Case 4
                t = "D"
            Case 5
                t = "E"
            Case 6
                t = "F"
            Case 7
                t = "G"
            Case 8
                t = "H"
            Case 9
                t = "I"
            Case 10
                t = "J"
            Case 11
                t = "K"
            Case 12
                t = "L"
            Case 13
                t = "M"
            Case 14
                t = "N"
            Case 15
                t = "O"
            Case 16
                t = "P"
            Case 17
                t = "Q"
            Case 18
                t = "R"
            Case 19
                t = "S"
            Case 20
                t = "T"
            Case 21
                t = "U"
            Case 22
                t = "V"
            Case 23
                t = "W"
            Case 24
                t = "X"
            Case 25
                t = "Y"
            Case 26
                t = "Z"
            Case 27
                t = "AA"
            Case 28
                t = "BB"
        End Select
        Return t
    End Function
    Private Sub releaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
End Module

