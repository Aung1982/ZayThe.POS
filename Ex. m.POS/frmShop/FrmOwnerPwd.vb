Imports System.Data.SqlClient
Imports Newtonsoft.Json.Linq

Public Class FrmOwnerPwd
    Public OwnerPwd As Boolean

    Private Sub FrmOwnerPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        OwnerPwd = False
        lblPhNo.Text = RegPhNo
        txtPwd.Text = ""
        txtPwd.Focus()
    End Sub
    Private Sub txtPwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtPwd.Text <> "" Then

                    'Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getLogin_79/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & RegPhNo & "/" & txtPwd.Text
                    'dt = Api_DtTable(url_)
                    Dim dt As DataTable
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("uname") = RegPhNo
                    jsonObject("pwd") = txtPwd.Text
                    jsonObject("IsDeliRmk") = x_VrIn3inRemark
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_2("Updated/getLogin_79_2", jsonToSend)
                    If api.Success Then
                        dt = api.Table
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        dt = Nothing
                    End If

                    If dt.Rows.Count > 0 Then
                        OwnerPwd = True
                        Me.Close()
                    Else
                        MsgBox("Owner password is worng!")
                        OwnerPwd = False
                    End If
                End If
        End Select
    End Sub
End Class