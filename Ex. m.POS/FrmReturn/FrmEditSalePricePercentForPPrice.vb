
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class FrmEditSalePricePercentForPPrice

    Private Sub uiBtnAdd2_Click(sender As Object, e As EventArgs)
        Dim pCent As Double = ChangeNumber(txtPercent.Text)
        If pCent <= 0 Then
            MsgBox("Invalid % !")
            Exit Sub
        End If
        If txtCatg.Text = "" Or txtStore.Text = "" Then
            MsgBox("Invalid data!")
            Exit Sub
        End If

        'Dim Stroe_ As String = txtStore.Text.Replace("/", "^")
        'Stroe_ = Stroe_.Replace("+", "§")

        'Dim catg_ As String = txtCatg.Text.Replace("/", "^")
        'catg_ = catg_.Replace("+", "§")

        'String rkey = Data.GetProperty("rkey").GetString();
        '        String Catg = Data.GetProperty("Catg").GetString();
        '        String Store = Data.GetProperty("Store").GetString();
        '        String RegAcNo = Data.GetProperty("RegAcNo").GetString();
        '        String Amount = Data.GetProperty("Amount").GetString();

        'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/RptData/UpdatePricePurchaseListByPer/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName &
        '    "/" & RegKey & "/" & catg_ & "/" & Stroe_ & "/" & RegAcNo & "/" & pCent
        'Dim dt_get As DataTable = Api_DtTable(url_)

        Dim dt_get As DataTable
        Dim jsonObject As New JObject()
        jsonObject("rkey") = RegKey
        jsonObject("Catg") = txtCatg.Text
        jsonObject("Store") = txtStore.Text
        jsonObject("RegAcNo") = RegAcNo
        jsonObject("Amount") = pCent.ToString
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_2("Updated/UpdatePricePurchaseListByPer", jsonToSend)
        If api.Success Then
            dt_get = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            dt_get = Nothing
        End If

        If dt_get.Rows.Count > 0 Then
            'If dt_get.Rows(0).Item(0) = 1 Then
            Dim d_ As String = " အရောင်း ရောင်းဈေး hints ပြသည့်နေရာတွင် ‌Update ဖြစ်လိုလျင် Software မှ ထွက်ပြီး / ပြန်ဝင်ပေးပါ။"
            MsgBox(dt_get.Rows(0).Item(1) & d_)

            Me.Close()
            'End If
        Else
            MsgBox("Fail")
        End If
        '       [Route("[action]/{SrvName}/{SrvPwd}/{dbName}/{rkey}/{Catg}/{Store}/{RegAcNo}")]
        'Public IActionResult UpdatePricePurchaseListByPer(String SrvName, String SrvPwd, String dbName, String rkey, String Cbo_Serch,String cbo_DoType,String Reg_AcNo)
    End Sub
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        Dim pCent As Double = ChangeNumber(txtPercent.Text)
        If pCent <= 0 Then
            MsgBox("Invalid % !")
            Exit Sub
        End If
        If txtCatg.Text = "" Or txtStore.Text = "" Then
            MsgBox("Invalid data!")
            Exit Sub
        End If
        Dim dt_get As DataTable
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("Catg") = txtCatg.Text
        jsonObject("Store") = txtCatg.Text
        jsonObject("Amount") = pCent.ToString
        jsonObject("RegAcNo") = RegAcNo
        Dim jsonToSend As String = jsonObject.ToString()
        Me.Cursor = Cursors.WaitCursor
        Dim api As ApiResult = PostJsonToApi_2("Return/DoEditSalePricePercentForPPrice", jsonToSend)
        Me.Cursor = Cursors.Arrow
        If api.Success Then
            dt_get = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            dt_get = Nothing
        End If

        If dt_get.Rows.Count > 0 Then
            Dim d_ As String = " အရောင်း ရောင်းဈေး hints ပြသည့်နေရာတွင် ‌Update ဖြစ်လိုလျင် Software မှ ထွက်ပြီး / ပြန်ဝင်ပေးပါ။"
            MsgBox(dt_get.Rows(0).Item(1) & d_)
            Me.Close()
        Else
            MsgBox("Fail")
        End If
    End Sub

    Private Sub FrmEditSalePricePercent_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class