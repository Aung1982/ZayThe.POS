Public Class FrmFindInAmt
    Dim Uc_InAmt As UCOthIn = New UCOthIn
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Dim Sq As String = " Where S.rKey = '" & RegKey & "'"
        'If cboStation.Text <> "" Then
        '    Sq = Sq & " and S.Store = N'" & cboStation.Text & "'"
        'End If
        'If cboCust.Text <> "" Then
        '    If UCOthIn.DoSle = "Customer" Then
        '        Sq = Sq & " and S.CAID = (Select Top(1) AID From TblCProfile Where CName = N'" & cboCust.Text & "' and rKey = '" & RegKey & "')"
        '    Else
        '        Sq = Sq & "  and S.Abt = N'" & cboCust.Text & "'"
        '    End If
        'End If

        Dim isCustomer As Boolean = False
        If UCOthIn.DoSle = "Customer" Then
            isCustomer = True
            'Sq = Sq & "  and S.CAID > '0'"
        Else
            isCustomer = False
            'Sq = Sq & "  and S.CAID = '0'"
        End If

        If chkByVr.Checked = True And cboCust.Text <> "" And UCOthIn.DoSle = "Customer" Then
            '    Public Sub FindInOutRecord(ByVal sDate As String, ByVal eDate As String, ByVal CAID As String, ByVal Store As String,
            '    ByVal CName As String)
            Uc_InAmt.FindInOutRecord(txtSDate.Text, txtEDate.Text, "", cboStation.Text, cboCust.Text)
        Else
            'FindInRecord(ByVal sDate As String, ByVal eDate As String, ByVal Store As String,
            'ByVal CName As String, ByVal isCustomer As Boolean)
            Uc_InAmt.FindInRecord(txtSDate.Text, txtEDate.Text, cboStation.Text, cboCust.Text, isCustomer, "")
            'Uc_InAmt.FindInAmtRcd(Sq & " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text &
            '                      "' and  S.InOutType = 7 and  SAID = '0'")
        End If
        Me.Close()
    End Sub

    Private Sub FrmFindInAmt_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        cboCust.Text = ""
        If UCOthIn.DoSle = "Customer" Then
            chkByVr.Visible = True
        Else
            chkByVr.Visible = False
        End If

    End Sub
End Class