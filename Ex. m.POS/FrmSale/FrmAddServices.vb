Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmAddServices
    Dim Cls As UCSale = New UCSale
    Private Sub FrmAddServices_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        CboName.Text = ""
        txtQty.Text = ""
        txtPrice.Text = ""
        txtAmount.Text = ""
        txtDiscount.Text = ""
    End Sub

    Private Sub CboName_TextChanged(sender As Object, e As EventArgs) Handles CboName.TextChanged
        If CboName.Text <> "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Top(1) UName,Price From TblServices Where SName = N'" & CboName.Text & "'", conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select UName,Price From TblServices Where SName = '" & CboName.Text & "' LIMIT 1", con_off)
                da.Fill(ds, "A")
            'End If

            If ds.Tables("A").Rows().Count > 0 Then
                txtPrice.Text = ds.Tables("A").Rows(0).Item("Price")
                cboUnit.Text = ds.Tables("A").Rows(0).Item("UName").ToString
            Else
                txtQty.Text = ""
                txtPrice.Text = ""
                txtAmount.Text = ""
                txtDiscount.Text = ""
            End If
        Else
            txtQty.Text = ""
            txtPrice.Text = ""
            txtAmount.Text = ""
            txtDiscount.Text = ""
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged, txtPrice.TextChanged, txtDiscount.TextChanged
        If txtQty.Text <> "" Then
            txtAmount.Text = ChangeNumber(txtQty.Text) * (ChangeNumber(txtPrice.Text) - ChangeNumber(txtDiscount.Text))
        Else
            txtAmount.Text = ""
        End If
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        CboName.Text = CboName.Text.Trim
        CboName.Text = CboName.Text.Replace(vbCrLf, " ")
        CboName.Text = CboName.Text.Replace("'", "")
        CboName.Text = CboName.Text.Replace("""", "")

        Dim Qt As Double = ChangeNumber(txtQty.Text)
        Dim Prc As Double = ChangeNumber(txtPrice.Text)
        Dim Dis As Double = ChangeNumber(txtDiscount.Text)
        If CboName.Text <> "" And Qt > 0 Then
            Dim D_p As Double = (Dis * 100) / Prc
            Cls.SetServices(Qt, CboName.Text, Prc, cboUnit.Text, D_p)
            Me.Close()
        End If
    End Sub

End Class