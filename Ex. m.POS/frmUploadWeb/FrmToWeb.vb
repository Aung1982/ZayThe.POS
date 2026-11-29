Imports System.IO
Imports System.Net
Imports Newtonsoft.Json.Linq

Public Class FrmToWeb
    Public p_url As String
    Dim imgSelect As Boolean
    'Public NumPost As Integer
    Private Sub LoadPackage()
        Try
            ServicePointManager.Expect100Continue = True

            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            Dim json As String = (New WebClient).DownloadString(HostApi & "/get/package/info/" & RegKey)
            Dim jsonLinq = JObject.Parse(json)
            txtItmQty.Text = jsonLinq.Item("item_remain")
            txtexpdate.Text = jsonLinq.Item("exp_date")
            'Dim dt As DataTable = Tabulate(json)
            'If dt.Rows.Count > 0 Then
            '    txtItmQty.Text = dt.Rows(0).Item("item_remain").ToString()
            '    txtexpdate.Text = dt.Rows(0).Item("exp_date").ToString()
            'Else
            '    txtItmQty.Text = ""
            '    txtexpdate.Text = ""
            'End If
        Catch ex As Exception
            MsgBox("er. " & ex.Message)
        End Try

    End Sub
    Private Sub FrmToWeb_Load(sender As Object, e As EventArgs) Handles Me.Load
        'https://www.emarketmm.com/api/get/package/info/mPosReg1
        LoadPackage()
        imgSelect = False
        If p_url <> "" Then
            Me.Cursor = Cursors.WaitCursor
            Dim tClient As WebClient = New WebClient
            Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(p_url)))
            PictureBox1.BackgroundImage = tImage
            imgSelect = True
            Me.Cursor = Cursors.Arrow
        End If
    End Sub

    Private Sub FrmToWeb_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        p_url = ""
        txtClrs()
        FrmWebPost.LoadDgv()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim itm As Integer = ChangeNumber(txtItmQty.Text)
        If itm <= 0 Then
            MsgBox("လက်ကျန် Post မရှိပါ။")
            Exit Sub
        End If
        'Dim dateTime As String = txtexpdate.Text
        '  Dim dt As DateTime = Convert.ToDateTime(dateTime)
        Dim forDay As Integer = 0
        Try
            If IsDate(txtexpdate.Text) Then
                Dim expDt As Date = txtexpdate.Text
                Dim txtDate2 As Date = CType(Today, Date)
                Dim MyDifference As TimeSpan
                MyDifference = expDt.Subtract(txtDate2)
                forDay = (MyDifference.Days)
            End If
        Catch ex As Exception

        End Try
        If forDay <= 0 Then
            MsgBox("Package expired!")
            Exit Sub
        End If
        If cboCatg.Text = "" Then
            MsgBox("Fill Catg!")
            Exit Sub
        End If
        If cboSubCatg.Text = "" Then
            MsgBox("Fill Sub Catg!")
            Exit Sub
        End If
        If cboSType.Text = "" Then
            MsgBox("Fill လက်လီ/လက်ကား!")
            Exit Sub
        End If
        If txtBrd.Text = "" Then
            MsgBox("Fill Brand!")
            Exit Sub
        End If
        If cboChildCatg.Text = "" Then
            MsgBox("Fill Child Catg!")
            Exit Sub
        End If
        If txtName.Text = "" Then
            MsgBox("Fill Name!")
            Exit Sub
        End If
        If imgSelect = False Then
            MsgBox("Fill image!")
            Exit Sub
        End If
        Dim ChrCount As Integer = txtDrp.Text.Count
        If ChrCount < 49 Then
            MsgBox("Description ကို စာလုံးရရေအတွက် ၅၀ အထက်ထည့်ပါ")
            Exit Sub
        End If
        Dim mxPrc As Double = ChangeNumber(txtPrice.Text)
        Dim miPrc As Double = ChangeNumber(txtMinPrc.Text)
        If mxPrc <= 0 Then
            MsgBox("Must be fill Hight Price!")
            Exit Sub
        End If
        'If miPrc <= 0 Then
        '    MsgBox("Fill Min Price!")
        '    Exit Sub
        'End If
        Me.Cursor = Cursors.WaitCursor
        Dim Dtr_Catg As DataRowView
        Dtr_Catg = cboCatg.SelectedItem

        Dim Dtr_sCatg As DataRowView
        Dtr_sCatg = cboSubCatg.SelectedItem

        Dim Dtr_cCatg As DataRowView
        Dtr_cCatg = cboChildCatg.SelectedItem

        Dim catg_id As Integer = Dtr_Catg(0)
        Dim sCatg_id As Integer = Dtr_sCatg(0) 'cboDvid.Items(cboDivision.SelectedIndex)
        Dim cCatg_id As Integer = Dtr_cCatg(0)

        Dim file_name As String = Application.StartupPath & "\xData\xxx.jpg"
        'PictureBox1.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PictureBox1.BackgroundImage
        Dim bmp As New Bitmap(500, 500)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
        End Using

        Dim bytes = imgToByteConverter(PictureBox1.BackgroundImage)
        'Name,category_id,subcategory_id,discount_per,price,day_limit,description,brand
        Dim data(11) As String
        data(0) = txtName.Text
        data(1) = catg_id
        data(2) = sCatg_id
        data(3) = cCatg_id
        data(4) = ChangeNumber(txtDiscount.Text) ' Max 100 check
        data(5) = mxPrc
        data(6) = 0 'ChangeNumber(txtLimit.Text)
        data(7) = txtDrp.Text
        data(8) = txtBrd.Text
        data(9) = miPrc
        Dim SIdx As Integer = cboSType.SelectedIndex
        cboSTypeAID.SelectedIndex = SIdx
        data(10) = cboSTypeAID.Text
        data(11) = cboSType.Text
        Dim fAmt As Double = 0
        If AID.Text <> "" Then
            SetToApiWimg(data, "/upd/item/" & AID.Text, bytes)
            MsgBox("Update complete!")
            Me.Close()
        Else
            'Dim msg_ As String = ""
            'If NumPost >= wFree_Qty Then
            '    'fAmt = wOne_Amt * ChangeNumber(txtLimit.Text)
            '    Dim Blc_Amt As Double = GetString_to_Double("Select SUM(InAmt - OutAmt) As Blc From TblTopup Where rKey = '" & RegKey & "'")
            '    If Blc_Amt < fAmt Then
            '        MsgBox("ငွေလက်ကျန် မလုံလောက်ပါ, ငွေဖြည့်ပါ")
            '        Exit Sub
            '    Else
            '        msg_ = "ကျသင့်ငွေ " & fAmt & " ရှိသည်, Post တင်မည် (Yes)"
            '    End If
            'End If
            'If msg_ <> "" Then
            '    Dim d2 As Integer = MessageBox.Show(msg_, "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            '    If d2 <> 6 Then
            '        Exit Sub
            '    End If
            'End If
            If SetToApiWimg(data, "/set/item/" & AID.Text, bytes) = 0 Then
                'Save
                'If fAmt > 0 Then
                '    Dim Sq_ As String = "INTO TblTopup (IDate,InAmt,OutAmt,AccNo,Abt,Remark,rKey) values ('"
                '    Sq_ = Sq_ & Today.Date & "','0','" & fAmt & "',N'" & LoginUser & "',N'Web Post','','" & RegKey & "');"
                '    CreateTBL(Sq_)
                'End If
                MsgBox("Save Complete!")
            End If
        End If
        txtClrs()
        Me.Cursor = Cursors.Arrow
    End Sub
    'Private Sub SaveFee()

    'End Sub
    Private Sub txtClrs()
        cboSubCatg.Text = ""
        cboCatg.Text = ""
        txtDiscount.Text = ""
        txtName.Text = ""
        txtPrice.Text = ""
        AID.Text = ""
        txtBrd.Text = ""
        txtDrp.Text = ""
        txtMinPrc.Text = ""
        PictureBox1.BackgroundImage = Nothing
    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            PictureBox1.BackgroundImage.Dispose()
            PictureBox1.BackgroundImage = Nothing
        Catch ex As Exception
        End Try
        UploadPhoto()
    End Sub
    Private Sub UploadPhoto()
        OpenFileDialog1.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim bm As Bitmap = System.Drawing.Image.FromFile(OpenFileDialog1.FileName) 'PictureBox1.BackgroundImage
            If bm.Width > 500 Or bm.Height > 500 Then
                Dim bmp As New Bitmap(500, 500)
                Using g As Graphics = Graphics.FromImage(bmp)
                    g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
                    PictureBox1.BackgroundImage = bmp
                End Using
            Else
                PictureBox1.BackgroundImage = bm
            End If
            imgSelect = True
        End If
    End Sub

    Private Sub cboCatg_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboCatg.SelectedIndexChanged
        Me.Cursor = Cursors.WaitCursor
        Dim Dtr_Catg As DataRowView
        Dtr_Catg = cboCatg.SelectedItem
        Dim catg_id As Integer = Dtr_Catg(0)
        jWeb_CBox(cboSubCatg, "/get/subcategory/bycategory/" & CStr(catg_id), "name") '/get/subcategory/bycategory/([0-9]*)
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub cboSubCatg_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSubCatg.SelectedIndexChanged
        Me.Cursor = Cursors.WaitCursor
        Dim Dtr_Catg As DataRowView
        Dtr_Catg = cboSubCatg.SelectedItem
        Dim catg_id As Integer = Dtr_Catg(0)
        jWeb_CBox(cboChildCatg, "/get/childcategory/bysubcategory/" & CStr(catg_id), "name") '/get/subcategory/bycategory/([0-9]*)
        Me.Cursor = Cursors.Arrow
    End Sub
End Class