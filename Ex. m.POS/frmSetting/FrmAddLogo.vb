Imports System.IO
Imports System.Net

Public Class FrmAddLogo
    Dim s_imgSelect As Boolean
    Dim i_img1 As Boolean
    Dim i_img2 As Boolean

    'Dim _sAID As Integer = 0
    'Dim _name As String = ""
    'Dim _shop_category As String = ""
    'Dim _phone As String = ""
    'Dim _address As String = ""
    'Dim _type_id As Integer = 0
    'Dim _township_id As Integer = 0
    'Dim _division_id As Integer = 0
    'Dim _logo As String = ""

    Dim _ivalue As Integer = 0
    Dim _iImg1 As String = ""
    Dim _iImg2 As String = ""
    Dim _iAid As Integer = 0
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
            PictureBox1.Image = Nothing
            PictureBox1.BackgroundImage = System.Drawing.Image.FromFile(OpenFileDialog1.FileName)
            i_img1 = True
        End If
    End Sub
    Private Sub SaveLocal(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\ShopLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PictureBox1.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PictureBox1.BackgroundImage
        Dim bmp As New Bitmap(480, 370)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
        End Using
    End Sub

    Private Sub UploadChatNotiLogo()
        OpenFileDialog2.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog2.ShowDialog() = DialogResult.OK Then
            PictureBox2.Image = Nothing
            PictureBox2.BackgroundImage = System.Drawing.Image.FromFile(OpenFileDialog2.FileName)
            i_img2 = True
        End If
    End Sub
    Private Sub SaveNotiLogo(ByVal InFld As String)
        Try
            If InFld = "" Then
                MsgBox("Browse file location!")
                Exit Sub
            End If
            Dim file_name As String = Application.StartupPath & "\xData\NotiLogo.jpg"
            If File.Exists(file_name) Then
                PictureBox2.BackgroundImage.Dispose()
                PictureBox2.BackgroundImage = Nothing
                PictureBox2.ImageLocation = ""
                IO.File.Delete(file_name)
            End If

            PictureBox2.BackgroundImage = System.Drawing.Image.FromFile(InFld)
            Dim bm As Bitmap = PictureBox2.BackgroundImage
            Dim bmp As New Bitmap(48, 48)
            Using g As Graphics = Graphics.FromImage(bmp)
                g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
                bmp.Save(file_name)
            End Using
            SaveChatLogo(InFld)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SaveChatLogo(ByVal In_Fld As String)
        Dim file_name As String = Application.StartupPath & "\xData\ChatLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If
        PictureBox3.BackgroundImage = System.Drawing.Image.FromFile(In_Fld)
        Dim bm As Bitmap = PictureBox3.BackgroundImage
        Dim bmp As New Bitmap(16, 16)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
        End Using
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Try
            PictureBox2.BackgroundImage.Dispose()
            PictureBox2.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadChatNotiLogo()
    End Sub
    'Private Sub Load_ShopReg()
    '    Try
    '        If SrvCloud = "c" Then
    '            ServicePointManager.Expect100Continue = True
    '            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '            Dim tt As String = "http://emarketmm.com/api/get/shop/mPosReg3757"
    '            Dim json As String = (New WebClient).DownloadString(HostApi & "/get/shop/" & RegKey)
    '            Dim dt As DataTable = Tabulate(json)
    '            If dt.Rows.Count > 0 Then
    '                _sAID = dt.Rows(0).Item("aid")
    '                _name = dt.Rows(0).Item("name").ToString
    '                _shop_category = dt.Rows(0).Item("shop_category").ToString
    '                _phone = dt.Rows(0).Item("phone").ToString
    '                _address = dt.Rows(0).Item("address").ToString
    '                _type_id = dt.Rows(0).Item("type_id")
    '                _township_id = dt.Rows(0).Item("township_id")
    '                _division_id = dt.Rows(0).Item("division_id")
    '                _logo = dt.Rows(0).Item("logo").ToString
    '            Else
    '                s_Clrd()
    '            End If
    '        End If
    '    Catch ex As Exception
    '        s_Clrd()
    '    End Try

    'End Sub
    'Private Sub s_Clrd()
    '    _sAID = 0
    '    _name = ""
    '    _shop_category = ""
    '    _phone = ""
    '    _address = ""
    '    _type_id = 0
    '    _township_id = 0
    '    _division_id = 0
    '    _logo = ""
    'End Sub
    Private Sub FrmAddLogo_Load(sender As Object, e As EventArgs) Handles Me.Load
        'If DemoUsing = False Then
        '    Load_ShopReg()
        '    'LoadShopImg()
        'End If

        'If SrvCloud = "f" Then
        'GroupBox2.Enabled = False
        'End If
        'txtAddress.Text = _address
        'txtShop.Text = _name
        'txtPhNo.Text = _phone
        s_imgSelect = False
        i_img1 = False
        i_img2 = False
        'If DemoUsing = False Then
        '    If _logo <> "" Then
        '        Me.Cursor = Cursors.WaitCursor
        '        Dim tClient As WebClient = New WebClient
        '        Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(HostApi & "/" & _logo)))
        '        PictureBox4.BackgroundImage = tImage
        '        s_imgSelect = True
        '        Me.Cursor = Cursors.Arrow
        '    End If
        'Else
        '    GroupBox2.Enabled = False
        'End If
        Dim file_name As String = Application.StartupPath & "\xData\NotiLogo.jpg"
        If File.Exists(file_name) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(file_name, IO.FileMode.Open, IO.FileAccess.Read)
            PictureBox2.Image = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
        Dim file_name2 As String = Application.StartupPath & "\xData\ShopLogo.jpg"
        If File.Exists(file_name2) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(file_name2, IO.FileMode.Open, IO.FileAccess.Read)
            PictureBox1.Image = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
        'LoadImg(PictureBox1, Application.StartupPath & "\xData\ShopLogo.jpg")
        'LoadImg(PictureBox2, Application.StartupPath & "\xData\NotiLogo.jpg")
        'If _iImg1 <> "" Then
        '    Me.Cursor = Cursors.WaitCursor
        '    Dim tClient As WebClient = New WebClient
        '    Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(HostApi & "/" & _iImg1)))
        '    PictureBox1.BackgroundImage = tImage
        '    Me.Cursor = Cursors.Arrow
        'End If
        'If _iImg2 <> "" Then
        '    Me.Cursor = Cursors.WaitCursor
        '    Dim tClient As WebClient = New WebClient
        '    Dim tImage As Bitmap = Bitmap.FromStream(New MemoryStream(tClient.DownloadData(HostApi & "/" & _iImg2)))
        '    PictureBox2.BackgroundImage = tImage
        '    Me.Cursor = Cursors.Arrow
        'End If
    End Sub
    'Private Sub LoadShopImg()
    '    Try
    '        If SrvCloud = "c" Then
    '            ServicePointManager.Expect100Continue = True
    '            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
    '            Dim json As String = (New WebClient).DownloadString(HostApi & "/get/data/" & RegKey)
    '            Dim dt As DataTable = Tabulate(json)
    '            If dt.Rows.Count > 0 Then
    '                _iImg1 = dt.Rows(0).Item("img1").ToString
    '                _iImg2 = dt.Rows(0).Item("img2").ToString
    '                _ivalue = dt.Rows(0).Item("value")
    '                _iAid = dt.Rows(0).Item("aid")
    '            Else
    '                iClrs()
    '            End If
    '        End If
    '    Catch ex As Exception
    '        iClrs()
    '    End Try

    'End Sub
    Private Sub iClrs()
        _iImg1 = ""
        _iImg2 = ""
        _ivalue = 0
        _iAid = 0
    End Sub
    'Private Sub Button1_Click(sender As Object, e As EventArgs)
    '    If s_imgSelect = False Then
    '        MsgBox("Select image!")
    '        Exit Sub
    '    End If
    '    If txtShop.Text = "" Or txtAddress.Text = "" Then
    '        MsgBox("Fill data complete!")
    '        Exit Sub
    '    End If
    '    Dim bytes As Byte() = Nothing
    '    bytes = imgToByteConverter(PictureBox4.BackgroundImage)
    '    Dim Rtn As Integer = 0
    '    If _sAID > 0 Then
    '        Rtn = UpdWebShop(txtShop.Text, _shop_category, txtPhNo.Text, txtAddress.Text, _type_id, _township_id, _division_id, "/upd/shop/" & RegKey, bytes)
    '        If Rtn = 0 Then
    '            MsgBox("Upload image Complete!")
    '            Me.Close()
    '        Else
    '            MsgBox("Upload image Fail!")
    '        End If
    '    Else
    '        MsgBox("Excellent Company တွင် Register လုပ်ပါ။")
    '    End If
    'End Sub
    'Private Sub UploadPhoto_sbanner()
    '    OpenFileDialog3.Filter = "Pic files(*.jpg)|*.jpg"
    '    If OpenFileDialog3.ShowDialog() = DialogResult.OK Then
    '        Dim bm As Bitmap = System.Drawing.Image.FromFile(OpenFileDialog3.FileName) 'PictureBox1.BackgroundImage
    '        Dim bmp As New Bitmap(210, 80)
    '        Using g As Graphics = Graphics.FromImage(bmp)
    '            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
    '            PictureBox4.BackgroundImage = bmp
    '        End Using
    '        s_imgSelect = True
    '    End If
    'End Sub


    Private Sub FrmAddLogo_Closed(sender As Object, e As EventArgs) Handles Me.Closed

    End Sub

    Private Sub btnWeb_Click(sender As Object, e As EventArgs) Handles btnWeb.Click
        If i_img1 = True And i_img2 = True Then
            'Dim bytes1 As Byte() = Nothing
            'bytes1 = imgToByteConverter(PictureBox1.BackgroundImage)

            'Dim bytes2 As Byte() = Nothing
            'bytes2 = imgToByteConverter(PictureBox2.BackgroundImage)
            'Dim Rtn As Integer = 0
            'If SrvCloud = "c" Then
            '    If _iAid > 0 Then
            '        Rtn = SetImageShop(bytes1, bytes2, _ivalue + 1, "/upd/data/" & RegKey)
            '    Else
            '        Rtn = SetImageShop(bytes1, bytes2, _ivalue + 1, "/set/data/")
            '    End If
            'End If
            'If Rtn = 0 Then
            SaveLocal(OpenFileDialog1.FileName)
            SaveNotiLogo(OpenFileDialog2.FileName)
                XmlSv(_ivalue + 1)
                MsgBox("Complete!")
                Me.Close()
            'Else
            '    MsgBox("Save to cloud fail!")
            'End If
        Else
            MsgBox("Image Select!")
        End If
    End Sub
    Private Sub XmlSv(ByVal std As Integer)
        'GrantAccess(Application.StartupPath & "\Config.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'IniFileConfig.SetKeyValue("CONFIG", "LogoUpdStdNo", std)
        'IniFileConfig.Save(Application.StartupPath & "\Config.ini")
    End Sub
End Class