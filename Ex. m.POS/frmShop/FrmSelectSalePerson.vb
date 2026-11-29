Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmSelectSalePerson
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Selected_SalePerson = cboStaff.Text
        Me.Close()
    End Sub

    Private Sub FrmSelectSalePerson_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select SPName From TblSaleInSP Order by SPName", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select SPName From TblSaleInSP Order by SPName", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("SPName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        cboStaff.DataSource = ds.Tables("A")
        cboStaff.DisplayMember = "SPName"
    End Sub
End Class