Imports System.Data.SqlClient

Public Class FrmEditStock
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        CboItCatg.Text = CboItCatg.Text.Trim
        CboItCatg.Text = CboItCatg.Text.Replace(vbCrLf, " ")
        CboItCatg.Text = CboItCatg.Text.Replace("'", "")
        CboItCatg.Text = CboItCatg.Text.Replace("""", "")

        cboUnit.Text = cboUnit.Text.Trim
        cboUnit.Text = cboUnit.Text.Replace(vbCrLf, " ")
        cboUnit.Text = cboUnit.Text.Replace("'", "")
        cboUnit.Text = cboUnit.Text.Replace("""", "")

        cboUnitPk.Text = cboUnitPk.Text.Trim
        cboUnitPk.Text = cboUnitPk.Text.Replace(vbCrLf, " ")
        cboUnitPk.Text = cboUnitPk.Text.Replace("'", "")
        cboUnitPk.Text = cboUnitPk.Text.Replace("""", "")

        If txtName.Text = "" And txtStore.Text = "" Then
            MsgBox("Unable to Edit!")
            Exit Sub
        End If
        If CboItCatg.Text = "" Then
            MsgBox("Select Categores!")
            Exit Sub
        End If
        Dim Qrt_ As String = ""
        'If c_RtnEOrdLvl = 1 Then Qrt_ = InsNoti("ကုန်ပစ္စည်းနှင့် အနည်းဆုံးအရေအတွက်ပြင်", LoginStore & ", Counter: " & LoginCounter & ". " & txtName.Text & ". ဆိုင်/ဆိုင်ခွဲ၊ " & txtStore.Text & ")") 'Prtn
        UCRtnEdit.U.EditStock_(txtStore.Text, txtName.Text, CboItCatg.Text, cboUnit.Text, ChangeNumber(txtReorder.Text),
                               txtBarcode.Text, Qrt_, cboUnitPk.Text, ChangeNumber(txtPkSize.Text))
        Me.Close()
    End Sub

    'Private Sub lblCatg_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblCatg.LinkClicked
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter("Select Catg From TblCatg Where rKey = '" & RegKey & "'", conn)
    '        da.Fill(ds, "A")
    '        Dim R As DataRow = ds.Tables("A").NewRow
    '        R("Catg") = ""
    '        ds.Tables("A").Rows.InsertAt(R, 0)
    '        CboItCatg.DataSource = ds.Tables("A")
    '        CboItCatg.DisplayMember = "Catg"
    '        FillCopy_SqLite_Dt("Delete From TblCatg", "TblCatg", ds.Tables("A"))
    '        Dim ixd As Integer = CboItCatg.FindString(txtCatg.Text)
    '        CboItCatg.SelectedIndex = ixd
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("er. " & ex.Message)
    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    'Private Sub lblUnit_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblUnit.LinkClicked
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter("Select UName From TblUnit Where Std <> 'Pk' and rKey = '" & RegKey & "'", conn)
    '        da.Fill(ds, "A")
    '        Dim R As DataRow = ds.Tables("A").NewRow
    '        R("UName") = ""
    '        ds.Tables("A").Rows.InsertAt(R, 0)
    '        cboUnit.DataSource = ds.Tables("A")
    '        FillCopy_SqLite_Dt("Delete From TblUnit Where Std <> 'Pk'", "TblUnit", ds.Tables("A"))
    '        cboUnit.DisplayMember = "UName"
    '        Dim ixd2 As Integer = cboUnit.FindString(txtUnit.Text)
    '        cboUnit.SelectedIndex = ixd2
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("er. " & ex.Message)
    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    'Private Sub lblPUnit_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lblPUnit.LinkClicked
    '    Me.Cursor = Cursors.WaitCursor
    '    Try
    '        Dim ds As New DataSet
    '        ds = New DataSet()
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter("Select UName From TblUnit Where Std = 'Pk' and rKey = '" & RegKey & "'", conn)
    '        da.Fill(ds, "A")
    '        Dim R As DataRow = ds.Tables("A").NewRow
    '        R("UName") = ""
    '        ds.Tables("A").Rows.InsertAt(R, 0)
    '        FillCopy_SqLite_Dt("Delete From TblUnit Where Std = 'Pk'", "TblUnit", ds.Tables("A"))
    '        cboUnitPk.DataSource = ds.Tables("A")
    '        cboUnitPk.DisplayMember = "UName"
    '        Dim ixd3 As Integer = cboUnitPk.FindString(txtPUnit.Text)
    '        cboUnitPk.SelectedIndex = ixd3
    '    Catch ex As Exception
    '        Me.Cursor = Cursors.Arrow
    '        MsgBox("er. " & ex.Message)
    '    End Try
    '    Me.Cursor = Cursors.Arrow
    'End Sub

    Private Sub FrmEditStock_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        IdxLoad()
    End Sub
    Private Sub IdxLoad()
        Try
            Dim ixd As Integer = CboItCatg.FindString(txtCatg.Text)
            CboItCatg.SelectedIndex = ixd

            Dim ixd2 As Integer = cboUnit.FindString(txtUnit.Text)
            cboUnit.SelectedIndex = ixd2

            Dim ixd3 As Integer = cboUnitPk.FindString(txtPUnit.Text)
            cboUnitPk.SelectedIndex = ixd3
        Catch ex As Exception

        End Try
    End Sub
End Class