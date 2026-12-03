
Imports Newtonsoft.Json.Linq

Public Class FrmAddCustomer
    Public Last_C_Name As String
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtPayAmt.Text = ""
        txtPhNo.Text = ""
        txtYaAmt.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        cboTown.Text = ""
        txtLAmt.Text = ""
    End Sub
    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            txtName.Text = txtName.Text.Trim
            txtName.Text = txtName.Text.Replace(vbCrLf, " ")
            txtName.Text = txtName.Text.Replace("'", "")
            txtName.Text = txtName.Text.Replace("""", "")

            txtPhNo.Text = txtPhNo.Text.Trim
            txtPhNo.Text = txtPhNo.Text.Replace(vbCrLf, " ")
            txtPhNo.Text = txtPhNo.Text.Replace("'", "")
            txtPhNo.Text = txtPhNo.Text.Replace("""", "")

            txtAddress.Text = txtAddress.Text.Trim
            txtAddress.Text = txtAddress.Text.Replace(vbCrLf, " ")
            txtAddress.Text = txtAddress.Text.Replace("'", "")
            txtAddress.Text = txtAddress.Text.Replace("""", "")

            txtRemark.Text = txtRemark.Text.Trim
            txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
            txtRemark.Text = txtRemark.Text.Replace("'", "")
            txtRemark.Text = txtRemark.Text.Replace("""", "")

            cboTown.Text = cboTown.Text.Trim
            cboTown.Text = cboTown.Text.Replace(vbCrLf, " ")
            cboTown.Text = cboTown.Text.Replace("'", "")
            cboTown.Text = cboTown.Text.Replace("""", "")
            If txtName.Text = "" Then
                MsgBox("အမည်ထည့်ပါ။")
                Exit Sub
            End If

            Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim SvAmt As Double = 0
            If PAmt > 0 Then
                SvAmt = -1 * PAmt
            Else
                SvAmt = YAmt
            End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = txtName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("SvAmt") = SvAmt.ToString
            jsonObjectnew("txtLAmt") = ChangeNumber(txtLAmt.Text).ToString
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("cboTown") = cboTown.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("LoginUser") = LoginUser
            jsonObjectnew("LoginDate") = LoginDate.ToString
            jsonObjectnew("RegAcNo") = RegAcNo

            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Add_CustomerSub", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    Last_C_Name = txtName.Text
                    'Dim sqLiteUpdate As String = responseDictnew("sqlite")
                    'If sqLiteUpdate <> "" Then
                    '    CreateTBL_Off(sqLiteUpdate)
                    'End If
                Else
                    MsgBox(responseDictnew("message").ToString())
                End If
                txtName.Enabled = True
                txtClrs()
                Me.Close()
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub

    'End If
    '==================================
    'If sqLiteUpdate <> "" Then
    '    M_ = M_ & SqLiteUpdateStock("Customer©" & sqLiteUpdate, "TblStockUpd")
    'End If
    'If CreateTBL(M_) = True Then
    '    Last_C_Name = txtName.Text
    '    If sqLiteUpdate <> "" Then
    '        CreateTBL_Off(sqLiteUpdate)
    '    Else
    '        If AID.Text = "" Then
    '            Dim sqLiteInsert As String = ""
    '            Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblCProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '            If cAID > 0 Then
    '                sqLiteInsert = "INSERT INTO  TblCProfile (AID,CName,PhNo,Address,OAmt,limitAmt,Town) values ('" & cAID & " ','" &
    '                txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & SvAmt & "','" &
    '                ChangeNumber(txtLAmt.Text) & "','" & cboTown.Text & "');"
    '            End If
    '            If sqLiteInsert <> "" Then
    '                CreateTBL_Off(sqLiteInsert)
    '                Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                If oth_ <> "" Then CreateTBL(oth_)
    '            End If
    '        End If
    '    End If


    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
    '    Try
    '        txtName.Text = txtName.Text.Trim
    '        txtName.Text = txtName.Text.Replace(vbCrLf, " ")
    '        txtName.Text = txtName.Text.Replace("'", "")
    '        txtName.Text = txtName.Text.Replace("""", "")
    '        txtPhNo.Text = txtPhNo.Text.Trim
    '        txtPhNo.Text = txtPhNo.Text.Replace(vbCrLf, " ")
    '        txtPhNo.Text = txtPhNo.Text.Replace("'", "")
    '        txtPhNo.Text = txtPhNo.Text.Replace("""", "")
    '        txtAddress.Text = txtAddress.Text.Trim
    '        txtAddress.Text = txtAddress.Text.Replace(vbCrLf, " ")
    '        txtAddress.Text = txtAddress.Text.Replace("'", "")
    '        txtAddress.Text = txtAddress.Text.Replace("""", "")
    '        txtRemark.Text = txtRemark.Text.Trim
    '        txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '        txtRemark.Text = txtRemark.Text.Replace("'", "")
    '        txtRemark.Text = txtRemark.Text.Replace("""", "")

    '        cboTown.Text = cboTown.Text.Trim
    '        cboTown.Text = cboTown.Text.Replace(vbCrLf, " ")
    '        cboTown.Text = cboTown.Text.Replace("'", "")
    '        cboTown.Text = cboTown.Text.Replace("""", "")
    '        If txtName.Text = "" Then
    '            MsgBox("အမည်ထည့်ပါ။")
    '            Exit Sub
    '        End If

    '        Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
    '        Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
    '        Dim SvAmt As Double = 0
    '        If PAmt > 0 Then
    '            SvAmt = -1 * PAmt
    '        Else
    '            SvAmt = YAmt
    '        End If
    '        Dim sqLiteUpdate As String = ""
    '        Dim M_ As String = ""
    '        If AID.Text = "" Then
    '            Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblCProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '            If ChkName > 0 Then
    '                MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                txtName.Focus()
    '                Exit Sub
    '            End If

    '            M_ = M_ & "IF NOT EXISTS (SELECT Top(1) CName FROM TblCProfile"
    '            M_ = M_ & " WHERE CName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt,Town) values (N'"
    '            M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & SvAmt & "','" & RegKey & "',N'" & txtRemark.Text & "','" &
    '                ChangeNumber(txtLAmt.Text) & "',N'" & cboTown.Text & "') End;"
    '        Else
    '            If txtOrgName.Text <> txtName.Text Then
    '                Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblCProfile Where CName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '                If ChkName > 0 Then
    '                    MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                    txtName.Focus()
    '                    Exit Sub
    '                End If

    '                M_ = M_ & "Update TblCProfile Set CName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text & "',Address = N'" &
    '                    txtAddress.Text & "',OAmt = '" & SvAmt & "',Remark = N'" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) &
    '                    "',Town = N'" & cboTown.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '                sqLiteUpdate = "Update TblCProfile Set CName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" &
    ' txtAddress.Text & "',OAmt = '" & SvAmt & "',Remark = '" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) &
    '"',Town = '" & cboTown.Text & "' Where AID = '" & AID.Text & "';"
    '            Else
    '                M_ = M_ & "Update TblCProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & SvAmt &
    '                    "',Remark = N'" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) & "',Town = N'" & cboTown.Text & "' Where AID = '" & AID.Text &
    '                    "' and rKey = '" & RegKey & "';"

    '                sqLiteUpdate = "Update TblCProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "',OAmt = '" & SvAmt &
    '             "',Remark = '" & txtRemark.Text & "',limitAmt = '" & ChangeNumber(txtLAmt.Text) & "',Town = '" & cboTown.Text & "' Where AID = '" & AID.Text & "';"
    '            End If

    '            M_ = M_ & "INSERT INTO TblLog (Action,Usr,rKey,Remark,Date,DTime) values (N'Update Customer',N'" & LoginUser & "','" & RegKey &
    '                    "',N'ဝယ်သူအမည်၊ " + txtName.Text + "','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "');"
    '        End If
    '        If sqLiteUpdate <> "" Then
    '            M_ = M_ & SqLiteUpdateStock("Customer©" & sqLiteUpdate, "TblStockUpd")
    '        End If
    '        If CreateTBL(M_) = True Then
    '            Last_C_Name = txtName.Text
    '            If sqLiteUpdate <> "" Then
    '                CreateTBL_Off(sqLiteUpdate)
    '            Else
    '                If AID.Text = "" Then
    '                    Dim sqLiteInsert As String = ""
    '                    Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblCProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '                    If cAID > 0 Then
    '                        sqLiteInsert = "INSERT INTO  TblCProfile (AID,CName,PhNo,Address,OAmt,limitAmt,Town) values ('" & cAID & " ','" &
    '                        txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & SvAmt & "','" &
    '                        ChangeNumber(txtLAmt.Text) & "','" & cboTown.Text & "');"
    '                    End If
    '                    If sqLiteInsert <> "" Then
    '                        CreateTBL_Off(sqLiteInsert)
    '                        Dim oth_ As String = SqLiteUpdateStock("Customer©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                        If oth_ <> "" Then CreateTBL(oth_)
    '                    End If
    '                End If
    '            End If

    '            txtName.Enabled = True
    '            txtClrs()
    '            Me.Close()
    '        End If
    '    Catch ex As Exception
    '        MsgBox("error: " & ex.Message)
    '    End Try
    'End Sub

    Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed

    End Sub

    Private Sub FrmAddCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        Last_C_Name = ""
        Button4.BackgroundImage = My.Resources.sale_credit_sale
        txtName.Enabled = True
    End Sub
End Class