Imports Newtonsoft.Json.Linq

Public Class FrmLGAddCounter
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        txtName.Text = txtName.Text.Trim
        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
        txtName.Text = txtName.Text.Replace("'", "")
        txtName.Text = txtName.Text.Replace("""", "")

        If txtName.Text = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        'Dim TblName As String = ""
        'Dim StUpdSqLiteOth As String = ""
        Dim Sq_Lite As String = ""


        'TblName = TblName & "IF NOT EXISTS (SELECT Top(1) Counter FROM TblCounter"
        'TblName = TblName & " WHERE Counter = N'" & txtName.Text & "' AND rKey= '" & RegKey &
        '    "') BEGIN INSERT INTO TblCounter (Counter,LogInStd,rKey) values (N'" & txtName.Text & "','0','" & RegKey & "') End;"

        Sq_Lite = Sq_Lite & "Insert Into TblCounter (Counter) Values ('" & txtName.Text & "');"

        'StUpdSqLiteOth = Sq_Lite
        'If TblName <> "" Then
        'If Intr_Condi = True Then TblName = TblName & SqLiteUpdateStock(StUpdSqLiteOth, "TblStockUpd")
        Dim Std As Boolean = False

            Dim jON As New JObject()
        jON("RegKey") = RegKey
        jON("txtName") = txtName.Text
        Dim jsonSend As String = jON.ToString()
            Dim rspDict As Dictionary(Of String, Object) = PostJsonToApi("Shop/AddNewCounter", jsonSend)
            If rspDict.ContainsKey("message") Then
                If rspDict("std") = 0 Then
                    Std = True
                Else
                    Std = False
                End If
            End If

            If Std = True Then
                If Sq_Lite <> "" Then
                    CreateTBL_Off(Sq_Lite)
                End If
                txtName.Text = ""
                txtOName.Text = ""
                Me.Close()
            End If
        'End If
    End Sub

    Private Sub FrmLGAddCounter_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
End Class