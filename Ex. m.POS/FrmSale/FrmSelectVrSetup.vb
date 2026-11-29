Public Class FrmSelectVrSetup

    Private Sub Load_Xml()
        ChkVrInRemark.Checked = x_VrIn3inRemark
        ChkVrInPoint.Checked = x_VrInPoint
        cboPrinterName.Text = x_PrinterName
        CboPVrSize.Text = x_CrPrintVrSize
        ChkPrintPrv.Checked = x_CrPrintPreview
        ChkVrMyanmar.Checked = x_VrMyanmar
        txtCopy.Text = x_VrPrtCopy
        CboPVrStyle.Text = x_CrPrintStyle
        If x_A5Middle = 1 Then
            chkPrinterMiddle.Checked = True
            chkPrinterLeft.Checked = False
        Else
            chkPrinterMiddle.Checked = False
            chkPrinterLeft.Checked = True
        End If
        If x_A5LineHide = 1 Then
            chkA45Line.Checked = True
        Else
            chkA45Line.Checked = False
        End If

        If x_A5SignHide = 1 Then
            chkA45Sign.Checked = True
        Else
            chkA45Sign.Checked = False
        End If

        If x_3inSlipinNo = 1 Then
            chkSlip3InNo.Checked = True
        Else
            chkSlip3InNo.Checked = False
        End If
    End Sub

    Private Sub FrmSelectVrSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        Load_Xml()
    End Sub

    Private Sub UiButton1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_VrIn3inRemark = ChkVrInRemark.Checked
        x_VrInPoint = ChkVrInPoint.Checked
        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintStyle = CboPVrStyle.Text
        x_CrPrintPreview = ChkPrintPrv.Checked
        x_VrMyanmar = ChkVrMyanmar.Checked
        x_VrPrtCopy = ChangeNumber(txtCopy.Text)

        If x_VrPrtCopy < 1 Then
            x_VrPrtCopy = 1
        End If
        If chkA45Line.Checked = True Then
            x_A5LineHide = 1
        Else
            x_A5LineHide = 0
        End If
        If chkA45Sign.Checked = True Then
            x_A5SignHide = 1
        Else
            x_A5SignHide = 0
        End If

        If chkSlip3InNo.Checked = True Then
            x_3inSlipinNo = 1
        Else
            x_3inSlipinNo = 0
        End If
        ConfigUpdate()
        GetConfig()
        VrLanCheck()
        MsgBox("Update Complete")
        Me.Close()
    End Sub
End Class