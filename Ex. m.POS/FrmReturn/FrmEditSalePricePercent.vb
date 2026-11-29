Imports Newtonsoft.Json.Linq

Public Class FrmEditSalePricePercent
    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
    '    Dim pCent As Double = ChangeNumber(txtPercent.Text)
    '    If pCent <= 0 Then
    '        MsgBox("Invalid % !")
    '        Exit Sub
    '    End If
    '    If txtCatg.Text = "" Or txtStore.Text = "" Then
    '        MsgBox("Invalid data!")
    '        Exit Sub
    '    End If

    '    Dim Qy As String = " Where rKey = '" & RegKey & "' and Store = N'" & txtStore.Text & "' and Catg = N'" & txtCatg.Text & "';"
    '    Dim Slite As String = " Where  Store = '" & txtStore.Text & "' and Catg = '" & txtCatg.Text & "';"
    '    Dim updQy As String = ""
    '    If cboDoType.Text = "ဈေးတင်ရန်" Then
    '        updQy = updQy & "Update TblStock set SPrice1 = SPrice1 + ((SPrice1 * '" & pCent & "') / 100),SPrice2 = SPrice2 + ((SPrice2 * '" & pCent & "') / 100),SPrice3 = SPrice3 + ((SPrice3 * '" & pCent & "') / 100),SPrice4 = SPrice4 + ((SPrice4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",FSPrice1 = FSPrice1 + ((FSPrice1 * '" & pCent & "') / 100),FSPrice2 = FSPrice2 + ((FSPrice2 * '" & pCent & "') / 100),FSPrice3 = FSPrice3 + ((FSPrice3 * '" & pCent & "') / 100),FSPrice4 = FSPrice4 + ((FSPrice4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",PkSale1 = PkSale1 + ((PkSale1 * '" & pCent & "') / 100),PkSale2 = PkSale2 + ((PkSale2 * '" & pCent & "') / 100),PkSale3 = PkSale3 + ((PkSale3 * '" & pCent & "') / 100),PkSale4 = PkSale4 + ((PkSale4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",FPkSale1 = FPkSale1 + ((FPkSale1 * '" & pCent & "') / 100),FPkSale2 = FPkSale2 + ((FPkSale2 * '" & pCent & "') / 100),FPkSale3 =FPkSale3 + ((FPkSale3 * '" & pCent & "') / 100),FPkSale4 = FPkSale4 + ((FPkSale4 * '" & pCent & "') / 100)"
    '    Else
    '        updQy = updQy & "Update TblStock set SPrice1 = SPrice1 - ((SPrice1 * '" & pCent & "') / 100),SPrice2 = SPrice2 - ((SPrice2 * '" & pCent & "') / 100),SPrice3 = SPrice3 - ((SPrice3 * '" & pCent & "') / 100),SPrice4 = SPrice4 - ((SPrice4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",FSPrice1 = FSPrice1 - ((FSPrice1 * '" & pCent & "') / 100),FSPrice2 = FSPrice2 - ((FSPrice2 * '" & pCent & "') / 100),FSPrice3 = FSPrice3 - ((FSPrice3 * '" & pCent & "') / 100),FSPrice4 = FSPrice4 - ((FSPrice4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",PkSale1 = PkSale1 - ((PkSale1 * '" & pCent & "') / 100),PkSale2 = PkSale2 - ((PkSale2 * '" & pCent & "') / 100),PkSale3 = PkSale3 - ((PkSale3 * '" & pCent & "') / 100),PkSale4 = PkSale4 - ((PkSale4 * '" & pCent & "') / 100)"
    '        updQy = updQy & ",FPkSale1 = FPkSale1 - ((FPkSale1 * '" & pCent & "') / 100),FPkSale2 = FPkSale2 - ((FPkSale2 * '" & pCent & "') / 100),FPkSale3 =FPkSale3 - ((FPkSale3 * '" & pCent & "') / 100),FPkSale4 = FPkSale4 - ((FPkSale4 * '" & pCent & "') / 100)"
    '    End If
    '    Dim Str_Sqlite As String = updQy & Slite
    '    updQy = updQy & Qy
    '    Dim Rmk As String = txtStore.Text & "၊ " & txtCatg.Text & "၊ " & cboDoType.Text
    '    Dim sq As String = "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey,Remark) values (N'ဈေးနှုန်းပြင်ခြင်း','" & LoginDate & "','" & TimeOfDay() & "',N'" & LoginUser & "," &
    '        LoginUser & "','" & RegKey & "',N'" & Rmk & "');"
    '    If Intr_Condi = True Then updQy = updQy & SqLiteUpdateStock(Str_Sqlite, "TblStockUpd")
    '    If CreateTBL(updQy & sq) = True Then
    '        If SrvCloud = "c" Then CreateTBL_Off(Str_Sqlite)
    '        MsgBox("Update Complete")
    '        Me.Close()
    '    End If

    'End Sub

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

        Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("Store") = txtStore.Text
        jON("Catg") = txtCatg.Text
        jON("pCent") = pCent.ToString
        jON("LoginUser") = LoginUser
        jON("LoginDate") = LoginDate.ToString
        jON("cboDoType") = cboDoType.Text
        'Stock ရဲ့ အမည်၊ အမျိုးအစား၊ Unit, Reorder, Packing Size ပြင်တာ ဖြစ်တဲ့ အတွက်  - other offline db အတွက်လဲ - ပြင်ပေးဖို့လိုမယ် *****
        Dim jsonSend As String = jON.ToString()
        Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Return/DoEditSalePricePercent", jsonSend)
        If rspDict.ContainsKey("message") Then
            If rspDict("std") = 0 Then
                '     If Intr_Condi = True Then Str = Str & SqLiteUpdateStock(Str_SqLite, "TblStockUpd")  ဒီလို account 2 ခု offline update အတွက်ကျန်
                Dim Str_Sqlite As String = rspDict("sqlite").ToString()
                If Str_Sqlite <> "" Then CreateTBL_Off(Str_Sqlite)
                MsgBox("Update Complete")
                Me.Close()
            Else
                MsgBox(rspDict("message").ToString())
            End If
        End If
    End Sub

    Private Sub FrmEditSalePricePercent_Load(sender As Object, e As EventArgs) Handles Me.Load
        uiBtnAdd.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class