Imports System.Windows.Forms

Public Class AutoCloseMsgBox
    Public Shared Sub ShowMessage(message As String, title As String, timeout As Integer)
        Dim msgForm As New Form
        Dim lblMessage As New Label
        Dim tmrClose As New Timer

        ' Configure the message form
        msgForm.Text = title
        msgForm.FormBorderStyle = FormBorderStyle.FixedDialog
        msgForm.StartPosition = FormStartPosition.CenterScreen
        msgForm.ClientSize = New Size(300, 100)
        msgForm.ControlBox = False
        msgForm.TopMost = True

        ' Configure the message label
        lblMessage.Text = message
        lblMessage.AutoSize = False
        lblMessage.Dock = DockStyle.Fill
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        lblMessage.Font = Ft11
        msgForm.Controls.Add(lblMessage)

        ' Configure the timer
        tmrClose.Interval = timeout * 1000 ' Convert seconds to milliseconds
        AddHandler tmrClose.Tick, Sub(sender, e)
                                      tmrClose.Stop()
                                      msgForm.Close()
                                  End Sub
        tmrClose.Start()

        ' Show the message form
        msgForm.ShowDialog()
    End Sub
End Class
