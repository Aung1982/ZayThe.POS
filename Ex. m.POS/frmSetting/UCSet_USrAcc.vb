Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
Imports Spire.Pdf.HtmlConverter
Public Class UCSet_USrAcc
    Public Shared U As UCSet_USrAcc
    Public Shared Dgv_Sale As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        lblReg.Text = RegKey
        lblRegPh1.Text = RegPhNo
        lblRegPh2.Text = RegPhNo2
        'lblSrvAdd.Text = SrvAddress
        lblDBName.Text = DbName
        Dgv_Sale = Me.DgvCust
        DesignDGV(Dgv_Sale)
        AddHandler Dgv_Sale.MouseClick, AddressOf Dgv_Sale_MouseClick
        ReportSellByDate()
    End Sub
    Public Sub ReportSellByDate()
        Try
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim PrtStore As String = "REPLACE(PrttStore, '£', ',') as prtStore,"
            'Dim Sq_ As String = "Select " & PrtStore & "ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey from TblAccount As S Where rKey = '" & RegKey & "' Order By AID"
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetUserAccount", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv_Sale
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UserName"
                    .Columns(2).DataPropertyName = "Pwd"
                    .Columns(3).DataPropertyName = "ExpDate"
                    .Columns(4).DataPropertyName = "LogInStd_79"
                    .Columns(5).DataPropertyName = "AID"
                    .Columns(6).DataPropertyName = "prtStore"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub UCSet_USrAcc_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        'If SrvCloud = "f" Then
        Button4.Visible = True
            MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
            MenuStrip1.Items.Add("ခွင့်ပြု ဆိုင်/ဆိုင်ခွဲ သတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf Define_Store))
            MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
            MenuStrip1.Hide()
        'Else
        '    MenuStrip1.Items.Clear()
        '    MenuStrip1.Items.Add("ခွင့်ပြု ဆိုင်/ဆိုင်ခွဲ သတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf Define_Store))
        '    MenuStrip1.Hide()
        '    Button4.Visible = False
        'End If
    End Sub
    Private Sub Define_Store()
        MenuStrip1.Hide()
        Try
            With FrmAccSetStore
                Dim StData As String = Dgv_Sale.CurrentRow.Cells(6).Value.ToString
                Dim AppData() As String = StData.Split(",")
                .DgvCust.Rows.Clear()
                'RegKey = AppData(0).Trim
                For i As Integer = 0 To AppData.Length - 1
                    If AppData(i) <> "" Then
                        .DgvCust.Rows.Add()
                        .DgvCust.Rows(i).Cells(0).Value = i + 1
                        .DgvCust.Rows(i).Cells(1).Value = AppData(i)
                    End If
                Next
                .txtAcc.Text = Dgv_Sale.CurrentRow.Cells(5).Value
                .ShowDialog()
                ReportSellByDate()
            End With
        Catch ex As Exception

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
    'Private Sub Dele()
    '    MenuStrip1.Hide()
    '    Try
    '        If Dgv_Sale.CurrentRow.Cells(1).Value.ToString = "Admin" Then
    '            MsgBox("Cann't Delete Admin Account!")
    '            Exit Sub
    '        End If
    '        Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            If CreateTBL("Delete From TblAccount where AID = '" & Dgv_Sale.CurrentRow.Cells(5).Value & "';") = True Then
    '                Dgv_Sale.Rows.Remove(Dgv_Sale.CurrentRow)
    '                MsgBox("Delete Complete!")
    '            Else
    '                MsgBox("Invalid Delete!")
    '            End If
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            If Dgv_Sale.CurrentRow.Cells(1).Value.ToString = "Admin" Then
                MsgBox("Cann't Delete Admin Account!")
                Exit Sub
            End If
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("AID") = Dgv_Sale.CurrentRow.Cells(5).Value.ToString
                jsonObjectnew("LoginDate") = LoginDate.ToString
                jsonObjectnew("LoginUser") = LoginUser
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("LoginAcc") = Dgv_Sale.CurrentRow.Cells(1).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/DoDeleteUserAccount", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dgv_Sale.Rows.Remove(Dgv_Sale.CurrentRow)
                        MsgBox("Delete Complete!")
                    Else
                        MsgBox("Invalid Delete!")
                    End If
                End If
                'If CreateTBL("Delete From TblAccount where AID = '" & Dgv_Sale.CurrentRow.Cells(5).Value & "';") = True Then
                '    Dgv_Sale.Rows.Remove(Dgv_Sale.CurrentRow)
                '    MsgBox("Delete Complete!")
                'Else
                '    MsgBox("Invalid Delete!")
                'End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            With FrmNewUserAcc
                .txtName.Text = Dgv_Sale.CurrentRow.Cells(1).Value
                .txtPwd.Text = Dgv_Sale.CurrentRow.Cells(2).Value
                .AID.Text = Dgv_Sale.CurrentRow.Cells(5).Value
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_Sale_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Sale.MouseClick
        Try
            If Dgv_Sale.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Sale.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Sale.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Sale.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 270)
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
        FrmNewUserAcc.AID.Text = ""
        FrmNewUserAcc.txtName.Text = ""
        FrmNewUserAcc.txtPwd.Text = ""
        FrmNewUserAcc.ShowDialog()
    End Sub
End Class
