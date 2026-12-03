
Imports Newtonsoft.Json.Linq

Public Class frmSupplierSub
    Public Last_S_Name As String
    Public Sub txtClrs()
        txtAddress.Text = ""
        txtName.Text = ""
        txtOAmt.Text = ""
        txtPhNo.Text = ""
        txtOAmtF.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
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

        If txtName.Text = "" Then
            MsgBox("အမည်ထည့်ပါ။")
            Exit Sub
        End If
        Dim PAmt As Double = ChangeNumber(txtOAmt.Text)
        Dim YAmt As Double = ChangeNumber(txtOAmtF.Text)
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtPhNo") = txtPhNo.Text
        jsonObjectnew("txtAddress") = txtAddress.Text
        jsonObjectnew("PAmt") = PAmt.ToString
        jsonObjectnew("YAmt") = YAmt.ToString
        jsonObjectnew("txtRemark") = txtRemark.Text
        jsonObjectnew("txtOrgName") = txtOrgName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Add_SupplierSub", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                'Dim sqLiteUpdate As String = responseDictnew("sqlite")
                Last_S_Name = txtName.Text
                'If sqLiteUpdate <> "" Then
                '    CreateTBL_Off(sqLiteUpdate)
                'End If
            Else
                MsgBox(responseDictnew("message").ToString())
            End If
        End If
        txtName.Enabled = True
        txtClrs()
        Me.Close()
    End Sub

    'Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    txtName.Text = txtName.Text.Trim
    '    txtName.Text = txtName.Text.Replace(vbCrLf, " ")
    '    txtName.Text = txtName.Text.Replace("'", "")
    '    txtName.Text = txtName.Text.Replace("""", "")

    '    txtPhNo.Text = txtPhNo.Text.Trim
    '    txtPhNo.Text = txtPhNo.Text.Replace(vbCrLf, " ")
    '    txtPhNo.Text = txtPhNo.Text.Replace("'", "")
    '    txtPhNo.Text = txtPhNo.Text.Replace("""", "")

    '    txtAddress.Text = txtAddress.Text.Trim
    '    txtAddress.Text = txtAddress.Text.Replace(vbCrLf, " ")
    '    txtAddress.Text = txtAddress.Text.Replace("'", "")
    '    txtAddress.Text = txtAddress.Text.Replace("""", "")

    '    txtRemark.Text = txtRemark.Text.Trim
    '    txtRemark.Text = txtRemark.Text.Replace(vbCrLf, " ")
    '    txtRemark.Text = txtRemark.Text.Replace("'", "")
    '    txtRemark.Text = txtRemark.Text.Replace("""", "")
    '    Dim sqLiteUpdate As String = ""
    '    If txtName.Text = "" Then
    '        MsgBox("အမည်ထည့်ပါ။")
    '        Exit Sub
    '    End If
    '    Dim PAmt As Double = ChangeNumber(txtOAmt.Text)
    '    Dim YAmt As Double = ChangeNumber(txtOAmtF.Text)
    '    Dim M_ As String = ""
    '    If AID.Text = "" Then
    '        Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblSProfile Where SName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '        If ChkName > 0 Then
    '            MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '            txtName.Focus()
    '            Exit Sub
    '        End If

    '        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) SName FROM TblSProfile"
    '        M_ = M_ & " WHERE SName = N'" & txtName.Text & "' AND rKey= '" & RegKey & "') BEGIN INSERT INTO TblSProfile (SName,PhNo,Address,OAmt,FAmt,rKey,Remark) values (N'"
    '        M_ = M_ & txtName.Text & "',N'" & txtPhNo.Text & "',N'" & txtAddress.Text & "',N'" & PAmt & "','" & YAmt & "','" & RegKey & "',N'" & txtRemark.Text & "') End;"
    '    Else
    '        If txtOrgName.Text <> txtName.Text Then
    '            Dim ChkName As Integer = GetString_to_ID("Select Top(1) AID From TblSProfile Where SName = N'" & txtName.Text & "' and rKey = '" & RegKey & "'")
    '            If ChkName > 0 Then
    '                MsgBox("နာမည်တူရှိနေပါသည် အခြားအမည်း ထည့်ပါ။")
    '                txtName.Focus()
    '                Exit Sub
    '            End If
    '            M_ = M_ & "Update TblSProfile Set SName = N'" & txtName.Text & "',PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text &
    '                    "',OAmt = '" & PAmt & "',FAmt = '" & YAmt & "',Remark = N'" & txtRemark.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '            sqLiteUpdate = "Update TblSProfile Set SName = '" & txtName.Text & "',PhNo = '" & txtPhNo.Text & "',Address = '" &
    '                txtAddress.Text & "',OAmt = '" & PAmt & "',FAmt = '" & YAmt & "',Remark = '" & txtRemark.Text & "' Where AID = '" & AID.Text & "';"
    '        Else
    '            M_ = M_ & "Update TblSProfile Set PhNo = N'" & txtPhNo.Text & "',Address = N'" & txtAddress.Text & "',OAmt = '" & PAmt & "',FAmt = '" &
    '                      YAmt & "',Remark = N'" & txtRemark.Text & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"

    '            sqLiteUpdate = "Update TblSProfile Set PhNo = '" & txtPhNo.Text & "',Address = '" & txtAddress.Text & "',OAmt = '" & PAmt & "',FAmt = '" &
    '          YAmt & "',Remark = '" & txtRemark.Text & "' Where AID = '" & AID.Text & "';"
    '        End If
    '    End If


    '    If sqLiteUpdate <> "" Then
    '        M_ = M_ & SqLiteUpdateStock("Supplier©" & sqLiteUpdate, "TblStockUpd")
    '    End If

    '    If CreateTBL(M_) = True Then
    '        Last_S_Name = txtName.Text
    '        If sqLiteUpdate <> "" Then
    '            CreateTBL_Off(sqLiteUpdate)
    '        Else
    '            If AID.Text = "" Then
    '                Dim sqLiteInsert As String = ""
    '                Dim cAID As Integer = GetString_to_ID("Select Top(1) AID from TblSProfile Where rKey = '" & RegKey & "' Order By AID DESC")
    '                If cAID > 0 Then
    '                    sqLiteInsert = "INSERT INTO TblSProfile (AID,SName,PhNo,Address,OAmt,FAmt,Remark) values ('" & cAID & "','" &
    '                    txtName.Text & "','" & txtPhNo.Text & "','" & txtAddress.Text & "','" & PAmt & "','" &
    '                        YAmt & "','" & txtRemark.Text & "');"
    '                End If
    '                If sqLiteInsert <> "" Then
    '                    CreateTBL_Off(sqLiteInsert)
    '                    Dim oth_ As String = SqLiteUpdateStock("Supplier©" & cAID & "©" & sqLiteInsert, "TblStockUpd")
    '                    If oth_ <> "" Then CreateTBL(oth_)
    '                End If
    '            End If
    '        End If
    '        txtName.Enabled = True
    '        txtClrs()
    '        Me.Close()
    '    End If

    'End Sub

    Private Sub FrmAddSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        Last_S_Name = ""
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        txtName.Enabled = True
        txtName.Focus()
        lblCurSymbol.Text = Std_Currency

        If Std_Currency <> "" Then
            lblCurSymbol.Visible = True
            txtOAmtF.Visible = True
            Label5.Visible = True
            'GroupBox1.Height = 262
            Me.Height = 327
            Button1.Location = New Point(284, 248)
        Else
            lblCurSymbol.Visible = False
            txtOAmtF.Visible = False
            Label5.Visible = False
            'GroupBox1.Height = 224
            Me.Height = 303
            Button1.Location = New Point(296, 209)
        End If

    End Sub

    Private Sub FrmAddSupplier_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        'Get_Supllier()
    End Sub
End Class