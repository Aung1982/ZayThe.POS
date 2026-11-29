Public Class UCSettingOutLine
    'Dim ClrWhite
    Dim UC_SetAdding As UCSet_Adding = New UCSet_Adding
    Dim UC_Shop As UCSet_Shop = New UCSet_Shop
    Dim UC_UsrAcc As UCSet_USrAcc = New UCSet_USrAcc
    Dim uc_uSRpER As UCSet_Permission = New UCSet_Permission
    Dim uc_ULog As UCSet_ULog = New UCSet_ULog
    Dim UC_hTopup As UCSet_hTopup = New UCSet_hTopup
    'Dim UC_Db As UCSet_Database = New UCSet_Database
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer

    Public Sub loadIni()
        picShop.BackgroundImage = My.Resources.sale_select
    End Sub
    Public Sub InClr()

        picShop.BackgroundImage = My.Resources.sale_select_empty
        picAdd.BackgroundImage = My.Resources.sale_select_empty
        picUser.BackgroundImage = My.Resources.sale_select_empty
        picPermission.BackgroundImage = My.Resources.sale_select_empty
        picBill.BackgroundImage = My.Resources.sale_select_empty
        picUserRcd.BackgroundImage = My.Resources.sale_select_empty
        picPrinter.BackgroundImage = My.Resources.sale_select_empty
    End Sub

    Private Sub UCSettingOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        InClr()
    End Sub

    Private Sub lblAdding_Click(sender As Object, e As EventArgs) Handles lblAdding.Click, picAdd.Click
        If p_Set_Add = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        UC_SetAdding.LoadIni()
        picAdd.BackgroundImage = My.Resources.sale_select
        Form1.UCFormPanel(UC_SetAdding, Form1.Panel_Main)
    End Sub

    Private Sub lblShopDetails_Click(sender As Object, e As EventArgs) Handles lblShopDetails.Click, picShop.Click
        If p_Set_Info = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        picShop.BackgroundImage = My.Resources.sale_select
        UC_Shop.LoadIni()
        Form1.UCFormPanel(UC_Shop, Form1.Panel_Main)
    End Sub

    Private Sub lblUsrAcc_Click(sender As Object, e As EventArgs) Handles lblUsrAcc.Click, picUser.Click
        If p_Set_Ac = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        picUser.BackgroundImage = My.Resources.sale_select
        UC_UsrAcc.LoadIni()
        Form1.UCFormPanel(UC_UsrAcc, Form1.Panel_Main)
    End Sub

    Private Sub lblPermission_Click(sender As Object, e As EventArgs) Handles lblPermission.Click, picPermission.Click
        If p_Set_Per = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        picPermission.BackgroundImage = My.Resources.sale_select
        uc_uSRpER.LoadIni()
        Form1.UCFormPanel(uc_uSRpER, Form1.Panel_Main)
    End Sub

    Private Sub lblUsrLog_Click(sender As Object, e As EventArgs) Handles lblUsrLog.Click, picUserRcd.Click
        If p_Set_Log = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        picUserRcd.BackgroundImage = My.Resources.sale_select
        uc_ULog.LoadIni()
        Form1.UCFormPanel(uc_ULog, Form1.Panel_Main)
        uc_ULog.DoSle = "Counter"
        uc_ULog.Dgv_Ctr.Visible = True
    End Sub

    Private Sub lblPrtVr_Click(sender As Object, e As EventArgs) Handles lblPrtVr.Click, picPrinter.Click
        If p_Set_Ptr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        picPrinter.BackgroundImage = My.Resources.sale_select
        UC_SPrinter.loadIni()
        Form1.UCFormPanel(UC_SPrinter, Form1.Panel_Main)
    End Sub

    Private Sub lblBillRpt_Click(sender As Object, e As EventArgs) Handles lblBillRpt.Click, picBill.Click
        If p_Set_Paid = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        picBill.BackgroundImage = My.Resources.sale_select
        UC_hTopup.LoadIni()
        Form1.UCFormPanel(UC_hTopup, Form1.Panel_Main)
    End Sub

End Class
