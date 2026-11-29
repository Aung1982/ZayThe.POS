Public Class FrmEditSalePrice
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        If txtName.Text = "" And txtStore.Text = "" Then
            MsgBox("Unable to Edit!")
            Exit Sub
        End If
        Dim P1_ As Double = ChangeNumber(txtPrc1.Text)
        Dim P2_ As Double = ChangeNumber(txtPrc2.Text)
        Dim P3_ As Double = ChangeNumber(txtPrc3.Text)
        Dim P4_ As Double = ChangeNumber(txtPrc4.Text)

        Dim PC1_ As Double = ChangeNumber(txtPrcC1.Text)
        Dim PC2_ As Double = ChangeNumber(txtPrcC2.Text)
        Dim PC3_ As Double = ChangeNumber(txtPrcC3.Text)
        Dim PC4_ As Double = ChangeNumber(txtPrcC4.Text)

        Dim Pk1_ As Double = ChangeNumber(txtpkPrice1.Text)
        Dim Pk2_ As Double = ChangeNumber(txtpkPrice2.Text)
        Dim Pk3_ As Double = ChangeNumber(txtpkPrice3.Text)
        Dim Pk4_ As Double = ChangeNumber(txtpkPrice4.Text)

        Dim fPk1_ As Double = ChangeNumber(txtFpkPrice1.Text)
        Dim fPk2_ As Double = ChangeNumber(txtFpkPrice2.Text)
        Dim fPk3_ As Double = ChangeNumber(txtFpkPrice3.Text)
        Dim fPk4_ As Double = ChangeNumber(txtFpkPrice4.Text)
        Dim Qrt_ As String = ""
        'If c_RtnESPrice = 1 Then Qrt_ = InsNoti("ရောင်းစျေးပြင်", LoginStore & ", Counter: " & LoginCounter & ". " & txtName.Text & ". ဆိုင်/ဆိုင်ခွဲ၊ " & txtStore.Text & ")") 'Prtn
        UCRtnEdit.U.EditSalePrice(P1_, P2_, P3_, P4_, PC1_, PC2_, PC3_, PC4_, txtName.Text, txtStore.Text, txtBCode.Text, Pk1_, Pk2_, Pk3_, Pk4_, fPk1_, fPk2_, fPk3_, fPk4_, Qrt_, chkStore.Checked)
        Me.Close()
    End Sub
    Private Sub S3pkCry()
        Label7.Visible = False
        Label33.Visible = False

        Label12.Visible = False
        Label25.Visible = False

        txtPrc4.Visible = False
        txtPrcC4.Visible = False
        txtpkPrice4.Visible = False
        txtFpkPrice4.Visible = False

        Label9.Location = New Point(6, 350 - 35)
        txtPrcC1.Location = New Point(127, 350 - 35)

        Label21.Location = New Point(6, 350)
        txtPrcC2.Location = New Point(127, 350)

        Label16.Location = New Point(6, 350 + 35)
        txtPrcC3.Location = New Point(127, 350 + 35)
        '## pk F
        Label31.Location = New Point(292, 350 - 35)
        txtFpkPrice1.Location = New Point(413, 350 - 35)

        Label29.Location = New Point(292, 350)
        txtFpkPrice2.Location = New Point(413, 350)

        Label27.Location = New Point(292, 350 + 35)
        txtFpkPrice3.Location = New Point(413, 350 + 35)

        GroupBox1.Height = 420
        uiBtnAdd.Location = New Point(144, 506 - 70 + 36)
        btnPPrice.Location = New Point(8, 506 - 70 + 36)
        Me.Height = 510 + 36
    End Sub
    Private Sub S2pkCry()
        Label7.Visible = False
        Label33.Visible = False

        Label12.Visible = False
        Label25.Visible = False

        txtPrc4.Visible = False
        txtPrcC4.Visible = False
        txtpkPrice4.Visible = False
        txtFpkPrice4.Visible = False
        '###
        Label5.Visible = False
        txtPrc3.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label35.Visible = False
        txtpkPrice3.Visible = False

        Label27.Visible = False
        txtFpkPrice3.Visible = False
        '@@@@

        Label9.Location = New Point(6, 350 - 70)
        txtPrcC1.Location = New Point(127, 350 - 70)

        Label21.Location = New Point(6, 350 - 35)
        txtPrcC2.Location = New Point(127, 350 - 35)

        '## pk F
        Label31.Location = New Point(292, 350 - 70)
        txtFpkPrice1.Location = New Point(413, 350 - 70)

        Label29.Location = New Point(292, 350 - 35)
        txtFpkPrice2.Location = New Point(413, 350 - 35)

        GroupBox1.Height = 350
        uiBtnAdd.Location = New Point(144, 506 - 140 + 36)
        btnPPrice.Location = New Point(8, 506 - 140 + 36)
        Me.Height = 440 + 36
    End Sub
    Private Sub S1pkCry()
        Label7.Visible = False
        Label33.Visible = False

        Label12.Visible = False
        Label25.Visible = False

        txtPrc4.Visible = False
        txtPrcC4.Visible = False
        txtpkPrice4.Visible = False
        txtFpkPrice4.Visible = False
        '###
        Label5.Visible = False
        txtPrc3.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label35.Visible = False
        txtpkPrice3.Visible = False

        Label27.Visible = False
        txtFpkPrice3.Visible = False
        '@@@@
        Label3.Visible = False
        txtPrc2.Visible = False

        Label21.Visible = False
        txtPrcC2.Visible = False

        Label37.Visible = False
        txtpkPrice2.Visible = False

        Label29.Visible = False
        txtFpkPrice2.Visible = False
        '@@@@
        Label9.Location = New Point(6, 350 - 105)
        txtPrcC1.Location = New Point(127, 350 - 105)

        '## pk F
        Label31.Location = New Point(292, 350 - 105)
        txtFpkPrice1.Location = New Point(413, 350 - 105)

        GroupBox1.Height = 280
        uiBtnAdd.Location = New Point(144, 506 - 210 + 36)
        btnPPrice.Location = New Point(8, 506 - 210 + 36)
        Me.Height = 370 + 36
    End Sub
    Private Sub S3NpkCry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False
        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False
        '@@
        Label9.Location = New Point(6, 350 - 35)
        txtPrcC1.Location = New Point(127, 350 - 35)

        Label21.Location = New Point(6, 350)
        txtPrcC2.Location = New Point(127, 350)

        Label16.Location = New Point(6, 350 + 35)
        txtPrcC3.Location = New Point(127, 350 + 35)

        GroupBox1.Height = 420
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 70 + 36)
        btnPPrice.Location = New Point(8, 506 - 70 + 36)
        Me.Height = 510 + 36
        Me.Width = 320
    End Sub
    Private Sub S2NpkCry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False
        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        Label5.Visible = False
        txtPrc3.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False
        '@@
        Label9.Location = New Point(6, 350 - 70)
        txtPrcC1.Location = New Point(127, 350 - 70)

        Label21.Location = New Point(6, 350 - 35)
        txtPrcC2.Location = New Point(127, 350 - 35)

        GroupBox1.Height = 350
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 140 + 36)
        btnPPrice.Location = New Point(8, 506 - 140 + 36)
        Me.Height = 440 + 36
        Me.Width = 320
    End Sub
    Private Sub S1NpkCry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False
        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        Label5.Visible = False
        txtPrc3.Visible = False

        Label3.Visible = False
        txtPrc2.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label21.Visible = False
        txtPrcC2.Visible = False
        '@@
        Label9.Location = New Point(6, 350 - 105)
        txtPrcC1.Location = New Point(127, 350 - 105)

        GroupBox1.Height = 280
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 210 + 36)
        btnPPrice.Location = New Point(8, 506 - 210 + 36)
        Me.Height = 370 + 36
        Me.Width = 320
    End Sub

    Private Sub S3NpkNcry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False

        Label9.Visible = False
        txtPrcC1.Visible = False

        txtPrcC2.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False

        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        '@@

        GroupBox1.Height = 490 - 175
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 175 + 36)
        btnPPrice.Location = New Point(8, 506 - 175 + 36)
        Me.Height = 580 - 175 + 36
        Me.Width = 320
    End Sub
    Private Sub S2NpkNcry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False

        Label9.Visible = False
        txtPrcC1.Visible = False

        txtPrcC2.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False

        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        Label5.Visible = False
        txtPrc3.Visible = False
        '@@

        GroupBox1.Height = 490 - 210
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 210 + 36)
        btnPPrice.Location = New Point(8, 506 - 210 + 36)
        Me.Height = 580 - 210 + 36
        Me.Width = 320
    End Sub
    Private Sub S1NpkNcry()
        Label24.Visible = False

        Label39.Visible = False
        Label37.Visible = False
        Label35.Visible = False
        Label33.Visible = False
        Label31.Visible = False
        Label29.Visible = False
        Label27.Visible = False
        Label25.Visible = False

        txtpkPrice1.Visible = False
        txtpkPrice2.Visible = False
        txtpkPrice3.Visible = False
        txtpkPrice4.Visible = False

        txtFpkPrice1.Visible = False
        txtFpkPrice2.Visible = False
        txtFpkPrice3.Visible = False
        txtFpkPrice4.Visible = False

        Label9.Visible = False
        txtPrcC1.Visible = False

        txtPrcC2.Visible = False

        Label16.Visible = False
        txtPrcC3.Visible = False

        Label12.Visible = False
        txtPrcC4.Visible = False

        '@@
        Label7.Visible = False
        txtPrc4.Visible = False

        Label5.Visible = False
        txtPrc3.Visible = False

        Label3.Visible = False
        txtPrc2.Visible = False

        GroupBox1.Height = 490 - 245
        GroupBox1.Width = 290
        uiBtnAdd.Location = New Point(144, 506 - 245 + 36)
        btnPPrice.Location = New Point(8, 506 - 245 + 36)
        Me.Height = 580 - 245 + 36
        Me.Width = 320
    End Sub
    Private Sub FrmEditSalePrice_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
        btnPPrice.BackgroundImage = My.Resources.sale_credit_sale
        If St_NumSalePrice = 3 And St_itmPackSize = 1 And Std_Currency <> "" Then S3pkCry()
        If St_NumSalePrice = 2 And St_itmPackSize = 1 And Std_Currency <> "" Then S2pkCry()
        If St_NumSalePrice = 1 And St_itmPackSize = 1 And Std_Currency <> "" Then S1pkCry()

        If St_NumSalePrice = 3 And St_itmPackSize = 0 And Std_Currency <> "" Then S3NpkCry()
        If St_NumSalePrice = 2 And St_itmPackSize = 0 And Std_Currency <> "" Then S2NpkCry()
        If St_NumSalePrice = 1 And St_itmPackSize = 0 And Std_Currency <> "" Then S1NpkCry()

        If St_NumSalePrice = 3 And St_itmPackSize = 0 And Std_Currency = "" Then S3NpkNcry()
        If St_NumSalePrice = 2 And St_itmPackSize = 0 And Std_Currency = "" Then S2NpkNcry()
        If St_NumSalePrice = 1 And St_itmPackSize = 0 And Std_Currency = "" Then S1NpkNcry()

        Label9.Text = "လက်လီ (" & Std_Currency & ")"
        Label21.Text = "လက်ကား ၁ (" & Std_Currency & ")"
        Label16.Text = "လက်ကား ၂ (" & Std_Currency & ")"
        Label12.Text = "လက်ကား ၃ (" & Std_Currency & ")"

        Label31.Text = "ပါကင်ဈေး ၁ (" & Std_Currency & ")"
        Label29.Text = "ပါကင်ဈေး ၂ (" & Std_Currency & ")"
        Label27.Text = "ပါကင်ဈေး ၃ (" & Std_Currency & ")"
        Label25.Text = "ပါကင်ဈေး ၄ (" & Std_Currency & ")"
        'chkStore.Location = New Point(chkStore.Location.X, btnPPrice.Location.Y)
    End Sub

    Private Sub btnPPrice_Click(sender As Object, e As EventArgs) Handles btnPPrice.Click
        FrmEditPPriceList.ShowDialog()
    End Sub
End Class