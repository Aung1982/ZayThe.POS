Public Class FrmSaleDiscount
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCSDrfTranf = New UCSDrfTranf
    Dim UC_Reprint As UCSReprint = New UCSReprint
    Private _toolTip As New ToolTip()
    Public Shared SetBank As Boolean
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

        _toolTip.SetToolTip(txtDiscount, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        _toolTip.SetToolTip(txtDisP, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.F11

                Me.Close()
                UC_Sale.Action_Sale(Keys.F11)
            Case Keys.F2
                If x_VrIn3inRemark Then
                    FrmVrInDeliRemark.ShowDialog()
                End If
                Me.Close()

                UC_Sale.Action_Sale(Keys.F2)

            Case Keys.F1
                Me.Close()
                UC_Sale.Action_Sale(Keys.F1)

            Case Keys.F7
                Me.Close()
                UC_Sale.Action_Sale(Keys.F7)

            Case Keys.Enter
                DisKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        UCSale.DoDisEnter = True
        DisRate = (100 * Discount_) / SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
    End Sub
    Private Sub txtDisP_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDisP.KeyDown
        Select Case e.KeyData
            Case Keys.F11
                Me.Close()
                UC_Sale.Action_Sale(Keys.F11)
            Case Keys.F2
                If x_VrIn3inRemark Then
                    FrmVrInDeliRemark.ShowDialog()
                End If
                Me.Close()
                UC_Sale.Action_Sale(Keys.F2)

            Case Keys.F1
                Me.Close()
                UC_Sale.Action_Sale(Keys.F1)

            Case Keys.F7
                Me.Close()
                UC_Sale.Action_Sale(Keys.F7)

            Case Keys.Enter
                DisPKeyDown()
                Me.Close()
        End Select
    End Sub
    Private Function ChkDisSet() As Boolean
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If D_Amt <> isDiscountKDownAmt Or Dp_Amt <> isDisKDownAmt Then
            Return True
        Else
            Return False
        End If
    End Function
    Private Sub DisPKeyDown()
        Dim SubTotal_ As Double = ChangeNumber(lblSubTotal.Text)
        Dim DisRate As Double = ChangeNumber(txtDisP.Text)
        isDisKDownAmt = DisRate
        UCSale.DoDisEnter = True
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
    End Sub
    Private Sub FrmSaleDiscount_Load(sender As Object, e As EventArgs) Handles Me.Load
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
    End Sub
End Class