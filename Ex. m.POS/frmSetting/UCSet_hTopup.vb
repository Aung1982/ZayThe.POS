Imports System.Data.SqlClient
Imports System.Globalization
Imports System.Resources
Imports Newtonsoft.Json.Linq

Public Class UCSet_hTopup
    Public Shared U As UCSet_hTopup
    Public Shared Dgv_Acc As DataGridView
    Dim culture As CultureInfo
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        Dgv_Acc = Me.DgvTopup
        ReportSellByDate(LoginDate, "") '" and IDate = '" & LoginDate & "'")
        lblTopUpAcc.Text = Ho_BankAcc
        Dim RW As Integer = lblTopUpAcc.Height - 21
        Dgv_Acc.Location = New Point(1, 132 + RW)
        Dim Dh As Integer = 477 ' 515 'Dgv_Acc.Height
        Dgv_Acc.Height = Dh - RW

        If x_VrInPoint = True Then
            Dgv_Acc.Columns(2).DefaultCellStyle.Format = "N2"
            Dgv_Acc.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            Dgv_Acc.Columns(2).DefaultCellStyle.Format = "N0"
            Dgv_Acc.Columns(3).DefaultCellStyle.Format = "N0"
        End If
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
    Public Sub ReportSellByDate(ByVal d1 As String, ByVal d2 As String)
        Try
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID DESC) AS Row,IDate,InAmt,OutAmt,AccNo,Remark,Abt,rKey from TblTopup" &
            '    " Where rKey = '" & RegKey & "'" & sq & " Order By AID DESC"
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")

            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("dt1") = d1
            jsonObject("dt2") = d2
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Setting/GetSettingTopup", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With DgvTopup
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "InAmt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "AccNo"
                    .Columns(5).DataPropertyName = "Abt"
                    .Columns(6).DataPropertyName = "Remark"

                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(InAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OutAmt)", "")
                    R("InAmt") = r0
                    R("OutAmt") = r2
                    dt.Rows.Add(R)
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    lblTotal.Text = Tp(r0 - r2)
                End If
            End With
            lblTotal.Text = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/GetTopupBalance", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                Dim Str As String = responseDictnew("message").ToString()
                If Str <> "" Then
                    lblTotal.Text = Tp(ChangeNumber(Str))
                End If
            End If

            'Dim Topup As Double = GetString_to_Double("Select (Sum(InAmt) - Sum(OutAmt)) As Blc from TblTopup Where rKey = '" & RegKey & "' Group By rKey")
            'lblTotal.Text = Tp(Topup)
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub UCSet_hTopup_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvTopup)
        DgvTopup.Location = New Point(1, 134)
        DgvTopup.Width = 1091
        DgvTopup.Height = 478
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        ReportSellByDate(txtSDate.Text, txtEDate.Text) '" and IDate Between '" & txtSDate.Text & "'  and '" & txtEDate.Text & "'")
    End Sub
End Class
