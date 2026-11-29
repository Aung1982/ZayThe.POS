
Imports System.IO
Imports System.Data.SqlClient

Imports System.Data.SQLite
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json.Linq

Module Global_Function
    Public Intr_Condi As Boolean
    Public About_Table As DataTable = Nothing
    Public AboutOut_Table As DataTable = Nothing
    Public Satff_Table As DataTable = Nothing
    Public User_Table As DataTable = Nothing

    Public Banner_Img As String
    Public Banner_Link As String

    Public Std_Currency As String = ""
    Public RegKey As String '= "AA"
    'Public SrvAddress As String
    'Public SrvIPAddress As String

    Public DbName As String
    Public RegPhNo As String
    Public RegMail As String
    Public RegPhNo2 As String
    Public RegAcNo As String

    Public wDbName As String

    Public Currency_Rate As Double
    Public Currency_AID As Integer
    Public PurchaseRtnOR_Sale As Boolean

    Public LoginUser As String
    Public LoginStore As String
    Public LoginCounter As String
    Public LoginDate As Date
    Public LoginStVrNo As String
    'Public Rate_perday As Double ' = 200
    Public LoginBalance As Double = 0
    Public Ln_PhNo As String = ""

    Public p_Sale As Integer = 0
    Public ps_Sale As Integer = 0
    Public ps_Draft As Integer = 0
    Public ps_Order As Integer = 0
    Public ps_Transfer As Integer = 0
    Public ps_rePrint As Integer = 0
    Public ps_edSale As Integer = 0

    Public p_Purchase As Integer = 0
    Public pp_Purchase As Integer = 0
    Public pp_Draft As Integer = 0
    Public pp_Supplier As Integer = 0

    Public p_Return As Integer = 0
    Public pr_Sale As Integer = 0
    Public pr_Purchase As Integer = 0
    Public pr_Edit As Integer = 0
    Public pr_EditStkAdj As Integer = 0
    Public pr_Record As Integer = 0
    Public pr_Record_BPrice As Integer = 0

    Public p_InOut As Integer = 0
    Public pio_In As Integer = 0
    Public pio_Out As Integer = 0
    Public pio_Fix As Integer = 0

    Public p_Balance As Integer = 0
    Public pb_SP As Integer = 0
    Public pb_CS As Integer = 0
    Public pb_IO As Integer = 0
    Public pb_PL As Integer = 0

    Public p_Setting As Integer = 0
    Public ChatCount As Integer = 0

    Public pb_SP_S As Integer = 0
    Public pb_SP_P As Integer = 0
    Public pb_SP_St As Integer = 0
    Public pb_SP_S_Prt As Integer = 0
    Public pb_CS_C As Integer = 0
    Public pb_CS_S As Integer = 0
    Public pb_IO_In As Integer = 0
    Public pb_IO_Out As Integer = 0
    Public pb_PL_PL As Integer = 0
    Public pb_PL_BL As Integer = 0

    Public p_Set_Info As Integer = 0
    Public p_Set_Ac As Integer = 0
    Public p_Set_Add As Integer = 0
    Public p_Set_Ptr As Integer = 0
    Public p_Set_Log As Integer = 0
    Public p_Set_Paid As Integer = 0
    Public p_Set_Per As Integer = 0
    Public p_SC_IO As Integer = 0

    'Permission End
    'Print Xml 
    Public x_ComPort As Integer = 0
    Public x_cPort As String = "0"
    Public x_BuadRate As Integer = 0
    Public x_PrinterName, x_RptPrinter As String
    Public x_VrMyanmar As String
    Public x_VrPrtCopy As Integer

    Public x_SlipAllign As String
    Public x_A5Middle As Integer
    Public x_A5LeftMergin As Integer = 0
    Public x_A5LineHide As Integer
    Public x_A5SignHide As Integer
    Public x_3inSlipinNo As Integer
    Public x_SName As String
    Public x_SType As String
    Public x_SAddress As String
    Public x_SPhNo As String
    Public x_SeMail As String
    Public x_VrInChange As Boolean
    Public x_VrInPoint As Boolean
    Public x_VrIn3inRemark As Boolean
    Public Config_JustifyPrinter As Integer
    Public x_VrIn3inRemarkStr As String
    Public x_SRemark As String
    Public x_CrPrintVrSize As String
    Public x_CrPrintStyle As String
    Public x_CrPrintPreview As Boolean
    Public w_LogoStd As Integer
    Public x_Shpinfo As String
    Public x_ShpName As String

    Public St_itmPackSize As Integer
    Public St_NumSalePrice As Integer
    Public St_StockAdj As Integer
    Public St_BankCash As Integer
    Public St_VrInCust As Integer
    Public St_SalePPrice As Integer
    Public St_StockQtyNoSale As Integer
    Public St_BackDateSale As Integer
    Public St_ProfitSys As Integer

    Public Ho_Bonus As String = ""
    Public Ho_Information As String = ""
    Public Ho_BankAcc As String = ""
    Public Ho_AnnounceByShop As String = ""
    'Public DemoUsing As Boolean
    'Public sf_SrvPcPwd As String = ""
    'Public sf_versionNew As String = ""
    Public sf_SrvUName As String = "Administrator"
    Public sf_SrvPwd As String = ""
    'Public sf_version As String = ""
    Public sf_details As String = ""
    Public sf_url As String = ""
    Public sf_releaseNotes As String = ""
    'Public sf_additionalfile As String = ""
    'Public sf_additionalfileNew As String = ""

    Public Item_row_limit As Integer = 0
    Public St_SaleInDis As Integer = 0
    Public St_VrInDis As Integer = 0

    Public bC_NumRwBcode As Integer
    Public bC_LblPWidth As Double
    Public bC_bWidth As Double
    Public bC_bHeight As Double
    Public bC_tMrgn As Double
    Public bC_lMrgn As Double
    Public bC_hMrgn As Double
    Public bC_vMrgn As Double
    Public bT_bWidth As Double
    Public bT_MxBc As Integer
    'Public bkRegReFill As Boolean = False
    Public SqlCopyRun As Boolean = False
    Public Oth_AccountNo() As String
    Public Ctr_Section_AID As Integer = 0
    Public OffLineSale_have As Integer
    Public Selected_SalePerson As String = ""
    Public isStockAdjFinish As Boolean
    Public isQtyByCloud As Boolean
    Public isShowLocalQty As Boolean
    Public isPcMDLoad As Integer = 0
    Public Using_SF_Version As String = ""
    'Public ftpServerPwd As String = ""
    Public SrvLogin As Boolean
    Public HttpPrefix As String
    Public PublicSessionKey As String
    Public Function MMWords(ByVal str As String) As String
        Dim A1 As String = "[\u1000-\u1021]\u103A"
        Dim A2 As String = "[\u1000-\u1021]\u103A\u1037"
        Dim A3 As String = "[\u1000-\u1021]\u1037\u103A"
        Dim A4 As String = "[\u1000-\u1021]\u1039"
        Dim A5 As String = "[^က-အ၀-၉a-zA-Z0-9]"
        Dim n_Str As String = Regex.Replace(str, A1, "")
        n_Str = Regex.Replace(n_Str, A2, "")
        n_Str = Regex.Replace(n_Str, A3, "")
        n_Str = Regex.Replace(n_Str, A4, "")
        n_Str = Regex.Replace(n_Str, A5, "")
        Return n_Str
    End Function
    Public Function SqLiteUpdateStock(ByVal qry As String, ByVal tbl As String) As String 'TblStockUpd
        Dim Rtn As String = ""
        If qry <> "" Then 'SrvCloud = "c" And
            Dim Sv_StUpdSqLiteOth As String = qry.Replace("'", "£")
            For t As Integer = 0 To Oth_AccountNo.Length - 1
                If Oth_AccountNo(t) <> "" And Oth_AccountNo(t) <> RegAcNo Then
                    Rtn = Rtn & "Insert Into " & tbl & " (Qry,AcNo,rKey) values (N'" & Sv_StUpdSqLiteOth & "',N'"
                    Rtn = Rtn & Oth_AccountNo(t) & "','" & RegKey & "');"
                End If
            Next
        End If
        Return Rtn
    End Function

    Public Function ChkLoginAdmin(ByVal std As String) As Boolean
        Try
            If CInt(std) = 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try

    End Function
    'End
    Public Sub NavigateWebURL(ByVal URL As String, Optional browser As String = "default")
        If Not (browser = "default") Then
            Try
                Process.Start(browser, URL)
            Catch ex As Exception
                Process.Start(URL)
            End Try
        Else
            Process.Start(URL)
        End If
    End Sub
    'Public Sub Db_Youtbue(ByVal loc As String, ByVal link As String)
    '    'Chk_NewLine_ini(loc, "Help.ini", link)
    '    Select Case loc
    '        Case "l_Shop"
    '            l_Shop = link
    '        Case "l_CloseShop"
    '            l_CloseShop = link

    '        Case "l_Sell"
    '            l_Sell = link
    '        Case "l_SellDraft"
    '            l_SellDraft = link
    '        Case "l_SellTransf"
    '            l_SellTransf = link

    '        Case "l_Purchase"
    '            l_Purchase = link
    '        Case "l_PurDraft"
    '            l_PurDraft = link
    '        Case "l_PurSup"
    '            l_PurSup = link

    '        Case "l_RtnEdit"
    '            l_RtnEdit = link
    '        Case "l_RtnS"
    '            l_RtnS = link
    '        Case "l_Rtnp"
    '            l_Rtnp = link
    '        Case "l_RtnRcd"
    '            l_RtnRcd = link

    '        Case "l_IOIn"
    '            l_IOIn = link
    '        Case "l_IOOut"
    '            l_IOOut = link
    '        Case "l_IOFix"
    '            l_IOFix = link

    '        Case "l_RptSP"
    '            l_RptSP = link
    '        Case "l_RptCS"
    '            l_RptCS = link
    '        Case "l_RptIO"
    '            l_RptIO = link
    '        Case "l_RptProfit"
    '            l_RptProfit = link

    '        Case "l_SetInfo"
    '            l_SetInfo = link
    '        Case "l_SetAdd"
    '            l_SetAdd = link
    '        Case "l_SetUser"
    '            l_SetUser = link
    '        Case "l_SetPerm"
    '            l_SetPerm = link
    '        Case "l_SetTopup"
    '            l_SetTopup = link
    '        Case "l_SetUsrRcd"
    '            l_SetUsrRcd = link
    '        Case "l_SetVr"
    '            l_SetVr = link
    '        Case "l_TermCondi"
    '            l_TermCondi = link
    '        Case "l_Reprint"
    '            l_Reprint = link
    '    End Select

    'End Sub

#Region "Noti"


#End Region
    Public Function convertPicBoxImageToByte(ByVal PB As PictureBox) As Byte()
        Dim ms As MemoryStream = New MemoryStream()
        PB.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
        Return ms.ToArray()
    End Function
    Public Sub GetPrinters(ByVal Lis As ComboBox)
        Lis.Items.Clear()
        Lis.Items.Add("")
        For Each printer In System.Drawing.Printing.PrinterSettings.InstalledPrinters
            Dim St As String = (printer.ToString)
            Lis.Items.Add(printer)
        Next
    End Sub
    Public Sub LoadRegXml()
        Try

            If File.Exists(Application.StartupPath & "\RegConfig.ini") Then
                'sf_additionalfile
                Dim IniFileConfig As New IniFile
                IniFileConfig.Load(Application.StartupPath & "\RegConfig.ini")
                RegKey = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegKey").Value)
                DbName = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("DbName ").Value)
                'SrvIPAddress = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value)
                HttpPrefix = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvAddress").Value)
                RegPhNo = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo").Value)
                RegPhNo2 = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("RegPhNo2").Value)
                'Try
                '    sf_version = IniFileConfig.GetSection("CONFIG").GetKey("sf_version").Value
                'Catch ex As Exception
                '    sf_version = ""
                'End Try
                'Try
                '    sf_additionalfile = IniFileConfig.GetSection("CONFIG").GetKey("sf_additionalfile").Value
                'Catch ex As Exception
                '    sf_additionalfile = ""
                'End Try

                'If SrvCloud = "c" Then
                'SrvPassword = "1"
                'Else
                '    SrvPassword = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("SrvPassword").Value)
                'End If
            Else
                RegKey = ""
                DbName = ""
                'SrvIPAddress = ""
                'SrvPassword = ""
                RegPhNo = ""
                RegPhNo2 = ""
                'sf_version = "1.0.1.0.4"
                'sf_additionalfile = ""
            End If
            'Dim P_Rate As String = DeCer(IniFileConfig.GetSection("CONFIG").GetKey("PerRate").Value)
            'If P_Rate = "" Then
            '    Rate_perday = 0
            'Else
            '    Rate_perday = ChangeNumber(P_Rate)
            'End If
        Catch ex As Exception
            RegKey = ""
            DbName = ""
            'SrvAddress = ""
            'SrvPassword = ""
            RegPhNo = ""
            RegPhNo2 = ""
            'sf_version = "1.0.1.0.4"
            'sf_additionalfile = ""

        End Try

    End Sub

    Public Sub LoadIniPrintXml()
        Try

            If File.Exists(Application.StartupPath & "\Config.ini") Then
                Dim IniFileConfig As New IniFile
                IniFileConfig.Load(Application.StartupPath & "\Config.ini")
                bC_LblPWidth = 405
                bC_NumRwBcode = 3
                Try
                    x_ComPort = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("ComPort").Value)
                Catch ex As Exception
                    x_ComPort = 8
                End Try

                Try
                    x_cPort = IniFileConfig.GetSection("CONFIG").GetKey("cPort").Value
                Catch ex As Exception
                    x_cPort = "800"
                End Try

                Try
                    x_BuadRate = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("BuadRate ").Value)
                Catch ex As Exception
                    x_BuadRate = 9600
                End Try

                Try
                    x_PrinterName = IniFileConfig.GetSection("CONFIG").GetKey("PrinterName").Value
                    If x_PrinterName = Nothing Then
                        x_PrinterName = ""
                    End If
                Catch ex As Exception
                    x_PrinterName = ""
                End Try

                Try
                    x_A5Middle = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("A5Middle").Value)
                Catch ex As Exception
                    x_A5Middle = 1
                End Try


                Try
                    x_SName = IniFileConfig.GetSection("CONFIG").GetKey("SName").Value
                    If x_SName = Nothing Then
                        x_SName = ""
                    End If
                Catch ex As Exception
                    x_SName = ""
                End Try

                Try
                    x_SType = IniFileConfig.GetSection("CONFIG").GetKey("SType").Value
                    If x_SType = Nothing Then
                        x_SType = ""
                    End If
                Catch ex As Exception
                    x_SType = ""
                End Try

                Try
                    x_SAddress = IniFileConfig.GetSection("CONFIG").GetKey("SAddress").Value
                    If x_SAddress = Nothing Then
                        x_SAddress = ""
                    End If
                Catch ex As Exception
                    x_SAddress = ""
                End Try

                Try
                    x_SPhNo = IniFileConfig.GetSection("CONFIG").GetKey("SPhNo").Value
                    If x_SPhNo = Nothing Then
                        x_SPhNo = ""
                    End If
                Catch ex As Exception
                    x_SPhNo = ""
                End Try

                Try
                    x_SeMail = IniFileConfig.GetSection("CONFIG").GetKey("SeMail").Value
                    If x_SeMail = Nothing Then
                        x_SeMail = ""
                    End If
                Catch ex As Exception
                    x_SeMail = ""
                End Try

                Try
                    x_SRemark = IniFileConfig.GetSection("CONFIG").GetKey("SRemark").Value
                    If x_SRemark = Nothing Then
                        x_SRemark = ""
                    End If
                Catch ex As Exception
                    x_SRemark = ""
                End Try

                Try
                    x_CrPrintStyle = IniFileConfig.GetSection("CONFIG").GetKey("x_CrPrintStyle").Value
                    If x_CrPrintStyle = Nothing Then
                        x_CrPrintStyle = "Normal"
                    End If
                Catch ex As Exception
                    x_CrPrintStyle = "Normal"
                End Try

                Try
                    x_CrPrintVrSize = IniFileConfig.GetSection("CONFIG").GetKey("CrPrintVrSize").Value
                    If x_CrPrintVrSize = Nothing Then
                        x_CrPrintVrSize = "3 in Slip"
                    End If
                Catch ex As Exception
                    x_CrPrintVrSize = "3 in Slip"
                End Try

                Try
                    x_RptPrinter = IniFileConfig.GetSection("CONFIG").GetKey("x_RptPrinter").Value
                    If x_RptPrinter = Nothing Then
                        x_RptPrinter = ""
                    End If
                Catch ex As Exception
                    x_RptPrinter = ""
                End Try

                Try
                    ChatCount = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("NotiCount").Value)
                Catch ex As Exception
                    ChatCount = 0
                End Try

                Try
                    Dim Lan As String = IniFileConfig.GetSection("CONFIG").GetKey("x_Paper_Lansc").Value
                    If Lan = "0" Then
                        Paper_Lansc = False
                    Else
                        Paper_Lansc = True
                    End If
                Catch ex As Exception
                    Paper_Lansc = False
                End Try

                Try
                    Dim LHide As String = IniFileConfig.GetSection("CONFIG").GetKey("x_A5LineHide").Value
                    If LHide <> "" Then
                        x_A5LineHide = ChangeNumber(LHide)
                    Else
                        x_A5LineHide = 0
                    End If
                Catch ex As Exception
                    x_A5LineHide = 0
                End Try

                Try
                    Dim SHide As String = IniFileConfig.GetSection("CONFIG").GetKey("x_A5SignHide").Value
                    If SHide <> "" Then
                        x_A5SignHide = ChangeNumber(SHide)
                    Else
                        x_A5SignHide = 0
                    End If
                Catch ex As Exception
                    x_A5SignHide = 0
                End Try

                Try
                    Dim slipNo As String = IniFileConfig.GetSection("CONFIG").GetKey("x_3inSlipinNo").Value
                    If slipNo <> "" Then
                        x_3inSlipinNo = ChangeNumber(slipNo)
                    Else
                        x_3inSlipinNo = 0
                    End If
                Catch ex As Exception
                    x_3inSlipinNo = 0
                End Try

                Try
                    Dim xPVire As String = IniFileConfig.GetSection("CONFIG").GetKey("CrPrintPreview").Value
                    If xPVire <> "" Then
                        x_CrPrintPreview = IniFileConfig.GetSection("CONFIG").GetKey("CrPrintPreview").Value
                    Else
                        x_CrPrintPreview = True
                    End If
                Catch ex As Exception
                    x_CrPrintPreview = True
                End Try

                Try
                    Dim xVrChange As String = IniFileConfig.GetSection("CONFIG").GetKey("x_VrInChange").Value
                    If xVrChange <> "" Then
                        x_VrInChange = IniFileConfig.GetSection("CONFIG").GetKey("x_VrInChange").Value
                    Else
                        x_VrInChange = True
                    End If
                Catch ex As Exception
                    x_VrInChange = True
                End Try

                Try
                    Dim xVrPoint As String = IniFileConfig.GetSection("CONFIG").GetKey("x_VrInPoint").Value
                    If xVrPoint <> "" Then
                        x_VrInPoint = IniFileConfig.GetSection("CONFIG").GetKey("x_VrInPoint").Value
                    Else
                        x_VrInPoint = True
                    End If
                Catch ex As Exception
                    x_VrInPoint = True
                End Try

                Try
                    Dim xVr3inRmk As String = IniFileConfig.GetSection("CONFIG").GetKey("x_VrIn3inRemark").Value
                    If xVr3inRmk <> "" Then
                        x_VrIn3inRemark = IniFileConfig.GetSection("CONFIG").GetKey("x_VrIn3inRemark").Value
                    Else
                        x_VrIn3inRemark = False
                    End If
                Catch ex As Exception
                    x_VrIn3inRemark = False
                End Try

                Try
                    x_ShpName = IniFileConfig.GetSection("CONFIG").GetKey("ShpName").Value
                    If x_ShpName = Nothing Then
                        x_ShpName = ""
                    End If
                Catch ex As Exception
                    x_ShpName = ""
                End Try

                Try
                    x_Shpinfo = IniFileConfig.GetSection("CONFIG").GetKey("ShpInfo").Value
                    If x_Shpinfo = Nothing Then
                        x_Shpinfo = ""
                    End If
                Catch ex As Exception
                    x_Shpinfo = ""
                End Try

                Try
                    x_VrMyanmar = IniFileConfig.GetSection("CONFIG").GetKey("VrMyanmar").Value
                    If x_VrMyanmar = Nothing Then
                        x_VrMyanmar = "0"
                    End If
                Catch ex As Exception
                    x_VrMyanmar = "0"
                End Try

                Try
                    Config_JustifyPrinter = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("JustifyPrinter").Value)
                Catch ex As Exception
                    Config_JustifyPrinter = 0
                End Try


                Try
                    w_LogoStd = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("LogoUpdStdNo").Value)
                Catch ex As Exception
                    w_LogoStd = 1
                End Try

                Try
                    x_VrPrtCopy = ChangeNumber(IniFileConfig.GetSection("CONFIG").GetKey("x_VrPrtCopy").Value)
                Catch ex As Exception
                    x_VrPrtCopy = 1
                End Try

                Try
                    x_SlipAllign = IniFileConfig.GetSection("CONFIG").GetKey("x_SlipAllign").Value
                    If x_SlipAllign = Nothing Then
                        x_SlipAllign = "L"
                    End If
                Catch ex As Exception
                    x_SlipAllign = "L"
                End Try

            Else
                bC_LblPWidth = 405
                bC_NumRwBcode = 3

                bC_bWidth = 126
                bC_bHeight = 75
                bC_tMrgn = 15
                bC_lMrgn = 8
                bC_hMrgn = 13
                bC_vMrgn = 10
                x_ComPort = 8
                x_BuadRate = 9600

                x_cPort = "COM8"
                x_PrinterName = ""
                x_A5Middle = 1
                x_SName = ""
                x_SType = ""
                x_SAddress = ""
                x_SPhNo = ""
                x_SeMail = ""
                x_SRemark = ""
                x_CrPrintStyle = "Normal"
                x_CrPrintVrSize = "3 in Slip"
                x_RptPrinter = ""

                x_CrPrintPreview = True
                x_VrInChange = True
                x_VrInPoint = True
                x_VrMyanmar = False
                Config_JustifyPrinter = 0
                w_LogoStd = 1
                x_VrPrtCopy = 1
                x_SlipAllign = "R"
                ChatCount = 0
            End If

        Catch ex As Exception
            bC_LblPWidth = 405
            bC_NumRwBcode = 3
            bC_bWidth = 126
            bC_bHeight = 75
            bC_tMrgn = 15
            bC_lMrgn = 8
            bC_hMrgn = 13
            bC_vMrgn = 10
            x_ComPort = 8
            x_BuadRate = 9600

            x_cPort = "COM8"
            x_PrinterName = ""
            x_A5Middle = 1
            x_SName = ""
            x_SType = ""
            x_SAddress = ""
            x_SPhNo = ""
            x_SeMail = ""
            x_SRemark = ""
            x_CrPrintStyle = "Normal"
            x_CrPrintVrSize = "3 in Slip"
            x_RptPrinter = ""

            x_CrPrintPreview = True
            x_VrInChange = True
            x_VrInPoint = True
            x_VrMyanmar = False
            Config_JustifyPrinter = 0
            w_LogoStd = 1
            x_VrPrtCopy = 1
            x_SlipAllign = "R"
            ChatCount = 0
        End Try
    End Sub

    Public Sub GetAppSetting_Off()
        Dim dt As DataTable ';St_SaleInSP
        Dim Qry_Login As String = "Select  Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,CashType,SalePPrice,St_StockQtyNoSale,St_StockAdj,St_StockQtyNoSale,St_SaleInSP,St_ProfitSys From TblAppSett LIMIT 1"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(Qry_Login, con_off)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        If dt.Rows().Count > 0 Then
            Std_Currency = dt.Rows(0).Item("Currency").ToString
            St_NumSalePrice = dt.Rows(0).Item("NumSale")
            St_itmPackSize = dt.Rows(0).Item("NoItmBCode")
            St_SaleInDis = dt.Rows(0).Item("St_SaleInDis")
            St_VrInDis = dt.Rows(0).Item("St_VrInDis")
            St_BankCash = dt.Rows(0).Item("CashType")
            St_SalePPrice = dt.Rows(0).Item("SalePPrice")
            St_BackDateSale = dt.Rows(0).Item("St_SaleInSP")
            St_StockQtyNoSale = dt.Rows(0).Item("St_StockQtyNoSale")
            St_StockAdj = dt.Rows(0).Item("St_StockAdj")
            St_ProfitSys = dt.Rows(0).Item("St_ProfitSys")
        Else
            Std_Currency = ""
            St_NumSalePrice = 2
            St_itmPackSize = 0
            St_SaleInDis = 0
            St_VrInDis = 0
            St_BankCash = 0
            St_SalePPrice = 0
            St_StockQtyNoSale = 0
            St_BackDateSale = 0
            St_StockAdj = 0
            St_ProfitSys = 0
        End If
    End Sub
    'Public Sub GetAppSetting()
    '    Dim err As String = ""
    '    Try
    '        Dim dt As DataTable
    '        'Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,CashType,SalePPrice,St_StockQtyNoSale,St_SaleInSP,St_StockAdj
    '        Dim Qry_Login As String = "Select Top(1) Currency,NumSale,NoItmBCode,ISNULL(St_SaleInDis,0) as St_SaleInDis,ISNULL(St_VrInDis,0) as St_VrInDis,ISNULL(CashType,0) As CashType,"
    '        Qry_Login = Qry_Login & "ISNULL(SalePPrice,0) As SalePPrice,ISNULL(St_StockQtyNoSale,0) As St_StockQtyNoSale,ISNULL(St_SaleInSP,0) as St_SaleInSP," &
    '            "ISNULL(St_StockAdj,0) as St_StockAdj,ISNULL(St_ProfitSys,0) as St_ProfitSys From TblAppSett"
    '        Dim ds As New DataSet
    '        Dim da As SqlDataAdapter
    '        da = New SqlDataAdapter(Qry_Login, conn)
    '        da.Fill(ds, "E")
    '        dt = ds.Tables("E")
    '        If dt.Rows().Count > 0 Then
    '            Std_Currency = dt.Rows(0).Item("Currency").ToString
    '            St_NumSalePrice = dt.Rows(0).Item("NumSale")
    '            St_itmPackSize = dt.Rows(0).Item("NoItmBCode")
    '            St_SaleInDis = dt.Rows(0).Item("St_SaleInDis")
    '            St_VrInDis = dt.Rows(0).Item("St_VrInDis")
    '            St_BankCash = dt.Rows(0).Item("CashType")
    '            St_SalePPrice = dt.Rows(0).Item("SalePPrice")
    '            St_StockQtyNoSale = dt.Rows(0).Item("St_StockQtyNoSale")
    '            St_BackDateSale = dt.Rows(0).Item("St_SaleInSP")
    '            St_StockAdj = dt.Rows(0).Item("St_StockAdj")
    '            St_ProfitSys = dt.Rows(0).Item("St_ProfitSys")
    '        Else
    '            Std_Currency = ""
    '            St_NumSalePrice = 2
    '            St_itmPackSize = 0
    '            St_SaleInDis = 0
    '            St_VrInDis = 0
    '            St_BankCash = 0
    '            St_SalePPrice = 0
    '            St_StockQtyNoSale = 0
    '            St_BackDateSale = 0
    '            St_StockAdj = 0
    '            St_ProfitSys = 0
    '        End If
    '    Catch ex As Exception
    '        err = ex.Message()
    '    End Try

    'End Sub

    Public Sub Get_AboutTitle()
        Try
            'Dim dt As DataTable
            'Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/Global/get_AboutTitle/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
            'dt = Api_DtTable(Qry_Login)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/get_AboutTitle", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If

            Dim R As DataRow = dt.NewRow
            R("Abt") = ""
            dt.Rows.InsertAt(R, 0)
            About_Table = dt
        Catch ex As Exception
        End Try
    End Sub
    Public Sub Get_AboutTitleOut()
        Try
            'Dim dt As DataTable
            'Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/Global/get_AboutTitleOut/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
            'dt = Api_DtTable(Qry_Login)

            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            Dim dt As DataTable
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_2("Updated/get_AboutTitle", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt = Nothing
            End If
            Dim R As DataRow = dt.NewRow
            R("Abt") = ""
            dt.Rows.InsertAt(R, 0)
            AboutOut_Table = dt
        Catch ex As Exception
        End Try
    End Sub

    Public Function loadPermission(ByVal UName As String, ByVal Pwd As String) As Integer
        Try
            Dim sQry As String = ""
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim ad As String = "ISNULL(pb_SP_S,0) As pb_SP_S,ISNULL(pb_SP_P,0) As pb_SP_P,ISNULL(pb_SP_St,0) As pb_SP_St,ISNULL(pb_CS_C,0) As pb_CS_C,"
            '    ad = ad & "ISNULL(pb_CS_S,0) As pb_CS_S,ISNULL(pb_IO_In,0) As pb_IO_In,ISNULL(pb_IO_Out,0) As pb_IO_Out,ISNULL(pb_PL_PL,0) As pb_PL_PL,ISNULL(pb_PL_BL,0) As pb_PL_BL,"
            '    ad = ad & "ISNULL(p_Set_Info,0) As p_Set_Info,ISNULL(p_Set_Ac,0) As p_Set_Ac,ISNULL(p_Set_Add,0) As p_Set_Add,ISNULL(p_Set_Ptr,0) As p_Set_Ptr,ISNULL(p_Set_Log,0) As p_Set_Log,"
            '    ad = ad & "ISNULL(p_Set_Paid,0) As p_Set_Paid,ISNULL(p_Set_Per,0) As p_Set_Per,ISNULL(p_SC_IO,0) As p_SC_IO,ISNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt," &
            '        "ISNULL(pr_Record_BPrice,1) as pr_Record_BPrice,ISNULL(pr_EditStkAdj,0) as pr_EditStkAdj,ISNULL(ps_Order,1) as ps_Order"
            '    sQry = "Select Top(1) AID,LoginType,Mac," &
            '     "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier," &
            '     "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix," &
            ' "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,ISNULL(ps_rePrint,0) As ps_rePrint,ISNULL(ps_EdSale,0) As ps_EdSale," & ad &
            '        " from TblLogin Where  UserName = N'" & UName & "'  and PWD = N'" & Pwd & "'"
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter(sQry, conn)
            '    da.Fill(ds, "A")
            'Else
            Dim ad As String = "IFNULL(pb_SP_S,0) As pb_SP_S,IFNULL(pb_SP_P,0) As pb_SP_P,IFNULL(pb_SP_St,0) As pb_SP_St,IFNULL(pb_CS_C,0) As pb_CS_C,"
            ad = ad & "IFNULL(pb_CS_S,0) As pb_CS_S,IFNULL(pb_IO_In,0) As pb_IO_In,IFNULL(pb_IO_Out,0) As pb_IO_Out,IFNULL(pb_PL_PL,0) As pb_PL_PL,IFNULL(pb_PL_BL,0) As pb_PL_BL,"
            ad = ad & "IFNULL(p_Set_Info,0) As p_Set_Info,IFNULL(p_Set_Ac,0) As p_Set_Ac,IFNULL(p_Set_Add,0) As p_Set_Add,IFNULL(p_Set_Ptr,0) As p_Set_Ptr,IFNULL(p_Set_Log,0) As p_Set_Log,"
            ad = ad & "IFNULL(p_Set_Paid,0) As p_Set_Paid,IFNULL(p_Set_Per,0) As p_Set_Per,IFNULL(p_SC_IO,0) As p_SC_IO,IFNULL(pb_SP_S_Prt,1) As pb_SP_S_Prt," &
                    "IFNULL(pr_Record_BPrice,1) as pr_Record_BPrice,IFNULL(pr_EditStkAdj,0) as pr_EditStkAdj,IFNULL(ps_Order,1) as ps_Order"
            sQry = "Select  AID,LoginType,Mac," &
                 "p_Sale,ps_Sale,ps_Draft,ps_Transfer,p_Purchase,pp_Purchase,pp_Draft,pp_Supplier," &
                 "p_Return,pr_Sale,pr_Purchase,pr_Edit,pr_Record,p_InOut,pio_In,pio_Out,pio_Fix," &
             "p_Balance,pb_SP,pb_CS,pb_IO,pb_PL,p_Setting,IFNULL(ps_rePrint,0) As ps_rePrint,IFNULL(ps_EdSale,0) As ps_EdSale," & ad &
                    " from TblLogin Where  UserName = '" & UName & "'  and PWD = '" & Pwd & "' LIMIT 1"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sQry, con_off)
            da.Fill(ds, "A")
            'End If
            dt = ds.Tables("A")
            If dt.Rows().Count > 0 Then
                p_Sale = dt.Rows(0).Item("p_Sale")
                ps_Sale = dt.Rows(0).Item("ps_Sale")
                ps_Draft = dt.Rows(0).Item("ps_Draft")
                ps_Transfer = dt.Rows(0).Item("ps_Transfer")
                p_Purchase = dt.Rows(0).Item("p_Purchase")
                pp_Purchase = dt.Rows(0).Item("pp_Purchase")
                pp_Draft = dt.Rows(0).Item("pp_Draft")
                pp_Supplier = dt.Rows(0).Item("pp_Supplier")
                p_Return = dt.Rows(0).Item("p_Return")
                pr_Sale = dt.Rows(0).Item("pr_Sale")
                pr_Purchase = dt.Rows(0).Item("pr_Purchase")
                pr_Edit = dt.Rows(0).Item("pr_Edit")
                pr_Record = dt.Rows(0).Item("pr_Record")
                p_InOut = dt.Rows(0).Item("p_InOut")
                pio_In = dt.Rows(0).Item("pio_In")
                pio_Out = dt.Rows(0).Item("pio_Out")
                pio_Fix = dt.Rows(0).Item("pio_Fix")
                p_Balance = dt.Rows(0).Item("p_Balance")
                pb_SP = dt.Rows(0).Item("pb_SP")
                pb_CS = dt.Rows(0).Item("pb_CS")
                pb_IO = dt.Rows(0).Item("pb_IO")
                pb_PL = dt.Rows(0).Item("pb_PL")
                p_Setting = dt.Rows(0).Item("p_Setting")
                ps_rePrint = dt.Rows(0).Item("ps_rePrint")
                ps_edSale = dt.Rows(0).Item("ps_EdSale")
                pb_SP_S = dt.Rows(0).Item("pb_SP_S")
                pb_SP_P = dt.Rows(0).Item("pb_SP_P")
                pb_SP_St = dt.Rows(0).Item("pb_SP_St")
                pb_CS_C = dt.Rows(0).Item("pb_CS_C")
                pb_CS_S = dt.Rows(0).Item("pb_CS_S")
                pb_IO_In = dt.Rows(0).Item("pb_IO_In")
                pb_IO_Out = dt.Rows(0).Item("pb_IO_Out")
                pb_PL_PL = dt.Rows(0).Item("pb_PL_PL")
                pb_PL_BL = dt.Rows(0).Item("pb_PL_BL")
                p_Set_Info = dt.Rows(0).Item("p_Set_Info")
                p_Set_Ac = dt.Rows(0).Item("p_Set_Ac")
                p_Set_Add = dt.Rows(0).Item("p_Set_Add")
                p_Set_Ptr = dt.Rows(0).Item("p_Set_Ptr")
                p_Set_Log = dt.Rows(0).Item("p_Set_Log")
                p_Set_Paid = dt.Rows(0).Item("p_Set_Paid")
                p_Set_Per = dt.Rows(0).Item("p_Set_Per")
                p_SC_IO = dt.Rows(0).Item("p_SC_IO")
                pb_SP_S_Prt = dt.Rows(0).Item("pb_SP_S_Prt")
                pr_Record_BPrice = dt.Rows(0).Item("pr_Record_BPrice")

                pr_EditStkAdj = dt.Rows(0).Item("pr_EditStkAdj")
                'End If
                ps_Order = dt.Rows(0).Item("ps_Order")
                If UName = "Admin" Then
                    ps_Order = 1
                End If
                Return dt.Rows(0).Item("AID")
            Else
                Return 0
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        End Try
    End Function

    Public Function ChkLoginCounter(ByVal ctrName As String) As String
        Dim GuidString As String = GetLocalMachineId()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("ctrName") = ctrName
        Dim dt As DataTable
        Dim jsonToSend As String = jsonObject.ToString()
        Dim api As ApiResult = PostJsonToApi_2("Setting/GetCounterStatus", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            dt = Nothing
        End If

        'Dim sq As String = "Select Top(1) AID,Counter,Mac,ISNULL(LogInStd,0) As LogInStd From TblCounter Where Counter = N'" & ctrName & "' and rKey = '" & RegKey & "'"
        'Dim ds As New DataSet
        'Dim da As SqlDataAdapter
        'da = New SqlDataAdapter(sq, conn)
        'da.Fill(ds, "E")
        If dt.Rows.Count > 0 Then
            Dim upd As String = "Update TblCounter Set LogInStd ='1',Mac = N'" & GuidString & "' Where AID = '" & dt.Rows(0).Item("AID") & "' and rKey = '" & RegKey & "';"
            If dt.Rows(0).Item("LogInStd") = 1 Then
                If dt.Rows(0).Item("Mac") <> GuidString Then
                    Return ""
                Else
                    Return upd
                End If
            Else
                Return upd
            End If
        Else
            MsgBox("ကောင်တာအမည်မှားနေသည် Login ပြန်ဝင်ပါ။")
            Return ""
        End If
    End Function

    'Public Function InOut_Qry(ByVal InAmt As Double, ByVal OutAmt As Double, ByVal Abt As String, ByVal Rmk As String, ByVal CaBk As String, ByVal VrNo As String, ByVal tm As String) As String 'ByVal Dt As String, 
    '    Dim M_ As String = "INSERT INTO TblCounterInOut (IDate,CtrName,CasName,Store,InAmt,OutAmt,Abt,Remark,LoginTime,LogoutTime,CashType,VrNo,SOpStd,OpAmt,ExtAmt,rKey,Ctr_Section_AID,sTime) values ('"
    '    M_ = M_ & LoginDate & "',N'" & LoginCounter & "',N'" & LoginUser & "',N'" & LoginStore & "','" & InAmt & "','" & OutAmt & "',N'" & Abt & "',N'" & Rmk & "','','',N'" & CaBk & "',N'" & VrNo
    '    M_ = M_ & "','1','0','0','" & RegKey & "','" & Ctr_Section_AID & "','" & tm & "');"
    '    Return M_
    'End Function
End Module
