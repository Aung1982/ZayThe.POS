Imports Newtonsoft.Json.Linq

Public Class FrmAddBank
    'Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    txtAcNo.Text = txtAcNo.Text.Replace("'", "")
    '    txtAcNo.Text = txtAcNo.Text.Replace("""", "")

    '    txtBName.Text = txtBName.Text.Replace("'", "")
    '    txtBName.Text = txtBName.Text.Replace("""", "")

    '    txtAmount.Text = txtAmount.Text.Replace("'", "")
    '    txtAmount.Text = txtAmount.Text.Replace("""", "")
    '    If txtAcNo.Text = "" Or txtBName.Text = "" Then
    '        MsgBox("Fill Data!")
    '        Exit Sub
    '    End If

    '    Dim M_ As String = ""
    '    Dim M_Lite As String = ""
    '    If AID.Text = "" Then
    '        'TblBankAcc BName,AccNo,OAmt,rkey
    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) BName FROM TblBankAcc"
    '        M_ = M_ & " WHERE AccNo = N'" & txtAcNo.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblBankAcc (BName,AccNo,OAmt,rKey) values (N'"
    '        M_ = M_ & txtBName.Text & "',N'" & txtAcNo.Text & "','" & ChangeNumber(txtAmount.Text) & "','" & RegKey & "') End;"
    '    Else
    '        M_ = "Update TblBankAcc Set BName = N'" & txtBName.Text & "',OAmt = '" & ChangeNumber(txtAmount.Text) & "',AccNo = N'" & txtAcNo.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
    '    End If
    '    If txtOName.Text = "" Then
    '        M_Lite = "INSERT INTO TblBankAcc (BName,OAmt,AccNo) values ('"
    '        M_Lite = M_Lite & txtBName.Text & "','" & ChangeNumber(txtAmount.Text) & "','" & txtAcNo.Text & "');"
    '    Else
    '        Dim Std As String = GetID_to_String_off("SELECT AccNo FROM TblBankAcc  WHERE AccNo = '" & txtOName.Text & "' LIMIT 1")
    '        M_Lite = "Update TblBankAcc Set BName = '" & txtBName.Text & "',OAmt = '" & ChangeNumber(txtAmount.Text) & "',AccNo = '" & txtAcNo.Text & "' Where AccNo = '" & Std & "';"
    '    End If
    '    If Intr_Condi = True Then M_ = M_ & SqLiteUpdateStock(M_Lite, "TblStockUpd")
    '    If CreateTBL(M_) = True Then
    '        If SrvCloud = "c" Then CreateTBL_Off(M_Lite)
    '        txtBName.Text = ""
    '        txtAmount.Text = "0"
    '        txtAcNo.Text = ""
    '        txtOName.Text = "" 'BName,AccNo,OAmt
    '        Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,BName As gName,OAmt as Price,AccNo As UName,AID,rKey From TblBankAcc Where rKey = '" & RegKey & "'"
    '        FrmSpEdit.ReportSellByDate(Rnt, "Bank")
    '        If AID.Text <> "" Then
    '            Me.Close()
    '        End If
    '    End If
    'End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtAcNo.Text = txtAcNo.Text.Replace("'", "")
        txtAcNo.Text = txtAcNo.Text.Replace("""", "")

        txtBName.Text = txtBName.Text.Replace("'", "")
        txtBName.Text = txtBName.Text.Replace("""", "")

        txtAmount.Text = txtAmount.Text.Replace("'", "")
        txtAmount.Text = txtAmount.Text.Replace("""", "")
        If txtAcNo.Text = "" Or txtBName.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If

        Dim M_ As String = ""
        Dim M_Lite As String = ""
        '======================
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtAcNo") = txtAcNo.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtBName") = txtBName.Text
        jsonObjectnew("txtAmount") = ChangeNumber(txtAmount.Text).ToString
        Dim Std As String = GetID_to_String_off("SELECT AccNo FROM TblBankAcc  WHERE AccNo = '" & txtOName.Text & "' LIMIT 1")
        jsonObjectnew("Std") = Std
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/AddBankAccount", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'If txtOName.Text = "" Then
                '    M_Lite = "INSERT INTO TblBankAcc (BName,OAmt,AccNo) values ('"
                '    M_Lite = M_Lite & txtBName.Text & "','" & ChangeNumber(txtAmount.Text) & "','" & txtAcNo.Text & "');"
                'Else
                '    'Dim Std As String = GetID_to_String_off("SELECT AccNo FROM TblBankAcc  WHERE AccNo = '" & txtOName.Text & "' LIMIT 1")
                '    M_Lite = "Update TblBankAcc Set BName = '" & txtBName.Text & "',OAmt = '" & ChangeNumber(txtAmount.Text) & "',AccNo = '" & txtAcNo.Text & "' Where AccNo = '" & Std & "';"
                'End If
                CreateTBL_Off(M_Lite)
                txtBName.Text = ""
                txtAmount.Text = "0"
                txtAcNo.Text = ""
                txtOName.Text = ""

                'Dim Rnt As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,BName As gName,OAmt as Price,AccNo As UName,AID,rKey From TblBankAcc Where rKey = '" & RegKey & "'"
                FrmSpEdit.ReportSellByDate() 'Rnt, "Bank")
                If AID.Text <> "" Then
                    Me.Close()
                End If
            Else
                MsgBox(responseDictnew("message").ToString())
            End If

        End If

    End Sub

    Private Sub FrmAddBank_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class