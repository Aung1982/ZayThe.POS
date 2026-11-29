Public Class FrmRegOTP
    Private Sub FrmRegOTP_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnOtpSend.BackgroundImage = My.Resources.sale_credit_sale
        txtRegPhNo.Text = ""
    End Sub

    Private Sub btnOtpSend_Click(sender As Object, e As EventArgs) Handles btnOtpSend.Click
        txtRegPhNo.Text = ChangePhNoNumber(txtRegPhNo.Text)
        Dim VlaidPh As String = ValidPhNo(txtRegPhNo.Text)
        If VlaidPh <> "" Then
            MsgBox(VlaidPh)
            Exit Sub
        Else
            FrmOTP.OTP_Mail = ""
            If chkMail.Checked = True Then
                If txtEmail.Text <> "" Then
                    If ValidateEmail(txtEmail.Text) = False Then
                        MsgBox("eMail မှားနေပါသည်")
                        Exit Sub
                    Else
                        FrmOTP.OTP_Mail = txtEmail.Text
                    End If
                Else
                    MsgBox("eMail address ထည့်ပါ။")
                    Exit Sub
                End If
            End If
        End If
        Me.Close()
    End Sub

    Public Function ValidateEmail(ByVal strCheck As String) As Boolean
        Try
            Dim vEmailAddress As New System.Net.Mail.MailAddress(strCheck)
        Catch ex As Exception
            Return False
        End Try
        Return True
    End Function
End Class