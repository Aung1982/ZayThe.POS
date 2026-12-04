Imports Newtonsoft.Json.Linq

Public Class FrmAddOther

    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    txtName.Text = txtName.Text.Trim
    '    txtName.Text = txtName.Text.Replace(vbCrLf, " ")
    '    txtName.Text = txtName.Text.Replace("'", "")
    '    txtName.Text = txtName.Text.Replace("""", "")

    '    If txtName.Text = "" Then
    '        MsgBox("Fill Data Complete!")
    '        Exit Sub
    '    End If

    '    Dim TblName As String = ""
    '    Dim StUpdSqLiteOth As String = ""
    '    Dim Rnt As String = ""
    '    Dim Sq_Lite As String = ""
    '    Dim Upd_AID As Integer = 0
    '    Dim StrMsg As String = ""
    '    '   Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
    '    Select Case FrmSpEdit.DoAction
    '        Case "Store"
    '            Dim StName As String = txtName.Text.Replace(",", "")
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
    '                TblName = TblName & " WHERE Store = N'" & StName & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'" & StName & "','" & RegKey & "') End;"
    '                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblStore  Where  Store = N'" & StName & "' and rKey = '" & RegKey & "'")
    '                'ဒါကိုပြန်ထည့်ရန်
    '                Dim Std As String = ""
    '                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
    '                If txtOName.Text = "" Then
    '                    'Sq_Lite = Sq_Lite & "Insert Into TblStore (Store) Values ('" & StName & "');"
    '                Else
    '                    Std = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & txtOName.Text & "' LIMIT 1")
    '                    'Sq_Lite = Sq_Lite & "Update TblStore Set Store = '" & StName & "' Where AID = '" & Std & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblCounterInOut Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblCtrBlc Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblPurchasePrice Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblSOpening Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblSSaveDraft Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                    'Sq_Lite = Sq_Lite & "Update TblStock Set Store = '" & StName & "' Where Store = '" & txtOName.Text & "';"
    '                End If

    '                If Upd_AID <> 0 Then
    '                    MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
    '                    Exit Sub
    '                End If

    '                Dim dt_get As DataTable
    '                Dim jsonObject As New JObject()
    '                jsonObject("rkey") = RegKey
    '                jsonObject("OldStore") = txtOName.Text
    '                jsonObject("NewStore") = StName
    '                jsonObject("RegAcNo") = RegAcNo
    '                jsonObject("Std") = Std

    '                Dim jsonToSend As String = jsonObject.ToString()
    '                Dim api As ApiResult = PostJsonToApi_2("Updated/UpdateStoreProcedure", jsonToSend)
    '                If api.Success Then
    '                    dt_get = api.Table
    '                Else
    '                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                    dt_get = Nothing
    '                End If

    '                If dt_get.Rows.Count > 0 Then
    '                    Dim g_ As String = dt_get.Rows(0).Item(1)
    '                    If g_ = "" Then
    '                        'If Sq_Lite <> "" Then
    '                        'CreateTBL_Off(Sq_Lite)
    '                        'End If
    '                        StrMsg = "ဆိုင် / ဆိုင်ခွဲများကို ပြင်ခြင်း / ဖျက်ခြင်းများ ပြုလုပ်လျှင် Account အလိုက် ခွင့်ပြု့ ဆိုင် / ဆိုင်ခွဲများ ပြန်လည် သတ်မှတ်ပေးရမည်။"
    '                        MsgBox("Update Store Complete!, " & StrMsg)
    '                        FrmSpEdit.ReportSellByDate(Rnt, FrmSpEdit.DoAction)
    '                        If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
    '                            txtOName.Text = ""
    '                            AllStoreLoad()
    '                            Me.Close()
    '                        End If
    '                    Else
    '                        MsgBox(g_)
    '                    End If
    '                Else
    '                    MsgBox("Fail")
    '                End If
    '            End If
    '            'ShKey = "Store"
    '            ' TblAccount  AID, UserName, Pwd, RegPhNo1, RegPhNo2, ExpDate, LoginType, Mac, LogInStd_79, rKey, PrttStore, Device, getSLiteDb
    '        Case "Counter"
    '            '      Select Case Top(200) Counter, AID, rKey From TblCounter
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
    '                TblName = TblName & " WHERE Counter = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCounter (Counter,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblCounter  Where  Counter = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '                TblName = "Update TblCounter Set Counter = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '            End If
    '            'ShKey = "Catg"
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"

    '            If txtOName.Text = "" Then
    '                Sq_Lite = Sq_Lite & "Insert Into TblCounter (Counter) Values ('" & txtName.Text & "');"
    '            Else
    '                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblCounter  WHERE Counter = '" & txtOName.Text & "' LIMIT 1")
    '                Sq_Lite = Sq_Lite & "Update TblCounter Set Counter = '" & txtName.Text & "' Where AID = '" & Std & "';"
    '            End If

    '        Case "Catg"
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Catg FROM TblCatg"
    '                TblName = TblName & " WHERE Catg = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCatg (Catg,rKey) values (N'" & txtName.Text & "','" & RegKey & "') End;"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblCatg  Where  Catg = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '                TblName = "Update TblCatg Set Catg = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '                'Upsate to Stock,Purchase,Sale ->
    '                TblName = TblName & "Update TblPurchase Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblSale Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblStock Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblUsgDmg Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblStockTranfer Set Catg = N'" & txtName.Text & "' Where Catg = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                'End
    '            End If
    '            'ShKey = "Catg"
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Catg As gName,AID,rKey From TblCatg Where rKey = '" & RegKey & "'"
    '            If txtOName.Text = "" Then
    '                Sq_Lite = Sq_Lite & "Insert Into TblCatg (Catg) Values ('" & txtName.Text & "');"
    '            Else
    '                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblCatg  WHERE Catg = '" & txtOName.Text & "' LIMIT 1")
    '                Sq_Lite = Sq_Lite & "Update TblCatg Set Catg = '" & txtName.Text & "' Where AID = '" & Std & "';"
    '                Sq_Lite = Sq_Lite & "Update TblStock Set Catg = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "';"
    '            End If
    '            StUpdSqLiteOth = Sq_Lite
    '        Case "Unit"
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
    '                TblName = TblName & " WHERE UName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "' and Std <> 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'"
    '                TblName = TblName & txtName.Text & "','" & RegKey & "','') End;"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblUnit  Where  UName = N'" & txtName.Text & "' and rKey = '" & RegKey & "' and Std <> 'Pk'")
    '                TblName = "Update TblUnit Set UName = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblPurchase Set UName = N'" & txtName.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblSale Set UName = N'" & txtName.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblStock Set UName = N'" & txtName.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblUsgDmg Set UName = N'" & txtName.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblStockTranfer Set UName = N'" & txtName.Text & "' Where UName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '                'End
    '            End If
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std <> 'Pk'"
    '            If txtOName.Text = "" Then
    '                Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName,Std) Values ('" & txtName.Text & "','');"
    '            Else
    '                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblUnit  WHERE UName = '" & txtOName.Text & "' and Std <> 'Pk' LIMIT 1")
    '                Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtName.Text & "' Where AID = '" & Std & "';"
    '                Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtName.Text & "' Where UName = '" & txtOName.Text & "';"
    '            End If
    '        Case "UnitPk"
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) UName FROM TblUnit"
    '                TblName = TblName & " WHERE UName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "' and Std = 'Pk') BEGIN INSERT INTO TblUnit (UName,rKey,Std) values (N'"
    '                TblName = TblName & txtName.Text & "','" & RegKey & "','Pk') End;"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblUnit  Where  UName = N'" & txtName.Text & "' and rKey = '" & RegKey & "' and Std = 'Pk'")
    '                TblName = "Update TblUnit Set UName = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblStock Set PkUName = N'" & txtName.Text & "' Where PkUName = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '            End If
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std = 'Pk'"
    '            If txtOName.Text = "" Then
    '                Sq_Lite = Sq_Lite & "Insert Into TblUnit (UName,Std) Values ('" & txtName.Text & "','');"
    '            Else
    '                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblUnit  WHERE UName = '" & txtOName.Text & "' and Std = 'Pk' LIMIT 1")
    '                Sq_Lite = Sq_Lite & "Update TblUnit Set UName = '" & txtName.Text & "' Where AID = '" & Std & "';"
    '                Sq_Lite = Sq_Lite & "Update TblStock Set UName = '" & txtName.Text & "' Where UName = '" & txtOName.Text & "';"
    '            End If

    '        Case "InOut"
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY Abt ASC) AS Row,Abt As gName,0 as Price,'' As UName,0 as AID,'" & RegKey & "' as rKey From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 Group By Abt"
    '            TblName = "Update TblBalance Set Abt = N'" & txtName.Text & "' Where Abt = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '            Upd_AID = GetString_to_ID("Select Top(1) AID From TblBalance  Where  Abt = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")

    '        Case "SPName"
    '            '  'TblSaleInSP (AID int IDENTITY,SPName nvarchar(200),rKey
    '            If AID.Text = "" Then
    '                TblName = TblName & "IF NOT EXISTS (SELECT Top(1) SPName FROM TblSaleInSP"
    '                TblName = TblName & " WHERE SPName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSaleInSP (SPName,rKey) values (N'"
    '                TblName = TblName & txtName.Text & "','" & RegKey & "') End;"
    '            Else
    '                Upd_AID = GetString_to_ID("Select Top(1) AID From TblSaleInSP  Where  SPName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '                TblName = "Update TblSaleInSP Set SPName = N'" & txtName.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '                TblName = TblName & "Update TblSale Set SPName  = N'" & txtName.Text & "' Where SPName  = N'" & txtOName.Text & "' and rKey = '" & RegKey & "';"
    '            End If
    '            Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SPName As gName,AID,rKey From TblSaleInSP Where rKey = '" & RegKey & "'"
    '            If txtOName.Text = "" Then
    '                Sq_Lite = Sq_Lite & "Insert Into TblSaleInSP (SPName) Values ('" & txtName.Text & "');"
    '            Else
    '                Dim Std As String = GetID_to_String_off("SELECT AID FROM TblSaleInSP  WHERE SPName = '" & txtOName.Text & "' LIMIT 1")
    '                Sq_Lite = Sq_Lite & "Update TblSaleInSP Set SPName = '" & txtName.Text & "' Where AID = '" & Std & "';"
    '            End If
    '    End Select

    '    If Upd_AID <> 0 Then
    '        MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
    '        Exit Sub
    '    End If

    '    If TblName <> "" Then
    '        Dim Std_2 As Boolean = False
    '        Dim jsonObjectnew As New JObject()
    '        jsonObjectnew("SqlQuy") = TblName
    '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteQuery", jsonToSendnew)
    '        If responseDictnew.ContainsKey("message") Then
    '            If responseDictnew("std") = 0 Then
    '                Std_2 = True
    '            Else
    '                Std_2 = False
    '            End If
    '        End If

    '        'If CreateTBL(TblName) = True Then
    '        If Std_2 Then
    '            If Sq_Lite <> "" Then
    '                CreateTBL_Off(Sq_Lite)
    '                AllStoreLoad()
    '            End If
    '            txtName.Text = ""
    '            If StrMsg <> "" Then
    '                MsgBox(StrMsg)
    '            End If
    '            FrmSpEdit.ReportSellByDate(Rnt, FrmSpEdit.DoAction)
    '            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
    '                txtOName.Text = ""
    '                Me.Close()
    '            End If
    '        End If
    '    End If
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        If txtName.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        Dim TblName As String = ""
        Dim StUpdSqLiteOth As String = ""
        Dim Rnt As String = ""
        Dim Sq_Lite As String = ""
        Dim Upd_AID As Integer = 0
        Dim StrMsg As String = ""
        '   Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
        Select Case FrmSpEdit.DoAction
            Case "Store"
                'Dim StName As String = txtName.Text.Replace(",", "")
                'If AID.Text <> "" Then
                '    Upd_AID = GetString_to_ID("Select Top(1) AID From TblStore  Where  Store = N'" & StName & "' and rKey = '" & RegKey & "'")
                '    If Upd_AID <> 0 Then
                '        MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
                '        Exit Sub
                '    End If
                'End If
                UpdateStore()
                'ShKey = "Store"
                ' TblAccount  AID, UserName, Pwd, RegPhNo1, RegPhNo2, ExpDate, LoginType, Mac, LogInStd_79, rKey, PrttStore, Device, getSLiteDb
            Case "Counter"
                '      Select Case Top(200) Counter, AID, rKey From TblCounter
                Counter()
            Case "Catg"
                Categories()
            Case "Unit"
                Unit()
            Case "UnitPk"
                UnitPk()

            Case "InOut"
                InOutTitle()

            Case "SPName"
                SalePersonName()
            Case Else
                MsgBox("Action not recognized!")
        End Select
    End Sub
    'If Upd_AID <> 0 Then
    '    MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
    '    Exit Sub
    'End If

    'If TblName <> "" Then
    '    Dim Std_2 As Boolean = False
    '    Dim jsonObjectnew As New JObject()
    '    jsonObjectnew("SqlQuy") = TblName
    '    Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Shop/DoExecuteQuery", jsonToSendnew)
    '    If responseDictnew.ContainsKey("message") Then
    '        If responseDictnew("std") = 0 Then
    '            Std_2 = True
    '        Else
    '            Std_2 = False
    '        End If
    '    End If

    '    'If CreateTBL(TblName) = True Then
    '    If Std_2 Then
    '        If Sq_Lite <> "" Then
    '            CreateTBL_Off(Sq_Lite)
    '            AllStoreLoad()
    '        End If
    '        txtName.Text = ""
    '        If StrMsg <> "" Then
    '            MsgBox(StrMsg)
    '        End If
    '        FrmSpEdit.ReportSellByDate(Rnt, FrmSpEdit.DoAction)
    '        If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
    '            txtOName.Text = ""
    '            Me.Close()
    '        End If
    '    End If
    'End If

    Private Sub SalePersonName()

        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertSalePersonName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            'If Sq_Lite <> "" Then
            '    CreateTBL_Off(Sq_Lite)
            AllStoreLoad()
            txtName.Text = ""

            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SPName As gName,AID,rKey From TblSaleInSP Where rKey = '" & RegKey & "'"
            FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If
    End Sub
    Private Sub InOutTitle()
        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertInOutTitle", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            'If Sq_Lite <> "" Then
            '    CreateTBL_Off(Sq_Lite)
            AllStoreLoad()
            'End If
            txtName.Text = ""
            'If StrMsg <> "" Then
            '    MsgBox(StrMsg)
            'End If
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY Abt ASC) AS Row,Abt As gName,0 as Price,'' As UName,0 as AID,'" & RegKey &
            '"' as rKey From TblBalance Where rKey = '" & RegKey & "'  and  CAID = 0 and SAID = 0 and Edit_Std = 0 Group By Abt"
            'FrmSpEdit.ReportSellByDate(Rnt, FrmSpEdit.DoAction)
            FrmSpEdit.Load_Title()
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If

    End Sub
    Private Sub UnitPk()
        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertPkUnit", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            'If Sq_Lite <> "" Then
            '    CreateTBL_Off(Sq_Lite)
            AllStoreLoad()
            'End If
            txtName.Text = ""
            'If StrMsg <> "" Then
            '    MsgBox(StrMsg)
            'End If
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std = 'Pk'"
            FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If
    End Sub
    Private Sub Unit()
        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertUnit", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            'If Sq_Lite <> "" Then
            '    CreateTBL_Off(Sq_Lite)
            AllStoreLoad()
            'End If
            txtName.Text = ""
            'If StrMsg <> "" Then
            '    MsgBox(StrMsg)
            'End If
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "' and Std <> 'Pk'"
            FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If
    End Sub
    Private Sub Categories()
        'Dim TblName As String = ""
        'Dim StUpdSqLiteOth As String = ""
        'Dim Rnt As String = ""

        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertCategories", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            'If Sq_Lite <> "" Then
            '    CreateTBL_Off(Sq_Lite)
            AllStoreLoad()
            'End If
            txtName.Text = ""
            'If StrMsg <> "" Then
            '    MsgBox(StrMsg)
            'End If
            FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If

    End Sub
    Private Sub Counter()
        Dim StName As String = txtName.Text.Replace(",", "")
        Dim Std_2 As Boolean = False
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = StName
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertCounter", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Std_2 = True
            Else
                Std_2 = False
            End If
        End If
        If Std_2 Then
            AllStoreLoad()
            txtName.Text = ""
            MsgBox(responseDictnew("message"))
            'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
            FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
            If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                txtOName.Text = ""
                Me.Close()
            End If
        End If
    End Sub
    Private Sub UpdateStore()
        Dim Upd_AID As Integer = 0
        'Dim Rnt As String = ""
        'Dim TblName As String = ""
        Dim StName As String = txtName.Text.Replace(",", "")
        If AID.Text = "" Then
            'TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Store FROM TblStore"
            'TblName = TblName & " WHERE Store = N'" & StName & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblStore (Store,rKey) values (N'" & StName & "','" & RegKey & "') End;"

            'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
            '========================
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("StName") = StName
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("RegAcNo") = RegAcNo
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Updated/InsertCategories", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
                    txtOName.Text = ""
                    AllStoreLoad()
                    Me.Close()
                End If
            Else
                MsgBox(responseDictnew("message"))
            End If
            '========================
        Else
            'Upd_AID = GetString_to_ID("Select Top(1) AID From TblStore  Where  Store = N'" & StName & "' and rKey = '" & RegKey & "'")
            'ဒါကိုပြန်ထည့်ရန်
            Dim Std As String = ""
            'Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
            If txtOName.Text <> "" Then
                Std = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & txtOName.Text & "' LIMIT 1")
            End If
            'If Upd_AID <> 0 Then
            '    MsgBox("နာမည်တူရှိနေပါသည် ပြင်မရပါ။")
            '    Exit Sub
            'End If

            Dim dt_get As DataTable
            Dim jsonObject As New JObject()
            jsonObject("rkey") = RegKey
            jsonObject("OldStore") = txtOName.Text
            jsonObject("NewStore") = StName
            jsonObject("RegAcNo") = RegAcNo
            jsonObject("Std") = Std

            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/UpdateStoreProcedure", jsonToSend)
            If api.Success Then
                dt_get = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_get = Nothing
            End If

            If dt_get.Rows.Count > 0 Then
                Dim g_ As String = dt_get.Rows(0).Item(1)
                If g_ = "" Then
                    Dim StrMsg As String = "ဆိုင် / ဆိုင်ခွဲများကို ပြင်ခြင်း / ဖျက်ခြင်းများ ပြုလုပ်လျှင် Account အလိုက် ခွင့်ပြု့ ဆိုင် / ဆိုင်ခွဲများ ပြန်လည် သတ်မှတ်ပေးရမည်။"
                    MsgBox("Update Store Complete!, " & StrMsg)
                    FrmSpEdit.ReportSellByDate() 'Rnt, FrmSpEdit.DoAction)
                    If AID.Text <> "" Or FrmSpEdit.DoAction = "InOut" Then
                        txtOName.Text = ""
                        AllStoreLoad()
                        Me.Close()
                    End If
                Else
                    MsgBox(g_)
                End If
            Else
                MsgBox("Fail")
            End If
        End If
    End Sub

    Private Sub FrmAddOther_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub

End Class