Public Class FrmFindOutAmt
    Dim Uc_InAmt As UCOthOut = New UCOthOut

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim Sq As String = " Where rKey = '" & RegKey & "'"
        'If cboStation.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStation.Text & "'"
        'End If

        'If cboSup.Text <> "" Then
        '    If UCOthOut.DoSle = "Supplier" Then
        '        Sq = Sq & " and S.SAID = (Select Top(1) AID From TblSProfile Where SName = N'" & cboSup.Text & "' and rKey = '" & RegKey & "')"
        '    Else
        '        Sq = Sq & " and Abt = N'" & cboSup.Text & "'"
        '    End If
        'End If

        Dim isSup As Boolean = False
        'Dim oQry As String = "  and  (OutAmt <> 0  or OutAmtC <> 0)"
        'If UCOthOut.DoSle = "Supplier" Then
        '    isSup = True
        '    oQry = oQry & "  and   S.CAID ='0' and  InOutType = 3"
        'Else
        '    oQry = oQry & "  and S.CAID = '0' and  InOutType = 5"
        'End If
        Dim oQry As String = "Supplier" ' UCOthOut.DoSle
        Uc_InAmt.FindIO_OutRecord(cboStation.Text, txtSDate.Text, txtEDate.Text, cboSup.Text, oQry, "", isSup)

        Me.Close()
    End Sub

    Private Sub FrmFindOutAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        cboSup.Text = ""
        Button1.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class