Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq
Public Class UCRptInOut
    Public Shared U As UCRptInOut
    Public Shared Dgv_InOut As DataGridView
    'Public Shared S_Cbo As ComboBox
    Public DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        txtTotal.Text = "0"
        cboStore.DataSource = Store_Table
        cboStore.DisplayMember = "Store"
        cboOption.SelectedIndex = 0
        If x_VrInPoint = True Then
            Dgv_InOut.Columns(3).DefaultCellStyle.Format = "N2"
            Dgv_InOut.Columns(4).DefaultCellStyle.Format = "N2"
            Dgv_InOut.Columns(5).DefaultCellStyle.Format = "N2"
        Else
            Dgv_InOut.Columns(3).DefaultCellStyle.Format = "N0"
            Dgv_InOut.Columns(4).DefaultCellStyle.Format = "N0"
            Dgv_InOut.Columns(5).DefaultCellStyle.Format = "N0"
        End If
        cboAbt.DataSource = AboutOut_Table
        cboAbt.DisplayMember = "Abt"
    End Sub
    Private Sub UCSupCust_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvInOut.Columns(4).HeaderText = "ထွက်ငွေ (" & Std_Currency & ")"
        DesignDGV(DgvInOut)
        Dgv_InOut = Me.DgvInOut

        Dgv_InOut.Location = New Point(1, 134)
        Dgv_InOut.Width = 1091
        Dgv_InOut.Height = 478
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        If DoSle = "Out" Then
            If pb_IO_Out = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        Else
            If pb_IO_In = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        End If
        Me.Cursor = Cursors.WaitCursor
        UCRptOut.Do_Dgv = "Out"
        'Dim Sq As String = " Where rKey = '" & RegKey & "'"
        'If cboStore.Text <> "" Then
        '    Sq = Sq & " and Store = N'" & cboStore.Text & "'"
        'End If
        If DoSle = "In" Then
            'Sq = Sq & " and (InAmt > 0)"
        Else
            DoSle = "Out"
            'Sq = Sq & " and (OutAmt > 0 or OutAmtC > 0)"
            UCRptOut.Do_Dgv = "Out"
        End If
        'If cboAbt.Text <> "" Then
        '    Sq = Sq & " and Abt = N'" & cboAbt.Text & "'"
        'End If
        ReportSellByDate() 'Sq, " and S.IDate BETWEEN '" & txtSDate.Text & "' AND '" & txtEDate.Text & "'")
        Me.Cursor = Cursors.Arrow
    End Sub

    'Dim dt As DataTable
    'If SrvCloud = "f" Then
    '    Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY S.AID ASC) AS Row,IDate,Abt,(OutAmt - DisAmt) As OAmt,(OutAmtC - DisAmtC) As OAmtC,"
    '    Sq_ = Sq_ + "(InAmt - DisAmt) As IAmt,Remark,Store from TblBalance As S " + v1 + dt_ + " and Edit_Std = '0' and SAID = '0' and CAID = '0' Order By IDate"
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter(Sq_, conn)
    '    da.Fill(ds, "E")
    '    dt = ds.Tables("E")
    'Else
    'Dim dtf As String = dt_.Replace("/", "^")
    'Dim S_ As String = v1.Replace("/", "^")
    'S_ = S_.Replace("+", "§")
    'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/RptInOut/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & dtf & "/" & S_
    'dt = Api_DtTable(url_)
    Public Sub ReportSellByDate() 'ByVal v1 As String, ByVal dt_ As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = cboStore.Text
            jsonObject("DoSle") = DoSle
            jsonObject("cboAbt") = cboAbt.Text
            jsonObject("txtSDate") = txtSDate.Text
            jsonObject("txtEDate") = txtEDate.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/RptInOut", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            With Dgv_InOut
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OAmt"
                    .Columns(4).DataPropertyName = "OAmtC"
                    .Columns(5).DataPropertyName = "IAmt"
                    .Columns(6).DataPropertyName = "Store"
                    .Columns(7).DataPropertyName = "Remark"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(OAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OAmtC)", "")
                    Dim r3 As Double = dt.Compute("SUM(IAmt)", "")
                    R("Abt") = "Total"
                    R("OAmt") = r1
                    R("OAmtC") = r2
                    R("IAmt") = r3

                    dt.Rows.Add(R)
                    .DataSource = dt 'ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b

                    If DoSle = "In" Then
                        .Columns(3).Visible = False
                        .Columns(4).Visible = False
                        .Columns(5).Visible = True
                        txtTotal.Text = Tp(CStr(r3))
                    Else
                        If Std_Currency <> "" Then
                            .Columns(4).Visible = True
                        Else
                            .Columns(4).Visible = False
                        End If
                        .Columns(3).Visible = True
                        .Columns(5).Visible = False
                        txtTotal.Text = Tp(CStr(r1))
                    End If
                End If

                'UCRptExcelPrint.U.txtRptType.Text = "In Out Rpt"
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub cboOption_DropDownClosed(sender As Object, e As EventArgs) Handles cboOption.DropDownClosed
        If cboOption.Text = "အခြားဝင်ငွေ" Then
            If pb_IO_In = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If

            DoSle = "In"
            cboAbt.DataSource = About_Table
            cboAbt.DisplayMember = "Abt"
            lblTitle.Text = cboOption.Text
        Else
            If pb_IO_Out = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
            DoSle = "Out"
            cboAbt.DataSource = AboutOut_Table
            cboAbt.DisplayMember = "Abt"
            lblTitle.Text = cboOption.Text
        End If
    End Sub
End Class
