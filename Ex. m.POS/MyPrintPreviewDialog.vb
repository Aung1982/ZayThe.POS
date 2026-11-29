Imports System.Reflection
Imports System.Windows.Forms

Public Class MyPrintPreviewDialog
    Inherits PrintPreviewDialog

    Public Event PrintButtonClicked As EventHandler

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)

        Dim toolStrip As ToolStrip = FindToolStrip(Me.Controls)
        If toolStrip IsNot Nothing Then
            For Each item As ToolStripItem In toolStrip.Items
                If TypeOf item Is ToolStripButton AndAlso item.ToolTipText = "Print" Then
                    RemoveHandler item.Click, AddressOf PrintButton_Click
                    AddHandler item.Click, AddressOf PrintButton_Click
                End If
            Next
        End If
    End Sub

    Private Sub PrintButton_Click(sender As Object, e As EventArgs)
        RaiseEvent PrintButtonClicked(Me, EventArgs.Empty)
    End Sub

    Private Function FindToolStrip(controls As Control.ControlCollection) As ToolStrip
        For Each control As Control In controls
            If TypeOf control Is ToolStrip Then
                Return CType(control, ToolStrip)
            Else
                Dim childResult As ToolStrip = FindToolStrip(control.Controls)
                If childResult IsNot Nothing Then
                    Return childResult
                End If
            End If
        Next
        Return Nothing
    End Function

    Private Sub InitializeComponent()
        Me.SuspendLayout()
        '
        'MyPrintPreviewDialog
        '
        Me.ClientSize = New System.Drawing.Size(924, 554)
        Me.Name = "MyPrintPreviewDialog"
        Me.ResumeLayout(False)

    End Sub
End Class
