
Imports System.Xml
    Imports System.IO
Public Class FrmPrintSetup

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_RptPrinter = cboPrinterName.Text
        Paper_Lansc = RadLansc.Checked
        'Dim isLan As Integer = 0
        'If Paper_Lansc Then isLan = 1
        'Chk_NewLine_ini("x_Paper_Lansc", "Config.ini", "1")
        'GrantAccess(Application.StartupPath & "\Config.ini")
        'Dim IniFileConfig As New IniFile
        'IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        'IniFileConfig.SetKeyValue("CONFIG", "x_RptPrinter", x_RptPrinter)
        'IniFileConfig.SetKeyValue("CONFIG", "x_Paper_Lansc", isLan)
        'IniFileConfig.Save(Application.StartupPath & "\Config.ini")
        'LoadIniPrintXml()

        ConfigUpdate()
        GetConfig()
        VrLanCheck()


        MsgBox("Saved Setting!")
        Me.Close()
    End Sub

    Private Sub FrmPrintSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Button4.BackgroundImage = My.Resources.sale_credit_sale

        GetPrinters(cboPrinterName)
        cboPrinterName.Text = x_RptPrinter
        RadLansc.Checked = Paper_Lansc

    End Sub
End Class
