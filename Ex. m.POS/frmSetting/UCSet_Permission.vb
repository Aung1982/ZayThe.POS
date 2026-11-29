Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq
Public Class UCSet_Permission
    Public Shared U As UCSet_Permission
    Public Shared Dgv_Acc As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DgvAcc.DefaultCellStyle.Font = Ft11b
        DgvAcc.ColumnHeadersDefaultCellStyle.Font = Ft11

        Dgv_Acc = Me.DgvAcc
        loadUper()

        ContextMenuStrip1.Font = Ft11
        ContextMenuStrip1.ForeColor = Color.White
        ContextMenuStrip1.Items.Clear()
        ContextMenuStrip1.Items.Add("Edit permission", Nothing, New EventHandler(AddressOf EdPerm))
        ContextMenuStrip1.Items.Add("အကောင့် ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        ContextMenuStrip1.Hide()

        txtClrs()
    End Sub
    Private Sub DgvAcc_CellMouseDown(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DgvAcc.CellMouseDown
        If DgvAcc.Rows.Count > 1 Then
            If e.Button = MouseButtons.Right Then
                Me.DgvAcc.Rows(e.RowIndex).Selected = True
                Dim rowIndex As Integer = e.RowIndex
                Me.DgvAcc.CurrentCell = Me.DgvAcc.Rows(e.RowIndex).Cells(1)
                Me.ContextMenuStrip1.Show(DgvAcc, e.Location)
                ContextMenuStrip1.Show(Cursor.Position)
            End If
        End If
    End Sub
    Private Sub txtClrs()
        GrSale(False)
        GrPurchase(False)
        GrRtn(False)
        GrIO(False)
        GrBalance(False)
        GrSetting(False)
        ChkSale.Checked = False
        chkPurchase.Checked = False
        chkRtn.Checked = False
        chkInOut.Checked = False
        chkBalance.Checked = False
        chkSetting.Checked = False
        ChkSCInOut.Checked = False
        AID.Text = ""
        txtCName.Text = ""
        txtPwd.Text = ""
    End Sub
    Private Sub EdPerm()
        MenuStrip1.Hide()
        Try
            With DgvAcc.CurrentRow
                If DgvAcc.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                    MsgBox("Can't edit Admin Account!")
                    Exit Sub
                End If

                Dim Qty As Integer = ChangeNumber(.Cells(5).Value.ToString)
                If Qty > 0 Then
                    txtCName.Text = .Cells(1).Value
                    txtPwd.Text = .Cells(2).Value

                    ChkSale.Checked = .Cells(6).Value
                    ChkSale_Sale.Checked = .Cells(7).Value
                    ChkSale_Draft.Checked = .Cells(8).Value
                    ChkSale_Trans.Checked = .Cells(9).Value

                    chkPurchase.Checked = .Cells(10).Value
                    chkPur_Purchase.Checked = .Cells(11).Value
                    chkPur_Draft.Checked = .Cells(12).Value
                    chkPur_Sup.Checked = .Cells(13).Value

                    chkRtn.Checked = .Cells(14).Value
                    chkRtn_Sale.Checked = .Cells(15).Value
                    chkRtn_Pur.Checked = .Cells(16).Value
                    chkRtn_Edit.Checked = .Cells(17).Value
                    chkRtn_Rcd.Checked = .Cells(18).Value

                    chkInOut.Checked = .Cells(19).Value
                    chkInOut_In.Checked = .Cells(20).Value
                    chkInOut_Out.Checked = .Cells(21).Value
                    chkInOut_Fix.Checked = .Cells(22).Value

                    chkBalance.Checked = .Cells(23).Value
                    chkBalance_SP.Checked = .Cells(24).Value
                    chkBalance_CS.Checked = .Cells(25).Value
                    chkBalance_IO.Checked = .Cells(26).Value
                    chkBalance_PL.Checked = .Cells(27).Value

                    chkSetting.Checked = .Cells(28).Value
                    ChkSale_rePrint.Checked = .Cells(29).Value
                    ChkSale_EditSale.Checked = .Cells(30).Value
                    AID.Text = Qty

                    chkB_SP_S.Checked = .Cells(31).Value
                    chkB_SP_P.Checked = .Cells(32).Value
                    chkB_SP_St.Checked = .Cells(33).Value

                    chkB_CS_C.Checked = .Cells(34).Value
                    chkB_CS_S.Checked = .Cells(35).Value

                    chkB_IO_In.Checked = .Cells(36).Value
                    chkB_IO_Out.Checked = .Cells(37).Value

                    chkB_PL_PL.Checked = .Cells(38).Value
                    chkB_PL_BL.Checked = .Cells(39).Value

                    chkSet_Info.Checked = .Cells(40).Value
                    chkSet_Ac.Checked = .Cells(41).Value
                    chkSet_Add.Checked = .Cells(42).Value
                    chkSet_Ptr.Checked = .Cells(43).Value
                    chkSet_Log.Checked = .Cells(44).Value
                    chkSet_Paid.Checked = .Cells(45).Value
                    chkSet_Per.Checked = .Cells(46).Value
                    ChkSCInOut.Checked = .Cells(47).Value

                    chkB_SP_S_Prt.Checked = .Cells(48).Value
                    chkEdit_Tran_BPrice.Checked = .Cells(49).Value

                    chkRtn_EditStkAdj.Checked = .Cells(50).Value
                    ChkSale_Order.Checked = .Cells(51).Value

                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim Qty As Integer = ChangeNumber(DgvAcc.CurrentRow.Cells(5).Value.ToString)
            If Qty > 0 Then
                If DgvAcc.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                    MsgBox("Can't edit delete Admin Account!")
                    Exit Sub
                End If
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("AID") = Qty
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoDeleteLoginAcc", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            DgvAcc.Rows.Remove(DgvAcc.CurrentRow)
                            MsgBox("Delete Complete!")
                        End If
                    End If
                    'If CreateTBL("Delete From TblLogin Where AID = '" & Qty & "' and rKey = '" & RegKey & "'") = True Then
                    '    DgvAcc.Rows.Remove(DgvAcc.CurrentRow)
                    '    MsgBox("Delete Complete!")
                    'End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GrSale(ByVal std As Boolean)
        grpSale.Enabled = std
        ChkSale_Draft.Checked = std
        ChkSale_Order.Checked = std
        ChkSale_Sale.Checked = std
        ChkSale_Trans.Checked = std
        ChkSale_rePrint.Checked = std
        ChkSale_EditSale.Checked = std
    End Sub
    Private Sub GrPurchase(ByVal std As Boolean)
        grpPurchase.Enabled = std
        chkPur_Draft.Checked = std
        chkPur_Purchase.Checked = std
        chkPur_Sup.Checked = std
    End Sub
    Private Sub GrRtn(ByVal std As Boolean)
        grpRtn.Enabled = std
        chkRtn_Edit.Checked = std
        chkRtn_EditStkAdj.Checked = std
        chkRtn_Pur.Checked = std
        chkRtn_Rcd.Checked = std
        chkEdit_Tran_BPrice.Checked = std
        chkRtn_Sale.Checked = std
    End Sub
    Private Sub GrIO(ByVal std As Boolean)
        grpIO.Enabled = std
        chkInOut_Fix.Checked = std
        chkInOut_In.Checked = std
        chkInOut_Out.Checked = std
    End Sub
    Private Sub GrBalance(ByVal std As Boolean)
        grpBalance.Enabled = std
        chkBalance_CS.Checked = std
        chkBalance_IO.Checked = std
        chkBalance_PL.Checked = std
        chkBalance_SP.Checked = std
        chkB_SP_S.Checked = std
        chkB_SP_P.Checked = std
        chkB_SP_St.Checked = std

        chkB_SP_S_Prt.Checked = std

        chkB_CS_C.Checked = std
        chkB_CS_S.Checked = std

        chkB_IO_In.Checked = std
        chkB_IO_Out.Checked = std

        chkB_PL_PL.Checked = std
        chkB_PL_BL.Checked = std

    End Sub
    Private Sub GrSetting(ByVal std As Boolean)
        grpSetting.Enabled = std
        chkSet_Info.Checked = std
        chkSet_Ac.Checked = std
        chkSet_Add.Checked = std
        chkSet_Ptr.Checked = std
        chkSet_Log.Checked = std
        chkSet_Paid.Checked = std
        chkSet_Per.Checked = std
    End Sub

    'Public Sub loadUper()
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim ad As String = "ISNULL(p_SC_IO,0) as p_SC_IO,pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
    '        ad = ad & "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,ISNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt," &
    '            "ISNULL(pr_Record_BPrice,1) as pr_Record_BPrice,ISNULL(pr_EditStkAdj,0) as pr_EditStkAdj,ISNULL(ps_Order,1) as ps_Order"
    '        Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,PWD,LoginType,Mac,LogInStd,rKey,"
    '        Sq_ = Sq_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,"
    '        Sq_ = Sq_ & "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,"
    '        Sq_ = Sq_ & "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) as ps_rePrint,ISNULL(ps_EdSale,0) As ps_EdSale," & ad &
    '            " from TblLogin Where rKey = '" & RegKey & "' Order By AID"
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With DgvAcc
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 52
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "UserName"
    '                .Columns(2).DataPropertyName = "PWD"
    '                .Columns(3).DataPropertyName = "LoginType"
    '                .Columns(4).DataPropertyName = "LogInStd"
    '                .Columns(5).DataPropertyName = "AID"
    '                'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
    '                .Columns(6).DataPropertyName = "p_Sale"
    '                .Columns(7).DataPropertyName = "ps_Sale"
    '                .Columns(8).DataPropertyName = "ps_Draft"
    '                .Columns(9).DataPropertyName = "ps_Transfer"
    '                'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
    '                .Columns(10).DataPropertyName = "p_Purchase"
    '                .Columns(11).DataPropertyName = "pp_Purchase"
    '                .Columns(12).DataPropertyName = "pp_Draft"
    '                .Columns(13).DataPropertyName = "pp_Supplier"
    '                'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
    '                .Columns(14).DataPropertyName = "p_Return"
    '                .Columns(15).DataPropertyName = "pr_Sale"
    '                .Columns(16).DataPropertyName = "pr_Purchase"
    '                .Columns(17).DataPropertyName = "pr_Edit"
    '                .Columns(18).DataPropertyName = "pr_Record"
    '                'p_InOut,pio_In,pio_Out,pio_Fix,
    '                .Columns(19).DataPropertyName = "p_InOut"
    '                .Columns(20).DataPropertyName = "pio_In"
    '                .Columns(21).DataPropertyName = "pio_Out"
    '                .Columns(22).DataPropertyName = "pio_Fix"
    '                'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
    '                .Columns(23).DataPropertyName = "p_Balance"
    '                .Columns(24).DataPropertyName = "pb_SP"
    '                .Columns(25).DataPropertyName = "pb_CS"
    '                .Columns(26).DataPropertyName = "pb_IO"
    '                .Columns(27).DataPropertyName = "pb_PL"
    '                'p_Setting
    '                .Columns(28).DataPropertyName = "p_Setting"
    '                'ps_rePrint
    '                .Columns(29).DataPropertyName = "ps_rePrint"
    '                .Columns(30).DataPropertyName = "ps_EdSale"
    '                .Columns(31).DataPropertyName = "pb_SP_S"
    '                .Columns(32).DataPropertyName = "pb_SP_P"
    '                .Columns(33).DataPropertyName = "pb_SP_St"
    '                .Columns(34).DataPropertyName = "pb_CS_C"
    '                .Columns(35).DataPropertyName = "pb_CS_S"
    '                .Columns(36).DataPropertyName = "pb_IO_In"
    '                .Columns(37).DataPropertyName = "pb_IO_Out"
    '                .Columns(38).DataPropertyName = "pb_PL_PL"
    '                .Columns(39).DataPropertyName = "pb_PL_BL"
    '                .Columns(40).DataPropertyName = "p_Set_Info"
    '                .Columns(41).DataPropertyName = "p_Set_Ac"
    '                .Columns(42).DataPropertyName = "p_Set_Add"
    '                .Columns(43).DataPropertyName = "p_Set_Ptr"
    '                .Columns(44).DataPropertyName = "p_Set_Log"
    '                .Columns(45).DataPropertyName = "p_Set_Paid"
    '                .Columns(46).DataPropertyName = "p_Set_Per"
    '                .Columns(47).DataPropertyName = "p_SC_IO"
    '                .Columns(48).DataPropertyName = "pb_SP_S_Prt"
    '                .Columns(49).DataPropertyName = "pr_Record_BPrice"
    '                .Columns(50).DataPropertyName = "pr_EditStkAdj"
    '                .Columns(51).DataPropertyName = "ps_Order"

    '                '.Columns(51).DataPropertyName = "pr_Edit_Tran_BPrice"
    '                .DataSource = ds.Tables("E")
    '                For i As Integer = 31 To 51
    '                    .Columns(i).Visible = False
    '                Next
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
    Public Sub loadUper()
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetSettingPermissionData", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With DgvAcc
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 52
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UserName"
                    .Columns(2).DataPropertyName = "PWD"
                    .Columns(3).DataPropertyName = "LoginType"
                    .Columns(4).DataPropertyName = "LogInStd"
                    .Columns(5).DataPropertyName = "AID"
                    'p_Sale,ps_Sale,ps_Draft,ps_Transfer,
                    .Columns(6).DataPropertyName = "p_Sale"
                    .Columns(7).DataPropertyName = "ps_Sale"
                    .Columns(8).DataPropertyName = "ps_Draft"
                    .Columns(9).DataPropertyName = "ps_Transfer"
                    'p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,
                    .Columns(10).DataPropertyName = "p_Purchase"
                    .Columns(11).DataPropertyName = "pp_Purchase"
                    .Columns(12).DataPropertyName = "pp_Draft"
                    .Columns(13).DataPropertyName = "pp_Supplier"
                    'p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,
                    .Columns(14).DataPropertyName = "p_Return"
                    .Columns(15).DataPropertyName = "pr_Sale"
                    .Columns(16).DataPropertyName = "pr_Purchase"
                    .Columns(17).DataPropertyName = "pr_Edit"
                    .Columns(18).DataPropertyName = "pr_Record"
                    'p_InOut,pio_In,pio_Out,pio_Fix,
                    .Columns(19).DataPropertyName = "p_InOut"
                    .Columns(20).DataPropertyName = "pio_In"
                    .Columns(21).DataPropertyName = "pio_Out"
                    .Columns(22).DataPropertyName = "pio_Fix"
                    'p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,
                    .Columns(23).DataPropertyName = "p_Balance"
                    .Columns(24).DataPropertyName = "pb_SP"
                    .Columns(25).DataPropertyName = "pb_CS"
                    .Columns(26).DataPropertyName = "pb_IO"
                    .Columns(27).DataPropertyName = "pb_PL"
                    'p_Setting
                    .Columns(28).DataPropertyName = "p_Setting"
                    'ps_rePrint
                    .Columns(29).DataPropertyName = "ps_rePrint"
                    .Columns(30).DataPropertyName = "ps_EdSale"
                    .Columns(31).DataPropertyName = "pb_SP_S"
                    .Columns(32).DataPropertyName = "pb_SP_P"
                    .Columns(33).DataPropertyName = "pb_SP_St"
                    .Columns(34).DataPropertyName = "pb_CS_C"
                    .Columns(35).DataPropertyName = "pb_CS_S"
                    .Columns(36).DataPropertyName = "pb_IO_In"
                    .Columns(37).DataPropertyName = "pb_IO_Out"
                    .Columns(38).DataPropertyName = "pb_PL_PL"
                    .Columns(39).DataPropertyName = "pb_PL_BL"
                    .Columns(40).DataPropertyName = "p_Set_Info"
                    .Columns(41).DataPropertyName = "p_Set_Ac"
                    .Columns(42).DataPropertyName = "p_Set_Add"
                    .Columns(43).DataPropertyName = "p_Set_Ptr"
                    .Columns(44).DataPropertyName = "p_Set_Log"
                    .Columns(45).DataPropertyName = "p_Set_Paid"
                    .Columns(46).DataPropertyName = "p_Set_Per"
                    .Columns(47).DataPropertyName = "p_SC_IO"
                    .Columns(48).DataPropertyName = "pb_SP_S_Prt"
                    .Columns(49).DataPropertyName = "pr_Record_BPrice"
                    .Columns(50).DataPropertyName = "pr_EditStkAdj"
                    .Columns(51).DataPropertyName = "ps_Order"
                    .DataSource = dt
                    For i As Integer = 31 To 51
                        .Columns(i).Visible = False
                    Next
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    If txtCName.Text.Trim = "" Or txtPwd.Text.Trim = "" Then
    '        MsgBox("အမည်နှင့် လျှို့ဝှက်နံပါတ်ထည့်ပါ။")
    '        Exit Sub
    '    End If
    '    Dim M_ As String = ""

    '    If AID.Text = "" Then
    '        'pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL
    '        'p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per
    '        Dim ad As String = "pb_SP_S,pb_SP_P,pb_SP_St,pb_CS_C,pb_CS_S,pb_IO_In,pb_IO_Out,pb_PL_PL,pb_PL_BL,"
    '        ad = ad & "p_Set_Info,p_Set_Ac,p_Set_Add,p_Set_Ptr,p_Set_Log,p_Set_Paid,p_Set_Per,p_SC_IO,pb_SP_S_Prt,pr_Record_BPrice,pr_EditStkAdj,ps_Order"
    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) UserName FROM TblLogin"
    '        M_ = M_ & " WHERE UserName = N'" & txtCName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblLogin (UserName,PWD,LoginType,Mac,LogInStd,rKey,"
    '        M_ = M_ & "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier,p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix,p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,"
    '        M_ = M_ & "p_Setting,ps_rePrint,ps_EdSale," & ad & ") values (N'"
    '        M_ = M_ & txtCName.Text & "',N'" & txtPwd.Text & "',N'PC','','0','" & RegKey & "','" & ChkSale.CheckState & "','" & ChkSale_Sale.CheckState & "','" & ChkSale_Draft.CheckState & "','" & ChkSale_Trans.CheckState & "','"
    '        M_ = M_ & chkPurchase.CheckState & "','" & chkPur_Purchase.CheckState & "','" & chkPur_Draft.CheckState & "','" & chkPur_Sup.CheckState &
    '            "','" & chkRtn.CheckState & "','" & chkRtn_Sale.CheckState & "','" & chkRtn_Pur.CheckState & "','"
    '        M_ = M_ & chkRtn_Edit.CheckState & "','" & chkRtn_Rcd.CheckState & "','" & chkInOut.CheckState & "','" & chkInOut_In.CheckState & "','" &
    '            chkInOut_Out.CheckState & "','" & chkInOut_Fix.CheckState & "','"
    '        M_ = M_ & chkBalance.CheckState & "','" & chkBalance_SP.CheckState & "','" & chkBalance_CS.CheckState & "','" & chkBalance_IO.CheckState &
    '            "','" & chkBalance_PL.CheckState & "','"
    '        M_ = M_ & chkSetting.CheckState & "','" & ChkSale_rePrint.CheckState & "','" & ChkSale_EditSale.CheckState & "','"
    '        M_ = M_ & chkB_SP_S.CheckState & "','" & chkB_SP_P.CheckState & "','" & chkB_SP_St.CheckState & "','" & chkB_CS_C.CheckState &
    '            "','" & chkB_CS_S.CheckState & "','"
    '        M_ = M_ & chkB_IO_In.CheckState & "','" & chkB_IO_Out.CheckState & "','" & chkB_PL_PL.CheckState & "','" & chkB_PL_BL.CheckState & "','"
    '        M_ = M_ & chkSet_Info.CheckState & "','" & chkSet_Ac.CheckState & "','" & chkSet_Add.CheckState & "','" & chkSet_Ptr.CheckState & "','"
    '        M_ = M_ & chkSet_Log.CheckState & "','" & chkSet_Paid.CheckState & "','" & chkSet_Per.CheckState & "','" & ChkSCInOut.CheckState & "','" &
    '            chkB_SP_S_Prt.CheckState & "','1','" & chkRtn_EditStkAdj.CheckState & "','" & ChkSale_Order.CheckState & "') End;" ''chkRtn_Rcd_BPrice.CheckState
    '    Else
    '        M_ = M_ & "Update TblLogin Set UserName = N'" & txtCName.Text & "',PWD = N'" & txtPwd.Text & "',p_Sale = '" & ChkSale.CheckState & "',ps_Sale = '" & ChkSale_Sale.CheckState & "',ps_Draft = '" & ChkSale_Draft.CheckState & "',ps_Transfer = '" & ChkSale_Trans.CheckState & "',"
    '        M_ = M_ & "p_Purchase = '" & chkPurchase.CheckState & "',pp_Purchase = '" & chkPur_Purchase.CheckState & "',pp_Draft = '" & chkPur_Draft.CheckState & "',pp_Supplier = '" & chkPur_Sup.CheckState & "',p_Return = '" & chkRtn.CheckState & "',pr_Sale = '" & chkRtn_Sale.CheckState
    '        M_ = M_ & "',pr_Purchase = '" & chkRtn_Pur.CheckState & "',pr_Edit = '" & chkRtn_Edit.CheckState & "',pr_Record = '" & chkRtn_Rcd.CheckState & "',"
    '        M_ = M_ & "p_InOut = '" & chkInOut.CheckState & "',pio_In = '" & chkInOut_In.CheckState & "',pio_Out = '" & chkInOut_Out.CheckState & "',pio_Fix = '" & chkInOut_Fix.CheckState & "',p_Balance = '" & chkBalance.CheckState & "',pb_SP = '" & chkBalance_SP.CheckState
    '        M_ = M_ & "',pb_CS = '" & chkBalance_CS.CheckState & "',pb_IO = '" & chkBalance_IO.CheckState & "',pb_PL = '" & chkBalance_PL.CheckState & "',p_Setting = '" & chkSetting.CheckState & "',ps_rePrint = '" & ChkSale_rePrint.CheckState & "',"
    '        M_ = M_ & "ps_EdSale = '" & ChkSale_EditSale.CheckState & "',pb_SP_S = '" & chkB_SP_S.CheckState & "',pb_SP_P = '" & chkB_SP_P.CheckState & "',pb_SP_St = '" & chkB_SP_St.CheckState & "',"
    '        M_ = M_ & "pb_CS_C = '" & chkB_CS_C.CheckState & "',pb_CS_S = '" & chkB_CS_S.CheckState & "',pb_IO_In = '" & chkB_IO_In.CheckState & "',pb_IO_Out = '" & chkB_IO_Out.CheckState & "',"
    '        M_ = M_ & "pb_PL_PL = '" & chkB_PL_PL.CheckState & "',pb_PL_BL = '" & chkB_PL_BL.CheckState & "',"
    '        M_ = M_ & "p_Set_Info = '" & chkSet_Info.CheckState & "',p_Set_Ac = '" & chkSet_Ac.CheckState & "',p_Set_Add = '" & chkSet_Add.CheckState & "',p_Set_Ptr = '" & chkSet_Ptr.CheckState & "',"
    '        M_ = M_ & "p_Set_Log = '" & chkSet_Log.CheckState & "',p_Set_Paid = '" & chkSet_Paid.CheckState & "',p_Set_Per = '" & chkSet_Per.CheckState
    '        M_ = M_ & "',p_SC_IO = '" & ChkSCInOut.CheckState & "',pb_SP_S_Prt = '" & chkB_SP_S_Prt.CheckState & "',pr_Record_BPrice = '" & chkEdit_Tran_BPrice.CheckState & "'," &
    '            "pr_EditStkAdj = '" & chkRtn_EditStkAdj.CheckState & "',ps_Order='" & ChkSale_Order.CheckState & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';" ''chkRtn_Rcd_BPrice.CheckState

    '    End If
    '    If M_ <> "" Then
    '        If CreateTBL(M_) = True Then
    '            loadUper()
    '            txtClrs()
    '        Else
    '            MsgBox("Fail!")
    '        End If
    '    End If


    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If txtCName.Text.Trim = "" Or txtPwd.Text.Trim = "" Then
            MsgBox("အမည်နှင့် လျှို့ဝှက်နံပါတ်ထည့်ပါ။")
            Exit Sub
        End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtCName") = txtCName.Text
        jsonObjectnew("txtPwd") = txtPwd.Text
        jsonObjectnew("ChkSale") = B_to_Int(ChkSale.CheckState).ToString
        jsonObjectnew("ChkSale_Sale") = B_to_Int(ChkSale_Sale.CheckState).ToString
        jsonObjectnew("ChkSale_Draft") = B_to_Int(ChkSale_Draft.CheckState).ToString
        jsonObjectnew("ChkSale_Trans") = B_to_Int(ChkSale_Trans.CheckState).ToString
        jsonObjectnew("chkPurchase") = B_to_Int(chkPurchase.CheckState).ToString
        jsonObjectnew("chkPur_Purchase") = B_to_Int(chkPur_Purchase.CheckState).ToString
        jsonObjectnew("chkPur_Draft") = B_to_Int(chkPur_Draft.CheckState).ToString
        jsonObjectnew("chkPur_Sup") = B_to_Int(chkPur_Sup.CheckState).ToString
        jsonObjectnew("chkRtn_Edit") = B_to_Int(chkRtn_Edit.CheckState).ToString
        jsonObjectnew("chkRtn_Rcd") = B_to_Int(chkRtn_Rcd.CheckState).ToString
        jsonObjectnew("chkInOut") = B_to_Int(chkInOut.CheckState).ToString
        jsonObjectnew("chkInOut_In") = B_to_Int(chkInOut_In.CheckState).ToString
        jsonObjectnew("chkInOut_Out") = B_to_Int(chkInOut_Out.CheckState).ToString
        jsonObjectnew("chkInOut_Fix") = B_to_Int(chkInOut_Fix.CheckState).ToString
        jsonObjectnew("chkBalance") = B_to_Int(chkBalance.CheckState).ToString
        jsonObjectnew("chkBalance_SP") = B_to_Int(chkBalance_SP.CheckState).ToString
        jsonObjectnew("chkRtn") = B_to_Int(chkRtn.CheckState).ToString
        jsonObjectnew("chkRtn_Sale") = B_to_Int(chkRtn_Sale.CheckState).ToString
        jsonObjectnew("chkRtn_Pur") = B_to_Int(chkRtn_Pur.CheckState).ToString
        jsonObjectnew("chkBalance_CS") = B_to_Int(chkBalance_CS.CheckState).ToString
        jsonObjectnew("chkBalance_IO") = B_to_Int(chkBalance_IO.CheckState).ToString
        jsonObjectnew("chkBalance_PL") = B_to_Int(chkBalance_PL.CheckState).ToString
        jsonObjectnew("chkSetting") = B_to_Int(chkSetting.CheckState).ToString
        jsonObjectnew("ChkSale_rePrint") = B_to_Int(ChkSale_rePrint.CheckState).ToString
        jsonObjectnew("ChkSale_EditSale") = B_to_Int(ChkSale_EditSale.CheckState).ToString
        jsonObjectnew("chkB_SP_S") = B_to_Int(chkB_SP_S.CheckState).ToString
        jsonObjectnew("chkB_SP_P") = B_to_Int(chkB_SP_P.CheckState).ToString
        jsonObjectnew("chkB_SP_St") = B_to_Int(chkB_SP_St.CheckState).ToString
        jsonObjectnew("chkB_CS_C") = B_to_Int(chkB_CS_C.CheckState).ToString
        jsonObjectnew("chkB_CS_S") = B_to_Int(chkB_CS_S.CheckState).ToString
        jsonObjectnew("chkB_IO_In") = B_to_Int(chkB_IO_In.CheckState).ToString
        jsonObjectnew("chkB_IO_Out") = B_to_Int(chkB_IO_Out.CheckState).ToString
        jsonObjectnew("chkB_PL_PL") = B_to_Int(chkB_PL_PL.CheckState).ToString
        jsonObjectnew("chkB_PL_BL") = B_to_Int(chkB_PL_BL.CheckState).ToString
        jsonObjectnew("chkSet_Info") = B_to_Int(chkSet_Info.CheckState).ToString
        jsonObjectnew("chkSet_Ac") = B_to_Int(chkSet_Ac.CheckState).ToString
        jsonObjectnew("chkSet_Add") = B_to_Int(chkSet_Add.CheckState).ToString
        jsonObjectnew("chkSet_Ptr") = B_to_Int(chkSet_Ptr.CheckState).ToString
        jsonObjectnew("chkSet_Log") = B_to_Int(chkSet_Log.CheckState).ToString
        jsonObjectnew("chkSet_Paid") = B_to_Int(chkSet_Paid.CheckState).ToString
        jsonObjectnew("chkSet_Per") = B_to_Int(chkSet_Per.CheckState).ToString
        jsonObjectnew("ChkSCInOut") = B_to_Int(ChkSCInOut.CheckState).ToString
        jsonObjectnew("chkB_SP_S_Prt") = B_to_Int(chkB_SP_S_Prt.CheckState).ToString
        jsonObjectnew("chkRtn_EditStkAdj") = B_to_Int(chkRtn_EditStkAdj.CheckState).ToString
        jsonObjectnew("ChkSale_Order") = B_to_Int(ChkSale_Order.CheckState).ToString
        jsonObjectnew("chkEdit_Tran_BPrice") = B_to_Int(chkEdit_Tran_BPrice.CheckState).ToString '50

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/UpdatPermissionLogin", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                loadUper()
                txtClrs()
            End If
            MsgBox(responseDictnew("message"))
        End If

    End Sub
    Private Function B_to_Int(ByVal c As CheckState) As Integer
        If c = CheckState.Checked Then
            Return 1
        Else
            Return 0
        End If
    End Function
    Private Sub ChkSale_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSale.CheckedChanged
        grpSale.Enabled = ChkSale.Checked
    End Sub
    Private Sub chkPurchase_CheckedChanged(sender As Object, e As EventArgs) Handles chkPurchase.CheckedChanged
        grpPurchase.Enabled = chkPurchase.Checked
    End Sub
    Private Sub chkRtn_CheckedChanged(sender As Object, e As EventArgs) Handles chkRtn.CheckedChanged
        grpRtn.Enabled = chkRtn.Checked
    End Sub
    Private Sub chkInOut_CheckedChanged(sender As Object, e As EventArgs) Handles chkInOut.CheckedChanged
        grpIO.Enabled = chkInOut.Checked
    End Sub
    Private Sub chkBalance_CheckedChanged(sender As Object, e As EventArgs) Handles chkBalance.CheckedChanged
        grpBalance.Enabled = chkBalance.Checked
    End Sub
    Private Sub chkSetting_CheckedChanged(sender As Object, e As EventArgs) Handles chkSetting.CheckedChanged
        grpSetting.Enabled = chkSetting.Checked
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


    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles ContextMenuStrip1.MouseLeave
        ContextMenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles ContextMenuStrip1.Paint
        Form_Gradient(Me.ContextMenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub UCSet_Permission_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        DesignDGV(DgvAcc)
    End Sub

End Class
