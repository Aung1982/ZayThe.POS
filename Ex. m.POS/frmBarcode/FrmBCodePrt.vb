Imports System.Data.SQLite
Imports Seagull.BarTender.Print

Imports System.IO
Imports System.Net
Imports System.Net.Mail

Public Class FrmBCodePrt
    'Private BarTender.Application btApp = New BarTender.Application()
    '    Private Const BarTender.Format btFormat = New BarTender.Format()

    'Private btApp As Bartender.ApplicationClass
    'Private btFormat As Bartender.Fo
    'var lb = @"C:\Users\Administrator\Desktop\线标.btw";
    '    Using (Engine engine = New Engine(true))
    '    {
    '        LabelFormatDocument btformate = engine.Documents.Open(lb);
    '        btformate.SubStrings["version"].Value = txtVersion.Text;
    '        btformate.SubStrings["pn"].Value = txtPN.Text;
    '        btformate.SubStrings["sn"].Value = txtsn.Text;
    '        btformate.SubStrings["week"].Value = txtWeek.Text;

    '        btformate.PrinterCodeTemplate.Performance.AllowSerialization = false;
    '        btformate.ExportImageToClipboard(Seagull.BarTender.Print.ColorDepth.ColorDepth256, New Resolution(200));
    '        engine.Stop();
    '    }
    Private Sub Eng_Prt()

        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        ' Dim strQuery As String = "UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
        da = New SQLiteDataAdapter("Select * From TblStock LIMIT 10", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            Using btEngine As New Engine(True)
                btEngine.Start()
                Dim btFormat As LabelFormatDocument = btEngine.Documents.Open("C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw")
                btFormat.PrintSetup.NumberOfSerializedLabels = 3
                'btFormat.PrintSetup.p
                Dim messages As Messages = Nothing
                Dim messageString As String = ""
                Dim result As Result
                'MessageBox.Show(btFormat.SubStrings.GetAll(",", ":"))
                If cboPrinters.SelectedItem IsNot Nothing Then
                    btFormat.PrintSetup.PrinterName = cboPrinters.SelectedItem.ToString()
                End If
                '######
                'Dim btDb As BarTender.Database
                'btDb = btFormat.Databas

                '####
                'If copies <> 0 Then
                btFormat.PrintSetup.IdenticalCopiesOfLabel = 1
                'btFormat.PrintSetup.SupportsSerializedLabels = True
                'btFormat.PrintSetup.SupportsSerializedLabels = True
                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    With ds.Tables("A").Rows(i)

                        btFormat.SubStrings("BCode").Value = .Item("Barcode").ToString
                        btFormat.SubStrings("SName").Value = "ABC" '.Item("StockName").ToString
                        btFormat.SubStrings("Catg").Value = .Item("Price").ToString '"Price: " & price & " SDG "

                        ' btFormat.pr
                    End With
                Next

                result = btFormat.Print("Ex POS Label Print", 10000, messages)
                messageString = Constants.vbLf + Constants.vbLf & "Messages:"
                btFormat.Close(SaveOptions.DoNotSaveChanges)

                For Each message As Seagull.BarTender.Print.Message In messages
                    messageString &= Constants.vbLf + Constants.vbLf + message.Text
                Next message

                If result = Result.Failure Then
                    MessageBox.Show(Me, "Print Failed" & messageString, "Ex POS Label Print")
                Else
                    MessageBox.Show(Me, "Label was successfully sent to printer." & messageString, "Ex POS Label Print")
                End If


                btEngine.Stop(SaveOptions.SaveChanges)

            End Using
        End If
    End Sub
    Private Sub Prt_3()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select * From TblStock LIMIT 1", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            Using btEngine As New Engine(True)
                btEngine.Start()
                Dim btFormat As LabelFormatDocument = btEngine.Documents.Open("C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw")
                'btFormat.PrintSetup.NumberOfSerializedLabels = 3
                'btFormat.PrintSetup.p
                Dim messages As Messages = Nothing
                Dim messageString As String = ""
                Dim result As Result
                If cboPrinters.SelectedItem IsNot Nothing Then
                    btFormat.PrintSetup.PrinterName = cboPrinters.SelectedItem.ToString()
                End If
                btFormat.PrintSetup.IdenticalCopiesOfLabel = 3

                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    With ds.Tables("A").Rows(i)

                        btFormat.SubStrings("BCode").Value = .Item("Barcode").ToString
                        btFormat.SubStrings("Price").Value = "Price: " & .Item("SPrice1").ToString
                        btFormat.SubStrings("StkName").Value = "ABCDEF" '.Item("StockName").ToString '"Price: " & price & " SDG "
                        result = btFormat.Print("PrintJob1")
                    End With
                Next
                btFormat.Close(SaveOptions.DoNotSaveChanges)
                btEngine.Stop(SaveOptions.SaveChanges)
            End Using
        End If
    End Sub
    'Private Sub BtrPrint()
    '    Dim btApp As BarTender.Application
    '    Dim btFormat As BarTender.Format
    '    Dim btDb As BarTender.Database
    '    'btApp = New BarTender.ApplicationClass()
    '    Dim ls As String = "C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw"
    '    btFormat = btApp.Formats.Open(ls, False, "")
    '    btDb = btFormat.Databases.GetDatabase(1)
    '    btDb.ODBC.UserId = "sa"
    '    btDb.ODBC.Password = "excellentsupermark"
    '    btDb.ODBC.SQLStatement = "Select * From TblStock"
    '    btFormat.PrintOut()
    '    'Using btEngine As New Engine(True)
    '    '    btEngine.Start()
    '    '    Dim btFormat As LabelFormatDocument = btEngine.Documents.Open()
    '    '    btFormat.PrintSetup.NumberOfSerializedLabels = 3

    '    '    btDb = btFormat.Da

    '    '    btEngine.Stop(SaveOptions.SaveChanges)

    '    'End Using
    'End Sub
    'Private Sub Prt_2()
    '    Dim btApp As BarTender.Application = New BarTender.Application
    '    Dim btFormat As BarTender.Format = New BarTender.Format
    '    Dim ls As String = "C:\1.MyWork\Current Work\Mobile POS\Ex. m.POS(+ Bank Acc)\Ex. m.POS(15-7-2022)\Ex. m.POS\bin\Debug\Sample2016A.btw"
    '    btFormat = btApp.Formats.Open(ls, False, "")
    '    'btFormat.NumberOfSerializedLabels = 3
    '    If cboPrinters.SelectedItem IsNot Nothing Then
    '        btFormat.Printer = cboPrinters.SelectedItem.ToString()
    '    End If

    '    Dim ds As New DataSet
    '    ds = New DataSet()
    '    Dim da As SQLiteDataAdapter
    '    ' Dim strQuery As String = "UPPER(Barcode) = UPPER('" & txtBarCode.Text & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
    '    da = New SQLiteDataAdapter("Select * From TblStock LIMIT 6", con_off)
    '    da.Fill(ds, "A")
    '    If ds.Tables("A").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
    '            With ds.Tables("A").Rows(i)

    '                btFormat.SetNamedSubStringValue("BCode", .Item("Barcode").ToString)
    '                btFormat.SetNamedSubStringValue("SName", .Item("StockName").ToString)
    '                btFormat.SetNamedSubStringValue("Catg", .Item("StockName").ToString)

    '                ' btFormat.pr
    '            End With
    '        Next
    '    End If
    '    Dim CopiesOfLabel As Integer = 1 ' Int32.Parse(Me.PrintLabNum.Text.ToString())
    '    btFormat.IdenticalCopiesOfLabel = CopiesOfLabel
    '    btFormat.PrintOut(False, False)
    '    btFormat.Close(BarTender.BtSaveOptions.btSaveChanges)

    'End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Prt_3()
    End Sub

    Private Sub FrmBCodePrt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim printers As New Printers()
        For Each printer As Printer In printers
            cboPrinters.Items.Add(printer.PrinterName)
        Next printer

        If printers.Count > 0 Then
            ' Automatically select the default printer.
            cboPrinters.SelectedItem = printers.Default.PrinterName
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' SendMail()

        Dim mail As New MailMessage()
        Dim SmtpServer As New SmtpClient("smtp.gmail.com")
        mail.From = New MailAddress("aungzawlatt.vps@gmail.com") 'txtid.Text)
        mail.[To].Add("ex.cloud.control@gmail.com")
        mail.Subject = "OTP" ' txtSbj.Text
        mail.Body = "5678" 'txtBdy.Text
        'mail.Attachments.Add(New Attachment(OpenFileDialog1.FileName))
        SmtpServer.Port = 587
        SmtpServer.UseDefaultCredentials = False
        SmtpServer.Credentials = New System.Net.NetworkCredential("aungzawlatt.vps@gmail.com", "bkagxpjpyyjwiczf") 'txtGmail.Text, txtPwd.Text)
        SmtpServer.EnableSsl = True
        SmtpServer.Send(mail)
        MsgBox("E-mail Has Been Send Successfully !")


    End Sub

    'Public Sub SendMailMessage(ByVal recepients As List(Of String), ByVal subject As String, ByVal body As String, Optional fle As List(Of String) = Nothing)
    '    ' Instantiate a new instance of MailMessage
    '    ' Set the sender address of the mail message
    '    Dim mMailMessage As New MailMessage() With {
    '        .From = New MailAddress(My.Resources.AdminEmailUserName + "@domain.com")
    '    }
    '    ' Set the recepient address of the mail message
    '    For Each r As String In recepients
    '        mMailMessage.To.Add(New MailAddress(r))
    '    Next

    '    ' Set the subject of the mail message
    '    mMailMessage.Subject = Mid(subject, 1, 50)
    '    ' Set the body of the mail message
    '    mMailMessage.Body = body

    '    If fle IsNot Nothing Then
    '        For x As Integer = 0 To fle.Count - 1
    '            If Not String.IsNullOrEmpty(fle.Item(x)) Then
    '                mMailMessage.Attachments.Add(New Attachment(fle.Item(x)))
    '            End If
    '        Next
    '    End If

    '    ' Set the format of the mail message body as HTML
    '    mMailMessage.IsBodyHtml = True
    '    ' Set the priority of the mail message to normal
    '    mMailMessage.Priority = MailPriority.Normal

    '    ' Instantiate a new instance of SmtpClient
    '    'mSmtpClient.EnableSsl = True
    '    Dim mSmtpClient As New SmtpClient() With {
    '        .Host = My.Resources.ExchServer,
    '        .Port = 587,
    '        .Credentials = New NetworkCredential(My.Resources.AdminEmailUserName, My.Resources.AdminEmailPassword)
    '    }
    '    ' Send the mail message
    '    mSmtpClient.Send(mMailMessage)


    'End Sub
    Private Sub SendMail()
        Dim mail As New MailMessage()
        Dim SmtpServer As New SmtpClient("https://win06-mailpro.zth.netdesignhost.com")
        mail.From = New MailAddress("aungzawlatt.vps@gmail.com") 'txtid.Text)
        mail.[To].Add("ex.cloud.control@gmail.com")
        mail.Subject = "OTP" ' txtSbj.Text
        mail.Body = "123456" 'txtBdy.Text
        'mail.Attachments.Add(New Attachment(OpenFileDialog1.FileName))
        SmtpServer.Port = 29
        SmtpServer.UseDefaultCredentials = False
        SmtpServer.Credentials = New System.Net.NetworkCredential("admin@gmail.com", "Excellent@2022") 'txtGmail.Text, txtPwd.Text)
        SmtpServer.EnableSsl = True
        SmtpServer.Send(mail)
        mail.From = New MailAddress("ex.cloud.control@gmail.com") 'txtid.Text)
        MsgBox("E-mail Has Been Send Successfully !")


    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim mail As New MailMessage()
        Dim SmtpServer As New SmtpClient("smtp.gmail.com")
        mail.From = New MailAddress("aungzawlatt.vps@gmail.com") 'txtid.Text)
        mail.[To].Add(TextBox1.Text)
        mail.Subject = "OTP" ' txtSbj.Text
        mail.Body = "5678 hi hi" 'txtBdy.Text
        'mail.Attachments.Add(New Attachment(OpenFileDialog1.FileName))
        SmtpServer.Port = 587
        SmtpServer.UseDefaultCredentials = False
        SmtpServer.Credentials = New System.Net.NetworkCredential("aungzawlatt.vps@gmail.com", "bkagxpjpyyjwiczf") 'txtGmail.Text, txtPwd.Text)
        SmtpServer.EnableSsl = True
        SmtpServer.Send(mail)
        MsgBox("E-mail Has Been Send Successfully !")
    End Sub
End Class