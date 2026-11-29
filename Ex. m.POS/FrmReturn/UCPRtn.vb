Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCPRtn
    Public Shared U As UCPRtn
    Public Shared Dgv As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("အဝယ်အရေအတွက်", Nothing, New EventHandler(AddressOf Edit_PQty))
        MenuStrip1.Items.Add("ဝယ်ဈေးပြင်ရန်", Nothing, New EventHandler(AddressOf EdiPPrice))
        MenuStrip1.Items.Add("အဝယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele_Purchase))
        MenuStrip1.Hide()

        Button1.Enabled = False
        Button2.Enabled = False
        cboDoType.SelectedIndex = 0
        cboStore.Text = LoginStore

        If x_VrInPoint = True Then
            Dgv.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv.Columns(10).DefaultCellStyle.Format = "N2"
        Else
            Dgv.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv.Columns(10).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If cboStore.Text = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If txtSearch.Text <> "" Then
                    Dim Sq As String = " Where rKey = '" & RegKey & "'"
                    'If GetPurchaseDataForReturn(Sq & " and VNo = N'" & txtSearch.Text & "' and Qty > 0 and Store = N'" & cboStore.Text & "'") = True Then
                    If GetPurchaseDataForReturn(txtSearch.Text, cboStore.Text) = True Then
                        Button2.Enabled = True
                    Else
                        Button2.Enabled = False
                    End If
                End If
        End Select
    End Sub
    Private Sub Dele_Purchase()
        MenuStrip1.Hide()
        If St_StockQtyNoSale = 0 Then
            'If Intr_Condi = True Then
            'If Dgv.CurrentRow.Cells(3).Value <> "" Then
            '    Dim BStr As String = Dgv.CurrentRow.Cells(3).Value
            '    Dim QStr As String = Dgv.CurrentRow.Cells(6).Value.ToString
            '    Dim pQtyStr As String = Dgv.CurrentRow.Cells(6).Value.ToString
            '    Dim SStr As String = Dgv.CurrentRow.Cells(11).Value
            '    Dim pAidStr As String = Dgv.CurrentRow.Cells(23).Value
            '    Dim Str As String = GetID_to_String("SELECT  dbo.chk_pRtn_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "','" & pAidStr & "','" & pQtyStr & "','|') AS Result")
            '    If Str <> "" Then
            '        MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
            '        Exit Sub
            '    End If
            'End If
            If Dgv.CurrentRow.Cells(3).Value <> "" Then
                    Dim jsonObjectnew As New JObject()
                jsonObjectnew("BStr") = Dgv.CurrentRow.Cells(3).Value.ToString
                jsonObjectnew("QStr") = Dgv.CurrentRow.Cells(6).Value.ToString '(O_Qty - E_Qty).ToString
                    jsonObjectnew("SStr") = Dgv.CurrentRow.Cells(11).Value.ToString ' txtStore.Text
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("pAidStr") = Dgv.CurrentRow.Cells(23).Value.ToString ' txtpAID.Text
                    jsonObjectnew("pQtyStr") = Dgv.CurrentRow.Cells(6).Value.ToString '(O_Qty - E_Qty).ToString()
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/PurchaseEdit", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        Dim Str As String = responseDictnew("message").ToString()
                        If Str <> "" Then
                            MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        End If
                    End If

                End If
            End If
        'End If
        Dim d2 As Integer = MessageBox.Show("အဝယ်ဖျက်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
        If d2 = 6 Then
            With Dgv.CurrentRow
                .Cells(6).Value = 0
                .Cells(10).Value = 0
                .Cells(9).Value = 0
                .Cells(21).Value = ""
                .Cells(22).Value = ""
                .Cells(17).Value = "1"
                Button1.Enabled = True
                Button2.Enabled = False
            End With
        End If

    End Sub
    Private Sub EdiPPrice()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("ဝယ်ဈေးပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                With frmPPriceEdit
                    .txtQty.Text = Dgv.CurrentRow.Cells(6).Value
                    .OrgQty.Text = Dgv.CurrentRow.Cells(14).Value
                    .txtPrice.Text = Dgv.CurrentRow.Cells(8).Value
                    .txtCurStd.Text = Dgv.CurrentRow.Cells(16).Value
                    .txtStockQty.Text = Dgv.CurrentRow.Cells(6).Value
                    .AID.Text = Dgv.CurrentRow.Cells(18).Value
                    .ShowDialog()
                End With
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub EditPurchase(ByVal Qt As Double, ByVal Price As Double, ByVal CStd As Integer) ', ByVal peStd As Integer)
        With Dgv.CurrentRow
            .Cells(6).Value = Qt
            .Cells(8).Value = Price
            If CStd > 0 Then
                .Cells(10).Value = Qt * Price
            Else
                .Cells(9).Value = Qt * Price
            End If
            .Cells(21).Value = ""
            .Cells(22).Value = ""
            .Cells(17).Value = "1"
            Button1.Enabled = True
            Button2.Enabled = False
        End With
    End Sub
    Public Function ChkDelVr() As Boolean
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                Dim O_Qty As Double = .Cells(6).Value
                Dim S_Qty As Double = .Cells(18).Value
                If O_Qty > S_Qty Then
                    MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေသည်။(" & .Cells(4).Value & ")")
                    Return False
                End If
            End With
        Next

        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                .Cells(17).Value = "1"
                .Cells(6).Value = 0
            End With
        Next
        Return True
    End Function
    'Public Sub Edit_Purchaseing(ByVal DelStd As Boolean, ByVal rmk As String)
    '    Try
    '        Dim STime As String = Now.TimeOfDay().ToString()
    '        Dim b_Date As String = ""
    '        Dim b_VNo As String = ""
    '        Dim b_CurStd As Integer = 0
    '        Dim b_SAID As Integer = 0
    '        Dim B_Type As String = ""
    '        If St_StockQtyNoSale = 0 Then

    '            If Intr_Condi = True Or SrvCloud = "f" Then
    '                Dim BStr As String = ""
    '                Dim QStr As String = ""
    '                Dim pQtyStr As String = ""
    '                Dim SStr As String = ""
    '                Dim pAidStr As String = ""

    '                For i As Integer = 0 To Dgv.Rows.Count - 3
    '                    With Dgv.Rows(i)
    '                        If .Cells(17).Value.ToString = "1" Then
    '                            b_Date = .Cells(1).Value.ToString
    '                            b_VNo = .Cells(2).Value.ToString
    '                            b_CurStd = .Cells(16).Value
    '                            b_SAID = .Cells(15).Value
    '                            B_Type = .Cells(24).Value.ToString

    '                            Dim K_BCode As String = .Cells(3).Value
    '                            Dim K_Store As String = .Cells(11).Value
    '                            Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
    '                            Dim AID As Integer = .Cells(23).Value
    '                            If K_BCode <> "" Then
    '                                BStr = BStr & K_BCode & "|"
    '                                QStr = QStr & DefQty.ToString & "|"
    '                                SStr = SStr & K_Store & "|"
    '                                pAidStr = pAidStr & AID & "|"
    '                                pQtyStr = pQtyStr & DefQty.ToString & "|"
    '                            End If
    '                        End If
    '                    End With
    '                Next
    '                If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
    '                If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
    '                If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)
    '                If pAidStr <> "" Then pAidStr = pAidStr.Substring(0, pAidStr.Length - 1)
    '                If pQtyStr <> "" Then pQtyStr = pQtyStr.Substring(0, pQtyStr.Length - 1)

    '                'string BStr, string QStr,string SStr,string RegKey,string pAidStr,string pQtyStr
    '                Dim jsonObjectnew As New JObject()
    '                jsonObjectnew("BStr") = BStr
    '                jsonObjectnew("QStr") = QStr
    '                jsonObjectnew("SStr") = SStr
    '                jsonObjectnew("RegKey") = RegKey
    '                jsonObjectnew("pAidStr") = pAidStr
    '                jsonObjectnew("pQtyStr") = pQtyStr
    '                Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/PurchaseEdit", jsonToSendnew)
    '                If responseDictnew.ContainsKey("message") Then
    '                    Dim Str As String = responseDictnew("message").ToString()
    '                    If Str <> "" Then
    '                        MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                        Exit Sub
    '                    End If
    '                End If
    '                'New
    '                'Dim Str As String = GetID_to_String("SELECT  dbo.chk_pRtn_qty(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "','" & pAidStr & "','" & pQtyStr & "','|') AS Result")
    '                'If Str <> "" Then
    '                '    MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
    '                '    Exit Sub
    '                'End If
    '                'End
    '            End If
    '        End If
    '        Dim Act As String = "Purchase Return"
    '        Dim DefAmt As Double = 0
    '        Dim DefAmtF As Double = 0
    '        Dim ExSq As String = ""
    '        Dim Ex_Sqlite As String = ""
    '        Dim StUpdSqLiteOth As String = ""
    '        For i As Integer = 0 To Dgv.Rows.Count - 3
    '            With Dgv.Rows(i)
    '                If .Cells(17).Value.ToString = "1" Then
    '                    Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
    '                    Dim CurStd As Integer = .Cells(16).Value
    '                    Dim K_BCode As String = .Cells(3).Value
    '                    Dim K_Store As String = .Cells(11).Value
    '                    Dim K_Date As Date = .Cells(1).Value
    '                    Dim K_VNo As String = .Cells(2).Value
    '                    Dim K_Price As Double = .Cells(19).Value
    '                    Dim K_FPrice As Double = .Cells(20).Value
    '                    Dim AID As Integer = .Cells(23).Value
    '                    Dim E_Price As Double = .Cells(8).Value
    '                    Dim EQty As Double = .Cells(6).Value
    '                    If DefQty > 0 Then
    '                        If DelStd = False Then
    '                            Dim TmpSq As String = " Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            Dim ExtSql As String = ""
    '                            If CurStd = 0 Then
    '                                DefAmt += (.Cells(14).Value * .Cells(19).Value) - (EQty * E_Price)
    '                                Dim UpdSq As String = ",Price = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                            Else
    '                                DefAmtF += (.Cells(14).Value * .Cells(20).Value) - (EQty * E_Price)
    '                                Dim UpdSq As String = ",FPrice = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                            End If
    '                        Else
    '                            If CurStd = 0 Then
    '                                DefAmt += (DefQty * .Cells(19).Value)
    '                                Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                            Else
    '                                DefAmtF += (DefQty * .Cells(20).Value)
    '                                Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                                ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                            End If
    '                        End If
    '                        ExSq = ExSq & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE Barcode = N'" & K_BCode & "' and rKey = '" & RegKey & "' and Store = N'" & K_Store & "';"
    '                        Ex_Sqlite = Ex_Sqlite & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE UPPER(Barcode) = UPPER('" & K_BCode & "') and UPPER(Store) = UPPER('" & K_Store & "');"
    '                        StUpdSqLiteOth = StUpdSqLiteOth & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE UPPER(Barcode) = UPPER('" & K_BCode & "') and UPPER(Store) = UPPER('" & K_Store & "');"
    '                        ExSq = ExSq & GetPPrice(K_BCode, DefQty, K_Store, K_Price)
    '                    Else
    '                        Act = "Edit Purchase Price"
    '                        If CurStd = 0 Then
    '                            DefAmt += (.Cells(19).Value - .Cells(8).Value) * .Cells(14).Value
    '                            ExSq = ExSq & "Update TblPurchase set Price = '" & E_Price & "',rRemark = N'" & rmk & "' Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            ExSq = ExSq & GetPPrice_EditPPrice(K_BCode, EQty, K_Store, E_Price, K_Price)
    '                        Else
    '                            DefAmtF += (.Cells(20).Value - .Cells(8).Value) * .Cells(14).Value
    '                            ExSq = ExSq & "Update TblPurchase set FPrice = '" & E_Price & "',rRemark = N'" & rmk & "' Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                            ExSq = ExSq & GetPPrice_EditPPrice(K_BCode, EQty, K_Store, (E_Price * Currency_Rate), (K_FPrice * Currency_Rate))
    '                        End If
    '                    End If
    '                End If
    '            End With
    '        Next
    '        If ExSq <> "" Then
    '            Dim ForNoti As String = " Ks"
    '            Dim CashAmt As Double = 0
    '            If b_CurStd = 0 Then
    '                CashAmt = GetString_to_Double("Select Top(1) OutAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '            Else
    '                CashAmt = GetString_to_Double("Select Top(1) OutAmtC From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '                ForNoti = " " & Std_Currency
    '            End If

    '            Dim Ctr_Upd As Double = 0
    '            Dim Blc_Upd As Double = 0
    '            Dim B_Upd As String = ""
    '            If b_CurStd = 0 Then
    '                If DefAmt < CashAmt Then
    '                    B_Upd = "OutAmt =  OutAmt - '" & DefAmt & "'"
    '                    Ctr_Upd = DefAmt
    '                    Blc_Upd = DefAmt
    '                Else
    '                    B_Upd = "OutAmt =  OutAmt - '" & CashAmt & "'"
    '                    Blc_Upd = CashAmt
    '                    Ctr_Upd = CashAmt
    '                End If
    '            Else
    '                If DefAmtF < CashAmt Then
    '                    B_Upd = "OutAmtC =  OutAmtC - '" & DefAmtF & "'"
    '                    Ctr_Upd = Currency_Rate * DefAmtF
    '                    Blc_Upd = DefAmtF
    '                Else
    '                    B_Upd = "OutAmtC =  OutAmtC - '" & CashAmt & "'"
    '                    Ctr_Upd = Currency_Rate * CashAmt
    '                    Blc_Upd = CashAmt
    '                End If
    '            End If

    '            If Blc_Upd <> 0 Then
    '                Dim d2 As Integer = MessageBox.Show("အဝယ်ဘောက်ချာအတွက် ပေးထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု ပြင်ဆင်ခြင်းအတွက် Amount: " & Blc_Upd & ForNoti & " ကိုပေးငွေစာရင်းမှ အပေါင်းအနုတ်လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and CrAID = '" & b_CurStd & "' and rKey = '" & RegKey & "';"
    '                Else
    '                    Ctr_Upd = 0
    '                End If
    '            End If
    '            Dim logRmk As String = "Vou. " & b_VNo
    '            ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'" & Act & "','" & LoginDate & "','" & Now.TimeOfDay().ToString() &
    '                "',N'" & LoginUser & "','" & RegKey & "',N'" & logRmk & "');"
    '            'TblBalance တွင် Update ဖြစ်တာကိုသာ အပေါင်း အနုတ်လုပ်ရန်
    '            If Ctr_Upd <> 0 Then
    '                ExSq = ExSq & InOut_Qry(Ctr_Upd, 0, "ကုန်ဝယ် vr. no. " & b_VNo & " အဝယ်ပြန်ပို့ခြင်းမှ ပြန်ဝင်ငွေ", "", B_Type, b_VNo, STime)
    '            End If
    '            If Intr_Condi = True Then
    '                If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '            End If
    '            If ExSq <> "" Then
    '                If CreateTBL(ExSq) = True Then
    '                    If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                    Dgv.DataSource = Nothing
    '                    MsgBox("အဝယ်ပြင်ပြီးပါပြီ။")
    '                    Button1.Enabled = False
    '                    Button2.Enabled = False
    '                    txtSearch.Text = ""
    '                Else
    '                    MsgBox("Error")
    '                End If
    '            End If
    '        End If

    '    Catch Ex As Exception
    '        MsgBox(Ex.Message)
    '    End Try
    'End Sub
    Public Sub Edit_Purchaseing(ByVal DelStd_ As Boolean, ByVal rmk_ As String)
        Try
            If St_StockQtyNoSale = 0 Then
                'If Intr_Condi = True Then
                Dim BStr As String = ""
                    Dim QStr As String = ""
                    Dim pQtyStr As String = ""
                    Dim SStr As String = ""
                    Dim pAidStr As String = ""

                    For i As Integer = 0 To Dgv.Rows.Count - 3
                        With Dgv.Rows(i)
                            If .Cells(17).Value.ToString = "1" Then
                                Dim K_BCode As String = .Cells(3).Value
                                Dim K_Store As String = .Cells(11).Value
                                Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
                                Dim AID As Integer = .Cells(23).Value
                                If K_BCode <> "" Then
                                    BStr = BStr & K_BCode & "|"
                                    QStr = QStr & DefQty.ToString & "|"
                                    SStr = SStr & K_Store & "|"
                                    pAidStr = pAidStr & AID & "|"
                                    pQtyStr = pQtyStr & DefQty.ToString & "|"
                                End If
                            End If
                        End With
                    Next
                    If BStr <> "" Then BStr = BStr.Substring(0, BStr.Length - 1)
                    If QStr <> "" Then QStr = QStr.Substring(0, QStr.Length - 1)
                    If SStr <> "" Then SStr = SStr.Substring(0, SStr.Length - 1)
                    If pAidStr <> "" Then pAidStr = pAidStr.Substring(0, pAidStr.Length - 1)
                    If pQtyStr <> "" Then pQtyStr = pQtyStr.Substring(0, pQtyStr.Length - 1)

                    'string BStr, string QStr,string SStr,string RegKey,string pAidStr,string pQtyStr
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("BStr") = BStr
                    jsonObjectnew("QStr") = QStr
                    jsonObjectnew("SStr") = SStr
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("pAidStr") = pAidStr
                    jsonObjectnew("pQtyStr") = pQtyStr
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/PurchaseEdit", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        Dim Str As String = responseDictnew("message").ToString()
                        If Str <> "" Then
                            MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        End If
                    End If
                End If
            'End If

            CallPurchaseCancel(DelStd_, rmk_)
        Catch Ex As Exception
            MsgBox(Ex.Message)
        End Try
    End Sub

    Private Sub CallPurchaseCancel(ByVal DelStd As Boolean, ByVal rmk As String)
        Dim isPaidAmtQry As String = isPaidToBalance(DelStd)
        Dim b_Date As String = ""
        Dim b_VNo As String = ""
        Dim b_CurStd As Integer = 0
        Dim b_SAID As Integer = 0
        Dim B_Type As String = ""
        Dim K_Store As String = ""
        Dim isEdit As Boolean = False
        Dim orderListnew As New List(Of Dictionary(Of String, String))()
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                If .Cells(17).Value.ToString = "1" Then
                    isEdit = True
                    Dim map As New Dictionary(Of String, String)()
                    Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
                    Dim K_BCode As String = .Cells(3).Value
                    Dim K_Price As Double = .Cells(19).Value
                    Dim K_FPrice As Double = .Cells(20).Value
                    Dim AID As Integer = .Cells(23).Value
                    Dim E_Price As Double = .Cells(8).Value
                    Dim EQty As Double = .Cells(6).Value
                    Dim OrgQty14 As Double = .Cells(14).Value
                    K_Store = .Cells(11).Value
                    b_Date = .Cells(1).Value.ToString
                    b_VNo = .Cells(2).Value.ToString
                    B_Type = .Cells(24).Value.ToString
                    map("DefQty") = CDec(DefQty)
                    map("K_BCode") = K_BCode
                    map("K_Price") = CDec(K_Price)
                    map("K_FPrice") = CDec(K_FPrice)
                    map("AID") = AID
                    map("E_Price") = CDec(E_Price)
                    map("EQty") = CDec(EQty)
                    map("OrgQty14") = CDec(OrgQty14)
                    orderListnew.Add(map)
                End If
            End With
        Next
        If isEdit = False Then
            MsgBox("ပြင်ဆင်ရမည့်အချက်အလက်မရှိပါ။")
            Exit Sub
        End If
        '        //   ' If Intr_Condi = True Then exq_c = exq_c & SqLiteUpdateStock(exq_l, "TblStockUpd")
        If K_Store = "" Or b_Date = "" Or b_VNo = "" Then
            MsgBox("အချက်အလက်မပြည့်စုံပါ။")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("rkey") = RegKey
        jsonObjectnew("K_Store") = K_Store
        jsonObjectnew("b_Date") = b_Date
        jsonObjectnew("b_VNo") = b_VNo
        jsonObjectnew("B_Type") = B_Type
        jsonObjectnew("b_CurStd") = b_CurStd
        jsonObjectnew("b_SAID") = b_SAID
        jsonObjectnew("DelStd") = DelStd
        jsonObjectnew("LoginDate") = LoginDate.ToString
        jsonObjectnew("rmk") = rmk
        jsonObjectnew("Currency_Rate") = CDec(Currency_Rate)
        jsonObjectnew("LoginUser") = LoginUser
        jsonObjectnew("Ctr_Section_AID") = Ctr_Section_AID.ToString
        jsonObjectnew("LoginCounter") = LoginCounter
        jsonObjectnew("isPaidAmtQry") = isPaidAmtQry
        jsonObjectnew("address") = JArray.FromObject(orderListnew)
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Try
            Me.Cursor = Cursors.WaitCursor
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/DoCallPurchaseCancel", jsonToSendnew)
            Dim std As Boolean = responseDictnew("std")
            If std = 0 Then
                Dgv.DataSource = Nothing
                MsgBox("အဝယ်ပြင်ပြီးပါပြီ။")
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
    End Sub

    Private Function isPaidToBalance(ByVal DelStd_ As Boolean) As String
        Dim rtnAmt As String = ""
        Dim DefAmt As Double = 0
        Dim DefAmtF As Double = 0
        Dim d_Store As String = ""
        Dim d_Date As String = ""
        Dim d_VNo As String = ""
        Dim d_CurStd As Integer = 0
        Dim d_SAID As Integer = 0
        For i As Integer = 0 To Dgv.Rows.Count - 3
            With Dgv.Rows(i)
                If .Cells(17).Value.ToString = "1" Then
                    Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
                    Dim K_BCode As String = .Cells(3).Value
                    d_Store = .Cells(11).Value
                    d_Date = .Cells(1).Value
                    d_VNo = .Cells(2).Value.ToString
                    d_CurStd = .Cells(16).Value
                    d_SAID = .Cells(15).Value

                    Dim K_Price As Double = .Cells(19).Value
                    Dim K_FPrice As Double = .Cells(20).Value
                    Dim AID As Integer = .Cells(23).Value
                    Dim E_Price As Double = .Cells(8).Value
                    Dim EQty As Double = .Cells(6).Value
                    If DefQty > 0 Then
                        If DelStd_ = False Then
                            If d_CurStd = 0 Then
                                DefAmt += (.Cells(14).Value * .Cells(19).Value) - (EQty * E_Price)
                            Else
                                DefAmtF += (.Cells(14).Value * .Cells(20).Value) - (EQty * E_Price)
                            End If
                        Else
                            If d_CurStd = 0 Then
                                DefAmt += (DefQty * .Cells(19).Value)
                            Else
                                DefAmtF += (DefQty * .Cells(20).Value)
                            End If
                        End If
                    Else
                        If d_CurStd = 0 Then
                            DefAmt += (.Cells(19).Value - .Cells(8).Value) * .Cells(14).Value
                        Else
                            DefAmtF += (.Cells(20).Value - .Cells(8).Value) * .Cells(14).Value
                        End If
                    End If
                End If
            End With
        Next
        If DefAmt <> 0 Or DefAmtF <> 0 Then
            Dim ForNoti As String = " Ks"
            Dim CashAmt As Double = 0
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("rkey") = RegKey
            jsonObjectnew("d_Date") = d_Date
            jsonObjectnew("d_VNo") = d_VNo
            jsonObjectnew("d_SAID") = d_SAID.ToString
            If d_CurStd = 0 Then
                jsonObjectnew("AmtClm") = "OutAmt"
                'CashAmt = GetString_to_Double("Select Top(1) OutAmt From TblBalance  Where IDate = '" & d_Date & "' and VNo = N'" & d_VNo &
                '                              "' and SAID = '" & d_SAID & "' and rKey = '" & RegKey & "'")
            Else
                jsonObjectnew("AmtClm") = "OutAmtC"
                'CashAmt = GetString_to_Double("Select Top(1) OutAmtC From TblBalance  Where IDate = '" & d_Date & "' and VNo = N'" & d_VNo &
                '                              "' and SAID = '" & d_SAID & "' and rKey = '" & RegKey & "'")
                ForNoti = " " & Std_Currency
            End If
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Return/GetPurcahseVrPaidAmount", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                Dim Out_Amt As String = responseDictnew("message").ToString()
                CashAmt = ChangeNumber(Out_Amt)
            End If

            'Dim Ctr_Upd As Double = 0
            Dim Blc_Upd As Double = 0
            Dim B_Upd As String = ""
            If d_CurStd = 0 Then
                If DefAmt < CashAmt Then
                    B_Upd = "OutAmt =  OutAmt - '" & DefAmt & "'"
                    'Ctr_Upd = DefAmt
                    Blc_Upd = DefAmt
                Else
                    B_Upd = "OutAmt =  OutAmt - '" & CashAmt & "'"
                    Blc_Upd = CashAmt
                    'Ctr_Upd = CashAmt
                End If
            Else
                If DefAmtF < CashAmt Then
                    B_Upd = "OutAmtC =  OutAmtC - '" & DefAmtF & "'"
                    'Ctr_Upd = Currency_Rate * DefAmtF
                    Blc_Upd = DefAmtF
                Else
                    B_Upd = "OutAmtC =  OutAmtC - '" & CashAmt & "'"
                    'Ctr_Upd = Currency_Rate * CashAmt
                    Blc_Upd = CashAmt
                End If
            End If

            If Blc_Upd <> 0 Then
                Dim d2 As Integer = MessageBox.Show("အဝယ်ဘောက်ချာအတွက် ပေးထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု ပြင်ဆင်ခြင်းအတွက် Amount: " &
                                                    Blc_Upd & ForNoti & " ကိုပေးငွေစာရင်းမှ အပေါင်းအနုတ်လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    rtnAmt = B_Upd
                    '       ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and CrAID = '" & b_CurStd & "' and rKey = '" & RegKey & "';"
                Else
                    rtnAmt = ""
                End If
            End If
        End If
        Return rtnAmt
    End Function

    'Private Sub CallPurchaseCancel(ByVal DelStd As Boolean, ByVal rmk As String)
    '    Dim STime As String = Now.TimeOfDay().ToString()
    '    Dim b_Date As String = ""
    '    Dim b_VNo As String = ""
    '    Dim b_CurStd As Integer = 0
    '    Dim b_SAID As Integer = 0
    '    Dim B_Type As String = ""

    '    Dim Act As String = "Purchase Return"
    '    Dim DefAmt As Double = 0
    '    Dim DefAmtF As Double = 0
    '    Dim ExSq As String = ""
    '    Dim Ex_Sqlite As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    For i As Integer = 0 To Dgv.Rows.Count - 3
    '        With Dgv.Rows(i)
    '            If .Cells(17).Value.ToString = "1" Then
    '                Dim DefQty As Double = .Cells(14).Value - .Cells(6).Value
    '                Dim K_BCode As String = .Cells(3).Value
    '                Dim K_Store As String = .Cells(11).Value
    '                b_Date = .Cells(1).Value
    '                b_VNo = .Cells(2).Value.ToString
    '                B_Type = .Cells(24).Value.ToString
    '                b_CurStd = .Cells(16).Value
    '                b_SAID = .Cells(15).Value

    '                Dim K_Price As Double = .Cells(19).Value
    '                Dim K_FPrice As Double = .Cells(20).Value
    '                Dim AID As Integer = .Cells(23).Value
    '                Dim E_Price As Double = .Cells(8).Value
    '                Dim EQty As Double = .Cells(6).Value

    '                If DefQty > 0 Then
    '                    If DelStd = False Then
    '                        Dim TmpSq As String = " Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        Dim ExtSql As String = ""
    '                        If b_CurStd = 0 Then
    '                            DefAmt += (.Cells(14).Value * .Cells(19).Value) - (EQty * E_Price)
    '                            Dim UpdSq As String = ",Price = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        Else
    '                            DefAmtF += (.Cells(14).Value * .Cells(20).Value) - (EQty * E_Price)
    '                            Dim UpdSq As String = ",FPrice = '" & E_Price & "',RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = Qty - '" & DefQty & "'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        End If
    '                    Else
    '                        If b_CurStd = 0 Then
    '                            DefAmt += (DefQty * .Cells(19).Value)
    '                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        Else
    '                            DefAmtF += (DefQty * .Cells(20).Value)
    '                            Dim UpdSq As String = ",RDate = '" & LoginDate & "',RDateRcd = RDateRcd + '" & LoginDate & ",'"
    '                            ExSq = ExSq & "UPDATE TblPurchase SET RQtyRcd = RQtyRcd + '" & DefQty & "/',RQty = RQty + '" & DefQty & "',Qty = '0'" & UpdSq & ",rRemark = N'" & rmk & "' WHERE AID = '" & AID & "' and rKey = '" & RegKey & "';"
    '                        End If
    '                    End If
    '                    ExSq = ExSq & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE Barcode = N'" & K_BCode & "' and rKey = '" & RegKey & "' and Store = N'" & K_Store & "';"
    '                    Ex_Sqlite = Ex_Sqlite & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE UPPER(Barcode) = UPPER('" & K_BCode & "') and UPPER(Store) = UPPER('" & K_Store & "');"
    '                    StUpdSqLiteOth = StUpdSqLiteOth & "UPDATE TblStock SET Qty = Qty - '" & DefQty & "' WHERE UPPER(Barcode) = UPPER('" & K_BCode & "') and UPPER(Store) = UPPER('" & K_Store & "');"
    '                    ExSq = ExSq & GetPPrice(K_BCode, DefQty, K_Store, K_Price)
    '                Else
    '                    Act = "Edit Purchase Price"
    '                    If b_CurStd = 0 Then
    '                        DefAmt += (.Cells(19).Value - .Cells(8).Value) * .Cells(14).Value
    '                        ExSq = ExSq & "Update TblPurchase set Price = '" & E_Price & "',rRemark = N'" & rmk & "' Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        ExSq = ExSq & GetPPrice_EditPPrice(K_BCode, EQty, K_Store, E_Price, K_Price)
    '                    Else
    '                        DefAmtF += (.Cells(20).Value - .Cells(8).Value) * .Cells(14).Value
    '                        ExSq = ExSq & "Update TblPurchase set FPrice = '" & E_Price & "',rRemark = N'" & rmk & "' Where AID = N'" & AID & "' and rKey = '" & RegKey & "';"
    '                        ExSq = ExSq & GetPPrice_EditPPrice(K_BCode, EQty, K_Store, (E_Price * Currency_Rate), (K_FPrice * Currency_Rate))
    '                    End If
    '                End If
    '            End If
    '        End With
    '    Next
    '    If ExSq <> "" Then
    '        Dim ForNoti As String = " Ks"
    '        Dim CashAmt As Double = 0
    '        If b_CurStd = 0 Then
    '            CashAmt = GetString_to_Double("Select Top(1) OutAmt From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '        Else
    '            CashAmt = GetString_to_Double("Select Top(1) OutAmtC From TblBalance  Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and rKey = '" & RegKey & "'")
    '            ForNoti = " " & Std_Currency
    '        End If

    '        Dim Ctr_Upd As Double = 0
    '        Dim Blc_Upd As Double = 0
    '        Dim B_Upd As String = ""
    '        If b_CurStd = 0 Then
    '            If DefAmt < CashAmt Then
    '                B_Upd = "OutAmt =  OutAmt - '" & DefAmt & "'"
    '                Ctr_Upd = DefAmt
    '                Blc_Upd = DefAmt
    '            Else
    '                B_Upd = "OutAmt =  OutAmt - '" & CashAmt & "'"
    '                Blc_Upd = CashAmt
    '                Ctr_Upd = CashAmt
    '            End If
    '        Else
    '            If DefAmtF < CashAmt Then
    '                B_Upd = "OutAmtC =  OutAmtC - '" & DefAmtF & "'"
    '                Ctr_Upd = Currency_Rate * DefAmtF
    '                Blc_Upd = DefAmtF
    '            Else
    '                B_Upd = "OutAmtC =  OutAmtC - '" & CashAmt & "'"
    '                Ctr_Upd = Currency_Rate * CashAmt
    '                Blc_Upd = CashAmt
    '            End If
    '        End If

    '        If Blc_Upd <> 0 Then
    '            Dim d2 As Integer = MessageBox.Show("အဝယ်ဘောက်ချာအတွက် ပေးထားသောငွေ၊ " & CashAmt & " ရှိသည်၊ ယခု ပြင်ဆင်ခြင်းအတွက် Amount: " & Blc_Upd & ForNoti & " ကိုပေးငွေစာရင်းမှ အပေါင်းအနုတ်လုပ်မည် (Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                ExSq = ExSq & "Update TblBalance set " & B_Upd & " Where IDate = '" & b_Date & "' and VNo = N'" & b_VNo & "' and SAID = '" & b_SAID & "' and CrAID = '" & b_CurStd & "' and rKey = '" & RegKey & "';"
    '            Else
    '                Ctr_Upd = 0
    '            End If
    '        End If
    '        Dim logRmk As String = "Vou. " & b_VNo
    '        ExSq = ExSq & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'" & Act & "','" & LoginDate & "','" & Now.TimeOfDay().ToString() &
    '            "',N'" & LoginUser & "','" & RegKey & "',N'" & logRmk & "');"
    '        'TblBalance တွင် Update ဖြစ်တာကိုသာ အပေါင်း အနုတ်လုပ်ရန်
    '        If Ctr_Upd <> 0 Then
    '            ExSq = ExSq & InOut_Qry(Ctr_Upd, 0, "ကုန်ဝယ် vr. no. " & b_VNo & " အဝယ်ပြန်ပို့ခြင်းမှ ပြန်ဝင်ငွေ", "", B_Type, b_VNo, STime)
    '        End If
    '        If Intr_Condi = True Then
    '            If isShowLocalQty Then ExSq = ExSq & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
    '        End If
    '        If ExSq <> "" Then
    '            If CreateTBL(ExSq) = True Then
    '                If Ex_Sqlite <> "" Then CreateTBL_Off(Ex_Sqlite)
    '                Dgv.DataSource = Nothing
    '                MsgBox("အဝယ်ပြင်ပြီးပါပြီ။")
    '                Button1.Enabled = False
    '                Button2.Enabled = False
    '                txtSearch.Text = ""
    '            Else
    '                MsgBox("Error")
    '            End If
    '        End If
    '    End If
    'End Sub

    'Private Function GetPPrice(ByVal SName As String, ByVal Qty As Double, ByVal BStore As String, ByVal o_Price As Double) As String
    '    Dim Rtn As String = ""
    '    Dim hole_ As Integer = GetString_to_ID("Select Top(1) AID from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty = '" & Qty & "' and Price = '" & o_Price & "'")
    '    If hole_ > 0 Then
    '        Return "Delete From TblPurchasePrice  WHERE AID = N'" & hole_ & "' and rKey = '" & RegKey & "';"
    '        Exit Function
    '    End If

    '    Dim OQty As Double = Qty
    '    '###
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 and Price = '" & o_Price & "' Order By AID ASC", conn)
    '    da.Fill(ds, "F")
    '    If ds.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    If ds.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    'Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Return Rtn
    '                Else
    '                    OQty = OQty - ds.Tables("F").Rows(i).Item("Qty")
    '                    ' Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If
    '    '###
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    da1 = New SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 Order By AID ASC", conn) ' and Store = N'" & St & "'
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Return Rtn
    '                Else
    '                    OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
    '                    Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If

    '    Return Rtn
    'End Function
    'Private Function GetPPrice_EditPPrice(ByVal SName As String, ByVal Qty As Double, ByVal BStore As String, ByVal E_Price As Double, ByVal o_Price As Double) As String
    'Dim Rtn As String = ""
    '    Dim hole_ As Integer = GetString_to_ID("Select Top(1) AID from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty = '" & Qty & "' and Price = '" & o_Price & "'")
    '    If hole_ > 0 Then
    '        Return "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = '" & hole_ & "' and rKey = '" & RegKey & "';"
    '        Exit Function
    '    End If
    '    Dim OQty As Double = Qty
    '    '###
    '    Dim da As SqlDataAdapter
    '    Dim ds As New DataSet
    '    da = New SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 and Price = '" & o_Price & "' Order By AID ASC", conn)
    '    da.Fill(ds, "F")
    '    If ds.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    If ds.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Return Rtn
    '                Else
    '                    OQty = OQty - ds.Tables("F").Rows(i).Item("Qty")
    '                    Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If
    '    '###
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    da1 = New SqlDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 Order By AID ASC", conn) ' and Store = N'" & St & "'
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';" '"Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Return Rtn
    '                Else
    '                    OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
    '                    Rtn = Rtn & "UPDATE TblPurchasePrice SET Price =  '" & E_Price & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If
    '    Return Rtn
    'End Function
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(14).Value.ToString)
            If Qty <= 0 Then
                MsgBox("Invalid Edit!")
            End If
            If Dgv.Rows.Count > 1 Then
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
    Private Sub Edit_PQty()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("အဝယ်အရေအတွက်ပြင်မည်?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim Qty As Double = ChangeNumber(Dgv.CurrentRow.Cells(14).Value.ToString)
                If Qty > 0 Then
                    With FrmPurchaseEdit
                        .txtQty.Text = "1" ' Dgv.CurrentRow.Cells(6).Value
                        .txtPOrgQty.Text = Dgv.CurrentRow.Cells(14).Value
                        .txtPrice.Text = Dgv.CurrentRow.Cells(8).Value
                        .txtCurStd.Text = Dgv.CurrentRow.Cells(16).Value
                        .txtStockQty.Text = Dgv.CurrentRow.Cells(18).Value
                        .txtCurRate.Text = Dgv.CurrentRow.Cells(25).Value
                        .txtBCode.Text = Dgv.CurrentRow.Cells(3).Value
                        .txtStore.Text = Dgv.CurrentRow.Cells(11).Value
                        .txtpAID.Text = Dgv.CurrentRow.Cells(23).Value

                        .ShowDialog()
                    End With
                Else
                    MsgBox("Invalid Qty!")
                End If
            End If
        Catch ex As Exception
            MsgBox("er. " & ex.Message)
        End Try
    End Sub
    'Public Shared Function GetPurchaseDataForReturn(ByVal v1 As String) As Boolean
    '    Try
    '        Dgv = U.DataGridView1
    '    Catch ex As Exception

    '    End Try
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID and rKey = '" & RegKey & "'),'') As SName,"
    '        Dim P_Std As String = "CASE WHEN ISNULL(CrAID,0) > 0 THEN ISNULL(FPrice,0) ELSE ISNULL(Price,0) END As BPrice,"
    '        Dim Stro As String = "Catg,UName,Remark,ISNULL((SID),0) as SID,ISNULL(CrAID,0) As CrAID,'0' as EditStd,ISNULL(CrRate,0) As CrRate,"
    '        Dim Sq_ As String = ""
    '        Dim RemQty As String = "ISNULL((Select (Qty) From TblStock As D Where D.Barcode = S.Barcode and rKey = '" & RegKey & "' and D.Store = S.Store),0) As RQty,"
    '        Sq_ = "Select " & SupName & Stro & P_Std & RemQty & "ROW_NUMBER() OVER(ORDER BY S.Barcode ASC) AS Row,ISNULL(Price,0) As Price,ISNULL(FPrice,0) As FPrice,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,(Qty) As OrgQt,"
    '        Sq_ = Sq_ & "(Qty * ISNULL(Price,0)) as Total,(Qty * ISNULL(FPrice,0)) as FTotal,'' As BList,'' As BQty,AID,ISNULL(CashType,'CASH') as CashType,'' as peStd,ISNULL(RQty,0) As RtnQty from TblPurchase As S " & v1

    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With Dgv
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 28
    '                .Columns(0).DataPropertyName = "Row"
    '                .Columns(1).DataPropertyName = "IDate"
    '                .Columns(2).DataPropertyName = "VNo"
    '                .Columns(3).DataPropertyName = "Barcode"
    '                .Columns(4).DataPropertyName = "StockName"
    '                .Columns(5).DataPropertyName = "Catg"
    '                .Columns(6).DataPropertyName = "Qt"
    '                .Columns(7).DataPropertyName = "UName"
    '                .Columns(8).DataPropertyName = "BPrice"
    '                .Columns(9).DataPropertyName = "Total"
    '                .Columns(10).DataPropertyName = "FTotal"
    '                If Std_Currency <> "" Then
    '                    .Columns(10).Visible = True
    '                Else
    '                    .Columns(10).Visible = False
    '                End If
    '                .Columns(11).DataPropertyName = "Store"
    '                .Columns(12).DataPropertyName = "SName"
    '                .Columns(13).DataPropertyName = "Remark"

    '                .Columns(14).DataPropertyName = "OrgQt"
    '                .Columns(15).DataPropertyName = "SID"
    '                .Columns(16).DataPropertyName = "CrAID"
    '                .Columns(17).DataPropertyName = "EditStd"
    '                .Columns(18).DataPropertyName = "RQty"
    '                .Columns(19).DataPropertyName = "Price"
    '                .Columns(20).DataPropertyName = "FPrice"
    '                .Columns(14).Visible = False
    '                .Columns(15).Visible = False
    '                .Columns(16).Visible = False
    '                .Columns(17).Visible = False
    '                .Columns(18).Visible = False
    '                .Columns(19).Visible = False
    '                .Columns(20).Visible = False

    '                .Columns(21).DataPropertyName = "BList"
    '                .Columns(22).DataPropertyName = "BQty"
    '                .Columns(21).Visible = False
    '                .Columns(22).Visible = False
    '                .Columns(23).DataPropertyName = "AID"
    '                .Columns(24).DataPropertyName = "CashType"
    '                .Columns(24).Visible = False
    '                .Columns(23).Visible = False

    '                .Columns(25).DataPropertyName = "CrRate"

    '                .Columns(25).Visible = False
    '                .Columns(26).DataPropertyName = "peStd"
    '                .Columns(26).Visible = False
    '                .Columns(27).DataPropertyName = "RtnQty"
    '                .Columns(27).Visible = False
    '                Dim R As DataRow = ds.Tables("E").NewRow
    '                Dim r1 As Double = ds.Tables("E").Compute("SUM(Qt)", "")
    '                Dim r2 As Double = ds.Tables("E").Compute("SUM(Total)", "")
    '                R("Catg") = "Total"
    '                R("Qt") = r1
    '                R("Total") = r2
    '                Dim r3 As Double = ds.Tables("E").Compute("SUM(FTotal)", "")
    '                R("FTotal") = r3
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
    Public Shared Function GetPurchaseDataForReturn(ByVal vno As String, ByVal store As String) As Boolean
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
            Dim api As ApiResult = PostJsonToApi_2("Return/GetPurchaseDataForReturn", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            With Dgv
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 28
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Barcode"
                    .Columns(4).DataPropertyName = "StockName"
                    .Columns(5).DataPropertyName = "Catg"
                    .Columns(6).DataPropertyName = "Qt"
                    .Columns(7).DataPropertyName = "UName"
                    .Columns(8).DataPropertyName = "BPrice"
                    .Columns(9).DataPropertyName = "Total"
                    .Columns(10).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(10).Visible = True
                    Else
                        .Columns(10).Visible = False
                    End If
                    .Columns(11).DataPropertyName = "Store"
                    .Columns(12).DataPropertyName = "SName"
                    .Columns(13).DataPropertyName = "Remark"

                    .Columns(14).DataPropertyName = "OrgQt"
                    .Columns(15).DataPropertyName = "SID"
                    .Columns(16).DataPropertyName = "CrAID"
                    .Columns(17).DataPropertyName = "EditStd"
                    .Columns(18).DataPropertyName = "RQty"
                    .Columns(19).DataPropertyName = "Price"
                    .Columns(20).DataPropertyName = "FPrice"
                    .Columns(14).Visible = False
                    .Columns(15).Visible = False
                    .Columns(16).Visible = False
                    .Columns(17).Visible = False
                    .Columns(18).Visible = False
                    .Columns(19).Visible = False
                    .Columns(20).Visible = False
                    .Columns(21).DataPropertyName = "BList"
                    .Columns(22).DataPropertyName = "BQty"
                    .Columns(21).Visible = False
                    .Columns(22).Visible = False
                    .Columns(23).DataPropertyName = "AID"
                    .Columns(24).DataPropertyName = "CashType"
                    .Columns(24).Visible = False
                    .Columns(23).Visible = False
                    .Columns(25).DataPropertyName = "CrRate"
                    .Columns(25).Visible = False
                    .Columns(26).DataPropertyName = "peStd"
                    .Columns(26).Visible = False
                    .Columns(27).DataPropertyName = "RtnQty"
                    .Columns(27).Visible = False
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Qt)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    R("Catg") = "Total"
                    R("Qt") = r1
                    R("Total") = r2
                    Dim r3 As Double = dt.Compute("SUM(FTotal)", "")
                    R("FTotal") = r3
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
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ChkDelVr() = True Then
            With FrmSetRntRmk
                .ShowDialog()
                Edit_Purchaseing(True, .txtRmk.Text)
            End With
            'Edit_Purchaseing(True)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmSetRntRmk
            .ShowDialog()
            Edit_Purchaseing(False, .txtRmk.Text)
        End With
        'Edit_Purchaseing(False)
    End Sub

    Private Sub UCPRtn_Load(sender As Object, e As EventArgs) Handles Me.Load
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

        Dgv = Me.DataGridView1
        AddHandler Dgv.MouseClick, AddressOf Dgv_MouseClick

        DataGridView1.Columns(10).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"

        Dgv.Location = New Point(1, 134)
        Dgv.Width = 1091
        Dgv.Height = 478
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
        With FrmFindPVrNo
            .ShowDialog()
            txtSearch.Text = .GetvrNo
            If cboStore.Text = "" Then
                MsgBox("Select Store!")
                Exit Sub
            End If
            If txtSearch.Text <> "" Then
                Dim Sq As String = " Where rKey = '" & RegKey & "'"
                Me.Cursor = Cursors.WaitCursor 'txtSearch.Text, cboStore.Text
                If GetPurchaseDataForReturn(txtSearch.Text, cboStore.Text) = True Then
                    'If GetPurchaseDataForReturn(Sq & " and VNo = N'" & txtSearch.Text & "' and Qty > 0 and Store = N'" & cboStore.Text & "'") = True Then
                    Button2.Enabled = True
                Else
                    Button2.Enabled = False
                End If
                Me.Cursor = Cursors.Arrow
            End If
        End With
    End Sub


End Class
