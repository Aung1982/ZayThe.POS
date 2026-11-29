Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net.Http
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class UCSRtn
    Public Shared U As UCSRtn
    Public Shared Dgv As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()

        Dgv = Me.DataGridView1
        AddHandler Dgv.MouseClick, AddressOf Dgv_MouseClick

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အရောင်း အရေအတွက်ပြင်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Items.Add("အရောင်းဖျက်ရန်", Nothing, New EventHandler(AddressOf DelSale))
        MenuStrip1.Hide()

        Button1.Enabled = False
        Button2.Enabled = False
        cboDoType.SelectedIndex = 0
        cboStore.Text = LoginStore

        If x_VrInPoint = True Then
            Dgv.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv.Columns(9).DefaultCellStyle.Format = "N2"
        Else
            Dgv.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv.Columns(9).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    'Public Shared Function ReportSellByDate(ByVal v1 As String) As Boolean
    '    Try
    '        Dgv = U.DataGridView1
    '    Catch ex As Exception

    '    End Try
    '    Try
    '        'TblSale AID, IDate, VNo, Barcode, StockName, Catg, Qty, Discount, Price, Store, CID, rKey, SaleType, AvAID, PPrice, UName, Tax
    '        'TblCProfile AID, CName, PhNo, Address, OAmt, rKey
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CID and rKey = '" & RegKey & "'),'') As CName,"
    '        Dim Stro As String = "ISNULL(PPrice,0) as PPrice,Catg,UName,SaleType,(Qty) as OrgQt,(CID) As C_AID,'' as BList,'' as BQty,'0' as EditStd,"
    '        Dim Sq_ As String = "Select " & SupName & Stro & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,AID,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty * (Price - ISNULL(Discount,0))) as Total,"
    '        Sq_ = Sq_ & "(Price - ISNULL(Discount,0) + ISNULL(Tax,0)) As SRate,CashType from TblSale As S " & v1
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 21
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Qt"
    '                .Columns(7).DataPropertyName = "UName"
    '                .Columns(8).DataPropertyName = "SRate"
    '                .Columns(9).DataPropertyName = "Total"
    '                .Columns(10).DataPropertyName = "SaleType"
    '                .Columns(11).DataPropertyName = "Store"
    '                .Columns(12).DataPropertyName = "CName"

    '                .Columns(13).DataPropertyName = "OrgQt"
    '                .Columns(14).DataPropertyName = "C_AID"
    '                .Columns(15).DataPropertyName = "EditStd"
    '                .Columns(16).DataPropertyName = "BList"
    '                .Columns(17).DataPropertyName = "BQty"
    '                .Columns(18).DataPropertyName = "PPrice"
    '                .Columns(19).DataPropertyName = "AID"
    '                .Columns(20).DataPropertyName = "CashType"
    '                .Columns(20).Visible = False
    '                .Columns(19).Visible = False
    '                .Columns(18).Visible = False
    '                .Columns(17).Visible = False
    '                .Columns(16).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(14).Visible = False
    '                .Columns(13).Visible = False

    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")

    '                R("Catg") = "Total"
    '                R("Qt") = r1
    '                R("Total") = r2

    '                ds.Tables("E").Rows.Add(R)
    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
    '                If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
    '                Return True
    '            Else
    '                Return False
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '        Return False
    '    End Try
    'End Function
    Public Shared Function GetSaleReturnData(ByVal vno As String, ByVal store As String) As Boolean
        Try
            Dgv = U.DataGridView1
        Catch ex As Exception

        End Try
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = vno
            jsonObject("cboStore") = store
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Return/GetSaleReturnData", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv
                .DataSource = Nothing
                If dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 21
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "SRate"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "SaleType"
                    .Columns(11).DataPropertyName = "Store"
                    .Columns(12).DataPropertyName = "CName"

                    .Columns(13).DataPropertyName = "OrgQt"
                    .Columns(14).DataPropertyName = "C_AID"
                    .Columns(15).DataPropertyName = "EditStd"
                    .Columns(16).DataPropertyName = "BList"
                    .Columns(17).DataPropertyName = "BQty"
                    .Columns(18).DataPropertyName = "PPrice"
                    .Columns(19).DataPropertyName = "AID"
                    .Columns(20).DataPropertyName = "CashType"
                    .Columns(20).Visible = False
                    .Columns(19).Visible = False
                    .Columns(18).Visible = False
                    .Columns(17).Visible = False
                    .Columns(16).Visible = False
                    .Columns(15).Visible = False
                    .Columns(14).Visible = False
                    .Columns(13).Visible = False

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")

                    R("Catg") = "Total"
                    R("Qt") = r1
                    R("Total") = r2

                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    Return True
                Else
                    Return False
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return False
        End Try
    End Function
    Private Sub DelSale()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                With Dgv.CurrentRow
                    .Cells(6).Value = 0
                    .Cells(9).Value = 0
                    .Cells(15).Value = "1"
                    .Cells(16).Value = ""
                    .Cells(17).Value = ""
                    Button1.Enabled = True
                    Button2.Enabled = False
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("အရောင်း အရေအတွက်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
                If Qty > 0 Then
                    With FrmSaleEdit
                        .txtQty.Text = Dgv.CurrentRow.Cells(6).Value
                        .OrgQty.Text = Dgv.CurrentRow.Cells(13).Value
                        .txtPrice.Text = Tp(Dgv.CurrentRow.Cells(8).Value)
                        .ShowDialog()
                    End With
                Else
                    MsgBox("Invalid Qty!")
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
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If Dgv.Rows.Count > 1 Then
                Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(13).Value.ToString)
                If Qty = 0 Then
                    MsgBox("Invalid Edit!")
                    Exit Sub
                End If
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 120)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Public Sub EditPurchase(ByVal Qt As Double)
        With Dgv.CurrentRow
            .Cells(6).Value = Qt
            .Cells(15).Value = "1"
            .Cells(16).Value = ""
            .Cells(17).Value = ""
            Button1.Enabled = True
            Button2.Enabled = False
        End With
    End Sub
    'Public Function ChkDelVr() As Boolean
    '    For i As Integer = 0 To Dgv.Rows.Count - 3
    '        With Dgv.Rows(i)
    '            Dim O_Qty As Double = .Cells(6).Value
    '            Dim S_Qty As Double = .Cells(13).Value
    '            If O_Qty > S_Qty Then
    '                MsgBox("အရောင်းအရေအတွက်ထက် ပြင်သောအရေအတွက်ကများနေသည်။(" & .Cells(4).Value & ")")
    '                Return False
    '            End If
    '        End With
    '    Next

    '    For i As Integer = 0 To Dgv.Rows.Count - 3
    '        With Dgv.Rows(i)
    '            .Cells(15).Value = "1"
    '            .Cells(6).Value = 0
    '        End With
    '    Next
    '    Return True
    'End Function

    Public Function CheckReturnQty() As String 'ByVal vNo As String, ByVal qlist As String, ByVal idList As String) As String
        Dim qtyList As String = ""
        Dim aidList As String = ""
        Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value.ToString

        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
                Dim AID As Integer = .Cells(19).Value
                If .Cells(15).Value = "1" Then
                    qtyList = qtyList & DefQty & "§"
                    aidList = aidList & AID & "§"
                End If
            End With
        Next
        Return CheckSaleReturnQty(b_VNo, qtyList, aidList)
        '.SrvName = wSrvAddress,
        '.SrvPwd = wSrvPassword,
        'Dim url = "http://" & SrvIPAddress & ":8090/api/Updated/chk_Rtn_qty_std"
    End Function


    'Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
    '    Try
    '        Dim qtyList As String = ""
    '        Dim aidList As String = ""
    '        Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value.ToString

    '        Dim StUpdSqLiteOth As String = ""
    '        Dim DefAmt As Double = 0
    '        Dim ExSq As String = ""
    '        Dim Ex_Sqlite As String = ""
    '        For i As Integer = 0 To Dgv.Rows.Count - 3
    '            With Dgv.Rows(i)
    '                Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
    '                Dim K_Bcode As String = .Cells(3).Value
    '                Dim K_Store As String = .Cells(11).Value
    '                Dim K_Date As Date = .Cells(1).Value
    '                Dim K_VNo As String = .Cells(2).Value
    '                Dim K_BPrice As Double = .Cells(18).Value
    '                Dim AID As Integer = .Cells(19).Value
    '                'SPC ရေးပြီး စစ်ရန် TblSale / Qty
    '                If .Cells(15).Value = "1" Then
    '                    qtyList = qtyList & DefQty & "§"
    '                    aidList = aidList & AID & "§"
    '                    If DefQty <> 0 Then
    '                        Dim E_Price As Double = .Cells(8).Value
    '                        Dim EQty As Double = .Cells(6).Value
    '                        If DelStd = False Then

    '                            DefAmt += (.Cells(13).Value * .Cells(8).Value) - (EQty * E_Price)
    '                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" & DefQty & "',RQty = RQty + '" &
    '                                DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & ",Remark = N'" & rmk & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            If K_Bcode <> "" Then
    '                                ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                                Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                                StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                            End If
    '                        Else
    '                            DefAmt += (DefQty * E_Price)
    '                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblSale SET RQtyRcd = RQtyRcd + '/" & DefQty & "',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq &
    '                                ",Remark = N'" & rmk & "' WHERE AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            If K_Bcode <> "" Then
    '                                ExSq = ExSq & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where Barcode = N'" & K_Bcode & "' and  Store = N'" & K_Store & "' and rKey = '" & RegKey & "';"
    '                                Ex_Sqlite = Ex_Sqlite & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                                StUpdSqLiteOth = StUpdSqLiteOth & "Update TblStock Set Qty = Qty + '" & DefQty & "' Where UPPER(Barcode) = UPPER('" & K_Bcode & "') and  UPPER(Store) = UPPER('" & K_Store & "');"
    '                            End If
    '                        End If
    '                        If K_Bcode <> "" Then
    '                            Dim PPQty As Double = DefQty
    '                            Dim CrStkQty As Double = GetString_to_Double("Select Top(1) Qty From TblStock Where rKey = '" & RegKey & "' and Barcode = N'" & K_Bcode & "' and Store = N'" & K_Store & "'")
    '                            If CrStkQty < 0 Then
    '                                PPQty = DefQty + CrStkQty
    '                            End If
    '                            If PPQty > 0 Then
    '                                ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                                ExSq = ExSq & K_Bcode & "','" & PPQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            End With
    '        Next
    '        'Pre checking Qty§
    '        Dim str As String = CheckReturnQty(b_VNo, qtyList, aidList)
    '        If str <> "" Then
    '            MsgBox("အရောင်းပြန်အမ်းပြီးသော ပစ္စည်းများဖြစ်ပါသည်။ ၎င်းတို့မှာ၊  " & str & " ထို့ကြောင့် အရောင်းပြန်အမ်းလုပ်မရပါ။")
    '            Exit Sub
    '        End If
    '        'End checking
    '        If ExSq <> "" Then
    '            Dim STime As String = Now.TimeOfDay().ToString()
    '            Dim b_Date As String = Dgv.Rows(0).Cells(1).Value

    '            Dim b_SAID As Integer = Dgv.Rows(0).Cells(14).Value
    '            Dim c_Type As String = Dgv.Rows(0).Cells(20).Value.ToString

    '            Dim CashAmt As Double = GetString_to_Double("Select Top(1) InAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '            Dim Ctr_Upd As Double = 0
    '            Dim Blc_Upd As Double = 0
    '            Dim B_Upd As String = ""
    '            If DefAmt < CashAmt Then
    '                B_Upd = "InAmt =  InAmt - '" & DefAmt & "'"
    '                Ctr_Upd = DefAmt
    '                Blc_Upd = DefAmt
    '            Else
    '                B_Upd = "InAmt =  InAmt - '" & CashAmt & "'"
    '                Blc_Upd = CashAmt
    '                Ctr_Upd = CashAmt
    '            End If
    '            If Blc_Upd > 0 Then
    '                Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " &
    '                                                    Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" &
    '                        b_SAID & "' and rKey = '" & RegKey & "';"
    '                Else
    '                    Ctr_Upd = 0
    '                End If
    '            End If
    '            ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'Sale Return','" & LoginDate & "','" & Now.TimeOfDay().ToString() &
    '                "',N'" & LoginUser & "','" & RegKey & "',N'Vou." & b_VNo & "');"
    '            If Ctr_Upd > 0 Then
    '                ExSq = ExSq & InOut_Qry(0, Ctr_Upd, "ကုန်ရောင်း vr. no. " & b_VNo & " အရောင်းပြန်ဝင်မှ နုတ်ငွေ", "", c_Type, b_VNo, STime)
    '            End If
    '            If Intr_Condi = True Then
    '                If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")

    '            End If
    '            If DelStd Then ExSq = ExSq & "Delete From TblRePrint  Where VrNo =N'" & b_VNo & "' and rKey = '" & RegKey & "';"
    '            If ExSq <> "" Then
    '                If CreateTBL(ExSq) = True Then
    '                    If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                    Dgv.DataSource = Nothing
    '                    MsgBox("အရောင်းပြင်ပြီးပါပြီ။")
    '                    Button1.Enabled = False
    '                    Button2.Enabled = False
    '                    txtSearch.Text = ""
    '                Else
    '                    MsgBox("Error")
    '                End If
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    'Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
    '    Try
    '        Dim str As String = CheckReturnQty()
    '        If str <> "" Then
    '            MsgBox("အရောင်းပြန်အမ်းပြီးသော ပစ္စည်းများဖြစ်ပါသည်။ ၎င်းတို့မှာ၊  " & str & " ထို့ကြောင့် အရောင်းပြန်အမ်းလုပ်မရပါ။")
    '            Exit Sub
    '        End If
    '        Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value.ToString
    '        Dim StUpdSqLiteOth As String = ""
    '        Dim DefAmt As Double = 0
    '        Dim ExSq As String = ""
    '        Dim Ex_Sqlite As String = ""
    '        For i As Integer = 0 To Dgv.Rows.Count - 3
    '            With Dgv.Rows(i)
    '                Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
    '                Dim K_Bcode As String = .Cells(3).Value
    '                Dim K_Store As String = .Cells(11).Value
    '                Dim K_Date As Date = .Cells(1).Value
    '                Dim K_VNo As String = .Cells(2).Value
    '                Dim K_BPrice As Double = .Cells(18).Value
    '                Dim AID As Integer = .Cells(19).Value
    '                'SPC ရေးပြီး စစ်ရန် TblSale / Qty
    '                If .Cells(15).Value = "1" Then

    '                    If DefQty <> 0 Then
    '                        Dim E_Price As Double = .Cells(8).Value
    '                        Dim EQty As Double = .Cells(6).Value
    '                        If DelStd = False Then
    '                            DefAmt += (.Cells(13).Value * .Cells(8).Value) - (EQty * E_Price)
    '                        Else
    '                            DefAmt += (DefQty * E_Price)

    '                        End If
    '                        If K_Bcode <> "" Then
    '                            Dim PPQty As Double = DefQty
    '                            Dim CrStkQty As Double = GetString_to_Double("Select Top(1) Qty From TblStock Where rKey = '" & RegKey & "' and Barcode = N'" & K_Bcode & "' and Store = N'" & K_Store & "'")
    '                            If CrStkQty < 0 Then
    '                                PPQty = DefQty + CrStkQty
    '                            End If
    '                            If PPQty > 0 Then
    '                                ExSq = ExSq & "INSERT INTO TblPurchasePrice (SName,Qty,Price,Store,rKey) values (N'"
    '                                ExSq = ExSq & K_Bcode & "','" & PPQty & "','" & K_BPrice & "',N'" & K_Store & "','" & RegKey & "');"
    '                            End If
    '                        End If
    '                    End If
    '                End If
    '            End With
    '        Next
    '        'Pre checking Qty§

    '        'End checking
    '        If ExSq <> "" Then
    '            Dim STime As String = Now.TimeOfDay().ToString()
    '            Dim b_Date As String = Dgv.Rows(0).Cells(1).Value

    '            Dim b_SAID As Integer = Dgv.Rows(0).Cells(14).Value
    '            Dim c_Type As String = Dgv.Rows(0).Cells(20).Value.ToString

    '            Dim CashAmt As Double = GetString_to_Double("Select Top(1) InAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '            Dim Ctr_Upd As Double = 0
    '            Dim Blc_Upd As Double = 0
    '            Dim B_Upd As String = ""
    '            If DefAmt < CashAmt Then
    '                B_Upd = "InAmt =  InAmt - '" & DefAmt & "'"
    '                Ctr_Upd = DefAmt
    '                Blc_Upd = DefAmt
    '            Else
    '                B_Upd = "InAmt =  InAmt - '" & CashAmt & "'"
    '                Blc_Upd = CashAmt
    '                Ctr_Upd = CashAmt
    '            End If
    '            If Blc_Upd > 0 Then
    '                Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " &
    '                                                    Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" &
    '                        b_SAID & "' and rKey = '" & RegKey & "';"
    '                Else
    '                    Ctr_Upd = 0
    '                End If
    '            End If


    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub

    Private Function isPaidToBalance(ByVal DelStd_ As Boolean) As String
        Dim rtnAmt As String = ""
        Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value.ToString
        Dim StUpdSqLiteOth As String = ""
        Dim DefAmt As Double = 0
        Dim ExSq As String = ""
        Dim Ex_Sqlite As String = ""
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
                Dim K_BPrice As Double = .Cells(18).Value
                'SPC ရေးပြီး စစ်ရန် TblSale / Qty
                If .Cells(15).Value = "1" Then
                    If DefQty <> 0 Then
                        Dim E_Price As Double = .Cells(8).Value
                        Dim EQty As Double = .Cells(6).Value
                        If DelStd_ = False Then
                            DefAmt += (.Cells(13).Value * .Cells(8).Value) - (EQty * E_Price)
                        Else
                            DefAmt += (DefQty * E_Price)
                        End If

                    End If
                End If
            End With
        Next
        'Pre checking Qty§
        'End checking
        If ExSq <> "" Then
            Dim b_Date As String = Dgv.Rows(0).Cells(1).Value
            Dim b_SAID As Integer = Dgv.Rows(0).Cells(14).Value
            'Dim CashAmt As Double = GetString_to_Double("Select Top(1) InAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and CAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
            Dim CashAmt As Double = 0
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("d_Date") = b_Date
            jsonObjectnew("d_VNo") = b_VNo
            jsonObjectnew("d_SAID") = b_SAID
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/GetSaleVrPaidAmount", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                Dim Out_Amt As String = responseDictnew("message").ToString()
                CashAmt = ChangeNumber(Out_Amt)
            End If
            'Dim Ctr_Upd As Double = 0
            Dim Blc_Upd As Double = 0
            Dim B_Upd As String = ""
            If DefAmt < CashAmt Then
                B_Upd = "InAmt =  InAmt - '" & DefAmt & "'"
                'Ctr_Upd = DefAmt
                Blc_Upd = DefAmt
            Else
                B_Upd = "InAmt =  InAmt - '" & CashAmt & "'"
                Blc_Upd = CashAmt
                'Ctr_Upd = CashAmt
            End If
            If Blc_Upd > 0 Then
                Dim d2 As Integer = MessageBox.Show("အရောင်းဘောက်ချာအတွက် သွင်းထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု Cancel အတွက် Amount: " &
                                                    Blc_Upd & " ကိုနုတ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    rtnAmt = B_Upd
                Else
                    rtnAmt = ""
                End If
            End If
        End If
        Return rtnAmt
    End Function
    Public Sub CallSaleReturn(ByVal DelStd As Boolean, ByVal rmk As String)
        Try
            Dim str As String = CheckReturnQty()
            If str <> "" Then
                MsgBox("အရောင်းပြန်အမ်းပြီးသော ပစ္စည်းများဖြစ်ပါသည်။ ၎င်းတို့မှာ၊  " & str & " ထို့ကြောင့် အရောင်းပြန်အမ်းလုပ်မရပါ။")
                Exit Sub
            End If
            Dim isEdit As Boolean = False
            Dim isPaidAmtQry As String = isPaidToBalance(DelStd)
            Dim orderListnew As New List(Of Dictionary(Of String, String))()
            For i As Integer = 0 To Dgv.Rows.Count - 3
                With Dgv.Rows(i)
                    'SPC ရေးပြီး စစ်ရန် TblSale / Qty
                    If .Cells(15).Value = "1" Then
                        Dim DefQty As Double = .Cells(13).Value - .Cells(6).Value
                        Dim K_Bcode As String = .Cells(3).Value

                        Dim K_BPrice As Double = .Cells(18).Value
                        Dim AID As Integer = .Cells(19).Value
                        Dim OrgQty13 As Double = .Cells(13).Value
                        Dim map As New Dictionary(Of String, String)()
                        map("DefQty") = CDec(DefQty)
                        map("K_BCode") = K_Bcode
                        map("K_BPrice") = CDec(K_BPrice)
                        map("AID") = AID.ToString
                        map("OrgQty13") = CDec(OrgQty13)
                        map("E_Price8") = CDec(.Cells(8).Value)
                        map("EQty6") = CDec(.Cells(6).Value)
                        orderListnew.Add(map)
                        isEdit = True
                    End If
                End With
            Next
            'Pre checking Qty§
            If isEdit = False Then
                MsgBox("ပြင်ဆင်ရမည့်အချက်အလက်မရှိပါ။")
                Exit Sub
            End If
            Dim b_VNo As String = Dgv.Rows(0).Cells(2).Value.ToString
            Dim K_Store As String = Dgv.Rows(0).Cells(11).Value
            Dim K_Date As String = Dgv.Rows(0).Cells(1).Value
            Dim b_SAID As Integer = Dgv.Rows(0).Cells(14).Value
            Dim c_Type As String = Dgv.Rows(0).Cells(20).Value.ToString
            '        //   ' If Intr_Condi = True Then exq_c = exq_c & SqLiteUpdateStock(exq_l, "TblStockUpd")
            If K_Store = "" Or K_Date = "" Or b_VNo = "" Then
                MsgBox("အချက်အလက်မပြည့်စုံပါ။")
                Exit Sub
            End If
            'End checking
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("b_VNo") = b_VNo
            jsonObjectnew("K_Date") = K_Date.ToString
            jsonObjectnew("DelStd") = DelStd
            jsonObjectnew("LoginDate") = LoginDate.ToString
            jsonObjectnew("rmk") = rmk
            jsonObjectnew("b_SAID") = b_SAID.ToString()
            jsonObjectnew("c_Type") = c_Type
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("LoginCounter") = LoginCounter
            jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString
            jsonObjectnew("K_Store") = K_Store
            jsonObjectnew("isPaidAmtQry") = isPaidAmtQry
            jsonObjectnew("address") = JArray.FromObject(orderListnew)
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Try
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/DoCallSaleCancel", jsonToSendnew)
                Dim std As Boolean = responseDictnew("std")
                If std = 0 Then
                    Dgv.DataSource = Nothing
                    MsgBox("အရောင်းပြင်ပြီးပါပြီ။")
                    Button1.Enabled = False
                    Button2.Enabled = False
                    txtSearch.Text = ""
                    Me.Cursor = Cursors.Arrow
                Else
                    MsgBox(responseDictnew("message").ToString())
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If cboStore.Text = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If txtSearch.Text <> "" Then
                    Me.Cursor = Cursors.WaitCursor
                    If GetSaleReturnData(txtSearch.Text, cboStore.Text) Then
                        Button2.Enabled = True
                    Else
                        Button2.Enabled = False
                    End If
                    Me.Cursor = Cursors.Arrow
                End If
        End Select
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                .Cells(6).Value = 0
                .Cells(15).Value = "1"
                .Cells(16).Value = ""
                .Cells(17).Value = ""
            End With
        Next
        With FrmSetRntRmk
            .ShowDialog()
            CallSaleReturn(True, .txtRmk.Text)
            'Edit_Purchaseing(True, .txtRmk.Text)
        End With
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmSetRntRmk
            .ShowDialog()
            CallSaleReturn(True, .txtRmk.Text)
            'Edit_Purchaseing(True, .txtRmk.Text)
        End With
    End Sub

    Private Sub UCSRtn_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Store From TblStore", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Store") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)

        cboStore.DataSource = ds.Tables("A")
        cboStore.DisplayMember = "Store"
        DesignDGV(DataGridView1)

        DataGridView1.Location = New Point(1, 134)
        DataGridView1.Width = 1091
        DataGridView1.Height = 478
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
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        With FrmFindSVrNo
            .ShowDialog()
            txtSearch.Text = .GetvrNo
            If cboStore.Text = "" Then
                MsgBox("Select Store!")
                Exit Sub
            End If
            If txtSearch.Text <> "" Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                'If ReportSellByDate(Sq & " and VNo = N'" & txtSearch.Text & "' and Qty <> 0 and Store = N'" & cboStore.Text & "'") = True Then
                If GetSaleReturnData(txtSearch.Text, cboStore.Text) Then
                        Button2.Enabled = True
                    Else
                        Button2.Enabled = False
                End If
            End If
        End With
    End Sub

End Class
