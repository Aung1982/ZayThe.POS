Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Public Class UCSet_Printer
    Public Shared U As UCSet_Printer
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCSet_Printer_Load(sender As Object, e As EventArgs) Handles Me.Load
        btnWeb.BackgroundImage = My.Resources.sale_credit_sale
        Button1.BackgroundImage = My.Resources.sale_credit_sale
        Button2.BackgroundImage = My.Resources.sale_credit_sale
        Button4.BackgroundImage = My.Resources.sale_credit_sale
    End Sub
    Public Sub loadIni()
        cbocPort.Items.Clear()
        For Each sp As String In My.Computer.Ports.SerialPortNames
            cbocPort.Items.Add(sp)
        Next

        GetPrinters(cboPrinterName)

        cboComPort.Text = x_ComPort
        cboComBRate.Text = x_BuadRate
        cbocPort.Text = x_cPort
        cboPrinterName.Text = x_PrinterName
        CboPVrSize.Text = x_CrPrintVrSize
        ChkPrintPrv.Checked = x_CrPrintPreview
        ChkVrMyanmar.Checked = x_VrMyanmar
        CboPVrStyle.Text = x_CrPrintStyle
        cboAndroid.SelectedIndex = 0
        If x_A5Middle = 1 Then
            chkPrinterMiddle.Checked = True
            chkPrinterLeft.Checked = False
        Else
            chkPrinterMiddle.Checked = False
            chkPrinterLeft.Checked = True
        End If
        If x_A5LineHide = 1 Then
            chkA45Line.Checked = True
        Else
            chkA45Line.Checked = False
        End If

        If x_A5SignHide = 1 Then
            chkA45Sign.Checked = True
        Else
            chkA45Sign.Checked = False
        End If
        If x_3inSlipinNo = 1 Then
            chkSlip3InNo.Checked = True
        Else
            chkSlip3InNo.Checked = False
        End If
        Select Case x_SlipAllign
            Case "", "L"
                radSlipL.Checked = True
            Case "M"
                radSlipM.Checked = True
            Case "R"
                radSlipR.Checked = True
        End Select

        LoadImgA4(Application.StartupPath & "\xData\A4Logo.jpg")
        LoadImgA5(Application.StartupPath & "\xData\A5Logo.jpg")
        LoadImgSlip(Application.StartupPath & "\xData\SlipLogo.jpg")
        'If SrvCloud = "f" Then
        '    grpDatabase.Visible = True
        '    chkOffUpd.Visible = True
        'Else
        grpDatabase.Visible = False
            chkOffUpd.Visible = False
        'End If
        txtLMergin.Text = x_A5LeftMergin
    End Sub
    Private Sub LoadImgSlip(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 100 Then
                PicSlip.Width = bmp.Width
            Else
                PicSlip.Width = 100
            End If
            If iHeight < 100 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 100
            End If

            'GroupBox3.Width = PicA4.Width + 20
            'GroupBox3.Height = PicA4.Height + 30
            PicSlip.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub LoadImgA5(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 535 Then
                PicA5.Width = bmp.Width
            Else
                PicA5.Width = 535
            End If
            If iHeight < 130 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 130
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA5.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub LoadImgA4(ByVal loc_ As String)
        If File.Exists(loc_) Then
            Dim fs As System.IO.FileStream
            fs = New System.IO.FileStream(loc_, IO.FileMode.Open, IO.FileAccess.Read)
            Dim bmp As New Bitmap(fs)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 760 Then
                PicA4.Width = bmp.Width
            Else
                PicA4.Width = 760
            End If
            If iHeight < 143 Then
                PicA4.Height = bmp.Height
            Else
                PicA4.Height = 143
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA4.BackgroundImage = System.Drawing.Image.FromStream(fs)
            fs.Close()
        End If
    End Sub
    Private Sub SaveSetting()
        x_ComPort = ChangeNumber(cboComPort.Text)
        x_BuadRate = ChangeNumber(cboComBRate.Text)
        x_cPort = cbocPort.Text
        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintPreview = ChkPrintPrv.Checked
        x_VrMyanmar = ChkVrMyanmar.Checked
        x_CrPrintStyle = CboPVrStyle.Text

        Select Case True
            Case radSlipL.Checked
                x_SlipAllign = "L"
            Case radSlipM.Checked
                x_SlipAllign = "M"
            Case radSlipR.Checked
                x_SlipAllign = "R"
            Case Else
                x_SlipAllign = "L"
        End Select
        If chkA45Line.Checked = True Then
            x_A5LineHide = 1
        Else
            x_A5LineHide = 0
        End If
        If chkA45Sign.Checked = True Then
            x_A5SignHide = 1
        Else
            x_A5SignHide = 0
        End If
        If chkSlip3InNo.Checked = True Then
            x_3inSlipinNo = 1
        Else
            x_3inSlipinNo = 0
        End If
        ConfigUpdate()
        GetConfig()
        VrLanCheck()

    End Sub

    Private Sub SaveToPurchase()
        x_VrMyanmar = ChkVrMyanmar.Checked
        If CboPVrSize.Text = "" Or cboPrinterName.Text = "" Then
            MsgBox("Fill Vr. Size and Printer Name!")
            Exit Sub
        End If
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal ' "စုစုပေါင်း"
        Lbl_P(1) = Vr_Footer_Dis ' "လျော့ငွေ"
        Lbl_P(2) = "အခွန်"
        Lbl_P(3) = "ဝန်ဆောင်ခ"
        Lbl_P(4) = Vr_Footer_Total ' "သင့်ငွေ"
        Lbl_P(5) = Vr_Footer_Crd_Cash ' "စရံ / ပေးချေငွေ"
        Lbl_P(6) = Vr_Footer_Crd_Rem ' "ကျန်ငွေ"
        Lbl_P(7) = "ယခင်ကျန်ငွေ"
        Lbl_P(8) = "စုစုပေါင်းကျန်ငွေ"
        Lbl_P(9) = Vr_Footer_Change

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tp(50000)
        Lbl_Dta(1) = Tp(5000)
        Lbl_Dta(2) = Tp(5000)
        Lbl_Dta(3) = Tp(10000)
        Lbl_Dta(4) = Tp(60000)
        Lbl_Dta(5) = Tp(60000)
        Lbl_Dta(6) = Tp(0)
        Lbl_Dta(7) = Tp(0)
        Lbl_Dta(8) = Tp(0)
        Lbl_Dta(9) = Tp(40000)

        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = "U Aung Aung"
        V_lbl(1) = "Pyin Oo Lwin Description Description Description Description Description နရ"
        'V_lbl(1) = "Pyin Oo Lwin"
        V_lbl(2) = "09966668888"
        V_lbl(3) = "No. 1"
        V_lbl(4) = Today.Date & ": " & TimeOfDay()
        V_lbl(5) = "Zin Zin"
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = "0"
        V_lbl(8) = ""
        'Dim i As Integer = 0
        CreateDGV_2(7)
        For i As Integer = 0 To 2
            Prt_Vr_DGV_2.Rows.Add()
            Prt_Vr_DGV_2.Rows(i).Cells(0).Value = i + 1 ' "1"
            Prt_Vr_DGV_2.Rows(i).Cells(1).Value = "Description Description Description Description DescriptionDescription Description Description Description"
            Prt_Vr_DGV_2.Rows(i).Cells(2).Value = "4"
            Prt_Vr_DGV_2.Rows(i).Cells(3).Value = Tp(12500)
            Prt_Vr_DGV_2.Rows(i).Cells(4).Value = Tp(50000)
            Prt_Vr_DGV_2.Rows(i).Cells(5).Value = Tp(1000)
            Prt_Vr_DGV_2.Rows(i).Cells(6).Value = "ပါကင်"
        Next
        x_CrPrintStyle = CboPVrStyle.Text
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, 1, True, cboPrinterName.Text, CboPVrSize.Text, "U Aung Aung", cboAndroid.Text)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_A5LeftMergin = ChangeNumber(txtLMergin.Text)
        Dim str As String = GetID_to_String_off("Select Title From TblConfig Where Title = 'x_A5LeftMergin' LIMIT 1")
        If str = "" Then
            Dim d As String = "Insert Into TblConfig (Title,Valx) values ('x_A5LeftMergin','" & x_A5LeftMergin & "');"
            CreateTBL_Off(d)
        End If

        Select Case True
            Case radSlipL.Checked
                x_SlipAllign = "L"
            Case radSlipM.Checked
                x_SlipAllign = "M"
            Case radSlipR.Checked
                x_SlipAllign = "R"
            Case Else
                x_SlipAllign = "L"
        End Select
        SaveToPurchase()
    End Sub

    Private Sub UCSet_Printer_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        SaveSetting()
    End Sub

    Private Sub ChkVrMyanmar_CheckedChanged(sender As Object, e As EventArgs) Handles ChkVrMyanmar.CheckedChanged
        VrLanCheck()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PicA4.Click
        A4img_vrStd = False
        Try
            PicA4.BackgroundImage.Dispose()
            PicA4.BackgroundImage = Nothing
        Catch ex As Exception
        End Try
        UploadPhoto()
    End Sub
    Private Sub UploadPhoto()
        OpenFileDialog1.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog1.FileName)
            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            'Dim dWdth As Integer = 0
            'Dim 
            If iWith < 760 Then
                PicA4.Width = bmp.Width
            Else
                PicA4.Width = 760
            End If
            If iHeight < 143 Then
                PicA4.Height = bmp.Height
            Else
                PicA4.Height = 143
            End If

            GroupBox3.Width = PicA4.Width + 20
            GroupBox3.Height = PicA4.Height + 30
            PicA4.BackgroundImage = bmp
            SaveLocal(OpenFileDialog1.FileName)
        End If
    End Sub
    Private Sub SaveLocal(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\A4Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicA4.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicA4.BackgroundImage

        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bm.Width, bm.Height)
            bmp.Save(file_name)
            A4img_vr = bmp
            A4img_vrStd = True
        End Using
    End Sub

    Private Sub PicA5_Click(sender As Object, e As EventArgs) Handles PicA5.Click
        A5img_vrStd = False
        Try
            PicA5.BackgroundImage.Dispose()
            PicA5.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadPhotoA5()
    End Sub
    Private Sub UploadPhotoA5()
        OpenFileDialog2.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog2.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog2.FileName)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 535 Then
                PicA5.Width = bmp.Width
            Else
                PicA5.Width = 535
            End If
            If iHeight < 130 Then
                PicA5.Height = bmp.Height
            Else
                PicA5.Height = 130
            End If

            GroupBox4.Width = PicA5.Width + 20
            GroupBox4.Height = PicA5.Height + 30
            PicA5.BackgroundImage = bmp
            SaveLocalA5(OpenFileDialog2.FileName)
        End If
    End Sub
    Private Sub SaveLocalA5(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\A5Logo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicA5.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicA5.BackgroundImage
        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
            A5img_vr = bmp
            A5img_vrStd = True
        End Using
    End Sub

    'Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
    '    Try
    '        With FrmOwnerPwd
    '            .ShowDialog()
    '            If .OwnerPwd = True Then

    '                Dim d2 As Integer = MessageBox.Show("Restore Database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    OpenFileDialog3.Filter = "Dbase files(*.bak)|*.bak"
    '                    If OpenFileDialog3.ShowDialog() = Windows.Forms.DialogResult.OK Then
    '                        Dim BkCon As String = "DATA SOURCE=OPTI_EXTREME; Initial Catalog=Master; User Id =sa; Password =excellentsupermark;"
    '                        Dim conn_Bk As New SqlConnection(BkCon)
    '                        Dim sqlcmd As New SqlCommand("Alter DATABASE ExcellentOfflinePOS Set SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE ExcellentOfflinePOS FROM Disk='" + OpenFileDialog3.FileName + "' WITH REPLACE; ALTER DATABASE ExcellentOfflinePOS Set MULTI_USER ", conn_Bk)
    '                        conn_Bk.Open()
    '                        sqlcmd.ExecuteNonQuery()
    '                        SqlConnection.ClearAllPools()
    '                        conn_Bk.Close()
    '                        'CreateTBL("INSERT INTO TblLog (Action,Date,DTime,Remark) values (N'Database RESTORE','" & ShopDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "');")
    '                        MsgBox("Restore Complete!")
    '                    End If
    '                End If
    '            Else
    '                MsgBox("Wrong owner password!")
    '            End If
    '        End With
    '    Catch ex As Exception
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub
    'Private Sub btnWeb_Click(sender As Object, e As EventArgs) Handles btnWeb.Click
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("Backup database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            SaveFileDialog1.CreatePrompt = True
    '            SaveFileDialog1.FileName = Today.Day & "-" & Today.Month & "-" & Today.Year & "Offline_POS"
    '            SaveFileDialog1.Filter = "DatabaseBackUp (*.bak)|*.bak"
    '            If SaveFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK Then
    '                Dim sqlcmd As New SqlCommand("BACKUP DATABASE ExcellentOfflinePOS TO DISK = '" & SaveFileDialog1.FileName & "'", conn) 'C:\PathtoBackup\testing.bak
    '                conn.Open()
    '                sqlcmd.ExecuteNonQuery()
    '                conn.Close()
    '                'CreateTBL("INSERT INTO TblLog (Action,Date,DTime,Remark) values (N'Database BACKUP','" & ShopDate & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "');")
    '                MsgBox("Backup Complete!")
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox("message: " & ex.Message)
    '    End Try

    'End Sub
    'Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    Try

    '        With FrmOwnerPwd
    '            .ShowDialog()
    '            If .OwnerPwd = True Then
    '                Dim d2 As Integer = MessageBox.Show("Reset Database?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '                If d2 = 6 Then
    '                    If DbReSet(RegKey) = True Then
    '                        MsgBox("Reset database complete")
    '                    Else
    '                        MsgBox("Fails!")
    '                    End If
    '                End If
    '            Else
    '                MsgBox("Wrong owner password!")
    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("message: " & ex.Message)
    '    End Try
    'End Sub
    'Private Function DbReSet(ByVal rKey As String) As Boolean

    '    Dim Sq_ As String = "Delete From TblBalance Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCatg Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCProfile Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCurrency Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPSaveDraft Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPurchase Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblPurchasePrice Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSale Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblServices Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSProfile Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSSaveDraft Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStfData Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStfProfile Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStock Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblStockTranfer Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblUnit Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblUsgDmg Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TbFixedAccess Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCounterInOut Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblCtrBlc Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblLog Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblSOpening Where rKey = '" & rKey & "';"
    '    Sq_ = Sq_ & "Delete From TblRePrint Where rKey = '" & rKey & "';"
    '    '    UpdSql = UpdSql & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Login Account','" & LoginDate & "','" & Now.TimeOfDay().ToString() & "',N'" & txtUName.Text & "','" & RegKey & "');"
    '    Sq_ = Sq_ & "INSERT INTO TblLog (Action,Date,DTime,Usr,rKey) values (N'Database RESET','" & Today.Date & "','" & Now.TimeOfDay().ToString() & "',N'" & LoginUser & "," & LoginCounter & "','" & rKey & "');"
    '    Return CreateTBL(Sq_)
    'End Function
    Private Sub PicSlip_Click(sender As Object, e As EventArgs) Handles PicSlip.Click
        Slipimg_vrStd = False
        Try
            PicSlip.BackgroundImage.Dispose()
            PicSlip.BackgroundImage = Nothing
        Catch ex As Exception

        End Try
        UploadPhotoSlip()
    End Sub
    Private Sub UploadPhotoSlip()
        OpenFileDialog4.Filter = "Pic files(*.jpg)|*.jpg"
        If OpenFileDialog4.ShowDialog() = DialogResult.OK Then
            Dim bmp As New Bitmap(OpenFileDialog4.FileName)

            Dim iWith As Integer = bmp.Width '760
            Dim iHeight As Integer = bmp.Height ' 143
            If iWith < 100 Then
                PicSlip.Width = bmp.Width
            Else
                PicSlip.Width = 100
            End If
            If iHeight < 100 Then
                PicSlip.Height = bmp.Height
            Else
                PicSlip.Height = 100
            End If

            'GroupBox4.Width = PicA5.Width + 20
            'GroupBox4.Height = PicA5.Height + 30
            PicSlip.BackgroundImage = bmp
            SaveLocalSlip(OpenFileDialog4.FileName)
        End If
    End Sub
    Private Sub SaveLocalSlip(ByVal InFld As String)
        If InFld = "" Then
            MsgBox("Browse file location!")
            Exit Sub
        End If
        Dim file_name As String = Application.StartupPath & "\xData\SlipLogo.jpg"
        If File.Exists(file_name) Then
            IO.File.Delete(file_name)
        End If

        PicSlip.BackgroundImage = System.Drawing.Image.FromFile(InFld)
        Dim bm As Bitmap = PicSlip.BackgroundImage
        Dim bmp As New Bitmap(bm.Width, bm.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.DrawImage(bm, 0, 0, bmp.Width, bmp.Height)
            bmp.Save(file_name)
            Slipimg_vr = bmp
            Slipimg_vrStd = True
        End Using
    End Sub

    Private Sub chkA45Line_CheckedChanged(sender As Object, e As EventArgs) Handles chkA45Line.CheckedChanged
        If chkA45Line.Checked = True Then
            x_A5LineHide = 1
        Else
            x_A5LineHide = 0
        End If
    End Sub

    Private Sub chkA45SignCheckedChanged(sender As Object, e As EventArgs) Handles chkA45Sign.CheckedChanged
        If chkA45Sign.Checked = True Then
            x_A5SignHide = 1
        Else
            x_A5SignHide = 0
        End If
    End Sub
    Private Sub chkSlip3InNoCheckedChanged(sender As Object, e As EventArgs) Handles chkSlip3InNo.CheckedChanged
        If chkSlip3InNo.Checked = True Then
            x_3inSlipinNo = 1
        Else
            x_3inSlipinNo = 0
        End If
    End Sub

End Class
