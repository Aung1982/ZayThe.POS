Imports System.IO
Imports System.Net
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class FrmWebPost
    Public Dt_Serch As DataTable
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FrmToWeb.ShowDialog()
    End Sub

    Public Sub LoadDgv()
        Try
            ServicePointManager.Expect100Continue = True
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim json As String = (New WebClient).DownloadString(HostApi & "/get/item/byshop/" & RegKey)
            Dim dt As DataTable = Tabulate(json)
            Dt_Serch = dt
            'Data(5) = mxPrc
            'Data(6) = 0 'ChangeNumber(txtLimit.Text)
            'Data(7) = txtDrp.Text
            'Data(8) = txtBrd.Text
            'Data(9) = miPrc
            DataGridView1.Rows.Clear()
            For j As Integer = 0 To dt.Rows.Count - 1
                DataGridView1.Rows.Add()
                With DataGridView1.Rows(j)
                    .Cells(0).Value = j + 1
                    .Cells(1).Value = dt.Rows(j).Item("name")
                    .Cells(2).Value = dt.Rows(j).Item("description")
                    .Cells(3).Value = dt.Rows(j).Item("brand")
                    .Cells(4).Value = dt.Rows(j).Item("category_name")
                    .Cells(5).Value = dt.Rows(j).Item("subcategory_name")
                    .Cells(6).Value = dt.Rows(j).Item("childcategory_name")
                    .Cells(7).Value = dt.Rows(j).Item("discount_per")
                    .Cells(8).Value = dt.Rows(j).Item("min_price")
                    .Cells(9).Value = dt.Rows(j).Item("price")
                    .Cells(10).Value = dt.Rows(j).Item("start_day")
                    .Cells(11).Value = dt.Rows(j).Item("end_day")
                    .Cells(12).Value = dt.Rows(j).Item("day_limit")
                    .Cells(13).Value = dt.Rows(j).Item("img")
                    .Cells(14).Value = dt.Rows(j).Item("aid")

                    .Cells(15).Value = dt.Rows(j).Item("category_id")
                    .Cells(16).Value = dt.Rows(j).Item("subcategory_id")
                    .Cells(17).Value = dt.Rows(j).Item("childcategory_id")
                    .Cells(18).Value = dt.Rows(j).Item("like_count")
                    .Cells(19).Value = dt.Rows(j).Item("view_count")
                    .Cells(21).Value = dt.Rows(j).Item("note")
                    .Cells(22).Value = dt.Rows(j).Item("is_approved")
                    Select Case dt.Rows(j).Item("is_approved")
                        Case 0
                            .Cells(20).Value = "pending"
                        Case 1
                            .Cells(20).Value = "approved"
                        Case 2
                            .Cells(20).Value = "need edit this item by owner"
                    End Select
                    .Cells(23).Value = dt.Rows(j).Item("type")
                    .Cells(24).Value = dt.Rows(j).Item("type_id")
                End With
            Next
            Dim R As DataRow = Dt_Serch.NewRow
            R("name") = ""
            R("description") = ""
            R("brand") = ""
            R("category_name") = ""
            R("childcategory_name") = ""
            R("subcategory_name") = ""
            R("type") = ""
            Dt_Serch.Rows.InsertAt(R, 0)
            'DataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True
            'DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
        Catch Ex As Exception

        End Try
    End Sub

    Private Sub FrmWebPost_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DataGridView1)
        LoadDgv()

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf EditWeb))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Web))
        MenuStrip1.Hide()

        Try
            If FrmToWeb.cboSTypeAID.Items.Count = 0 Then
                jWeb_CBox(FrmToWeb.cboSTypeAID, "/get/all/itemtype", "aid")
            End If
        Catch ex As Exception
            jWeb_CBox(FrmToWeb.cboSTypeAID, "/get/all/itemtype", "aid")
        End Try

        Try
            If FrmToWeb.cboSType.Items.Count = 0 Then
                jWeb_CBox(FrmToWeb.cboSType, "/get/all/itemtype", "type")
            End If
        Catch ex As Exception
            jWeb_CBox(FrmToWeb.cboSType, "/get/all/itemtype", "type")
        End Try

        Try
            If FrmToWeb.cboCatg.Items.Count = 0 Then
                jWeb_CBox(FrmToWeb.cboCatg, "/get/all/category", "name")
            End If

        Catch ex As Exception
            jWeb_CBox(FrmToWeb.cboCatg, "/get/all/category", "name")
            jWeb_CBox(FrmToWeb.cboSubCatg, "/get/all/subcategory", "name")
            jWeb_CBox(FrmToWeb.cboChildCatg, "/get/all/childcategory", "name")
        End Try
    End Sub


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
    'Private Sub GetWSubCatg_Table()
    '    Try

    '        Dim json As String = (New WebClient).DownloadString(HostApi & "/get/all/subcategory")
    '        Dim dt As DataTable = wDTable(json)
    '        FrmToWeb.cboSubCatg.DataSource = dt
    '        FrmToWeb.cboSubCatg.DisplayMember = "name"
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Private Sub GetWCatg_Table()
    '    'ServicePointManager.Expect100Continue = True
    '    'ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '    Try

    '        Dim json As String = (New WebClient).DownloadString(HostApi & "/get/all/category")
    '        Dim dt As DataTable = wDTable(json)
    '        FrmToWeb.cboCatg.DataSource = dt
    '        FrmToWeb.cboCatg.DisplayMember = "name"
    '    Catch ex As Exception

    '    End Try

    'End Sub
    Private Sub EditWeb()
        Try
            Dim d2 As Integer = MessageBox.Show("ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                With FrmToWeb
                    .txtName.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString
                    .txtDrp.Text = DataGridView1.CurrentRow.Cells(2).Value.ToString
                    .txtBrd.Text = DataGridView1.CurrentRow.Cells(3).Value.ToString
                    .cboCatg.Text = DataGridView1.CurrentRow.Cells(4).Value.ToString
                    .cboSubCatg.Text = DataGridView1.CurrentRow.Cells(5).Value.ToString
                    .cboChildCatg.Text = DataGridView1.CurrentRow.Cells(6).Value.ToString
                    .txtDiscount.Text = DataGridView1.CurrentRow.Cells(7).Value.ToString
                    .txtMinPrc.Text = DataGridView1.CurrentRow.Cells(8).Value.ToString
                    .txtPrice.Text = DataGridView1.CurrentRow.Cells(9).Value.ToString
                    .AID.Text = DataGridView1.CurrentRow.Cells(14).Value.ToString
                    .cboSType.Text = DataGridView1.CurrentRow.Cells(23).Value.ToString
                    .cboSTypeAID.Text = DataGridView1.CurrentRow.Cells(24).Value.ToString
                    '.cboSType.Text =
                    '    .cboSTypeAID.Text
                    .p_url = HostApi & "/" & DataGridView1.CurrentRow.Cells(13).Value.ToString
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele_Web()
        Try
            If DataGridView1.CurrentRow.Cells(14).Value.ToString <> "" Then
                Dim d2 As Integer = MessageBox.Show("ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim httpRequest As HttpWebRequest = CType(WebRequest.Create(HostApi & "/del/item/" & DataGridView1.CurrentRow.Cells(14).Value.ToString), HttpWebRequest)
                    Dim response = DirectCast(httpRequest.GetResponse(), HttpWebResponse)
                    Dim reader As StreamReader = New StreamReader(response.GetResponseStream())
                    Dim result = reader.ReadToEnd()
                    Dim jsonResult = JsonConvert.DeserializeObject(Of Dictionary(Of String, Object))(result)
                    LoadDgv()
                End If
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
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
        Try
            If DataGridView1.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DataGridView1.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DataGridView1.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DataGridView1.HitTest(e.X, e.Y)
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

    Private Sub cboSearch_TextChanged(sender As Object, e As EventArgs) Handles cboSearch.TextChanged
        Try
            If cboSType.Text <> "" Then
                Dim dq As String = ""
                Select Case cboSType.Text
                    Case "အမည်"
                        dq = " name = '" & cboSearch.Text & "'"
                    Case "Description"
                        dq = " description = '" & cboSearch.Text & "'"
                    Case "Brand"
                        dq = " brand = '" & cboSearch.Text & "'"
                    Case "Category"
                        dq = " category_name = '" & cboSearch.Text & "'"
                    Case "Sub Category"
                        dq = " subcategory_name = '" & cboSearch.Text & "'"
                    Case "Child Category"
                        dq = " childcategory_name = '" & cboSearch.Text & "'"
                    Case "လက်လီ/လက်ကား"
                        dq = " type = '" & cboSearch.Text & "'"
                End Select
                Dim rows As DataRow() = Dt_Serch.Select(dq) '" BCode = '" & b_Code & "' and DpyPrice = '" & Price & "'")
                If rows.Count > 0 Then
                    DataGridView1.Rows.Clear()
                    For j As Integer = 0 To rows.Count - 1
                        DataGridView1.Rows.Add()
                        With DataGridView1.Rows(j)
                            .Cells(0).Value = j + 1
                            .Cells(1).Value = rows(j).Item("name")
                            .Cells(2).Value = rows(j).Item("description")
                            .Cells(3).Value = rows(j).Item("brand")
                            .Cells(4).Value = rows(j).Item("category_name")
                            .Cells(5).Value = rows(j).Item("subcategory_name")
                            .Cells(6).Value = rows(j).Item("childcategory_name")
                            .Cells(7).Value = rows(j).Item("discount_per")
                            .Cells(8).Value = rows(j).Item("min_price")
                            .Cells(9).Value = rows(j).Item("price")

                            .Cells(10).Value = rows(j).Item("start_day")
                            .Cells(11).Value = rows(j).Item("end_day")
                            .Cells(12).Value = rows(j).Item("day_limit")
                            .Cells(13).Value = rows(j).Item("img")
                            .Cells(14).Value = rows(j).Item("aid")
                            .Cells(15).Value = rows(j).Item("category_id")
                            .Cells(16).Value = rows(j).Item("subcategory_id")
                            .Cells(17).Value = rows(j).Item("childcategory_id")
                            .Cells(18).Value = rows(j).Item("like_count")
                            .Cells(19).Value = rows(j).Item("view_count")
                            .Cells(21).Value = rows(j).Item("note")
                            .Cells(22).Value = rows(j).Item("is_approved")
                            Select Case rows(j).Item("is_approved")
                                Case 0
                                    .Cells(20).Value = "pending"
                                Case 1
                                    .Cells(20).Value = "approved"
                                Case 2
                                    .Cells(20).Value = "need edit this item by owner"
                            End Select
                            .Cells(23).Value = rows(j).Item("type")
                            .Cells(24).Value = rows(j).Item("type_id")
                        End With
                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cboSType_DropDownClosed(sender As Object, e As EventArgs) Handles cboSType.DropDownClosed
        reLoad_Itm()
    End Sub
    Private Sub reLoad_Itm()
        Select Case cboSType.Text
            Case "အမည်"
                cboSearch.DataSource = Dt_Serch
                cboSearch.DisplayMember = "name"
            Case "Description"
                cboSearch.DataSource = Dt_Serch
                cboSearch.DisplayMember = "description"
            Case "Brand"
                Dim distinctDT As DataTable = Dt_Serch.DefaultView.ToTable(True, "brand")
                cboSearch.DataSource = distinctDT
                cboSearch.DisplayMember = "brand"
            Case "Category"
                Dim distinctDT As DataTable = Dt_Serch.DefaultView.ToTable(True, "category_name")
                cboSearch.DataSource = distinctDT
                cboSearch.DisplayMember = "category_name"
            Case "Sub Category"
                Dim distinctDT As DataTable = Dt_Serch.DefaultView.ToTable(True, "subcategory_name")
                cboSearch.DataSource = distinctDT
                cboSearch.DisplayMember = "subcategory_name"
            Case "Child Category"
                Dim distinctDT As DataTable = Dt_Serch.DefaultView.ToTable(True, "childcategory_name")
                cboSearch.DataSource = distinctDT
                cboSearch.DisplayMember = "childcategory_name"
            Case "လက်လီ/လက်ကား"
                Dim distinctDT As DataTable = Dt_Serch.DefaultView.ToTable(True, "type")
                cboSearch.DataSource = distinctDT
                cboSearch.DisplayMember = "type"
        End Select
    End Sub
End Class