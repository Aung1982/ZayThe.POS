Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class UCSReprint
    Public Shared U As UCSReprint
    Private Sub TxtVIDSell_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtVIDSell.KeyDown

        Select Case e.KeyData
            Case Keys.Enter
                If TxtVIDSell.Text <> "" Then
                    DGV_AllList.Rows.Clear()
                    ReportSellByDate(TxtVIDSell.Text) '"SELECT * from TblRePrint  Where VrNo =N'" & TxtVIDSell.Text & "' and rKey = '" & RegKey & "' order by aid ASC") ' and rpType = 'Pc'") 'Group BY SID
                End If
                TxtVIDSell.Text = ""
        End Select
    End Sub

    Public Sub ReportSellByDate(ByVal vNo As String)
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("VNo") = vNo
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Sale/GetForSaleVou", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            DGV_AllList.Rows.Clear()
            If dt.Rows().Count > 0 Then
                For i As Integer = 0 To dt.Rows().Count - 1
                    DGV_AllList.Rows.Add()
                    DGV_AllList.Rows(i).Cells(0).Value = i + 1
                    DGV_AllList.Rows(i).Cells(1).Value = dt.Rows(i).Item("Description").ToString
                    DGV_AllList.Rows(i).Cells(2).Value = dt.Rows(i).Item("Qty").ToString '& " " & dt.Rows(i).Item("L_Services").ToString
                    DGV_AllList.Rows(i).Cells(3).Value = dt.Rows(i).Item("L_Services").ToString
                    DGV_AllList.Rows(i).Cells(4).Value = dt.Rows(i).Item("Price").ToString
                    DGV_AllList.Rows(i).Cells(5).Value = dt.Rows(i).Item("DisAmt").ToString
                    DGV_AllList.Rows(i).Cells(6).Value = dt.Rows(i).Item("Amount").ToString
                    DGV_AllList.Rows(i).Cells(7).Value = dt.Rows(i).Item("Qty").ToString

                Next
                txtRCa.Text = dt.Rows(0).Item("Cashier").ToString
                txtRDT.Text = dt.Rows(0).Item("DTime").ToString
                txtRVrNo.Text = dt.Rows(0).Item("VrNo").ToString
                txtRCName.Text = dt.Rows(0).Item("CName").ToString
                txtRCAdd.Text = dt.Rows(0).Item("CAddress").ToString
                txtRPhNo.Text = dt.Rows(0).Item("CPh").ToString

                lblRp1.Text = dt.Rows(0).Item("L_STotal").ToString
                lblRp2.Text = dt.Rows(0).Item("L_Discount").ToString
                lblRp3.Text = dt.Rows(0).Item("L_Total").ToString
                lblRp4.Text = dt.Rows(0).Item("L_Cash").ToString
                lblRp5.Text = dt.Rows(0).Item("L_Reamin").ToString
                lblTotalRemain.Text = dt.Rows(0).Item("L_TRemAmt").ToString
                lblPrvAmt.Text = dt.Rows(0).Item("L_PrvAmt").ToString

                txtRSTotal.Text = dt.Rows(0).Item("STotal").ToString
                txtRDisc.Text = dt.Rows(0).Item("Discount").ToString
                txtRTotal.Text = dt.Rows(0).Item("Total").ToString
                txtRCash.Text = dt.Rows(0).Item("Cash").ToString
                txtRRem.Text = dt.Rows(0).Item("Reamin").ToString

                txtTotalRemain.Text = dt.Rows(0).Item("TRemAmt").ToString
                txtPrvAmt.Text = dt.Rows(0).Item("PrvAmt").ToString

                lblChange.Text = dt.Rows(0).Item("L_Change").ToString
                txtChange.Text = dt.Rows(0).Item("Change").ToString

                txtTotalQty.Text = dt.Rows(0).Item("L_Tax").ToString
                If x_VrIn3inRemark Then
                    x_VrIn3inRemarkStr = dt.Rows(0).Item("x_VrIn3inRemark").ToString
                Else
                    x_VrIn3inRemarkStr = ""
                End If
                If dt.Rows(0).Item("rpType").ToString = "Pc" Then
                    lblInfo.Text = "Pc Voucher"
                Else
                    lblInfo.Text = "Android Voucher"
                End If
            Else
                MsgBox("အရောင်း ဘောက်ချာမရှိပါ ( " & TxtVIDSell.Text & " )  reprint ထုတ်လို့မရပါ။")
            End If
        Catch ex As Exception
        End Try
    End Sub

    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds1 As New DataSet
    '        da = New SqlDataAdapter(v1, conn)
    '        da.Fill(ds1, "F")
    '        DGV_AllList.Rows.Clear()
    '        If ds1.Tables("F").Rows().Count > 0 Then
    '            For i As Integer = 0 To ds1.Tables("F").Rows().Count - 1
    '                DGV_AllList.Rows.Add()
    '                DGV_AllList.Rows(i).Cells(0).Value = i + 1
    '                DGV_AllList.Rows(i).Cells(1).Value = ds1.Tables("F").Rows(i).Item("Description").ToString
    '                DGV_AllList.Rows(i).Cells(2).Value = ds1.Tables("F").Rows(i).Item("Qty").ToString '& " " & ds1.Tables("F").Rows(i).Item("L_Services").ToString
    '                DGV_AllList.Rows(i).Cells(3).Value = ds1.Tables("F").Rows(i).Item("L_Services").ToString
    '                DGV_AllList.Rows(i).Cells(4).Value = ds1.Tables("F").Rows(i).Item("Price").ToString
    '                DGV_AllList.Rows(i).Cells(5).Value = ds1.Tables("F").Rows(i).Item("DisAmt").ToString
    '                DGV_AllList.Rows(i).Cells(6).Value = ds1.Tables("F").Rows(i).Item("Amount").ToString
    '                DGV_AllList.Rows(i).Cells(7).Value = ds1.Tables("F").Rows(i).Item("Qty").ToString

    '            Next
    '            txtRCa.Text = ds1.Tables("F").Rows(0).Item("Cashier").ToString
    '            txtRDT.Text = ds1.Tables("F").Rows(0).Item("DTime").ToString
    '            txtRVrNo.Text = ds1.Tables("F").Rows(0).Item("VrNo").ToString
    '            txtRCName.Text = ds1.Tables("F").Rows(0).Item("CName").ToString
    '            txtRCAdd.Text = ds1.Tables("F").Rows(0).Item("CAddress").ToString
    '            txtRPhNo.Text = ds1.Tables("F").Rows(0).Item("CPh").ToString

    '            lblRp1.Text = ds1.Tables("F").Rows(0).Item("L_STotal").ToString
    '            lblRp2.Text = ds1.Tables("F").Rows(0).Item("L_Discount").ToString
    '            lblRp3.Text = ds1.Tables("F").Rows(0).Item("L_Total").ToString
    '            lblRp4.Text = ds1.Tables("F").Rows(0).Item("L_Cash").ToString
    '            lblRp5.Text = ds1.Tables("F").Rows(0).Item("L_Reamin").ToString
    '            lblTotalRemain.Text = ds1.Tables("F").Rows(0).Item("L_TRemAmt").ToString
    '            lblPrvAmt.Text = ds1.Tables("F").Rows(0).Item("L_PrvAmt").ToString

    '            txtRSTotal.Text = ds1.Tables("F").Rows(0).Item("STotal").ToString
    '            txtRDisc.Text = ds1.Tables("F").Rows(0).Item("Discount").ToString
    '            txtRTotal.Text = ds1.Tables("F").Rows(0).Item("Total").ToString
    '            txtRCash.Text = ds1.Tables("F").Rows(0).Item("Cash").ToString
    '            txtRRem.Text = ds1.Tables("F").Rows(0).Item("Reamin").ToString

    '            txtTotalRemain.Text = ds1.Tables("F").Rows(0).Item("TRemAmt").ToString
    '            txtPrvAmt.Text = ds1.Tables("F").Rows(0).Item("PrvAmt").ToString

    '            lblChange.Text = ds1.Tables("F").Rows(0).Item("L_Change").ToString
    '            txtChange.Text = ds1.Tables("F").Rows(0).Item("Change").ToString

    '            txtTotalQty.Text = ds1.Tables("F").Rows(0).Item("L_Tax").ToString
    '            If x_VrIn3inRemark Then
    '                x_VrIn3inRemarkStr = ds1.Tables("F").Rows(0).Item("x_VrIn3inRemark").ToString
    '            Else
    '                x_VrIn3inRemarkStr = ""
    '            End If
    '            If ds1.Tables("F").Rows(0).Item("rpType").ToString = "Pc" Then
    '                lblInfo.Text = "Pc Voucher"
    '            Else
    '                lblInfo.Text = "Android Voucher"
    '            End If
    '        Else
    '            MsgBox("အရောင်း ဘောက်ချာမရှိပါ ( " & TxtVIDSell.Text & " )  reprint ထုတ်လို့မရပါ။")
    '        End If
    '    Catch ex As Exception
    '    End Try
    'End Sub
    Private Sub txtClrs()
        txtRCa.Text = ""
        txtRDT.Text = ""
        txtRVrNo.Text = ""
        txtRCName.Text = ""
        txtRCAdd.Text = ""
        txtRPhNo.Text = ""

        txtRSTotal.Text = ""
        txtRDisc.Text = ""
        txtRRem.Text = ""
        txtRTotal.Text = ""
        txtRCash.Text = ""

        lblChange.Text = ""
        txtChange.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = lblRp1.Text ' lblSubTotal.Text
        Lbl_P(1) = lblRp2.Text 'lblDisc.Text
        Lbl_P(2) = "" 'lblTax.Text
        Lbl_P(3) = "" ' lblServices.Text
        Lbl_P(4) = lblRp3.Text
        Lbl_P(5) = lblRp4.Text ' lblCash.Text
        Lbl_P(6) = lblRp5.Text ' "" ' lblRem.Text
        Lbl_P(7) = lblPrvAmt.Text
        Lbl_P(8) = ""
        Lbl_P(9) = lblChange.Text

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = txtRSTotal.Text
        Lbl_Dta(1) = txtRDisc.Text ' Tp(D_Amt)
        Lbl_Dta(2) = "" 'Tp(T_Amt)
        Lbl_Dta(3) = "" 'Tp(Srv_Amt)
        Lbl_Dta(4) = txtRTotal.Text ' Tp(TotalAmt)
        Lbl_Dta(5) = txtRCash.Text ' Tp(PayAmt_)
        Lbl_Dta(6) = txtRRem.Text ' Tp(RemainAmt)
        Lbl_Dta(7) = txtPrvAmt.Text
        Lbl_Dta(8) = "" ' txtTotalRemain.Text ' Tp(TotalRemain)
        Lbl_Dta(9) = txtChange.Text
        '###

        '###
        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = txtRCName.Text
        V_lbl(1) = txtRCAdd.Text 'Address
        V_lbl(2) = txtRPhNo.Text 'Ph No.
        V_lbl(3) = txtRVrNo.Text ' "" ' UCSale.U.GetVrNo ' txtVNo.Text
        V_lbl(4) = txtRDT.Text ' txtDate.Text & ": " & TimeOfDay()
        V_lbl(5) = txtRCa.Text ' LoginUser ' UCSaleSetting.tx_Cashier.Text
        V_lbl(6) = txtTotalQty.Text
        V_lbl(7) = "0"
        V_lbl(8) = ""
        AddToVrDGV()
        Dim rType As String = ""
        If lblInfo.Text = "Android Voucher" Then rType = "Android"
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, 1, True, x_PrinterName, x_CrPrintVrSize, V_lbl(0), rType)
    End Sub
    Private Sub AddToVrDGV()
        Prt_Vr_DGV_2.Rows.Clear()
        For j = 0 To DGV_AllList.RowCount - 2
            With DGV_AllList.Rows(j)
                Prt_Vr_DGV_2.Rows.Add()
                Prt_Vr_DGV_2.Rows(j).Cells(0).Value = .Cells(0).Value
                Prt_Vr_DGV_2.Rows(j).Cells(1).Value = .Cells(1).Value
                Prt_Vr_DGV_2.Rows(j).Cells(2).Value = .Cells(2).Value '.Cells(6).Value
                Prt_Vr_DGV_2.Rows(j).Cells(3).Value = Tp(.Cells(4).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(4).Value = Tp(.Cells(6).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(5).Value = Tp(.Cells(5).Value)
                Prt_Vr_DGV_2.Rows(j).Cells(6).Value = .Cells(3).Value
            End With
        Next
    End Sub
    Public Sub LoadIni()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        txtClrs()
        DGV_AllList.Rows.Clear()

        If x_VrInPoint = True Then
            DGV_AllList.Columns(4).DefaultCellStyle.Format = "N2"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_AllList.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            DGV_AllList.Columns(4).DefaultCellStyle.Format = "N0"
            DGV_AllList.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_AllList.Columns(6).DefaultCellStyle.Format = "N0"
        End If
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
            Else
                Exit Sub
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
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_AllList.MouseClick
        Try
            If DGV_AllList.Rows.Count > 1 Then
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
                        MenuStrip1.Location = New Point(e.X + 275, e.Y + 75)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub UCSReprint_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
        With DGV_AllList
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmFindRePrintVr
            .ShowDialog()
            If .GetvrNo <> "" Then
                DGV_AllList.Rows.Clear()
                ReportSellByDate(.GetvrNo) '"SELECT * from TblRePrint  Where VrNo =N'" & .GetvrNo & "' and rKey = '" & RegKey & "' order by aid ASC") ' and rpType = 'Pc'") 'Group BY SID
            End If
            TxtVIDSell.Text = ""
        End With
    End Sub
End Class
