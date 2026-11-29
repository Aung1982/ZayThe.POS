Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class FrmAddCustomerList

    Private Sub LoadCustomer(ByVal v1 As String)
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Me.Cursor = Cursors.WaitCursor
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select  AID,CName,PhNo,Address,Town From TblCProfile " & v1, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select  AID,CName,PhNo,Address,Town From TblCProfile " & v1, con_off)
                da.Fill(ds, "A")
            'End If
            DGV_AllList.DataSource = Nothing
            If ds.Tables("A").Rows().Count > 0 Then
                DGV_AllList.AutoGenerateColumns = False
                DGV_AllList.ColumnCount = 5
                DGV_AllList.Columns(0).DataPropertyName = "CName"
                DGV_AllList.Columns(1).DataPropertyName = "PhNo"
                DGV_AllList.Columns(2).DataPropertyName = "Address"
                DGV_AllList.Columns(3).DataPropertyName = "AID"
                DGV_AllList.Columns(4).DataPropertyName = "Town"
                DGV_AllList.DataSource = ds.Tables("A")
                Me.Cursor = Cursors.Arrow
                DGV_AllList.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DGV_AllList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If
            DGV_AllList.Columns(3).Visible = False
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        DGV_AllList.Cursor = Cursors.Arrow
    End Sub
    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "CName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "CName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                    Case "မြို့"
                        fit = "Town"
                End Select
                'If SrvCloud = "f" Then
                '    LoadCustomer(" Where " & fit & " like N'%" & txtSCName.Text & "%'  order by CName")
                'Else
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%')  order by CName")
                'End If
            Else
                LoadCustomer("")
            End If
        End If
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            Dim cAID As String = GetID_to_String_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1")
            'If SrvCloud = "f" Then
            '    cAID = GetID_to_String("Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "'")
            'End If
            If cAID <> "" Then
                UCSale.CustName = txtSCName.Text
                UCSale.CustID = cAID
                Me.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DGV_AllList.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
                    txtSCName.Focus()
                    Dim cAID As String = GetID_to_String_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1")
                    'If SrvCloud = "f" Then
                    '    cAID = GetID_to_String("Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "'")
                    'End If
                    If cAID <> "" Then
                        UCSale.CustName = txtSCName.Text
                        UCSale.CustID = cAID
                        Me.Close()
                    End If
                Catch ex As Exception
                End Try
            Case Keys.Up
                If DGV_AllList.RowCount > 0 And DGV_AllList.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If DGV_AllList.RowCount > 0 Then
                    DGV_AllList.Focus()
                    DGV_AllList.Rows(0).Selected = True
                End If
            Case Keys.Enter
                Dim cAID As String = GetID_to_String_off("Select AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1")
                'If SrvCloud = "f" Then
                '    cAID = GetID_to_String("Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "'")
                'End If
                If cAID <> "" Then
                    UCSale.CustName = txtSCName.Text
                    UCSale.CustID = cAID
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        DGV_AllList.DefaultCellStyle.Font = Ft11
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
        LoadTextFiles(Application.StartupPath & "\Town")
    End Sub
    Private Sub LoadTextFiles(folderPath As String)
        'If Directory.Exists(folderPath) Then
        Dim fl As String = Application.StartupPath & "\Town.txt"
        If System.IO.File.Exists(fl) Then
            'If File.Exists(filePath) Then
            Dim lines As String() = File.ReadAllLines(fl) ' Read all lines into an array
            FrmAddCustomer.cboTown.Items.Clear()
            FrmAddCustomer.cboTown.Items.AddRange(lines) ' Add lines to ComboBox
            'Else
            '    MessageBox.Show("File not found!")
        End If

    End Sub
    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = True Then
            Try
                With FrmAddCustomer
                    Dim CName_ As String = ""
                    Dim sq As String = ""
                    'If SrvCloud = "f" Then
                    '    sq = "Select Top(1) ISNULL(limitAmt,0) as limitAmt,AID,CName,PhNo,Address,OAmt,Remark,ISNULL(Town,'') as Town From TblCProfile As S Where CName = N'" &
                    '                        DGV_AllList.CurrentRow.Cells(0).Value & "'"
                    'Else
                    '    sq = "Select Top(1) ISNULL(limitAmt,0) as limitAmt,AID,CName,PhNo,Address,OAmt,Remark,ISNULL(Town,'') as Town From TblCProfile As S Where CName = N'" &
                    '                        DGV_AllList.CurrentRow.Cells(0).Value & "' and rKey = '" & RegKey & "'"
                    'End If
                    'Dim ds As New DataSet
                    'Dim da As SqlDataAdapter
                    'da = New SqlDataAdapter(sq, conn)
                    'da.Fill(ds, "E")
                    Dim dt As DataTable
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("CName") = DGV_AllList.CurrentRow.Cells(0).Value.ToString
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_2("Sale/GetCustomerProfile", jsonToSend)
                    If api.Success Then
                        dt = api.Table
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        dt = Nothing
                    End If

                    If dt.Rows.Count > 0 Then
                        .txtName.Enabled = False
                        CName_ = dt.Rows(0).Item("CName").ToString
                        .txtName.Text = dt.Rows(0).Item("CName").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                        .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                        .cboTown.Text = dt.Rows(0).Item("Town").ToString
                        Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                        If Amt_ > 0 Then
                            .txtPayAmt.Text = 0
                            .txtYaAmt.Text = Amt_
                        Else
                            .txtPayAmt.Text = (-1) * Amt_
                            .txtYaAmt.Text = 0
                        End If
                        .AID.Text = dt.Rows(0).Item("AID").ToString
                        .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                        .txtLAmt.Text = dt.Rows(0).Item("limitAmt")
                        .ShowDialog()
                        LoadCustomer("")
                        .txtName.Enabled = True
                        Exit Sub
                    End If
                End With
            Catch ex As Exception

            End Try
        Else
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
    End Sub

    'Private Sub Del_Profile()
    '    MenuStrip1.Hide()
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Try
    '            Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                Dim QQ As String = "((ISNULL((Select  Sum(((D.Price - ISNULL(Discount,0)) * D.Qty)) As Amt" &
    '                    " from TblSale As D where D.CID = S.AID and rKey = '" + RegKey + "' Group By D.CID),0) + S.OAmt) "
    '                QQ = QQ + " - ISNULL((Select Sum((InAmt  + DisAmt) - OutAmt) from TblBalance As D1 where D1.CAID = S.AID and rKey = '" + RegKey + "' Group By D1.CAID),0)) As Balance"
    '                Dim qry As String = "Select " + QQ + " from TblCProfile As S Where rKey = '" & RegKey
    '                qry = qry & "' and AID = N'" & DGV_AllList.CurrentRow.Cells(3).Value & "'"
    '                Dim Amt_ As Double = GetString_to_Double(qry)

    '                If Amt_ = 0 Then
    '                    Dim log_ As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Delete Customer','" & LoginDate & "','" &
    '                        Now.TimeOfDay().ToString() & "',N'" & LoginUser & "','" & RegKey &
    '                        "',N'ဝယ်သူအမည်၊ " & DGV_AllList.CurrentRow.Cells(0).Value & "');"
    '                    Dim Del As String = "Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';"

    '                    Dim oth_ As String = ""
    '                    If SrvCloud = "c" Then oth_ = SqLiteUpdateStock("Customer©" & Del, "TblStockUpd")
    '                    If CreateTBL("Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';" & log_ & oth_) Then
    '                        If SrvCloud = "c" Then CreateTBL_Off(Del)
    '                        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
    '                        MsgBox("Complete!")
    '                    End If
    '                Else
    '                    MsgBox("ငွေလက်ကျန် (" & Amt_ & ") ရှိနေသဖြင့် ဖျက်မရပါ!")
    '                End If
    '            End If
    '        Catch ex As Exception
    '            MsgBox("error: " & ex.Message)
    '        End Try
    '    Else
    '        MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
    '        Exit Sub
    '    End If
    'End Sub

    Private Sub Del_Profile()
        MenuStrip1.Hide()
        Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            Try
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("LoginDate") = LoginDate
                jsonObjectnew("CustName") = DGV_AllList.CurrentRow.Cells(0).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_Customer", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value.ToString & "';")
                        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                        '  String Del = "Delete from TblSProfile Where AID = '" + AID + "';";  -- ဒီ အပိုင်းကိုနောက်မှ ထပ်ထည့်ရန်
                        ' Dim oth_ As String = SqLiteUpdateStock("Supplier©" & Del, "TblStockUpd") 

                        'CreateTBL_Off("Delete from TblSProfile Where AID = '" & AID.Text & "';")
                        'SendNoti("", "Delete from TblSProfile Where AID = '" & AID.Text & "'«")
                        'FrmSupplierInList.DGV_AllList.Rows.Remove(FrmSupplierInList.DGV_AllList.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
                'End If
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If



    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If DGV_AllList.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_AllList.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_AllList.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_AllList.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 90)
                        MenuStrip1.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'If Intr_Condi = True Then
        FrmAddCustomer.txtClrs()
            FrmAddCustomer.ShowDialog()
            Dim cName As String = GetID_to_String_off("Select CName From TblCProfile Where CName = '" & FrmAddCustomer.Last_C_Name & "' Order By AID DESC")
            'If SrvCloud = "f" Then
            '    cName = GetID_to_String("Select Top(1) CName From TblCProfile Where CName = N'" & FrmAddCustomer.Last_C_Name & "' Order By AID DESC")
            'End If
            txtSCName.Text = cName
        'Else
        '    MsgBox("Offline mode ဖြင့် ဝယ်သူအမည် အသစ်ထည့်မရပါ")
        '    Exit Sub
        'End If

    End Sub
End Class