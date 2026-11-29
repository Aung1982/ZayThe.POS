Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq

Public Class FrmAccSetStore
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmAccSetStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        DesignDGV(DgvCust)
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                DgvCust.Rows.Remove(DgvCust.CurrentRow)
                MsgBox("Delete Complete!(need to Save button)")
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DgvCust_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvCust.MouseClick
        Try
            If DgvCust.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvCust.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvCust.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvCust.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 10)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If cboStore.Text <> "" Then
            For i As Integer = 0 To DgvCust.Rows.Count - 2
                If cboStore.Text = DgvCust.Rows(i).Cells(1).Value.ToString Then
                    MsgBox("ရှိပြီးသားဖြစ်သည်")
                    Exit Sub
                End If
            Next
            Dim dCount As Integer = DgvCust.Rows.Count - 1
            DgvCust.Rows.Add()
            DgvCust.Rows(dCount).Cells(0).Value = dCount + 1
            DgvCust.Rows(dCount).Cells(1).Value = cboStore.Text
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtAcc.Text <> "" Then
            Dim sq As String = ""
            For i As Integer = 0 To DgvCust.Rows.Count - 2
                sq = sq & DgvCust.Rows(i).Cells(1).Value.ToString()
                If i <> DgvCust.Rows.Count - 2 Then sq = sq & "£"
            Next
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = txtAcc.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("sq") = sq
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdatePermissionStore", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                MsgBox(responseDictnew("message"))
                If responseDictnew("std") = 0 Then
                    Me.Close()
                End If
            End If
            'Dim m_ As String = "Update TblAccount Set PrttStore = N'" & sq & "'  Where  AID = '" & txtAcc.Text & "';" 'rKey = '" & RegKey & "' and
            '        If CreateTBL(m_) = True Then
            '            MsgBox("Save complete!")
            '            Me.Close()
            '        Else
            '            MsgBox("Fails!")
            '        End If
        Else
                    MsgBox("Error aid!")
        End If
    End Sub

End Class