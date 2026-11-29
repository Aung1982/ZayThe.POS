Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Spire.Xls
Public Class FrmPurchaseOption
    Dim UC_P2 As UC_P2 = New UC_P2
    Dim UC_P2Out As UC_POut2 = New UC_POut2
    Private GridPrinter As DataGridPrinter
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F1)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F2)
    End Sub

    Private Sub btnCrdSale_Click(sender As Object, e As EventArgs) Handles btnCrdSale.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F7)
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F8)
    End Sub

    Private Sub btnDiscount_Click(sender As Object, e As EventArgs) Handles btnDiscount.Click
        Me.Close()
        FrmPurchaseDiscount.ShowDialog()
    End Sub

    Private Sub btnBank_Click(sender As Object, e As EventArgs) Handles btnBank.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F11)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Close()
        UC_P2.Action_Purchase(Keys.F3)
    End Sub

    Private Sub btnOrder_Click(sender As Object, e As EventArgs) Handles btnOrder.Click
        Excel_()
    End Sub
    Private Sub Excel_()
        If UC_P2Out.ChkData_Purchase() = False Then Exit Sub

        Dim OpenFileDialog1 As New OpenFileDialog
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim FileName As String = OpenFileDialog1.FileName.ToUpper
            Dim workbook As Workbook = New Workbook
            workbook.LoadFromFile(FileName)
            Dim sheet As Worksheet = workbook.Worksheets(0)
            Dim dt As DataTable = sheet.ExportDataTable
            DataGridView2.DataSource = sheet.ExportDataTable
            AddDGV()
        End If
    End Sub
    Private Sub AddDGV()
        Dim Qury As String = ""
        Dim PCur As Boolean = UC_P2.Chk_PurByCury.Checked
        'UC_P2.U.ChkPurByCury.Checked
        'Dim CrStd As Integer = 0
        For i As Integer = 0 To DataGridView2.RowCount - 2
            If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" And DataGridView2.Rows(i).Cells(1).Value.ToString <> "" And DataGridView2.Rows(i).Cells(2).Value.ToString <> "" Then
                With DataGridView2.Rows(i)
                    Dim CrStd As Integer = 0
                    Dim Rdr As Double = ChangeNumber(.Cells(3).Value.ToString)
                    Dim Qty As Double = ChangeNumber(.Cells(5).Value.ToString)
                    Dim BPrice As Double = ChangeNumber(.Cells(6).Value.ToString)

                    Dim SPrice1 As Double = ChangeNumber(.Cells(7).Value.ToString)
                    Dim SPrice2 As Double = ChangeNumber(.Cells(8).Value.ToString)
                    Dim SPrice3 As Double = ChangeNumber(.Cells(9).Value.ToString)
                    Dim SPrice4 As Double = ChangeNumber(.Cells(10).Value.ToString)

                    Dim Spk1 As Double = ChangeNumber(.Cells(11).Value.ToString)
                    Dim Spk2 As Double = ChangeNumber(.Cells(12).Value.ToString)
                    Dim Spk3 As Double = ChangeNumber(.Cells(13).Value.ToString)
                    Dim Spk4 As Double = ChangeNumber(.Cells(14).Value.ToString)

                    Dim pSize As Double = ChangeNumber(.Cells(15).Value.ToString)

                    'Currency 
                    Dim SPrice1_f As Double = ChangeNumber(.Cells(17).Value.ToString)
                    Dim SPrice2_f As Double = ChangeNumber(.Cells(18).Value.ToString)
                    Dim SPrice3_f As Double = ChangeNumber(.Cells(19).Value.ToString)
                    Dim SPrice4_f As Double = ChangeNumber(.Cells(20).Value.ToString)

                    Dim Spk1_f As Double = ChangeNumber(.Cells(21).Value.ToString)
                    Dim Spk2_f As Double = ChangeNumber(.Cells(22).Value.ToString)
                    Dim Spk3_f As Double = ChangeNumber(.Cells(23).Value.ToString)
                    Dim Spk4_f As Double = ChangeNumber(.Cells(24).Value.ToString)
                    'End
                    Dim s1 As Double = SPrice1_f
                    Dim s2 As Double = SPrice2_f
                    Dim s3 As Double = SPrice3_f
                    Dim s4 As Double = SPrice4_f

                    If SPrice1 > 0 Then s1 = SPrice1
                    If SPrice2 > 0 Then s2 = SPrice2
                    If SPrice3 > 0 Then s3 = SPrice3
                    If SPrice4 > 0 Then s4 = SPrice4
                    'New
                    Dim s1_f As Double = Spk1_f
                    Dim s2_f As Double = Spk2_f
                    Dim s3_f As Double = Spk3_f
                    Dim s4_f As Double = Spk4_f

                    If Spk1 > 0 Then s1_f = Spk1
                    If Spk2 > 0 Then s2_f = Spk2
                    If Spk3 > 0 Then s3_f = Spk3
                    If Spk4 > 0 Then s4_f = Spk4

                    If SPrice1_f = 0 And SPrice2_f = 0 And SPrice3_f = 0 And SPrice4_f = 0 And Spk1_f = 0 And Spk2_f = 0 And Spk3_f = 0 And Spk4_f = 0 And
                            SPrice1 = 0 And SPrice2 = 0 And SPrice3 = 0 And SPrice4 = 0 And Spk1 = 0 And Spk2 = 0 And Spk3 = 0 And Spk4 = 0 Then
                        If PCur = False Then
                            CrStd = 0
                        Else
                            CrStd = 1
                        End If
                    Else
                        If (SPrice1_f > 0 Or SPrice2_f > 0 Or SPrice3_f > 0 Or SPrice4_f > 0 Or Spk1_f > 0 Or Spk2_f > 0 Or Spk3_f > 0 Or Spk4_f > 0) And PCur = True Then
                            CrStd = 1
                            If PCur = False Then
                                MsgBox("အဝယ်စာရင်းအား Currency နှင့် သတ်မှတ်ထားပါမှ အရောင်းကို Currency တန်ဘိုးနှင့်သတ်မှတ်နိုင်သည်။ Line No. " & i + 1)
                                Exit Sub
                            End If
                        Else
                            CrStd = 0
                        End If
                    End If
                    Dim bCode As String = .Cells(0).Value.ToString
                    bCode = bCode.Replace(vbCrLf, " ")
                    bCode = bCode.Replace("'", "")
                    bCode = bCode.Replace("""", "")

                    Dim BDisPer As Double = 0
                    Dim BDis As Double = 0

                    Dim SName As String = ""
                    Dim SCatg As String = ""
                    Dim SUnit As String = ""
                    Dim pkUName As String = ""

                    Dim ex_ As String = GetID_to_String_off("Select Barcode From TblStock Where  UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                    If ex_ = "" Then
                        SName = .Cells(1).Value.ToString
                        SName = SName.Replace(vbCrLf, " ")
                        SName = SName.Replace("'", "")
                        SName = SName.Replace("""", "")

                        SCatg = .Cells(2).Value.ToString
                        SCatg = SCatg.Replace(vbCrLf, " ")
                        SCatg = SCatg.Replace("'", "")
                        SCatg = SCatg.Replace("""", "")

                        SUnit = .Cells(4).Value.ToString
                        SUnit = SUnit.Replace(vbCrLf, " ")
                        SUnit = SUnit.Replace("'", "")
                        SUnit = SUnit.Replace("""", "")

                        pkUName = .Cells(16).Value.ToString
                        pkUName = pkUName.Replace(vbCrLf, " ")
                        pkUName = pkUName.Replace("'", "")
                        pkUName = pkUName.Replace("""", "")
                    Else
                        Dim q As String = "Select StockName,Catg,UName,PkUName From TblStock Where  UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1"
                        Dim Std() As String = GetID_to_String_off4val(q)
                        SName = Std(0)
                        SCatg = Std(1)
                        SUnit = Std(2)
                        pkUName = Std(3)
                    End If

                    'Check 
                    Dim ds As New DataSet
                    ds = New DataSet()
                    'If SrvCloud = "f" Then
                    '    Dim da As SqlDataAdapter
                    '    Dim qry As String = "Select Top(1) CrStd From TblStock As S Where Barcode = N'" & bCode & "' and Store = N'" & LoginStore & "'"
                    '    da = New SqlDataAdapter(qry, conn)
                    '    da.Fill(ds, "A")
                    'Else
                    Dim da As SQLiteDataAdapter
                        Dim strQuery As String = " UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
                        da = New SQLiteDataAdapter("Select CrStd From TblStock Where " & strQuery & " LIMIT 1", con_off)
                        da.Fill(ds, "A")
                    'End If
                    If ds.Tables("A").Rows().Count > 0 Then
                        With ds.Tables("A").Rows(0)
                            If .Item("CrStd") <> CrStd Then
                                MsgBox("Barcode: " & bCode & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။ Line No. " & i + 1)
                                Exit Sub
                            End If
                        End With
                    End If
                    'end

                    UC_P2.dt_Src.Rows.Add(New Object() {UC_P2.dt_Src.Rows.Count + 1, bCode, SName,
                   SCatg, Rdr, SUnit, BPrice, BDisPer, BDis, 0, s1, 0, s2, 0, s3, 0, s4, Qty, "", LoginStore,
                    s1_f, s2_f, s3_f, s4_f, pSize, CrStd, (BPrice - BDis) * Qty, pkUName})
                End With
            Else
                MsgBox("Wrong Format at Row No. " & i)
                Exit Sub
            End If
        Next
        For j As Integer = 0 To DataGridView2.RowCount - 2
            DataGridView2.Rows.RemoveAt(0)
        Next
        DataGridView2.DataSource = Nothing
        If UC_P2.dt_Src.Rows.Count > 0 Then
            UC_P2.U.AddingToDgv()
            UC_P2.U.Cal_Total()
        End If
        Me.Close()
    End Sub

    Private Sub btnTras_Click(sender As Object, e As EventArgs) Handles btnTras.Click
        Me.Close()
        If UC_P2.dt_Src.Rows.Count > 0 Then
            With FrmBarcodeSelect
                .DGPurchase.Rows.Clear()
                For j As Integer = 0 To UC_P2.Dgv.Rows.Count - 2
                    .DGPurchase.Rows.Add()
                    .DGPurchase.Rows(j).Cells(0).Value = True
                    .DGPurchase.Rows(j).Cells(1).Value = UC_P2.Dgv.Rows(j).Cells(1).Value
                    .DGPurchase.Rows(j).Cells(2).Value = UC_P2.Dgv.Rows(j).Cells(2).Value
                    .DGPurchase.Rows(j).Cells(3).Value = UC_P2.Dgv.Rows(j).Cells(3).Value
                    .DGPurchase.Rows(j).Cells(4).Value = UC_P2.Dgv.Rows(j).Cells(7).Value
                Next
                .ShowDialog()
            End With
        Else
            FrmBarcodePrint.ShowDialog()
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Me.Close()
        FrmSelectVrSetup.ShowDialog()
    End Sub
End Class