Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Runtime.Remoting.Metadata.W3cXsd2001
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.General.Paper.Drawing.Rendering

Public Class FrmSupplierList

    Private Sub LoadCustomer(ByVal v1 As String)
        DGV_AllList.Rows.Clear()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select  AID,SName,PhNo,Address,'' as Town From TblSProfile " & v1, conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address,'' as Town From TblSProfile " & v1, con_off)
            da.Fill(ds, "A")
        'End If

        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = .Item("SName").ToString
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("AID")
                    DGV_AllList.Rows(j).Cells(4).Value = .Item("Town").ToString
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11

                End With
            Next
        End If
    End Sub
    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "SName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "SName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                        'Case "မြို့"
                        '    fit = "Town"
                End Select
                'If SrvCloud = "f" Then
                '    LoadCustomer(" Where " & fit & " like N'%" & txtSCName.Text & "%'  order by SName")
                'Else
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%')  order by SName")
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

            Dim cAID As String = GetID_to_String_off("Select AID From TblSProfile Where SName = '" & txtSCName.Text & "' LIMIT 1")
            'If SrvCloud = "f" Then
            '    cAID = GetID_to_String("Select Top(1) AID From TblSProfile Where SName = N'" & txtSCName.Text & "'")
            'End If
            If cAID <> "" Then
                UC_P2.CustName = txtSCName.Text
                UC_P2.CustID = cAID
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
                    Dim cAID As String = GetID_to_String_off("Select AID From TblSProfile Where SName = '" & txtSCName.Text & "' LIMIT 1")
                    'If SrvCloud = "f" Then
                    '    cAID = GetID_to_String("Select Top(1) AID From TblSProfile Where SName = N'" & txtSCName.Text & "'")
                    'End If
                    If cAID <> "" Then
                        UC_P2.CustName = txtSCName.Text
                        UC_P2.CustID = cAID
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
                Dim cAID As String = GetID_to_String_off("Select AID From TblSProfile Where SName = '" & txtSCName.Text & "' LIMIT 1")
                'If SrvCloud = "f" Then
                '    cAID = GetID_to_String("Select Top(1) AID From TblSProfile Where SName = N'" & txtSCName.Text & "'")
                'End If
                If cAID <> "" Then
                    UC_P2.CustName = txtSCName.Text
                    UC_P2.CustID = cAID
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCustomer("")
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
    End Sub

    'Private Sub Edit_Profile()
    '    MenuStrip1.Hide()
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Try
    '            With frmSupplierSub
    '                Dim CName_ As String = ""
    '                Dim ds As New DataSet
    '                Dim da As SqlDataAdapter
    '                Dim sq As String = ""
    '                If SrvCloud = "f" Then
    '                    sq = "Select Top(1) AID,SName,PhNo,Address,OAmt,FAmt,Remark" &
    '                                        " From TblSProfile As S Where SName = N'" & DGV_AllList.CurrentRow.Cells(0).Value & "'"
    '                Else
    '                    sq = "Select Top(1) AID,SName,PhNo,Address,OAmt,FAmt,Remark" &
    '                                     " From TblSProfile As S Where SName = N'" & DGV_AllList.CurrentRow.Cells(0).Value & "' and rKey = '" & RegKey & "'"
    '                End If
    '                da = New SqlDataAdapter(sq, conn)
    '                da.Fill(ds, "E")
    '                If ds.Tables("E").Rows.Count > 0 Then
    '                    .txtName.Enabled = False
    '                    CName_ = ds.Tables("E").Rows(0).Item("SName").ToString
    '                    .txtName.Text = ds.Tables("E").Rows(0).Item("SName").ToString
    '                    .txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
    '                    .txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
    '                    .txtOrgName.Text = ds.Tables("E").Rows(0).Item("SName").ToString
    '                    Dim Amt_ As Double = ds.Tables("E").Rows(0).Item("OAmt")
    '                    Dim Amt_f As Double = ds.Tables("E").Rows(0).Item("FAmt")
    '                    .txtOAmt.Text = Tp(Amt_)
    '                    .txtOAmtF.Text = Tp(Amt_f)
    '                    .AID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
    '                    .txtRemark.Text = ds.Tables("E").Rows(0).Item("Remark").ToString
    '                    .ShowDialog()
    '                    LoadCustomer("")
    '                    .txtName.Enabled = True
    '                    Exit Sub
    '                End If
    '            End With
    '        Catch ex As Exception

    '        End Try
    '    Else
    '        MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
    '        Exit Sub
    '    End If
    'End Sub

    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        'If Intr_Condi = True Then
        Try
                With frmSupplierSub
                    Dim dt As DataTable
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("SName") = DGV_AllList.CurrentRow.Cells(0).Value.ToString
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_2("Purchase/GetSupplierProfile", jsonToSend)
                    If api.Success Then
                        dt = api.Table
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        dt = Nothing
                    End If
                    If dt.Rows.Count > 0 Then
                        .txtName.Enabled = False
                        'CName_ = dt.Rows(0).Item("SName").ToString
                        .txtName.Text = dt.Rows(0).Item("SName").ToString
                        .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                        .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                        .txtOrgName.Text = dt.Rows(0).Item("SName").ToString
                        Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                        Dim Amt_f As Double = dt.Rows(0).Item("FAmt")
                        .txtOAmt.Text = Tp(Amt_)
                        .txtOAmtF.Text = Tp(Amt_f)
                        .AID.Text = dt.Rows(0).Item("AID").ToString
                        .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                        .ShowDialog()
                        LoadCustomer("")
                        .txtName.Enabled = True
                        Exit Sub
                    End If
                End With
            Catch ex As Exception

            End Try
        'Else
        '    MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
        '    Exit Sub
        'End If
    End Sub

    'Private Sub Del_Profile()
    '    MenuStrip1.Hide()
    '    If Intr_Condi = True Or SrvCloud = "f" Then
    '        Try
    '            Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then

    '                Dim r01() As String
    '                Dim Q1 As String = "((ISNULL((Select  Sum(D.Price * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.OAmt) "
    '                Q1 = Q1 & " - ISNULL((Select Sum(OutAmt + DisAmt) from TblBalance As D1 where D1.SAID = S.AID   Group By D1.SAID),0)) As Amt,"
    '                Q1 = Q1 & "((ISNULL((Select  Sum(D.FPrice * D.Qty) As Amt from TblPurchase As D where D.SID = S.AID   Group By D.SID),0) + S.FAmt) "
    '                Q1 = Q1 & " - ISNULL((Select Sum(OutAmtC + DisAmtC) from TblBalance As D1 where D1.SAID = S.AID  Group By D1.SAID),0)) As FrAmt"
    '                Dim qry As String = "Select " & Q1 & " from TblSProfile As S Where  rKey = '" & RegKey
    '                qry = qry & "' and AID = N'" & DGV_AllList.CurrentRow.Cells(3).Value & "'"
    '                r01 = GetString_to_2Val(qry)
    '                Dim Amt_ As Double = ChangeNumber(r01(0))
    '                Dim Amt_f As Double = ChangeNumber(r01(1))
    '                If Amt_ = 0 And Amt_f = 0 Then
    '                    Dim log_ As String = "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Delete Supplier',N'" &
    '                           LoginUser & "','" & RegKey & "',N'ကုန်သွင်းသူအမည်၊ " & DGV_AllList.CurrentRow.Cells(0).Value & "','" & LoginDate &
    '                           "','" & Now.TimeOfDay().ToString() & "');"

    '                    Dim Del As String = "Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';"
    '                    Dim oth_ As String = SqLiteUpdateStock("Supplier©" & Del, "TblStockUpd")

    '                    If CreateTBL("Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';" & oth_) Then

    '                        CreateTBL_Off(Del)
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
        Dim AID_ As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
        If AID_ = "" Then
            MsgBox("No Data!")
            Exit Sub
        End If
        'If Intr_Condi = False Then
        '    MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
        '    Exit Sub
        'End If

        Try
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID_
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("LoginDate") = LoginDate
            jsonObjectnew("SupName") = DGV_AllList.CurrentRow.Cells(0).Value.ToString
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Del_Profile_Supplier", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    CreateTBL_Off("Delete from TblSProfile Where AID = '" & AID_ & "';")
                    DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                    MsgBox("Complete!")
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
        frmSupplierSub.ShowDialog()
        Dim sName As String = GetID_to_String_off("Select SName From TblSProfile Where SName = '" & frmSupplierSub.Last_S_Name & "' Order By AID DESC")
            'If SrvCloud = "f" Then
            '    sName = GetID_to_String("Select SName From TblSProfile Where SName = N'" & frmSupplierSub.Last_S_Name & "' Order By AID DESC")
            'End If
            txtSCName.Text = sName
        'Else
        '    MsgBox("Offline mode ဖြင့် ဝယ်သူအမည် အသစ်ထည့်မရပါ")
        '    Exit Sub
        'End If
    End Sub
End Class