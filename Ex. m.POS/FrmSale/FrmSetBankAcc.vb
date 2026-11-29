Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmSetBankAcc
    Public cBank As String = ""
    'Public Customer_ As Boolean
    Public SaleDone As Boolean
    Private Sub FrmSetBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        cBank = ""
        cboBankAcc.Text = ""
        txtBankName.Text = ""
        SaleDone = False
        'cboBankAcc.DropDownStyle = ComboBoxStyle.DropDownList
        'cboBankAcc.MaxDropDownItems = 10
    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If txtBankName.Text = "" Or cboBankAcc.Text = "" Then
            MsgBox("Select Bank Acc No.!")
            Exit Sub
        End If
        'If x_VrIn3inRemark Then
        '    FrmVrInDeliRemark.ShowDialog()
        'End If
        SaleDone = True
        cBank = cboBankAcc.Text
        Me.Close()
    End Sub

    Private Sub cboBankAcc_TextChanged(sender As Object, e As EventArgs) Handles cboBankAcc.TextChanged
        If cboBankAcc.Text <> "" Then
            'If SrvCloud = "f" Then
            '    txtBankName.Text = GetID_to_String("Select Top(1) BName From TblBankAcc Where AccNo = N'" & cboBankAcc.Text & "'")
            'Else
            txtBankName.Text = GetID_to_String_off("Select BName From TblBankAcc Where AccNo = '" & cboBankAcc.Text & "' LIMIT 1")
            'End If
        Else
            txtBankName.Text = ""
        End If
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        cBank = "CASH"
        SaleDone = False
        Me.Close()
    End Sub
End Class