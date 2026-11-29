Imports Newtonsoft.Json.Linq

Public Class FrmSetExRate
    'Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            Currency_Rate = ChangeNumber(txtAmt.Text)
    '            Dim sLit As String = ""
    '            If Intr_Condi = True Or SrvCloud = "f" Then
    '                Dim M_ As String = "INSERT INTO TblCurrency (Amt,rKey) values ('" & Currency_Rate & "','" & RegKey & "');"

    '                Dim Max_AID As Integer = GetString_to_ID_off("Select AID From TblCurrency Order By AID DESC LIMIT 1")
    '                sLit = "INSERT INTO TblCurrency (AID,Amt) values ('" & Max_AID + 1 & "','" & Currency_Rate & "');"
    '                If SrvCloud = "c" Then M_ = M_ & SqLiteUpdateStock("Currency©0©" & sLit, "TblStockUpd")
    '                CreateTBL(M_)
    '            End If
    '            If SrvCloud = "f" Then
    '                Currency_Rate = GetString_to_Double("Select  Top(1) Amt From TblCurrency  Order By AID DESC")
    '                Currency_AID = GetString_to_ID("Select  Top(1) AID From TblCurrency  Order By AID DESC")
    '            Else
    '                CreateTBL_Off(sLit)
    '                Currency_Rate = GetString_to_Double_off("Select  Amt From TblCurrency  Order By AID DESC LIMIT 1")
    '                Currency_AID = GetString_to_ID_off("Select  AID From TblCurrency  Order By AID DESC LIMIT 1")
    '            End If

    '            UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
    '            Me.Close()
    '    End Select

    'End Sub
    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SetData()
                Me.Close()
        End Select

    End Sub
    Private Sub SetData()
        Currency_Rate = ChangeNumber(txtAmt.Text)
        'If Intr_Condi = True Then
        '    Dim M_ As String = "INSERT INTO TblCurrency (Amt,rKey) values ('" & Currency_Rate & "','" & RegKey & "');"
        '    CreateTBL(M_)
        'End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SetExRate", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Currency_Rate = responseDictnew("crate")
                Currency_AID = responseDictnew("cAid")
                'SendNoti("Currency", "")
            End If
            MsgBox(responseDictnew("message"))
        End If
        UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
        'FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub
    Private Sub FrmSetExRate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAmt.Text = CStr(Currency_Rate)
    End Sub
End Class