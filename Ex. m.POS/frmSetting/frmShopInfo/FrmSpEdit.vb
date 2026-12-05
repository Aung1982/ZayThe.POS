Imports System.Data.Entity.Core
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core.Spreadsheet
Public Class FrmSpEdit
    Public DoAction As String

    'Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
    '    Try
    '        '=========
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        da = New SqlDataAdapter(v1, conn)
    '        da.Fill(ds, "E")
    '        With DgvEdit
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 6
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "gName"

    '                .Columns(1).HeaderText = "အမည်"
    '                .Columns(1).Width = 250

    '                If FindType = "InOut" Then
    '                    .Columns(2).Visible = False
    '                    .Columns(3).Visible = False
    '                    .Columns(4).Visible = False
    '                    .Columns(5).Visible = False
    '                End If
    '                If FindType = "Bank" Then
    '                    .Columns(1).HeaderText = "ဘဏ်"
    '                    .Columns(1).DataPropertyName = "gName"

    '                    .Columns(2).HeaderText = "အကောင့်နံပါတ်"
    '                    .Columns(2).DataPropertyName = "UName"

    '                    .Columns(3).HeaderText = "စာရင်းဖွင့် လက်ကျန်"
    '                    .Columns(3).DataPropertyName = "Price"
    '                    .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    '                    .Columns(3).DefaultCellStyle.Format = "N2"
    '                    .Columns(3).Width = 100

    '                    .Columns(4).DataPropertyName = "AID"
    '                    .Columns(5).DataPropertyName = "rKey"
    '                    .Columns(2).Visible = True
    '                    .Columns(3).Visible = True
    '                Else

    '                    If (FindType = "Store" Or FindType = "Catg" Or FindType = "Unit" Or FindType = "Counter" Or FindType = "UnitPk" Or FindType = "SPName") Then
    '                        .Columns(2).DataPropertyName = "AID"
    '                        .Columns(3).DataPropertyName = "rKey"

    '                        .Columns(2).Visible = False
    '                        .Columns(3).Visible = False
    '                    End If

    '                    If (FindType = "Service") Then
    '                        .Columns(2).Visible = True
    '                        .Columns(3).Visible = True

    '                        .Columns(1).HeaderText = "အမည်"
    '                        .Columns(1).Width = 250

    '                        .Columns(2).DataPropertyName = "UName"
    '                        .Columns(2).HeaderText = "Unit"
    '                        .Columns(2).Width = 100

    '                        .Columns(3).DataPropertyName = "Price"
    '                        .Columns(3).HeaderText = "Price"
    '                        .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    '                        .Columns(3).DefaultCellStyle.Format = "N2"
    '                        .Columns(3).Width = 100

    '                        .Columns(4).DataPropertyName = "AID"
    '                        .Columns(5).DataPropertyName = "rKey"
    '                    End If
    '                End If
    '                .Columns(4).Visible = False
    '                .Columns(5).Visible = False

    '                .DataSource = ds.Tables("E")
    '                .DefaultCellStyle.WrapMode = DataGridViewTriState.True
    '                .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub

    Public Sub ReportSellByDate() 'ByVal v1 As String, ByVal FindType As String)
        Try

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            'jsonObject("Qury") = v1
            jsonObject("DoAction") = DoAction
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetSpEdit", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
                Exit Sub
            End If

            With DgvEdit
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "gName"

                    .Columns(1).HeaderText = "အမည်"
                    .Columns(1).Width = 250

                    If DoAction = "InOut" Then
                        .Columns(2).Visible = False
                        .Columns(3).Visible = False
                        .Columns(4).Visible = False
                        .Columns(5).Visible = False
                    End If
                    If DoAction = "Bank" Then
                        .Columns(1).HeaderText = "ဘဏ်"
                        .Columns(1).DataPropertyName = "gName"

                        .Columns(2).HeaderText = "အကောင့်နံပါတ်"
                        .Columns(2).DataPropertyName = "UName"

                        .Columns(3).HeaderText = "စာရင်းဖွင့် လက်ကျန်"
                        .Columns(3).DataPropertyName = "Price"
                        .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                        .Columns(3).DefaultCellStyle.Format = "N2"
                        .Columns(3).Width = 100

                        .Columns(4).DataPropertyName = "AID"
                        .Columns(5).DataPropertyName = "rKey"
                        .Columns(2).Visible = True
                        .Columns(3).Visible = True
                    Else

                        If (DoAction = "Store" Or DoAction = "Catg" Or DoAction = "Unit" Or DoAction = "Counter" Or DoAction = "UnitPk" Or DoAction = "SPName") Then
                            .Columns(2).DataPropertyName = "AID"
                            .Columns(3).DataPropertyName = "rKey"

                            .Columns(2).Visible = False
                            .Columns(3).Visible = False
                        End If

                        If (DoAction = "Service") Then
                            .Columns(2).Visible = True
                            .Columns(3).Visible = True

                            .Columns(1).HeaderText = "အမည်"
                            .Columns(1).Width = 250

                            .Columns(2).DataPropertyName = "UName"
                            .Columns(2).HeaderText = "Unit"
                            .Columns(2).Width = 100

                            .Columns(3).DataPropertyName = "Price"
                            .Columns(3).HeaderText = "Price"
                            .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                            .Columns(3).DefaultCellStyle.Format = "N2"
                            .Columns(3).Width = 100

                            .Columns(4).DataPropertyName = "AID"
                            .Columns(5).DataPropertyName = "rKey"
                        End If
                    End If
                    .Columns(4).Visible = False
                    .Columns(5).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Sub Load_Title() 'ByVal v1 As String)
        Try
            '   Rnt = "Select DISTINCT  Abt From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 and Abt <> ''"
            '   Dim Rnt As String = "Select DISTINCT  Abt From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 and Abt <> ''"
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetLoadExpTitle", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(v1, conn)
            'da.Fill(ds, "E")
            With DataGridView1
                .Rows.Clear()
                If dt.Rows().Count > 0 Then
                    For i As Integer = 0 To dt.Rows().Count - 1
                        .Rows.Add()
                        .Rows(i).Cells(0).Value = i + 1
                        .Rows(i).Cells(1).Value = dt.Rows(i).Item("Abt").ToString
                    Next
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGr1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DataGridView1.MouseClick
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
                        MenuStrip2.Location = New Point(e.X, e.Y + 10)
                        MenuStrip2.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvEdit.MouseClick
        Try
            If DgvEdit.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvEdit.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvEdit.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvEdit.HitTest(e.X, e.Y)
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
    Private Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select UName From TblUnit Where Std <> 'pk'", con_off)
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmServicesAdd.cboUnit.DataSource = ds.Tables("A")
        FrmServicesAdd.cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub UCEditDelete_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        DesignDGV(DgvEdit)
        DesignDGV(DataGridView1)
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Title))
        'MenuStrip2.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Title))
        MenuStrip2.Hide()

        DataGridView1.DefaultCellStyle.Font = Ft11b
        DataGridView1.ColumnHeadersDefaultCellStyle.Font = Ft11

        DgvEdit.DefaultCellStyle.Font = Ft11b
        DgvEdit.ColumnHeadersDefaultCellStyle.Font = Ft11

        LoadUnit()
        DgvEdit.Visible = True
        DataGridView1.Visible = False
        Button1.Visible = False
        'Dim Rnt As String = ""
        Select Case DoAction
            Case "Store"
                Button1.Visible = True
                Button1.Text = "ဆိုင်/ဆိုင်ခွဲထည့်ရန်"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
            Case "Counter"
                Button1.Visible = True
                Button1.Text = "ကောင်တာထည့်ရန်"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
            Case "Catg"
                Button1.Visible = True
                Button1.Text = "အမျိုးအစား ထည့်ရန်"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Catg As gName,AID,rKey From TblCatg Where rKey = '" & RegKey & "'"
            Case "Unit"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std <> 'pk'"
            Case "UnitPk"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std = 'pk'"
            Case "Service"
                Button1.Visible = True
                Button1.Text = "ဝန်ဆောင်မှု ထည့်ရန်"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SName As gName,Price,UName,AID,rKey From TblServices Where rKey = '" & RegKey & "'"
            Case "Bank"
                Button1.Visible = True
                Button1.Text = "ဘဏ်အကောင့်ထည့်ရန်"
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,BName As gName,OAmt as Price,AccNo As UName,AID,rKey From TblBankAcc Where rKey = '" & RegKey & "'"
            Case "InOut"
                DgvEdit.Visible = False
                DataGridView1.Visible = True
                Button1.Visible = False
                'Rnt = "Select DISTINCT  Abt From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 and Abt <> ''"
                Load_Title() 'Rnt)
                Exit Sub
            Case "SPName"
                'TblSaleInSP (AID int IDENTITY,SPName nvarchar(200),rKey
                'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SPName As gName,AID,rKey From TblSaleInSP Where rKey = '" & RegKey & "'"
                Button1.Visible = True
                Button1.Text = "အရောင်းဝန်ထမ်း ထည့်ရန်"
        End Select
        ReportSellByDate() 'Rnt, DoAction)

    End Sub
    Private Sub Edit_Title()
        MenuStrip2.Hide()
        Try
            With FrmEditTitle
                .txtOName.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = DataGridView1.CurrentRow.Cells(1).Value.ToString
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            Dim GTbl As String = GetDbTbl()
            Select Case GTbl
                Case "TblBankAcc"
                    With FrmAddBank
                        .txtOName.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                        .txtBName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                        .txtAcNo.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                        .txtAmount.Text = DgvEdit.CurrentRow.Cells(3).Value
                        .AID.Text = DgvEdit.CurrentRow.Cells(4).Value
                        .ShowDialog()
                    End With
                Case "TblServices"
                    With FrmServicesAdd
                        .txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                        .txtName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                        .cboUnit.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                        .txtPrice.Text = DgvEdit.CurrentRow.Cells(3).Value
                        .AID.Text = DgvEdit.CurrentRow.Cells(4).Value
                        .ShowDialog()
                    End With
                Case Else
                    With FrmAddOther
                        .Text = GetName()
                        .txtName.Text = DgvEdit.CurrentRow.Cells(1).Value
                        .txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value
                        .AID.Text = DgvEdit.CurrentRow.Cells(2).Value
                        .ShowDialog()
                    End With
            End Select
        Catch ex As Exception

        End Try
    End Sub
    Private Function GetName() As String
        Dim Rtn As String = ""
        Select Case DoAction
            Case "Store"
                Rtn = "ဆိုင်/ဆိုင်ခွဲ"
            Case "Catg"
                Rtn = "ကုန်ပစ္စည်း အမျိုးအစာ"
            Case "Unit" 'Unit
                Rtn = "Unit"
            Case "UnitPk" 'Unit
                Rtn = "ပါကင် Unit"
            Case "Service"
                Rtn = "ဝန်ဆောင်မှု"
            Case "Counter"
                Rtn = "ကောင်တာ"
            Case "Bank"
                Rtn = "ဘဏ်အကောင့်"
            Case "InOut"
                Rtn = "ဝင်ငွေ ထွက်ငွေ ခေါင်းစဉ်"
            Case "SPName"
                Rtn = "အရောင်းဝန်ထမ်းအမည်"
        End Select
        Return Rtn
    End Function
    Private Function GetDbTbl() As String
        Dim Rtn As String = ""
        Select Case DoAction
            Case "Store"
                Rtn = "TblStore"
            Case "Catg"
                Rtn = "TblCatg"
            Case "Unit"
                Rtn = "TblUnit"
            Case "UnitPk"
                Rtn = "TblUnit"
            Case "Service"
                Rtn = "TblServices"
            Case "Counter"
                Rtn = "TblCounter"
            Case "Bank"
                Rtn = "TblBankAcc"
            Case "InOut"
                Rtn = "TblBalance"
            Case "SPName"
                Rtn = "TblSaleInSP"
                'TblSaleInSP (AID int IDENTITY,SPName nvarchar(200),rKey
        End Select
        'TblSaleInSP,TblUnit,
        Return Rtn
    End Function
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim PPtStore As String = ""
            Dim StrMsg As String = ""
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim GTbl As String = GetDbTbl()
                If GTbl = "" Then
                    MsgBox("Invalid Delete!")
                End If
                If GTbl = "TblBalance" Then
                    MsgBox("ဝင်ငွေ ထွက်ငွေ ခေါင်းစဉ် ကိုဖျက်မရပါ။")
                End If

                Dim AID_ As Integer = 0
                Dim AID_SqLite As Integer = 0
                Dim Name_ As String = DgvEdit.CurrentRow.Cells(1).Value.ToString
                If GTbl = "TblServices" Or GTbl = "TblBankAcc" Then
                    AID_ = DgvEdit.CurrentRow.Cells(4).Value
                Else
                    AID_ = DgvEdit.CurrentRow.Cells(2).Value
                End If
                'TblBankAcc
                If AID_ > 0 Then
                    'bank
                    If GTbl = "TblBankAcc" Then
                        Name_ = DgvEdit.CurrentRow.Cells(2).Value.ToString
                        Dim Chk_AID As Integer = GetStockAIDByStore("CashType", Name_, "TblBalance")
                        ' GetString_to_ID("Select Top(1) AID From TblBalance Where CashType = N'" & Name_ & "' and rKey = '" & RegKey & "'")
                        If Chk_AID > 0 Then
                            MsgBox("Already Used, Can't Delete!")
                            Exit Sub
                        Else
                            AID_SqLite = GetString_to_ID_off("Select AID From TblBankAcc Where AccNo = '" & Name_ & "' LIMIT 1")
                        End If
                    End If

                    If GTbl = "TblCounter" Then
                        If LoginCounter = Name_ Then
                            MsgBox("လက်ရှိအသုံးပြုနေသော Counter ဖြစ်သည် ဖျက်မရပါ။")
                            Exit Sub
                        End If
                        AID_SqLite = GetString_to_ID_off("Select AID From TblCounter Where Counter = '" & Name_ & "' LIMIT 1")
                    End If

                    If GTbl = "TblStore" Then
                        If LoginStore = Name_ Then
                            MsgBox("လက်ရှိအသုံးပြုနေသော ဆိုင်/ဆိုင်ခွဲ ဖြစ်သည် ဖျက်မရပါ။")
                            Exit Sub
                        End If
                        Dim Chk_AID As Integer = GetStockAIDByStore("Store", Name_, "TblStock") ' = GetString_to_ID("Select Top(1) AID From TblStock Where Store = N'" & Name_ & "' and rKey = '" & RegKey & "'")
                        If Chk_AID > 0 Then
                            MsgBox("Already Used, Can't Delete!")
                            Exit Sub
                        Else
                            AID_SqLite = GetString_to_ID_off("Select AID From TblStore Where Store = '" & Name_ & "' LIMIT 1")
                        End If

                        PPtStore = "have" '"Update TblAccount Set PrttStore = '' Where rKey = '" & RegKey & "';"
                        StrMsg = "ဆိုင် / ဆိုင်ခွဲများကို ပြင်ခြင်း / ဖျက်ခြင်းများ ပြုလုပ်လျှင် Account အလိုက် ခွင့်ပြု့ ဆိုင် / ဆိုင်ခွဲများ ပြန်လည် သတ်မှတ်ပေးရမည်။"
                    End If
                    'Check For Catg
                    If GTbl = "TblCatg" Then
                        Dim Chk_AID As Integer = GetStockAIDByStore("Catg", Name_, "TblStock") ' GetString_to_ID("Select Top(1) AID From TblStock Where Catg = N'" & Name_ & "' and rKey = '" & RegKey & "'")
                        If Chk_AID > 0 Then
                            MsgBox("Already Used, Can't Delete!")
                            Exit Sub
                        Else
                            AID_SqLite = GetString_to_ID_off("Select AID From TblCatg Where Catg = '" & Name_ & "' LIMIT 1")
                        End If
                    End If

                    Dim Std As Boolean = False
                    Dim jsonObjectnew As New JObject()
                    'jsonObjectnew("SqlQuy") = "Delete From " & GTbl & " where AID = '" & AID_ & "';" & PPtStore
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("AID") = AID_.ToString
                    jsonObjectnew("Tbl") = GTbl
                    jsonObjectnew("PrttStore") = PPtStore
                    jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
                    jsonObjectnew("LoginUser") = LoginUser
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("DoAction") = DoAction
                    jsonObjectnew("AID_SqLite") = AID_SqLite
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoDeleteShopOtherTable", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            Std = True
                        Else
                            Std = False
                        End If
                    End If

                    ' If CreateTBL("Delete From " & GTbl & " where AID = '" & AID_ & "';" & PPtStore) = True Then
                    If Std Then
                        DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                        MsgBox("Delete Complete! " & StrMsg)
                    End If
                Else
                    MsgBox("Invalid Delete!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Function GetStockAIDByStore(ByVal ClmName As String, ByVal ClmValue As String, ByVal TblName As String) As Integer
        Try
            Dim rtn As Integer = 0
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("ClmName") = ClmName
            jsonObjectnew("ClmValue") = ClmValue
            jsonObjectnew("TblName") = TblName
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/GetStockAIDByStore", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                rtn = ChangeNumber(responseDictnew("message").ToString())
            End If
            Return rtn

        Catch ex As Exception
            Return 0
        End Try
    End Function
    'Private Sub Dele()
    '    MenuStrip1.Hide()
    '    Try
    '        Dim PPtStore As String = ""
    '        Dim StrMsg As String = ""
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Dim GTbl As String = GetDbTbl()
    '            If GTbl = "" Then
    '                MsgBox("Invalid Delete!")
    '            End If
    '            If GTbl = "TblBalance" Then
    '                MsgBox("ဝင်ငွေ ထွက်ငွေ ခေါင်းစဉ် ကိုဖျက်မရပါ။")
    '            End If

    '            Dim AID_ As Integer = 0
    '            Dim AID_SqLite As Integer = 0
    '            Dim Name_ As String = DgvEdit.CurrentRow.Cells(1).Value.ToString
    '            If GTbl = "TblServices" Or GTbl = "TblBankAcc" Then
    '                AID_ = DgvEdit.CurrentRow.Cells(4).Value
    '            Else
    '                AID_ = DgvEdit.CurrentRow.Cells(2).Value
    '            End If
    '            'TblBankAcc
    '            If AID_ > 0 Then
    '                'bank
    '                If GTbl = "TblBankAcc" Then
    '                    Name_ = DgvEdit.CurrentRow.Cells(2).Value.ToString
    '                    Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblBalance Where CashType = N'" & Name_ & "' and rKey = '" & RegKey & "'")
    '                    If Chk_AID > 0 Then
    '                        MsgBox("Already Used, Can't Delete!")
    '                        Exit Sub
    '                    Else
    '                        AID_SqLite = GetString_to_ID_off("Select AID From TblBankAcc Where AccNo = '" & Name_ & "' LIMIT 1")
    '                    End If
    '                End If
    '                'end bank
    '                'If GTbl = "TblServices" Then
    '                '    AID_SqLite = GetString_to_ID_off("Select AID From TblServices Where SName = '" & Name_ & "' LIMIT 1")
    '                'End If
    '                If GTbl = "TblCounter" Then
    '                    If LoginCounter = Name_ Then
    '                        MsgBox("လက်ရှိအသုံးပြုနေသော Counter ဖြစ်သည် ဖျက်မရပါ။")
    '                        Exit Sub
    '                    End If
    '                    AID_SqLite = GetString_to_ID_off("Select AID From TblCounter Where Counter = '" & Name_ & "' LIMIT 1")
    '                End If

    '                If GTbl = "TblStore" Then
    '                    If LoginStore = Name_ Then
    '                        MsgBox("လက်ရှိအသုံးပြုနေသော ဆိုင်/ဆိုင်ခွဲ ဖြစ်သည် ဖျက်မရပါ။")
    '                        Exit Sub
    '                    End If
    '                    Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Store = N'" & Name_ & "' and rKey = '" & RegKey & "'")
    '                    If Chk_AID > 0 Then
    '                        MsgBox("Already Used, Can't Delete!")
    '                        Exit Sub
    '                    Else
    '                        AID_SqLite = GetString_to_ID_off("Select AID From TblStore Where Store = '" & Name_ & "' LIMIT 1")
    '                    End If

    '                    PPtStore = "have" '"Update TblAccount Set PrttStore = '' Where rKey = '" & RegKey & "';"
    '                    StrMsg = "ဆိုင် / ဆိုင်ခွဲများကို ပြင်ခြင်း / ဖျက်ခြင်းများ ပြုလုပ်လျှင် Account အလိုက် ခွင့်ပြု့ ဆိုင် / ဆိုင်ခွဲများ ပြန်လည် သတ်မှတ်ပေးရမည်။"
    '                End If
    '                'Check For Catg
    '                If GTbl = "TblCatg" Then
    '                    Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Catg = N'" & Name_ & "' and rKey = '" & RegKey & "'")
    '                    If Chk_AID > 0 Then
    '                        MsgBox("Already Used, Can't Delete!")
    '                        Exit Sub
    '                    Else
    '                        AID_SqLite = GetString_to_ID_off("Select AID From TblCatg Where Catg = '" & Name_ & "' LIMIT 1")
    '                    End If
    '                End If

    '                Dim Std As Boolean = False
    '                Dim jsonObjectnew As New JObject()
    '                'jsonObjectnew("SqlQuy") = "Delete From " & GTbl & " where AID = '" & AID_ & "';" & PPtStore
    '                jsonObjectnew("RegKey") = RegKey
    '                jsonObjectnew("AID") = AID_.ToString
    '                jsonObjectnew("Tbl") = GTbl
    '                jsonObjectnew("PrttStore") = PPtStore
    '                jsonObjectnew("LoginDate") = LoginDate.ToString("yyyy-MM-dd")
    '                jsonObjectnew("LoginUser") = LoginUser
    '                jsonObjectnew("Name_") = Name_
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString() '"Shop/DoExecuteQuery"
    '                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoDeleteShopOtherTable", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    If responseDictnew("std") = 0 Then
    '                        Std = True
    '                    Else
    '                        Std = False
    '                    End If
    '                End If

    '                ' If CreateTBL("Delete From " & GTbl & " where AID = '" & AID_ & "';" & PPtStore) = True Then
    '                If Std Then
    '                    Dim sqLite_ As String = ""
    '                    Select Case DoAction
    '                        Case "TblBankAcc"
    '                            sqLite_ = "Delete From " & GTbl & " where AID = '" & AID_SqLite & "'"
    '                        Case "TblCounter"
    '                            sqLite_ = "Delete From " & GTbl & " where AID = '" & AID_SqLite & "'"
    '                        Case "TblStore"
    '                            sqLite_ = "Delete From " & GTbl & " where AID = '" & AID_SqLite & "'"
    '                        Case "TblCatg"
    '                            sqLite_ = "Delete From " & GTbl & " where AID = '" & AID_SqLite & "'"

    '                        Case "Unit"
    '                            sqLite_ = "Delete From TblUnit where UName = '" & Name_ & "' and Std <> 'Pk'"
    '                        Case "UnitPk"
    '                            sqLite_ = "Delete From TblUnit where UName = '" & Name_ & "' and Std = 'Pk'"
    '                        Case "Service"
    '                            sqLite_ = "Delete From TblServices where SName = '" & Name_ & "'"
    '                        Case "SPName"
    '                            sqLite_ = "Delete From TblSaleInSP where SPName = '" & Name_ & "'"
    '                    End Select
    '                    If sqLite_ <> "" Then CreateTBL_Off(sqLite_)
    '                    DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
    '                    MsgBox("Delete Complete! " & StrMsg)
    '                End If
    '            Else
    '                MsgBox("Invalid Delete!")
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case DoAction
            Case "Bank"
                With FrmAddBank
                    .txtOName.Text = ""
                    .AID.Text = ""
                    .ShowDialog()
                End With
            Case "Service"
                With FrmServicesAdd
                    .txtPrice.Text = ""
                    .cboUnit.Text = ""
                    .txtName.Text = ""
                    .txtOName.Text = ""
                    .AID.Text = ""
                    .ShowDialog()
                End With

            Case Else
                With FrmAddOther
                    .Text = GetName()
                    .AID.Text = ""
                    .ShowDialog()
                End With
        End Select
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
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
End Class