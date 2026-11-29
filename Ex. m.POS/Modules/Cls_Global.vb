
Imports System.Collections.Generic
    Imports System.Linq
    Imports System.Text
    Imports System.Drawing
    Imports System.Windows.Forms

Class Cls_Global

    Public Shared dgv As DataGridView = Nothing

    Public Shared Sub DGView_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs, DGView As DataGridView)
        Try
            Dim sf As New StringFormat()
            sf.Alignment = StringAlignment.Center
            If e.ColumnIndex < 0 And e.RowIndex >= 0 And e.RowIndex < DGView.Rows.Count Then
                e.PaintBackground(e.ClipBounds, True)
                e.Graphics.DrawString(e.RowIndex + 1 + ".", New Font("Pyidaungsu", 9, FontStyle.Regular), Brushes.Black, e.CellBounds, sf)
                e.Handled = True
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.[Error])
        End Try
    End Sub

End Class


