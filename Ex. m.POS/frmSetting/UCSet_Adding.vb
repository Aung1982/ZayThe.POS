Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
Public Class UCSet_Adding
    Dim photobyte As Byte()
    Dim cmd As SqlCommand
    Public onEnter As Boolean
    Private Sub UCSet_Adding_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        UpdData()
    End Sub
    'Private Sub UpdData()
    '    Dim StkAdj As Integer = 0
    '    If ChkStkAdj.Checked = True Then StkAdj = 1
    '    Dim strPk As String = "Packing ရောင်းဈေး (False),"
    '    Dim itm2 As Integer = 0
    '    If ChkPacking.Checked = True Then
    '        itm2 = 1
    '        strPk = "Packing ရောင်းဈေး (True),"
    '    End If
    '    Dim St_SaleD As Integer = 0
    '    Dim St_VrIn As Integer = 0
    '    Dim CashType As Integer = 0
    '    Dim ProfitSys As Integer = cboProfitSys.SelectedIndex

    '    If chkBankAcc.Checked = True Then CashType = 1
    '    Dim StSaleInSP As Integer = 0
    '    If ChkBackDateSale.Checked = True Then StSaleInSP = 1
    '    If chkDis.Checked = True Then
    '        St_SaleD = 1
    '        If chkDisInVr.Checked = True Then
    '            St_VrIn = 1
    '        Else
    '            St_VrIn = 0
    '        End If
    '    Else
    '        St_SaleD = 0
    '    End If
    '    Dim SalePPrice As Integer = 0
    '    If chkSalePPrice.Checked = True Then SalePPrice = 1
    '    Dim StockPM As Integer = 0
    '    Dim strStm As String = "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (Flase),"
    '    If chkStockPM.Checked = True Then
    '        StockPM = 1
    '        strStm = "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (True),"
    '    End If
    '    Dim StrCry As String = ""
    '    If cboCurrency.Text <> "" Then StrCry = "Select Currency(" & cboCurrency.Text & "),"
    '    Dim PrSys As String = ""
    '    If ProfitSys <> St_ProfitSys Then
    '        PrSys = cboProfitSys.Text & " သို့ပြင်ခြင်း"
    '    End If
    '    'chkSalePPrice
    '    Dim StrSp As String = "ရောင်းဈေး(" & cboSalePrice.SelectedIndex + 1 & "),"
    '    Dim M_ As String = ""
    '    M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
    '    M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (IDate,Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,CashType,SalePPrice,St_StockQtyNoSale,rKey,St_SaleInSP,St_StockAdj,St_ProfitSys)"
    '    M_ = M_ & " values ('" & LoginDate & "','" & cboCurrency.Text & "','" & cboSalePrice.SelectedIndex + 1 & "','" & itm2 & "','" & St_SaleD & "','" &
    '        St_VrIn & "','" & CashType & "','" & SalePPrice & "','" & StockPM & "','" & RegKey & "','" & StSaleInSP & "','" & StkAdj & "','" & ProfitSys & "') End ELSE "
    '    'TblAppSett   St_SaleInDis, St_VrInDis
    '    M_ = M_ & "Update TblAppSett Set IDate = '" & LoginDate & "',Currency = '" & cboCurrency.Text & "',NumSale = '" & cboSalePrice.SelectedIndex + 1 & "',NoItmBCode = '" & itm2
    '    M_ = M_ & "',St_SaleInDis = '" & St_SaleD & "',St_VrInDis = '" & St_VrIn & "',CashType = '" & CashType & "',SalePPrice = '" & SalePPrice & "',St_StockQtyNoSale = '" &
    '        StockPM & "',St_SaleInSP = '" & StSaleInSP & "',St_StockAdj = '" & StkAdj & "',St_ProfitSys = '" & ProfitSys & "' Where rKey = '" & RegKey & "';"
    '    Dim Act As String = "Action. " & strPk & strStm & StrCry & StrSp & PrSys
    '    M_ = M_ & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'ဖြည့်စွတ်အသုံးပြုခြင်း','" & LoginDate & "','" & Now.TimeOfDay().ToString() &
    '        "',N'" & LoginUser & "','" & RegKey & "',N'" & Act & "');"

    '    If CreateTBL(M_) = True Then
    '        Std_Currency = cboCurrency.Text
    '        St_NumSalePrice = cboSalePrice.SelectedIndex + 1
    '        St_itmPackSize = itm2
    '        St_SaleInDis = St_SaleD
    '        St_VrInDis = St_VrIn
    '        St_BankCash = CashType
    '        St_SalePPrice = SalePPrice
    '        St_StockQtyNoSale = StockPM
    '        St_BackDateSale = StSaleInSP
    '        St_StockAdj = StkAdj
    '        St_ProfitSys = ProfitSys
    '    End If
    'End Sub

    Private Sub UpdData()
        Dim StkAdj As Integer = 0
        If ChkStkAdj.Checked = True Then StkAdj = 1
        Dim strPk As String = "Packing ရောင်းဈေး (False),"
        Dim itm2 As Integer = 0
        If ChkPacking.Checked = True Then
            itm2 = 1
            strPk = "Packing ရောင်းဈေး (True),"
        End If
        Dim St_SaleD As Integer = 0
        Dim St_VrIn As Integer = 0
        Dim CashType As Integer = 0
        Dim ProfitSys As Integer = cboProfitSys.SelectedIndex

        If chkBankAcc.Checked = True Then CashType = 1
        Dim StSaleInSP As Integer = 0
        If ChkBackDateSale.Checked = True Then StSaleInSP = 1
        If chkDis.Checked = True Then
            St_SaleD = 1
            If chkDisInVr.Checked = True Then
                St_VrIn = 1
            Else
                St_VrIn = 0
            End If
        Else
            St_SaleD = 0
        End If
        Dim SalePPrice As Integer = 0
        If chkSalePPrice.Checked = True Then SalePPrice = 1
        Dim StockPM As Integer = 0
        Dim strStm As String = "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (Flase),"
        If chkStockPM.Checked = True Then
            StockPM = 1
            strStm = "stock လက်ကျန်မရှိပဲ အနုတ် (-) ဖြင့်ရောင်းခွင့်ပြုမည် (True),"
        End If
        Dim StrCry As String = ""
        If cboCurrency.Text <> "" Then StrCry = "Select Currency(" & cboCurrency.Text & "),"
        Dim PrSys As String = ""
        If ProfitSys <> St_ProfitSys Then
            PrSys = cboProfitSys.Text & " သို့ပြင်ခြင်း"
        End If

        Dim StrSp As String = "ရောင်းဈေး(" & cboSalePrice.SelectedIndex + 1 & "),"
        Dim Act As String = "Action. " & strPk & strStm & StrCry & StrSp & PrSys

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("LoginDate") = LoginDate.ToString()
        jsonObjectnew("cboCurrency") = cboCurrency.Text
        jsonObjectnew("cboSalePrice") = (cboSalePrice.SelectedIndex + 1).ToString
        jsonObjectnew("itm2") = itm2.ToString
        jsonObjectnew("St_SaleD") = St_SaleD.ToString
        jsonObjectnew("St_VrIn") = St_VrIn.ToString
        jsonObjectnew("CashType") = CashType.ToString
        jsonObjectnew("SalePPrice") = SalePPrice.ToString
        jsonObjectnew("StockPM") = StockPM.ToString
        jsonObjectnew("StSaleInSP") = StSaleInSP.ToString
        jsonObjectnew("StkAdj") = StkAdj.ToString
        jsonObjectnew("ProfitSys") = ProfitSys.ToString
        jsonObjectnew("Act") = Act
        jsonObjectnew("LoginUser") = LoginUser
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/SetSettingAdding", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_Currency = cboCurrency.Text
                St_NumSalePrice = cboSalePrice.SelectedIndex + 1
                St_itmPackSize = itm2
                St_SaleInDis = St_SaleD
                St_VrInDis = St_VrIn
                St_BankCash = CashType
                St_SalePPrice = SalePPrice
                St_StockQtyNoSale = StockPM
                St_BackDateSale = StSaleInSP
                St_StockAdj = StkAdj
                St_ProfitSys = ProfitSys
            End If
            MsgBox(responseDictnew("message"))
        End If
    End Sub

    Private Sub UCSet_Adding_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub LoadIni()
        onEnter = False
        Dim Path_ As String = Application.StartupPath & "\xData\xCurrency"
        cboCurrency.Items.Clear()
        cboCurrency.Items.Add("")
        Dim fileEntries As String() = IO.Directory.GetFiles(Path_, "*.png")
        Dim fileName As String
        For Each fileName In fileEntries
            If (System.IO.File.Exists(fileName)) Then
                Dim Of_ As String = fileName.Substring(Path_.Count + 1, 3)
                cboCurrency.Items.Add(Of_)
            End If
        Next
        cboProfitSys.SelectedIndex = St_ProfitSys
        cboCurrency.Text = Std_Currency
        cboSalePrice.SelectedIndex = St_NumSalePrice - 1
        If St_SalePPrice = 1 Then
            chkSalePPrice.Checked = True
        Else
            chkSalePPrice.Checked = False
        End If
        If St_BankCash = 1 Then
            chkBankAcc.Checked = True
        Else
            chkBankAcc.Checked = False
        End If

        If St_itmPackSize = 1 Then
            ChkPacking.Checked = True
        Else
            ChkPacking.Checked = False
        End If

        If St_SaleInDis = 1 Then
            chkDis.Checked = True
            chkDisInVr.Enabled = True
            If St_VrInDis = 1 Then
                chkDisInVr.Checked = True
            Else
                chkDisInVr.Checked = False
            End If
        Else
            chkDis.Checked = False
            chkDisInVr.Checked = False
            chkDisInVr.Enabled = False
        End If
        If St_StockQtyNoSale = 1 Then
            chkStockPM.Checked = True
        Else
            chkStockPM.Checked = False
        End If
        If St_BackDateSale = 1 Then
            ChkBackDateSale.Checked = True
        Else
            ChkBackDateSale.Checked = False
        End If

        If St_StockAdj = 1 Then
            ChkStkAdj.Checked = True
        Else
            ChkStkAdj.Checked = False
        End If

        Dim PrvStd As Integer = GetStkAdjAID() ' GetString_to_ID("Select Top(1) AID From TblStkAdj Where rKey = '" & RegKey & "'")
        If PrvStd > 0 Then
            St_StockAdj = 1
            ChkStkAdj.Checked = True
            ChkStkAdj.Enabled = False
        End If

        onEnter = True
    End Sub
    Private Function GetStkAdjAID() As Integer
        Try
            Dim rtn As Integer = 0
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("RegKey") = RegKey
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/GetStkAdjAID", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                rtn = ChangeNumber(responseDictnew("message").ToString())
            End If
            Return rtn
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Sub UCSet_Adding_ControlRemoved(sender As Object, e As ControlEventArgs) Handles Me.ControlRemoved
        UpdData()
        'If SrvCloud = "c" Then SetAppSetting_Off()
    End Sub
    Private Sub chkDis_CheckedChanged(sender As Object, e As EventArgs) Handles chkDis.CheckedChanged
        chkDisInVr.Enabled = chkDis.Checked
        If chkDis.Checked = False Then
            chkDisInVr.Checked = False
        End If
    End Sub

    Private Sub chkStockPM_MouseClick(sender As Object, e As MouseEventArgs) Handles chkStockPM.MouseClick
        If chkStockPM.Checked = True Then
            MsgBox("stock လက်ကျန်မရှိပဲ (-)အနုတ်ဖြင့်ရောင်းလျင် အရှုံးအမြတ်နှင့်စာရင်းချုပ် မမှန်နိုင်ပါ။")
        End If
    End Sub

    Private Sub ChkStkAdj_CheckedChanged(sender As Object, e As EventArgs) Handles ChkStkAdj.CheckedChanged
        If onEnter = True Then
            If ChkStkAdj.Checked = True Then
                Dim str As String = "(ဒီ Setting ကိုအသုံးပြုလျင် Stock အဝင် / အထွက် / လက်ကျန်ကို တိုက်ဆိုင်
စစ်ဆေး၍မရနိုင်ခြင်း၊ ဆိုင်လက်ကျန်တန်ဘိုး မမှန်နိုင်ခြင်း၊ အရှုံး / အမြတ် 
မမှန်နိုင်ခြင်တို့ ဖြစ်ပါမည်။)"
                Dim result As DialogResult = MessageBox.Show(str, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)

                If DialogResult.OK Then
                    MessageBox.Show(str, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                End If
                'Else
                '    Dim PrvStd As Integer = GetString_to_ID("Select Top(1) AID From TblStkAdj Where rKey = '" & RegKey & "'")
                '    If PrvStd > 0 Then
                '        MsgBox("ဒီ Setting ကို သုံးပြီးသားဖြစ်ပါသည်။ ပြန်ဖြုတ်မရပါ")
                '        ChkStkAdj.Checked = True
                '        onEnter = False
                '    End If
            End If
        End If
    End Sub
End Class
