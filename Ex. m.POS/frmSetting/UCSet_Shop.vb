Imports System.Data.SqlClient
Public Class UCSet_Shop
    Public Shared U As UCSet_Shop
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        txtVShop.Text = x_SName
        txtSType.Text = x_SType
        txtVAddress.Text = x_SAddress
        txtVPhNo.Text = x_SPhNo
        txtVSRmk.Text = x_SRemark
        txtSName.Text = x_ShpName
        ChkVrInChange.Checked = x_VrInChange
        ChkVrInPoint.Checked = x_VrInPoint
        ChkVrInRemark.Checked = x_VrIn3inRemark

        If St_BankCash = 1 Then
            PictureBox3.Visible = True
            Label19.Visible = True
        Else
            PictureBox3.Visible = False
            Label19.Visible = False
        End If
        If St_itmPackSize = 1 Then
            lblPkUnit.Visible = True
            btnPkUnit.Visible = True
        Else
            lblPkUnit.Visible = False
            btnPkUnit.Visible = False
        End If
    End Sub
    Private Sub UpdShop()
        x_SName = txtVShop.Text
        x_SType = txtSType.Text.Replace("'", "''")
        x_SAddress = txtVAddress.Text.Replace("'", "''")
        x_SPhNo = txtVPhNo.Text.Replace("'", "''")
        x_SRemark = txtVSRmk.Text.Replace("'", "''")
        x_VrInChange = ChkVrInChange.Checked
        x_VrInPoint = ChkVrInPoint.Checked
        x_VrIn3inRemark = ChkVrInRemark.Checked
        ConfigUpdate()
        GetConfig()
    End Sub
    Private Sub UCSet_Adding_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        UpdShop()
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        With FrmSpEdit
            .Text = "ဆိုင်/ဆိုင်ခွဲ"
            .DoAction = "Store"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnCounter_Click(sender As Object, e As EventArgs) Handles btnCounter.Click
        With FrmSpEdit
            .Text = "ကောင်တာ"
            .DoAction = "Counter"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnCatg_Click(sender As Object, e As EventArgs) Handles btnCatg.Click
        With FrmSpEdit
            .Text = "ကုန်ပစ္စည်း အမျိုးအစာ"
            .DoAction = "Catg"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnUnit_Click(sender As Object, e As EventArgs) Handles btnUnit.Click
        With FrmSpEdit
            .Text = "Unit"
            .DoAction = "Unit"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        With FrmSpEdit
            .Text = "ဝန်ဆောင်မှု"
            .DoAction = "Service"
            .ShowDialog()
        End With
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmAddLogo.ShowDialog()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        With FrmSpEdit
            .Text = "ဘဏ်အကောင့်"
            .DoAction = "Bank"
            .ShowDialog()
        End With
    End Sub

    Private Sub UCSet_Shop_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        With FrmSpEdit
            .Text = "ဝင်ငွေ ထွက်ငွေ ခေါင်းစဉ်ပြင်ရန်"
            .DoAction = "InOut"
            .ShowDialog()
            Get_AboutTitle()
            Get_AboutTitleOut()
        End With
    End Sub

    Private Sub btnPkUnit_Click(sender As Object, e As EventArgs) Handles btnPkUnit.Click
        With FrmSpEdit
            .Text = "Packing Unit"
            .DoAction = "UnitPk"
            .ShowDialog()
        End With
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PicSPName.Click
        With FrmSpEdit
            .Text = "အရောင်းဝန်ထမ်းများ"
            .DoAction = "SPName"
            .ShowDialog()
        End With
    End Sub
End Class
