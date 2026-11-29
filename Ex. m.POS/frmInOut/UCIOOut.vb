Imports System.Data.SQLite

Public Class UCIOOut
    Dim UC_IOIn As UCOthIn = New UCOthIn
    Dim UC_IOOut As UCOthOut = New UCOthOut
    Dim UC_Fix As UCFix = New UCFix
    Public Shared U As UCIOOut

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        btnOut.BackgroundImage = My.Resources.sale_select_empty
        btnFix.BackgroundImage = My.Resources.sale_select_empty
        btnIn.BackgroundImage = My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        btnIn.BackgroundImage = My.Resources.sale_select

        FrmFindOutAmt.cboSup.DataSource = AllLoadSupplier()
        FrmFindOutAmt.cboSup.DisplayMember = "SName"
        Try
            If AboutOut_Table.Rows.Count = 0 Then
                Get_AboutTitleOut()
            End If
        Catch ex As Exception
            Get_AboutTitleOut()
        End Try

        UC_IOOut.cboOAbt.DataSource = AboutOut_Table
        UC_IOOut.cboOAbt.DisplayMember = "Abt"
        Try
            If About_Table.Rows.Count = 0 Then
                Get_AboutTitle()
            End If
        Catch ex As Exception
            Get_AboutTitle()
        End Try

        FrmInEditAmt.CboAbt.DataSource = About_Table
        FrmInEditAmt.CboAbt.DisplayMember = "Abt"

        FrmOutEditAmt.CboAbt.DataSource = AboutOut_Table
        FrmOutEditAmt.CboAbt.DisplayMember = "Abt"
    End Sub

    Private Sub btnOut_Click(sender As Object, e As EventArgs) Handles lblOut.Click
        If pio_Out = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Form1.UCFormPanel(UC_IOOut, Form1.Panel_Main)
        InClr()
        btnOut.BackgroundImage = My.Resources.sale_select
        'lblOut.ForeColor = Sl_Clr
        UC_IOOut.LoadIni()
        UC_IOOut.IniClr()
        UC_IOOut.DoSle = "Supplier"
        UC_IOOut.btnSup.BackColor = Sl_MainLeft
        UC_IOOut.btnSup.ForeColor = Color.White
        UC_IOOut.txtClrs()
        UC_IOOut.pnl_Oth.Visible = False
        UC_IOOut.pnl_Sup.Visible = True
    End Sub

    Private Sub btnIn_Click(sender As Object, e As EventArgs) Handles lblIn.Click
        If pio_In = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        Form1.UCFormPanel(UC_IOIn, Form1.Panel_Main)
        InClr()
        btnIn.BackgroundImage = My.Resources.sale_select
        'lblIn.ForeColor = Sl_Clr

        UC_IOIn.LoadIni()
        UC_IOIn.DoSle = "Customer"
        FrmFindInAmt.cboCust.DataSource = AllLoadCust()
        FrmFindInAmt.cboCust.DisplayMember = "CName"
        UC_IOIn.txtDis.Text = "0"
        UC_IOIn.txtDis.Enabled = True
    End Sub

    Private Sub btnFix_Click(sender As Object, e As EventArgs) Handles lblFix.Click
        If pio_Fix = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        Form1.UCFormPanel(UC_Fix, Form1.Panel_Main)
        InClr()
        btnFix.BackgroundImage = My.Resources.sale_select
        UC_Fix.LoadIni()
    End Sub
End Class
