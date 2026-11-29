Imports System.Drawing.Printing
Imports System.Drawing.Text
Imports System.IO

Module Mdu_Print
    Dim Inch4Line As Integer = 50
    Dim A5Line As Integer = 20
    Dim A4Line As Integer = 25
    Dim StatusA5 As Boolean
    Dim StatusA5Pn As Integer

    Public Ft8i As Font = New Font("Pyidaungsu", 8, FontStyle.Italic)
    Public Ft7i As Font = New Font("Pyidaungsu", 7, FontStyle.Italic)

    Public Ft8 As Font = New Font("Pyidaungsu", 8, FontStyle.Regular)
    Public Ft8b As Font = New Font("Pyidaungsu", 8, FontStyle.Bold)

    Public Ft9 As Font = New Font("Pyidaungsu", 9, FontStyle.Regular)
    Public Ft9b As Font = New Font("Pyidaungsu", 9, FontStyle.Bold)

    Public Ft10 As Font = New Font("Pyidaungsu", 10, FontStyle.Regular)
    Public Ft10b As Font = New Font("Pyidaungsu", 10, FontStyle.Bold)

    Public Ft11 As Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
    Public Ft11b As Font = New Font("Pyidaungsu", 11, FontStyle.Bold)

    Public Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12b As Font = New Font("Pyidaungsu", 12, FontStyle.Bold)

    Public Ft13 As Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
    Public Ft13b As Font = New Font("Pyidaungsu", 13, FontStyle.Bold)

    Public Ft14 As Font = New Font("Pyidaungsu", 14, FontStyle.Regular)
    Public Ft14b As Font = New Font("Pyidaungsu", 14, FontStyle.Bold)

    Public Ft15 As Font = New Font("Pyidaungsu", 15, FontStyle.Regular)
    Public Ft15b As Font = New Font("Pyidaungsu", 15, FontStyle.Bold)

    Public Ft16 As Font = New Font("Pyidaungsu", 16, FontStyle.Regular)
    Public Ft16b As Font = New Font("Pyidaungsu", 16, FontStyle.Bold)

    Public Ft17 As Font = New Font("Pyidaungsu", 17, FontStyle.Regular)
    Public Ft17b As Font = New Font("Pyidaungsu", 17, FontStyle.Bold)

    'Dim Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12_I As Font = New Font("Pyidaungsu", 12, FontStyle.Italic)

    Public Ft25 As Font = New Font("Pyidaungsu", 25, FontStyle.Regular)
    Public Ft25b As Font = New Font("Pyidaungsu", 25, FontStyle.Bold)

    Dim P_lbl_1 As String
    Dim P_lbl_2 As String
    Dim P_lbl_3 As String
    Dim P_lbl_4 As String
    Dim P_lbl_5 As String
    Dim P_lbl_6 As String
    Dim P_lbl_7 As String
    Dim P_lbl_8 As String
    Dim P_lbl_9 As String
    Dim P_lbl_10 As String
    'Dim P_lbl_11 As String

    Dim P_Dta_1 As String
    Dim P_Dta_2 As String
    Dim P_Dta_3 As String
    Dim P_Dta_4 As String
    Dim P_Dta_5 As String
    Dim P_Dta_6 As String
    Dim P_Dta_7 As String
    Dim P_Dta_8 As String
    Dim P_Dta_9 As String
    Dim P_Dta_10 As String
    'Dim P_Dta_11 As String

    Dim C_Name As String
    Dim C_Address As String
    Dim C_Ph As String
    Dim V_VrNo As String
    Dim V_DTime As String
    Dim V_Prv_Amt As String
    Dim V_Chashier As String
    Dim P_Dta_Qty As String = ""
    Public Prt_Vr_DGV As DataGridView
    Public Prt_Vr_DGV_2 As DataGridView
    ReadOnly Fr_Ft As String = " "

    Public Paper_Kind As PaperKind = PaperKind.A4
    Public Paper_Lansc As Boolean = False
    Public Paper_Left As Integer = 100
    Public Paper_Right As Integer = 100
    Public Paper_Top As Integer = 100
    Public Paper_Bottom As Integer = 100
    Public AlignBoday() As Integer
    'Public DfA4A5_img As Image
    'Public DfSlip3_img As Image
    Public std_DfA4A5 As Boolean
    Public std_DfSlip3 As Boolean
    Dim UdLine6 As Integer

    'Public Config_PrinterName As String = ""

    Public vr_Title_No As String
    Public Vr_Title_Description As String
    Public Vr_Title_Qty_A4 As String
    Public Vr_Title_Qty_A5 As String
    Public Vr_Title_Unit As String
    Public Vr_Title_Price As String
    Public Vr_Titlte_Total As String
    Public Vr_Titlte_Slip As String
    Public Vr_Titlte_Slip2 As String
    Public Vr_Title_Dis_A4A5 As String

    Public Vr_Banner_Name As String
    Public Vr_Banner_Addr As String
    Public Vr_Banner_Vr As String
    Public Vr_Banner_Date As String
    Public Vr_Banner_Cashier As String

    Public Vr_Footer_SubTotal As String
    Public Vr_Footer_Dis As String
    Public Vr_Footer_Total As String

    Public Vr_Footer_Ca_Cash As String
    Public Vr_Footer_Crd_Cash As String
    Public Vr_Footer_Change As String
    Public Vr_Footer_Crd_Rem As String
    Public A4img_vr As Image
    Public A4img_vrStd As Boolean

    Public A5img_vr As Image
    Public A5img_vrStd As Boolean

    Public Slipimg_vr As Image
    Public Slipimg_vrStd As Boolean

    Public Sub VrLanCheck()
        If x_VrMyanmar = True Then
            vr_Title_No = "စဉ်" & Fr_Ft
            Vr_Title_Description = "ပစ္စည်းအမည်" & Fr_Ft
            Vr_Title_Qty_A4 = "အရေအတွက်" & Fr_Ft
            Vr_Title_Qty_A5 = "ခုရေ" & Fr_Ft
            Vr_Title_Unit = "ယူနစ်" & Fr_Ft
            Vr_Title_Dis_A4A5 = "လျော့ငွေ" & Fr_Ft
            Vr_Title_Price = "ဈေးနှုန်း" & Fr_Ft
            Vr_Titlte_Total = "သင့်ငွေ" & Fr_Ft
            'Vr_Titlte_Slip = "______ပစ္စည်းအမည်________ခုရေ___နှုန်း___သင့်ငွေ" & Fr_Ft '"____ပစ္စည်းအမည်_____ခုရေ______နှုန်း______သင့်ငွေ" & Fr_Ft
            Vr_Titlte_Slip = "ပစ္စည်းအမည်                              ခုရေ       နှုန်း        သင့်ငွေ" & Fr_Ft '"____ပစ္စည်းအမည်_____ခုရေ______နှုန်း______သင့်ငွေ" & Fr_Ft
            'Vr_Titlte_Slip = "DESCRIPTION                          QTY   PRICE    AMOUNT"
            ' Vr_Titlte_Slip2 = "___DESCRIPTION_____QTY_AMOUNT"
            'Vr_Titlte_Slip2 = "____ပစ္စည်းအမည်______ခုရေ_သင့်ငွေ" & Fr_Ft
            Vr_Titlte_Slip2 = "ပစ္စည်းအမည်                     ခုရေ သင့်ငွေ" & Fr_Ft

            Vr_Banner_Name = "အမည်" & Fr_Ft
            Vr_Banner_Addr = "လိပ်စာ" & Fr_Ft
            Vr_Banner_Vr = "ဘောက်ချာ" & Fr_Ft
            Vr_Banner_Date = "ရက်စွဲ" & Fr_Ft
            Vr_Banner_Cashier = "ရောင်းသူ" & Fr_Ft

            Vr_Footer_SubTotal = "စုစုပေါင်း" & Fr_Ft
            Vr_Footer_Dis = "လျော့ငွေ" & Fr_Ft
            Vr_Footer_Total = "သင့်ငွေ" & Fr_Ft
            Vr_Footer_Ca_Cash = "ပေးငွေ" & Fr_Ft
            Vr_Footer_Crd_Cash = "စရံ/ပေးချေငွေ" & Fr_Ft
            Vr_Footer_Crd_Rem = "ကျန်ငွေ" & Fr_Ft
            Vr_Footer_Change = "အမ်းငွေ" & Fr_Ft
        Else
            vr_Title_No = "No"
            Vr_Title_Description = "DESCRIPTION"
            Vr_Title_Qty_A4 = "QUANTITY"
            Vr_Title_Qty_A5 = "QTY"
            Vr_Title_Unit = "Unit" & Fr_Ft
            Vr_Title_Dis_A4A5 = "DISCOUNT"
            Vr_Title_Price = "PRICE"
            Vr_Titlte_Total = "TOTAL"
            'Vr_Titlte_Slip = "_____DESCRIPTION_______QTY__PRICE__AMOUNT" ' "___DESCRIPTION____QTY_____PRICE____AMOUNT"
            Vr_Titlte_Slip = "DESCRIPTION                          QTY       PRICE     AMOUNT" ' "___DESCRIPTION____QTY_____PRICE____AMOUNT"
            'Vr_Titlte_Slip2 = "___DESCRIPTION_____QTY_AMOUNT" ' "___DESCRIPTION____QTY_____PRICE____AMOUNT"
            Vr_Titlte_Slip2 = "DESCRIPTION                  QTY AMOUNT" ' "___DESCRIPTION____QTY_____PRICE____AMOUNT"
            Vr_Banner_Name = "Name"
            Vr_Banner_Addr = "Address"
            Vr_Banner_Vr = "Vr. No."
            Vr_Banner_Date = "Date"
            Vr_Banner_Cashier = "Cashier"

            Vr_Footer_SubTotal = "Sub Total"
            Vr_Footer_Dis = "Discount"
            Vr_Footer_Total = "Total"
            Vr_Footer_Ca_Cash = "Cash"
            Vr_Footer_Crd_Cash = "Cash"
            Vr_Footer_Crd_Rem = "Balance"

            Vr_Footer_Change = "Change"
        End If
    End Sub
    Public Sub CreateDGV(ByVal Clumn As Integer)
        Dim TDGV As New DataGridView
        TDGV.ColumnCount = Clumn
        For cc As Integer = 0 To Clumn - 1
            TDGV.Columns(cc).Name = "Column" & cc.ToString
        Next
        Prt_Vr_DGV = TDGV
    End Sub
    Public Sub CreateDGV_2(ByVal Clumn As Integer)
        Dim TDGV As New DataGridView
        TDGV.ColumnCount = Clumn
        For cc As Integer = 0 To Clumn - 1
            TDGV.Columns(cc).Name = "Column" & cc.ToString
        Next
        Prt_Vr_DGV_2 = TDGV
    End Sub
    Public Sub Global_Print(ByVal Ar_lbl() As String, ByVal Ar_Dta() As String, ByVal Ar_Vr() As String, ByVal Num_ As Integer, ByVal Prv_ As Boolean, ByVal P_Name As String, ByVal P_Size As String, ByVal Cur_Name As String, ByVal pType As String)
        P_lbl_1 = Ar_lbl(0)
        P_lbl_2 = Ar_lbl(1)
        P_lbl_3 = Ar_lbl(2)
        P_lbl_4 = Ar_lbl(3)
        P_lbl_5 = Ar_lbl(4)
        P_lbl_6 = Ar_lbl(5)
        P_lbl_7 = Ar_lbl(6)
        P_lbl_8 = Ar_lbl(7)
        P_lbl_9 = Ar_lbl(8)
        P_lbl_10 = Ar_lbl(9)
        'P_lbl_11 = Ar_lbl(10)

        P_Dta_1 = Ar_Dta(0)
        P_Dta_2 = Ar_Dta(1)
        P_Dta_3 = Ar_Dta(2)
        P_Dta_4 = Ar_Dta(3)
        P_Dta_5 = Ar_Dta(4)
        P_Dta_6 = Ar_Dta(5)
        P_Dta_7 = Ar_Dta(6)
        P_Dta_8 = Ar_Dta(7)
        P_Dta_9 = Ar_Dta(8)
        P_Dta_10 = Ar_Dta(9)
        'P_Dta_11 = Ar_Dta(10)

        C_Name = Cur_Name ' Ar_Vr(0)
        C_Address = Ar_Vr(1)
        C_Ph = Ar_Vr(2)
        V_VrNo = Ar_Vr(3)
        V_DTime = Ar_Vr(4)
        V_Chashier = Ar_Vr(5)
        P_Dta_Qty = Ar_Vr(6)

        'Prt_Vr_DGV_2.Rows.Clear()
        If Prt_Vr_DGV_2.RowCount > 1 Then
            ToPrintBouchar(Num_, Prv_, P_Name, P_Size, pType)
        End If
    End Sub
    Private Sub ToPrintBouchar(ByVal num As Integer, ByVal Prw As Boolean, ByVal PName As String, ByVal PSize As String, ByVal vType As String)
        Try
            Select Case PSize
                Case "A4"
                    If vType = "Android" Then
                        PrClPrint(385, Ft11)
                        Dim pd As New PrintPreviewDialog
                        Dim pdoc As New PrintDocument
                        AddHandler pdoc.PrintPage, AddressOf A4_AndroidPrint
                        Dim a As New System.Drawing.Printing.PaperSize("A4 (210 x 148 mm)", 827, 1169)
                        a.Width = 827
                        a.Height = 1169
                        Dim ps As New PageSettings
                        ps.PaperSize = a
                        ps.Margins.Top = 10
                        ps.Margins.Bottom = 10
                        ps.Margins.Left = 10
                        ps.Margins.Right = 10
                        pdoc.DefaultPageSettings = ps
                        pdoc.PrinterSettings.PrinterName = PName
                        StatusA5 = False
                        Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                        Dim UndLine As Integer = 6
                        UdLine6 = 0
                        'If P_Dta_8 = "" And C_Name = "" Then
                        '    UndLine = 5
                        '    UdLine6 = 30
                        'End If
                        'If P_Dta_8 <> "" And C_Name <> "" Then
                        '    UndLine = 6
                        '    UdLine6 = 0
                        'End If

                        Dim lop As Integer = GetNumPage(rowcz, A4Line, UndLine)
                        StatusA5Pn = 0
                        For i As Integer = 0 To lop - 1
                            If i = lop - 1 Then StatusA5 = True
                            StatusA5Pn = i * A4Line
                            For j As Integer = 1 To num
                                If Prw = True Then
                                    pd.Document = pdoc
                                    pd.WindowState = FormWindowState.Maximized
                                    pd.ShowDialog()
                                Else
                                    pdoc.Print()
                                End If
                            Next
                        Next
                    Else
                        If x_CrPrintStyle = "Normal" Then
                            If St_VrInDis = 0 Then
                                PrClPrint(385, Ft11)
                            Else
                                PrClPrint(335, Ft11)
                            End If
                            Dim pd As New PrintPreviewDialog

                            Dim pdoc As New PrintDocument
                            AddHandler pdoc.PrintPage, AddressOf A14Print
                            Dim a As New System.Drawing.Printing.PaperSize("A4 (210 x 148 mm)", 827, 1169)
                            a.Width = 827
                            a.Height = 1169
                            Dim ps As New PageSettings
                            ps.PaperSize = a
                            ps.Margins.Top = 10
                            ps.Margins.Bottom = 10
                            ps.Margins.Left = 10
                            ps.Margins.Right = 10
                            pdoc.DefaultPageSettings = ps
                            pdoc.PrinterSettings.PrinterName = PName
                            StatusA5 = False
                            Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                            Dim UndLine As Integer = 5
                            UdLine6 = 30
                            If P_Dta_8 = "" And C_Name = "" Then
                                UndLine = 5
                                UdLine6 = 30
                            End If
                            If P_Dta_8 <> "" And C_Name <> "" Then
                                UndLine = 6
                                UdLine6 = 0
                            End If
                            If x_VrInChange = True Then
                                UndLine = 6
                                UdLine6 = 0
                            End If
                            Dim lop As Integer = GetNumPage(rowcz, A4Line, UndLine)
                            StatusA5Pn = 0
                            For i As Integer = 0 To lop - 1
                                If i = lop - 1 Then StatusA5 = True
                                StatusA5Pn = i * A4Line
                                For j As Integer = 1 To num
                                    If Prw = True Then
                                        pd.Document = pdoc
                                        pd.WindowState = FormWindowState.Maximized
                                        pd.ShowDialog()
                                    Else
                                        pdoc.Print()
                                    End If
                                Next
                            Next
                        Else
                            If St_VrInDis = 0 Then
                                PrClPrint(385, Ft11)
                            Else
                                PrClPrint(335, Ft11)
                            End If
                            Dim pd As New PrintPreviewDialog
                            Dim pdoc As New PrintDocument
                            AddHandler pdoc.PrintPage, AddressOf A4SimplePrint
                            Dim a As New System.Drawing.Printing.PaperSize("A4 (210 x 148 mm)", 827, 1169)
                            a.Width = 827
                            a.Height = 1169
                            Dim ps As New PageSettings
                            ps.PaperSize = a
                            ps.Margins.Top = 10
                            ps.Margins.Bottom = 10
                            ps.Margins.Left = 10
                            ps.Margins.Right = 10
                            pdoc.DefaultPageSettings = ps
                            pdoc.PrinterSettings.PrinterName = PName
                            StatusA5 = False
                            Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                            Dim UndLine As Integer = 0
                            UdLine6 = 0
                            Dim lop As Integer = GetNumPage(rowcz, 23, 0)
                            StatusA5Pn = 0
                            For i As Integer = 0 To lop - 1
                                If i = lop - 1 Then StatusA5 = True
                                StatusA5Pn = i * 23
                                For j As Integer = 1 To num
                                    If Prw = True Then
                                        pd.Document = pdoc
                                        pd.WindowState = FormWindowState.Maximized
                                        pd.ShowDialog()
                                    Else
                                        pdoc.Print()
                                    End If
                                Next
                            Next
                        End If
                    End If
                Case "A5"
                    If vType = "Android" Then
                        PrClPrint(220, Ft10)
                        Dim pd As New PrintPreviewDialog
                        Dim pdoc As New PrintDocument
                        AddHandler pdoc.PrintPage, AddressOf A5AndroidPrint
                        Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 584, 827)
                        a.Width = 827
                        a.Height = 827
                        Dim ps As New PageSettings
                        ps.PaperSize = a
                        ps.Margins.Top = 10
                        ps.Margins.Bottom = 10
                        ps.Margins.Left = 121.5 + 10
                        ps.Margins.Right = 121.5 + 10
                        pdoc.DefaultPageSettings = ps
                        pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                        StatusA5 = False
                        Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                        Dim UndLine As Integer = 6
                        UdLine6 = 0

                        Dim lop As Integer = GetNumPage(rowcz, A5Line, UndLine)
                        StatusA5Pn = 0
                        For i As Integer = 0 To lop - 1
                            If i = lop - 1 Then StatusA5 = True
                            StatusA5Pn = i * A5Line
                            For j As Integer = 1 To num
                                If Prw = True Then
                                    pd.Document = pdoc
                                    pd.WindowState = FormWindowState.Maximized
                                    pd.ShowDialog()
                                Else
                                    pdoc.Print()
                                End If
                            Next
                        Next
                    Else
                        If x_CrPrintStyle = "Normal" Then
                            If St_VrInDis = 0 Then
                                PrClPrint(220, Ft10)
                            Else
                                PrClPrint(195, Ft10)
                            End If
                            Dim pd As New PrintPreviewDialog
                            Dim pdoc As New PrintDocument
                            AddHandler pdoc.PrintPage, AddressOf A5Print
                            Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 584, 827)
                            a.Width = 827
                            a.Height = 827
                            Dim ps As New PageSettings
                            ps.PaperSize = a
                            ps.Margins.Top = 10
                            ps.Margins.Bottom = 10
                            ps.Margins.Left = 121.5 + 10
                            ps.Margins.Right = 121.5 + 10
                            pdoc.DefaultPageSettings = ps
                            pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                            StatusA5 = False
                            Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                            Dim UndLine As Integer = 5
                            UdLine6 = 30
                            If P_Dta_8 = "" And C_Name = "" Then
                                UndLine = 5
                                UdLine6 = 30
                            End If
                            If P_Dta_8 <> "" And C_Name <> "" Then
                                UndLine = 6
                                UdLine6 = 0
                            End If
                            If x_VrInChange = True Then
                                UndLine = 6
                                UdLine6 = 0
                            End If
                            Dim lop As Integer = GetNumPage(rowcz, A5Line, UndLine)
                            StatusA5Pn = 0
                            For i As Integer = 0 To lop - 1
                                If i = lop - 1 Then StatusA5 = True
                                StatusA5Pn = i * A5Line
                                For j As Integer = 1 To num
                                    If Prw = True Then
                                        pd.Document = pdoc
                                        pd.WindowState = FormWindowState.Maximized
                                        pd.ShowDialog()
                                    Else
                                        pdoc.Print()
                                    End If
                                Next
                            Next
                        Else '########################################
                            If St_VrInDis = 0 Then
                                PrClPrint(210, Ft10)
                            Else
                                PrClPrint(185, Ft10)
                            End If
                            Dim pd As New PrintPreviewDialog
                            Dim pdoc As New PrintDocument
                            AddHandler pdoc.PrintPage, AddressOf A5_SimplePrint
                            Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 584, 827)
                            a.Width = 827
                            a.Height = 827
                            Dim ps As New PageSettings
                            ps.PaperSize = a
                            ps.Margins.Top = 10
                            ps.Margins.Bottom = 10
                            ps.Margins.Left = 121.5 + 10
                            ps.Margins.Right = 121.5 + 10
                            pdoc.DefaultPageSettings = ps
                            pdoc.PrinterSettings.PrinterName = PName
                            StatusA5 = False
                            Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                            Dim UndLine As Integer = 1
                            UdLine6 = 0
                            Dim lop As Integer = GetNumPage(rowcz, 19, 0)
                            StatusA5Pn = 0
                            For i As Integer = 0 To lop - 1
                                If i = lop - 1 Then StatusA5 = True
                                StatusA5Pn = i * 19
                                For j As Integer = 1 To num
                                    If Prw = True Then
                                        pd.Document = pdoc
                                        pd.WindowState = FormWindowState.Maximized
                                        pd.ShowDialog()
                                    Else
                                        pdoc.Print()
                                    End If
                                Next
                            Next
                        End If
                    End If
                Case "4 in Paper"
                    'If St_VrInDis = 0 Then
                    PrClPrint(160, Ft10)
                    'Else
                    '    PrClPrint(195, Ft10)
                    'End If
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf Inch4Print
                    Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 430, 1600)
                    a.Width = 430
                    a.Height = 1600
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                    StatusA5 = False
                    Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                    Dim UndLine As Integer = 5
                    'UdLine6 = 30
                    'If P_Dta_8 = "" And C_Name = "" Then
                    '    UndLine = 5
                    '    UdLine6 = 30
                    'End If
                    'If P_Dta_8 <> "" And C_Name <> "" Then
                    '    UndLine = 6
                    '    UdLine6 = 0
                    'End If
                    'If x_VrInChange = True Then
                    '    UndLine = 6
                    '    UdLine6 = 0
                    'End If
                    Dim lop As Integer = GetNumPage(rowcz, Inch4Line, UndLine) ''rowcz, A5Line, UndLine)
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * Inch4Line
                        For j As Integer = 1 To num
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next
                Case "Slip", "3 in Slip"
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    If x_CrPrintStyle = "Simple 2" Then
                        PrClPrint_SM2(240, Ft8)
                    Else
                        PrClPrint(130, Ft8)
                    End If
                    AddHandler pdoc.PrintPage, AddressOf Inc3Print
                    Dim rw As Integer = 1750 ' 500 + (25 * Prt_Vr_DGV.RowCount - 1)
                    Dim a As New System.Drawing.Printing.PaperSize("Slip (78 x ... mm)", rw, 293)
                    a.Width = 293
                    a.Height = rw
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName 'PrinterName
                    'New
                    Dim rowc As Integer = Prt_Vr_DGV.RowCount
                    StatusA5 = False
                    Dim lop As Integer = 1
                    If rowc > 50 Then
                        lop = (rowc \ 50)
                        If rowc Mod 50 <> 0 Then
                            lop = lop + 1
                        End If
                    End If
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * 50
                        For j As Integer = 1 To num
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next

                Case "2 in Slip"
                    If x_CrPrintStyle = "Simple 2" Then
                        PrClPrint_SM2(160, Ft8)
                    Else
                        PrClPrint(105, Ft8)
                    End If

                    ' PrClPrint(105, Ft8)
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf Inc2Print
                    Dim rw As Integer = 1750 ' 500 + (25 * Prt_Vr_DGV.RowCount - 1)
                    Dim a As New System.Drawing.Printing.PaperSize("Slip (58 x ... mm)", rw, 228)
                    a.Width = 228
                    a.Height = rw
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName 'PrinterName
                    'New
                    Dim rowc As Integer = Prt_Vr_DGV.RowCount
                    StatusA5 = False
                    Dim lop As Integer = 1
                    If rowc > 50 Then
                        lop = (rowc \ 50)
                        If rowc Mod 50 <> 0 Then
                            lop = lop + 1
                        End If
                    End If
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * 50
                        For j As Integer = 1 To num
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                                'pd.DrawToBitmap()
                            End If
                        Next
                    Next
            End Select
        Catch Ex As Exception
            MsgBox("Error:: " & Ex.Message)
        End Try
    End Sub
    Public Function GetNumPage(ByVal CurLine As Integer, ByVal LimitLine As Integer, ByVal UnderLine As Integer) As Integer
        Dim RtnLine As Integer
        Dim GLine As Integer = GetOnlyInt(CurLine / LimitLine)
        Dim ModGline As Integer = CurLine Mod LimitLine
        Dim ExLime As Integer = GetOnlyInt((ModGline + UnderLine) / LimitLine)
        Dim ModExLine As Integer = (ModGline + UnderLine) Mod LimitLine '(((ModGline + UnderLine) Mod LimitLine) + UnderLine) Mod LimitLine
        If ModExLine > 0 Then
            RtnLine = GLine + ExLime + 1
        Else
            RtnLine = GLine + ExLime
        End If
        Return RtnLine
    End Function
    Private Sub PrClPrint(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                Dim pre_ As String = ""
                If x_3inSlipinNo = 1 And (x_CrPrintVrSize = "Slip" Or x_CrPrintVrSize = "3 in Slip") Then pre_ = .Cells(0).Value.ToString & ". "
                PreCalStrWidth_New(pre_ & .Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
            End With
        Next
    End Sub
    Public Function PreCalStrWidth(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String) As Integer
        Dim DplyStr As String = Str
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
        While stringSize.Width > StrSize
            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = DplyStr
        Else
            PrtStr = strNew
        End If
        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        If PlusYx = 0 Then
            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
        Else
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
        End If
        If strNew <> DplyStr And gk > 1 Then
            Dim str2line As String = Replace(DplyStr, strNew, "")
            DplyStr = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function
    Public Function PreCalStrWidth_New(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String, ByVal Uint_ As String)
        Dim DplyStr As String = Str
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
        While stringSize.Width > StrSize
            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = DplyStr
        Else
            PrtStr = strNew
        End If
        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        If PlusYx = 0 Then
            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
        Else
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
        End If
        If strNew <> DplyStr And gk > 1 Then
            Dim str2linef As String = DplyStr.Substring(strNew.Length)
            DplyStr = str2linef
            PlusYx += 1
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            GoTo A
        Else
            Prt_Vr_DGV.Rows(i).Cells(6).Value = " "
        End If
        Return PlusYx
    End Function
    Private Sub PrClPrint_SM2(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                Dim pre_ As String = ""
                If x_3inSlipinNo = 1 Then pre_ = .Cells(0).Value.ToString & ". "
                PreCalStrWidth_NewSm2(pre_ & .Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
            End With
        Next
    End Sub
    Public Function PreCalStrWidth_NewSm2(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String, ByVal Uint_ As String)
        Dim DplyStr As String = Str
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
        While stringSize.Width > StrSize
            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = DplyStr
        Else
            PrtStr = strNew
        End If
        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        If PlusYx = 0 Then
            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
        Else
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
        End If
        If strNew <> DplyStr And gk > 1 Then
            Dim str2linef As String = DplyStr.Substring(strNew.Length)
            DplyStr = str2linef
            PlusYx += 1
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            GoTo A
        Else
            Prt_Vr_DGV.Rows(i).Cells(6).Value = " "
        End If
        '###########
        i = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(1).Value = Qt & " " & Uint_ & " x " & Prc
        Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(7).Value = "£"
        Return PlusYx
    End Function
    Private Sub A14Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 20
        Dim yy As Integer = 110
        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width '760
            Dim iHeight As Integer = A4img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 760 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 760
            End If
            If iHeight < 143 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 143
            End If
            e.Graphics.DrawImage(A4img_vr, 25, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 25, 185, 805 - Xx, 185)
            e.Graphics.DrawLine(Pens.Black, 25, 186, 805 - Xx, 186)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990, 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990, 70, Ft16b)
            'x_SAddress = "A4 Voucher တွင် မိမိဆိုင်၏လိပ်စာ ရှည်သည့်အခါ မဆံ့ဘူးဖြစ်နေပါသည်။နှစ်ကြောင်းလောက်ဖြစ်အောင် လုပ်ပေးစေချင်ပါတယ်ဆရာ ( မရဘူးဖြစ်နေတာဆရာ )"
            'MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990, 95, Ft14b)
            MeasureStringWidthMenuCustomCtr(e, x_SAddress & Fr_Ft, 750, 25, 105, Ft14b, 25)
            'MeasureStringWidthMenu
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990, 160, Ft11b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25, 235)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585, 195)
        e.Graphics.DrawString("Ph.", Ft11, Brushes.Black, 540, 235)
        e.Graphics.DrawLine(Pens.LightGray, 585, 250, 805 - Xx, 250)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft11, Brushes.Black, 585, 230)
        e.Graphics.DrawLine(Pens.LightGray, 85, 215, 270, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355, 215, 525, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585, 215, 805 - Xx, 215)
        '   e.Graphics.DrawLine(Pens.LightGray, 85, 250, 525, 250)
        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85, 195)
        'e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85, 230)

        If C_Address = "" Then
            e.Graphics.DrawLine(Pens.LightGray, 85, 250, 525, 250)
        Else
            MeasureStringWidthMenuCustom(e, C_Address & Fr_Ft, 440, 85, 218, Ft11, 20)
            e.Graphics.DrawLine(Pens.LightGray, 85, 238, 525, 238)
        End If

        e.Graphics.DrawLine(Pens.Black, 25, 260, 805 - Xx, 260)
        e.Graphics.DrawLine(Pens.Black, 25, 310, 805 - Xx, 310)

        e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1140 - yy)
        e.Graphics.FillRectangle(Brushes.LightGray, 25 + 1, 235 + 1 + 25, (805 - Xx) - 25 - 2, 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35, 270)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft11b, Brushes.Black, 728 - Xx, 270)
        If St_VrInDis = 0 Then
            e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 245, 270)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft11b, Brushes.Black, 485, 260)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 485, 285)
            e.Graphics.DrawString(Vr_Title_Unit, Ft11b, Brushes.Black, 525, 285)

            e.Graphics.DrawLine(Pens.Black, 480, 285, 580, 285)
            If StatusA5 = True Then
                e.Graphics.DrawLine(Pens.Black, 520, 285, 520, 990 - yy + UdLine6)
            Else
                e.Graphics.DrawLine(Pens.Black, 520, 285, 520, 1147 - yy)
            End If

            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 625 - Xx, 270)
            e.Graphics.DrawLine(Pens.Black, 580, 260, 580, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 700 - Xx, 260, 700 - Xx, 1140 - yy)
        Else
            e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 205, 270)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft11b, Brushes.Black, 422, 260)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 422, 285)
            e.Graphics.DrawString(Vr_Title_Unit, Ft11b, Brushes.Black, 462, 285)
            e.Graphics.DrawLine(Pens.Black, 420, 285, 515, 285)
            If StatusA5 = True Then
                e.Graphics.DrawLine(Pens.Black, 460, 285, 460, 990 - yy + UdLine6)
            Else
                e.Graphics.DrawLine(Pens.Black, 460, 285, 460, 1147 - yy)
            End If

            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 550 - Xx, 270)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft11b, Brushes.Black, 635 - Xx, 270)

            e.Graphics.DrawLine(Pens.Black, 420, 260, 420, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 605, 260, 605, 990 - yy + UdLine6)
            ''e.Graphics.DrawLine(Pens.Black, 715 - Xx, 260, 715 - Xx, 1140 - yy)
        End If
        Dim LastLine As Integer
        Dim DCount As Integer
        If StatusA5 = True Then
            LastLine = 990 - yy + UdLine6
            e.Graphics.DrawLine(Pens.Black, 25, 990 - yy + UdLine6, 805 - Xx, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 25, 260, 25, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 70, 260, 70, 990 - yy + UdLine6)
            Dim UnLbl As Integer = 0
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1140 - yy)
                If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 480, 1020 - yy, 805 - Xx, 1020 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 1050 - yy, 805 - Xx, 1050 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 1080 - yy, 805 - Xx, 1080 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 1110 - yy, 805 - Xx, 1110 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 1140 - yy, 805 - Xx, 1140 - yy)
            Else
                e.Graphics.DrawLine(Pens.Black, 695, 260, 695, 1140 - yy) 'new

                e.Graphics.DrawLine(Pens.Black, 515, 260, 515, 1140 - yy)
                If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 515, 1020 - yy, 805 - Xx, 1020 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 1050 - yy, 805 - Xx, 1050 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 1080 - yy, 805 - Xx, 1080 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 1110 - yy, 805 - Xx, 1110 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 1140 - yy, 805 - Xx, 1140 - yy)
                UnLbl = 35
            End If

            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & ", " & P_Dta_Qty & Fr_Ft, Ft11b, Brushes.Black, 25, 1000 - yy + UdLine6)
            MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 450, 25, 1030 - yy + UdLine6, Ft10b)

            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by____________________  Received by____________________" & Fr_Ft, Ft9b, Brushes.Black, 25, 1085 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_1, Ft11, Brushes.Black, 483 + UnLbl, 995 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_1, Ft11, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_1, Ft11) - 0), 995 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_2, Ft11, Brushes.Black, 483 + UnLbl, 1025 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_2, Ft11, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_2, Ft11) - 0), 1025 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft12b, Brushes.Black, 483 + UnLbl, 1050 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_5, Ft12b) + 0), 1050 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_6, Ft11, Brushes.Black, 483 + UnLbl, 1085 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_6, Ft11, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_6, Ft11) - 0), 1085 - yy + UdLine6)

            If UdLine6 = 0 Then
                If P_lbl_10 <> "" Then
                    e.Graphics.DrawString(P_lbl_10, Ft11, Brushes.Black, 483 + UnLbl, 1115 - yy)
                    e.Graphics.DrawString(P_Dta_10, Ft11, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_10, Ft11) - 0), 1115 - yy)
                Else
                    e.Graphics.DrawString(P_lbl_7, Ft11, Brushes.Black, 483 + UnLbl, 1115 - yy)
                    e.Graphics.DrawString(P_Dta_7, Ft11, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_7, Ft11) - 0), 1115 - yy)
                End If
            End If
            DCount = Prt_Vr_DGV.RowCount - 1
            e.Graphics.DrawString("End Page", Ft11, Brushes.Black, 405, 1167 - yy)
        Else
            LastLine = 1140 - yy + 7

            e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 25, 1147 - yy, 805 - Xx, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 25, 260, 25, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 70, 260, 70, 1147 - yy)
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 700 - Xx, 260, 700 - Xx, 1147 - yy)
                e.Graphics.DrawLine(Pens.Black, 580, 990 - yy, 580, 1147 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1147 - yy)
            Else
                e.Graphics.DrawLine(Pens.Black, 715 - Xx, 260, 715 - Xx, 1147 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 260, 515, 1147 - yy)
                e.Graphics.DrawLine(Pens.Black, 420, 990 - yy, 420, 1147 - yy)
                e.Graphics.DrawLine(Pens.Black, 605, 990 - yy, 605, 1147 - yy)
            End If
            e.Graphics.DrawString("Page " & (StatusA5Pn / (A4Line)) + 1, Ft11, Brushes.Black, 405, 1160 - yy + 7)
            If Prt_Vr_DGV.RowCount - 1 > A4Line Then
                DCount = StatusA5Pn + (A4Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If
        Dim Dhigh As Integer = 287
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 29
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft11, Brushes.Black, 35, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, Ft11, Brushes.Black, 75, Dhigh)
                If St_VrInDis = 0 Then
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 485, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft11, Brushes.Black, 522, Dhigh + 3)
                    e.Graphics.DrawString(S1, Ft11, Brushes.Black, (700 - Xx) - GetSize(e, S1, Ft11), Dhigh)
                Else
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 423, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft11, Brushes.Black, 462, Dhigh + 3)
                    e.Graphics.DrawString(S1, Ft11, Brushes.Black, (625 - Xx) - GetSize(e, S1, Ft11), Dhigh)
                    e.Graphics.DrawString(S2, Ft11, Brushes.Black, (715 - Xx) - GetSize(e, S2, Ft11), Dhigh)
                End If
                e.Graphics.DrawString(S3, Ft11, Brushes.Black, (806 - Xx) - GetSize(e, S3, Ft11) + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + 29, 805 + -Xx, Dhigh + 29)
                End If
            End If
        Next
        If (x_A5LineHide = 0) Then
            If ((LastLine - 29) - Dhigh) > 29 Then
                Dim nLCount As Integer = ((LastLine - 29) - Dhigh) / 29
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + (j * 29) + 29, 805 + -Xx, Dhigh + (j * 29) + 29)
                Next
            End If
        End If
        If P_Dta_8 <> "" And StatusA5 = True Then
            Dhigh += 29
            e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft11b, Brushes.Black, 75, Dhigh)
            e.Graphics.DrawString(P_Dta_8, Ft11b, Brushes.Black, (800 - Xx) - GetSize(e, P_Dta_8, Ft11), Dhigh)
        End If

    End Sub
    Private Sub A4SimplePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 20
        Dim yy As Integer = 110
        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width '760
            Dim iHeight As Integer = A4img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 760 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 760
            End If
            If iHeight < 143 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 143
            End If
            e.Graphics.DrawImage(A4img_vr, 25, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 25, 185, 805 - Xx, 185)
            e.Graphics.DrawLine(Pens.Black, 25, 186, 805 - Xx, 186)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990, 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990, 70, Ft16b)
            'x_SAddress = "A4 Voucher တွင် မိမိဆိုင်၏လိပ်စာ ရှည်သည့်အခါ မဆံ့ဘူးဖြစ်နေပါသည်။နှစ်ကြောင်းလောက်ဖြစ်အောင် လုပ်ပေးစေချင်ပါတယ်ဆရာ ( မရဘူးဖြစ်နေတာဆရာ )"
            'MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990, 95, Ft14b)
            MeasureStringWidthMenuCustomCtr(e, x_SAddress & Fr_Ft, 750, 25, 105, Ft14b, 25)
            'MeasureStringWidthMenu
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990, 160, Ft11b)
            'e.Graphics.DrawLine(Pens.Black, 25, 185, 805 - Xx, 185)
            'e.Graphics.DrawLine(Pens.Black, 25, 186, 805 - Xx, 186)
            'MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990, 20, Ft25b)
            'MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990, 80, Ft16b)
            'MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990, 115, Ft14b)
            'MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990, 150, Ft11b)
        End If
        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25, 235)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585, 195)

        e.Graphics.DrawString("Ph.", Ft11, Brushes.Black, 540, 235)
        e.Graphics.DrawLine(Pens.LightGray, 585, 250, 805 - Xx, 250)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft11, Brushes.Black, 585, 230)
        e.Graphics.DrawLine(Pens.LightGray, 85, 215, 270, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355, 215, 525, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585, 215, 805 - Xx, 215)
        'e.Graphics.DrawLine(Pens.LightGray, 85, 250, 525, 250)
        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85, 195)
        'e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85, 230)
        If C_Address = "" Then
            e.Graphics.DrawLine(Pens.LightGray, 85, 250, 525, 250)
        Else
            MeasureStringWidthMenuCustom(e, C_Address & Fr_Ft, 440, 85, 218, Ft11, 20)
            e.Graphics.DrawLine(Pens.LightGray, 85, 238, 525, 238)
        End If
        e.Graphics.DrawLine(Pens.Black, 25, 260, 805 - Xx, 260)
        e.Graphics.DrawLine(Pens.Black, 25, 310, 805 - Xx, 310)

        e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1110 - yy)
        e.Graphics.FillRectangle(Brushes.LightGray, 25 + 1, 235 + 1 + 25, (805 - Xx) - 25 - 2, 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35, 270)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft11b, Brushes.Black, 728 - Xx, 270)
        If St_VrInDis = 0 Then
            e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 245, 270)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft11b, Brushes.Black, 485, 260)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 485, 285)
            e.Graphics.DrawString(Vr_Title_Unit, Ft11b, Brushes.Black, 525, 285)
            '########
            e.Graphics.DrawLine(Pens.Black, 480, 285, 580, 285)
            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 625 - Xx, 270)
            e.Graphics.DrawLine(Pens.Black, 520, 285, 520, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 580, 260, 580, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 700 - Xx, 260, 700 - Xx, 1110 - yy)
        Else
            e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 205, 270)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft11b, Brushes.Black, 422, 260)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 422, 285)
            e.Graphics.DrawString(Vr_Title_Unit, Ft11b, Brushes.Black, 462, 285)
            e.Graphics.DrawLine(Pens.Black, 420, 285, 515, 285)

            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 550 - Xx, 270)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft11b, Brushes.Black, 635 - Xx, 270)

            e.Graphics.DrawLine(Pens.Black, 460, 285, 460, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 420, 260, 420, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 605, 260, 605, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 715 - Xx, 260, 715 - Xx, 1110 - yy)
        End If

        e.Graphics.DrawLine(Pens.Black, 25, 1110 - yy, 805 - Xx, 1110 - yy)
        e.Graphics.DrawLine(Pens.Black, 25, 260, 25, 1110 - yy)
        e.Graphics.DrawLine(Pens.Black, 70, 260, 70, 1110 - yy)
        ''e.Graphics.DrawLine(Pens.Black, 715 - Xx, 260, 715 - Xx, 1110 - yy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1110 - yy)

        Dim DCount As Integer
        If StatusA5 = True Then
            e.Graphics.DrawLine(Pens.Black, 715 - Xx, 1110 - yy, 715 - Xx, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 805 - Xx, 1110 - yy, 805 - Xx, 1140 - yy)
            Dim UnLbl As Integer = 0
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1140 - yy)
                e.Graphics.DrawLine(Pens.Black, 580, 260, 580, 1140 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 1140 - yy, 805 - Xx, 1140 - yy)
            Else
                e.Graphics.DrawLine(Pens.Black, 515, 260, 515, 1140 - yy)
                e.Graphics.DrawLine(Pens.Black, 715 - Xx, 1110 - yy, 715 - Xx, 1140 - yy)
                e.Graphics.DrawLine(Pens.Black, 515, 1140 - yy, 805 - Xx, 1140 - yy)
                UnLbl = 35
            End If
            MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 450, 25, 1115 - yy, Ft10b)
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft12b, Brushes.Black, 483 + UnLbl, 1110 - yy)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (806 - Xx) - (GetSize(e, P_Dta_5, Ft12b) + 0), 1110 - yy)
            DCount = Prt_Vr_DGV.RowCount - 1
            e.Graphics.DrawString("End Page", Ft11, Brushes.Black, 405, 1140 - yy)
        Else
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 580, 990 - yy, 580, 1110 - yy)
                e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1110 - yy)
            Else
                e.Graphics.DrawLine(Pens.Black, 515, 260, 515, 1110 - yy)
                e.Graphics.DrawLine(Pens.Black, 420, 990 - yy, 420, 1110 - yy)
                e.Graphics.DrawLine(Pens.Black, 605, 990 - yy, 605, 1110 - yy)
            End If
            e.Graphics.DrawString("Page " & (StatusA5Pn / (23)) + 1, Ft11, Brushes.Black, 405, 1140 - yy)
            If Prt_Vr_DGV.RowCount - 1 > 23 Then
                DCount = StatusA5Pn + (23)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If
        Dim Dhigh As Integer = 280
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 30
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft11, Brushes.Black, 35, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, Ft11, Brushes.Black, 75, Dhigh)
                If St_VrInDis = 0 Then
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 485, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft11, Brushes.Black, 522, Dhigh + 3)
                    e.Graphics.DrawString(S1, Ft11, Brushes.Black, (700 - Xx) - GetSize(e, S1, Ft11), Dhigh)
                Else
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 423, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft11, Brushes.Black, 462, Dhigh + 3)
                    e.Graphics.DrawString(S1, Ft11, Brushes.Black, (625 - Xx) - GetSize(e, S1, Ft11), Dhigh)
                    e.Graphics.DrawString(S2, Ft11, Brushes.Black, (715 - Xx) - GetSize(e, S2, Ft11), Dhigh)
                End If
                e.Graphics.DrawString(S3, Ft11, Brushes.Black, (806 - Xx) - GetSize(e, S3, Ft11) + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + 29, 805 + -Xx, Dhigh + 29)
                End If
            End If
        Next
        If x_A5LineHide = 0 Then
            If (((1110 - yy) - 30) - Dhigh) > 30 Then
                Dim nLCount As Integer = (((1110 - yy) - 30) - Dhigh) / 30
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + (j * 30) + 30, 805 + -Xx, Dhigh + (j * 30) + 30)
                Next
            End If
        End If
    End Sub
#Region "A5"
    Private Sub A5Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 96 + x_A5LeftMergin
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + x_A5LeftMergin
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 130 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 130
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft16b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)

        If C_Address = "" Then
            e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        Else
            MeasureStringWidthMenuCustom(e, C_Address & Fr_Ft, 280, 75 + Xx, 188, Ft9, 18)
            e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 206, 355 + Xx, 206)
        End If
        'e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)

        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 200 + Xx, 170)
        e.Graphics.DrawLine(Pens.LightGray, 220 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 220 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 190 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)


        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)

        If St_VrInDis = 0 Then
            e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 155 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft10b, Brushes.Black, 292 + Xx, 225)

            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft10b, Brushes.Black, 290 + Xx, 250)
            e.Graphics.DrawString(Vr_Title_Unit, Ft10b, Brushes.Black, 327 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 250, 375 + Xx, 250)
            If StatusA5 = True Then
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 250, 320 + Xx, 780)
                e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 630 + UdLine6)
                e.Graphics.DrawLine(Pens.Black, 465 + Xx, 225, 465 + Xx, 780)
            Else
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 250, 320 + Xx, 770)
                e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 770)
                e.Graphics.DrawLine(Pens.Black, 465 + Xx, 225, 465 + Xx, 770)
            End If

            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 400 + Xx, 235)
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 495 + Xx, 235)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 375 + Xx, 225, 375 + Xx, 630 + UdLine6)
        Else
            e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 135 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft10b, Brushes.Black, 272 + Xx, 225)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft10b, Brushes.Black, 270 + Xx, 250)
            e.Graphics.DrawString(Vr_Title_Unit, Ft10b, Brushes.Black, 305 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 270 + Xx, 250, 350 + Xx, 250)
            If StatusA5 = True Then
                e.Graphics.DrawLine(Pens.Black, 300 + Xx, 250, 300 + Xx, 630 + UdLine6)
                e.Graphics.DrawLine(Pens.Black, 487 + Xx, 225, 487 + Xx, 780)
                'e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, 780)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, 780)
            Else
                e.Graphics.DrawLine(Pens.Black, 300 + Xx, 250, 300 + Xx, 770)
                'e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, 770)
                e.Graphics.DrawLine(Pens.Black, 487 + Xx, 225, 487 + Xx, 770)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, 770)
            End If
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 360 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft10b, Brushes.Black, 420 + Xx, 235)
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 505 + Xx, 235)
            e.Graphics.DrawLine(Pens.Black, 270 + Xx, 225, 270 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, 630 + UdLine6)
        End If
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, 770)

        Dim DCount As Integer
        Dim LastLine As Integer
        If StatusA5 = True Then
            Dim UnLbl As Integer = 0
            If St_VrInDis = 0 Then
                If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 320 + Xx, 660, 565 + Xx, 660)
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 690, 565 + Xx, 690)
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 720, 565 + Xx, 720)
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 750, 565 + Xx, 750)
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 780, 565 + Xx, 780)
            Else
                'e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, 780)

                If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 350 + Xx, 660, 565 + Xx, 660)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 690, 565 + Xx, 690)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 720, 565 + Xx, 720)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 750, 565 + Xx, 750)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 780, 565 + Xx, 780)
                e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, 630 + UdLine6)
                UnLbl = 40
            End If
            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & ", " & P_Dta_Qty & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, 640 + UdLine6)
            If St_VrInDis = 0 Then
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + Xx, 670 + UdLine6, Ft9b)
            Else
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 310, 30 + Xx, 670 + UdLine6, Ft9b)
            End If

            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, 726 + UdLine6)
            e.Graphics.DrawString("End Page", Ft8, Brushes.Black, 35 + Xx, 785)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 630 + UdLine6, 565 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, 780)
            LastLine = 630 + UdLine6
            e.Graphics.DrawString(P_lbl_1, Ft10, Brushes.Black, 320 + Xx + UnLbl, 670 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_1, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_1, Ft10)) + Xx, 670 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_2, Ft10, Brushes.Black, 320 + Xx + UnLbl, 700 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_2, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_2, Ft10)) + Xx, 700 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_5, Ft10b, Brushes.Black, 320 + Xx + UnLbl, 726 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_5, Ft11b, Brushes.Black, (565) - (GetSize(e, P_Dta_5, Ft11b)) + Xx, 726 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_6, Ft10, Brushes.Black, 320 + Xx + UnLbl, 760 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_6, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_6, Ft10)) + Xx, 760 - 34 + UdLine6)

            If UdLine6 = 0 Then
                If P_Dta_10 <> "" Then
                    e.Graphics.DrawString(P_lbl_10, Ft10, Brushes.Black, 320 + Xx + UnLbl, 790 - 34)
                    e.Graphics.DrawString(P_Dta_10, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_10, Ft10)) + Xx, 790 - 34)
                Else
                    e.Graphics.DrawString(P_lbl_7, Ft10, Brushes.Black, 320 + Xx + UnLbl, 790 - 34)
                    e.Graphics.DrawString(P_Dta_7, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_7, Ft10)) + Xx, 790 - 34)
                End If
            End If

            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 375 + Xx, 620, 375 + Xx, 770)
            Else
                e.Graphics.DrawLine(Pens.Black, 270 + Xx, 620, 270 + Xx, 770)
                e.Graphics.DrawLine(Pens.Black, 420 + Xx, 620, 420 + Xx, 770)
            End If
            LastLine = 770
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 770, 565 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 770)

            e.Graphics.DrawString("Page " & (StatusA5Pn / A5Line) + 1, Ft8, Brushes.Black, 35 + Xx, 775)
            If Prt_Vr_DGV.RowCount - 1 > A5Line Then
                DCount = StatusA5Pn + (A5Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If

        Dim Dhigh As Integer = 250
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, Dhigh)
                If St_VrInDis = 0 Then
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 290 + Xx, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 322 + Xx, Dhigh)
                    e.Graphics.DrawString(S1, Ft10, Brushes.Black, (465 - GetSize(e, S1, Ft10)) + Xx, Dhigh)
                Else
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 272 + Xx, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 302 + Xx, Dhigh)
                    e.Graphics.DrawString(S1, Ft10, Brushes.Black, (420 - GetSize(e, S1, Ft10)) + Xx, Dhigh)
                    e.Graphics.DrawString(S2, Ft10, Brushes.Black, (488 - GetSize(e, S2, Ft10)) + Xx, Dhigh)
                End If
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (565) - GetSize(e, S3, Ft10) + Xx + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + 25, 565 + Xx, Dhigh + 25)
                End If
            End If
        Next
        If x_A5LineHide = 0 Then
            If ((LastLine - 25) - Dhigh) > 25 Then
                Dim nLCount As Integer = ((LastLine - 25) - Dhigh) / 25
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + (j * 25) + 25, 565 + Xx, Dhigh + (j * 25) + 25)
                Next
            End If
        End If

        If P_Dta_8 <> "" And StatusA5 = True Then
            Dhigh += 25
            e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft10b, Brushes.Black, 70 + Xx, Dhigh)
            e.Graphics.DrawString(P_Dta_8, Ft10b, Brushes.Black, (565) - GetSize(e, P_Dta_8, Ft10b) + Xx, Dhigh)
        End If
    End Sub
    Private Sub Inch4Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        'Dim Xx As Integer = 96
        'Dim Hildr As Integer = 96
        'If x_A5Middle = 0 Then
        '    Hildr = -55
        '    Xx = -20
        'End If
        Dim Xx As Integer = -10
        Dim Hildr As Integer = 0
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 150, 410 + Xx, 150)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 151, 410 + Xx, 151)
        MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 620 + Hildr, 45, Ft16b)
        MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 620 + Hildr, 80, Ft12b)
        MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 620 + Hildr, 105, Ft10b)
        MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 620 + Hildr, 130, Ft9b)
        'End If
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 20 + Xx, 155)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 80 + Xx, 153)
        e.Graphics.DrawLine(Pens.Black, 80 + Xx, 170, 220 + Xx, 170)

        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 230 + Xx, 155)
        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 265 + Xx, 153)
        e.Graphics.DrawLine(Pens.Black, 265 + Xx, 170, 410 + Xx, 170)

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 20 + Xx, 180)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 80 + Xx, 178)
        e.Graphics.DrawLine(Pens.Black, 80 + Xx, 195, 220 + Xx, 195)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 230 + Xx, 180)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 265 + Xx, 178)
        e.Graphics.DrawLine(Pens.Black, 265 + Xx, 195, 410 + Xx, 195)

        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 20 + Xx, 205)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 65 + Xx, 203)
        e.Graphics.DrawLine(Pens.Black, 65 + Xx, 220, 410 + Xx, 220)

        '########################

        e.Graphics.FillRectangle(Brushes.DarkGray, 20 + Xx, 225 + 1, 390, 25 - 2)

        e.Graphics.DrawString(vr_Title_No, Ft9b, Brushes.Black, 20 + Xx, 230)
        e.Graphics.DrawString(Vr_Title_Description, Ft9b, Brushes.Black, 70 + Xx, 230)
        e.Graphics.DrawString(Vr_Title_Qty_A5, Ft9b, Brushes.Black, 210 + Xx, 230)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 225, 410 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 250, 410 + Xx, 250)

        e.Graphics.DrawString(Vr_Title_Price, Ft9b, Brushes.Black, 260 + Xx, 230)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft9b, Brushes.Black, 350 + Xx, 230)


        Dim DCount As Integer
        'Dim LastLine As Integer
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            If Prt_Vr_DGV.RowCount - 1 > Inch4Line Then 'A5Line Then
                DCount = StatusA5Pn + Inch4Line '' (A5Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If

        Dim Dhigh As Integer = 225
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 25 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 52 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 200 + Xx, Dhigh)
                'e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 322 + Xx, Dhigh)
                e.Graphics.DrawString(S1, Ft10, Brushes.Black, (330 - GetSize(e, S1, Ft10)) + Xx, Dhigh)
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (410) - GetSize(e, S3, Ft10) + Xx + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Black, 20 + Xx, Dhigh + 25, 410 + Xx, Dhigh + 25)
                End If
            End If
        Next
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 225, 20 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 50 + Xx, 225, 50 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 200 + Xx, 225, 200 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 250 + Xx, 225, 250 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 330 + Xx, 225, 330 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 410 + Xx, 225, 410 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, Dhigh + 25, 410 + Xx, Dhigh + 25)
        '#########################
        If StatusA5 = True Then
            Dhigh = Dhigh + 25
            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & ", " & P_Dta_Qty & Fr_Ft, Ft9b, Brushes.Black, 20 + Xx, Dhigh)
            MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 230, 20 + Xx, Dhigh + 25, Ft9)
            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by_____  Received by_____" & Fr_Ft, Ft8, Brushes.Black, 20 + Xx, Dhigh + 75)
            e.Graphics.DrawString("End Page", Ft8, Brushes.Black, 20 + Xx, Dhigh + 100)

            e.Graphics.DrawString(P_lbl_1, Ft10, Brushes.Black, 252 + Xx, Dhigh + 30 - 25)
            e.Graphics.DrawString(P_Dta_1, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_1, Ft10)) + Xx, Dhigh + 30 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 30, 410 + Xx, Dhigh + 30)

            e.Graphics.DrawString(P_lbl_2, Ft10, Brushes.Black, 252 + Xx, Dhigh + 60 - 25)
            e.Graphics.DrawString(P_Dta_2, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_2, Ft10)) + Xx, Dhigh + 60 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 60, 410 + Xx, Dhigh + 60)

            e.Graphics.DrawString(P_lbl_5, Ft10, Brushes.Black, 252 + Xx, Dhigh + 90 - 25)
            e.Graphics.DrawString(P_Dta_5, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_5, Ft10)) + Xx, Dhigh + 90 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 90, 410 + Xx, Dhigh + 90)

            e.Graphics.DrawString(P_lbl_6, Ft10, Brushes.Black, 252 + Xx, Dhigh + 120 - 25)
            e.Graphics.DrawString(P_Dta_6, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_6, Ft10)) + Xx, Dhigh + 120 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 120, 410 + Xx, Dhigh + 120)

            e.Graphics.DrawString(P_lbl_10, Ft10, Brushes.Black, 252 + Xx, Dhigh + 150 - 25)
            e.Graphics.DrawString(P_Dta_10, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_10, Ft10)) + Xx, Dhigh + 150 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 150, 410 + Xx, Dhigh + 150)

            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh, 250 + Xx, Dhigh + 150)
            e.Graphics.DrawLine(Pens.Black, 330 + Xx, Dhigh, 330 + Xx, Dhigh + 150)
            e.Graphics.DrawLine(Pens.Black, 410 + Xx, Dhigh, 410 + Xx, Dhigh + 150)
        Else
            e.Graphics.DrawString("Page " & (StatusA5Pn / Inch4Line) + 1, Ft8, Brushes.Black, 20 + Xx, Dhigh + 50)
        End If

    End Sub
    Private Sub A5_SimplePrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 96 + (x_A5LeftMergin)
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + (x_A5LeftMergin)
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 130 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 130
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft16b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If
        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        'e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)
        If C_Address = "" Then
            e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        Else
            MeasureStringWidthMenuCustom(e, C_Address & Fr_Ft, 280, 75 + Xx, 188, Ft9, 18)
            e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 206, 355 + Xx, 206)
        End If
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 200 + Xx, 170)
        e.Graphics.DrawLine(Pens.LightGray, 220 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 220 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 190 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)

        'e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)

        If St_VrInDis = 0 Then
            e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 155 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft10b, Brushes.Black, 292 + Xx, 225)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft10b, Brushes.Black, 290 + Xx, 250)
            e.Graphics.DrawString(Vr_Title_Unit, Ft10b, Brushes.Black, 327 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 250, 375 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 250, 320 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 465 + Xx, 225, 465 + Xx, 750)
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 400 + Xx, 235)
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 495 + Xx, 235)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 375 + Xx, 225, 375 + Xx, 750)
        Else
            e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 135 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Qty_A4, Ft10b, Brushes.Black, 272 + Xx, 225)
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft10b, Brushes.Black, 270 + Xx, 250)
            e.Graphics.DrawString(Vr_Title_Unit, Ft10b, Brushes.Black, 305 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 270 + Xx, 250, 350 + Xx, 250)
            e.Graphics.DrawLine(Pens.Black, 300 + Xx, 250, 300 + Xx, 750)
            'e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 487 + Xx, 225, 487 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, 750)
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 360 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft10b, Brushes.Black, 420 + Xx, 235)
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 505 + Xx, 235)
            e.Graphics.DrawLine(Pens.Black, 270 + Xx, 225, 270 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, 750)
        End If
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, 750)

        Dim DCount As Integer
        If StatusA5 = True Then
            Dim UnLbl As Integer = 0
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 780, 565 + Xx, 780)
                e.Graphics.DrawLine(Pens.Black, 320 + Xx, 750, 320 + Xx, 780)
            Else
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 780, 565 + Xx, 780)
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 750, 350 + Xx, 780)
                UnLbl = 40
            End If
            If St_VrInDis = 0 Then
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + Xx, 755, Ft8b)
                e.Graphics.DrawLine(Pens.Black, 465 + Xx, 750, 465 + Xx, 780)
            Else
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 310, 30 + Xx, 755, Ft8b)
                e.Graphics.DrawLine(Pens.Black, 487 + Xx, 750, 487 + Xx, 780)
            End If
            e.Graphics.DrawString("End Page", Ft8, Brushes.Black, 35 + Xx, 780)

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 750, 565 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 750, 565 + Xx, 780)
            'e.Graphics.DrawLine(Pens.Black, 490 + Xx, 750, 490 + Xx, 780)

            e.Graphics.DrawString(P_lbl_5, Ft11b, Brushes.Black, 320 + Xx + UnLbl, 755)
            e.Graphics.DrawString(P_Dta_5, Ft11b, Brushes.Black, (565) - (GetSize(e, P_Dta_5, Ft11b)) + Xx, 755)

            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            If St_VrInDis = 0 Then
                e.Graphics.DrawLine(Pens.Black, 375 + Xx, 620, 375 + Xx, 750)
            Else
                e.Graphics.DrawLine(Pens.Black, 270 + Xx, 620, 270 + Xx, 750)
                e.Graphics.DrawLine(Pens.Black, 420 + Xx, 620, 420 + Xx, 750)
            End If

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 750, 565 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 750)

            e.Graphics.DrawString("Page " & (StatusA5Pn / 19) + 1, Ft8, Brushes.Black, 35 + Xx, 775)
            If Prt_Vr_DGV.RowCount - 1 > 19 Then
                DCount = StatusA5Pn + (19)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If

        Dim Dhigh As Integer = 250
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, Dhigh)
                If St_VrInDis = 0 Then
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 290 + Xx, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 322 + Xx, Dhigh)
                    e.Graphics.DrawString(S1, Ft10, Brushes.Black, (465 - GetSize(e, S1, Ft10b)) + Xx, Dhigh)
                Else
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 272 + Xx, Dhigh)
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 302 + Xx, Dhigh)
                    e.Graphics.DrawString(S1, Ft10, Brushes.Black, (420 - GetSize(e, S1, Ft10b)) + Xx, Dhigh)
                    e.Graphics.DrawString(S2, Ft10, Brushes.Black, (490 - GetSize(e, S2, Ft10b)) + Xx, Dhigh)
                End If
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (565) - GetSize(e, S3, Ft10b) + Xx + 3, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + 25, 565 + Xx, Dhigh + 25)
                End If
            End If
        Next
        If x_A5LineHide = 0 Then
            If ((740 - 25) - Dhigh) > 25 Then
                Dim nLCount As Integer = ((740 - 25) - Dhigh) / 25
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + (j * 25) + 25, 565 + Xx, Dhigh + (j * 25) + 25)
                Next
            End If
        End If
    End Sub
#End Region
    Private Sub Inc3Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 85, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 165, 10, DWidth, DHeight)
            End Select
            yy = 100
        End If

        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 35 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 293, Yxis, Ft14b, 35)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft14b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 35
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 293, Yxis, Ft10b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft10b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 293, Yxis, Ft9, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft9, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SPhNo <> "" Then
            MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 293, Yxis, Ft9)
            Yxis += 30
        End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 293, Yxis, Ft8)
            Yxis += 25
        End If
        e.Graphics.DrawString(Vr_Banner_Vr, Ft8, Brushes.Black, 2, Yxis)
        e.Graphics.DrawString(V_VrNo, Ft8, Brushes.Black, 65, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date, Ft8, Brushes.Black, 2, Yxis)
        e.Graphics.DrawString(V_DTime, Ft8, Brushes.Black, 65, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
            e.Graphics.DrawString(C_Name & Fr_Ft, Ft8, Brushes.Black, 65, Yxis)
        End If

        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & "        " & C_Address & Fr_Ft, 270, 2, Yxis, Ft8)
        End If

        If C_Ph <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Ph. No. " & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
            e.Graphics.DrawString(C_Ph & Fr_Ft, Ft8, Brushes.Black, 65, Yxis)
        End If

        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Cashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        e.Graphics.DrawString(V_Chashier & Fr_Ft, Ft8, Brushes.Black, 65, Yxis)
        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If x_CrPrintStyle = "Normal" Then
            Yxis += 30
            e.Graphics.DrawString(Vr_Titlte_Slip, Ft8b, Brushes.Black, 0, Yxis - 25)
            e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        End If
        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            Dim Price As String = Prt_Vr_DGV.Rows(i).Cells(3).Value
            Dim Amount As String = Prt_Vr_DGV.Rows(i).Cells(4).Value
            If x_CrPrintStyle <> "Simple 2" Then
                MeasureStringWidth(e, Prt_Vr_DGV.Rows(i).Cells(2).Value & " " & Prt_Vr_DGV.Rows(i).Cells(7).Value & Fr_Ft, 55, 137, Yxis, Ft8b)
                e.Graphics.DrawString(Price, Ft8, Brushes.Black, (265) - (GetSize(e, Price, Ft8) + 45), Yxis)
            End If
            e.Graphics.DrawString(Amount, Ft8b, Brushes.Black, (270) - GetSize(e, Amount, Ft8b), Yxis)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft, Ft8, Brushes.Black, 1, Yxis)
            Yxis += 25
            If Prt_Vr_DGV.Rows(i).Cells(7).Value.ToString = "£" Then Yxis += 5
        Next
        Yxis += 5
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If StatusA5 = True Then
            Yxis += 10
            If x_CrPrintStyle = "Normal" Then
                e.Graphics.DrawString(P_lbl_1 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                e.Graphics.DrawString(P_Dta_1, Ft8, Brushes.Black, (270) - GetSize(e, P_Dta_1, Ft8), Yxis)
                Yxis += 22
                e.Graphics.DrawString(P_lbl_2 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                e.Graphics.DrawString(P_Dta_2, Ft8, Brushes.Black, (270) - GetSize(e, P_Dta_2, Ft8), Yxis)

                If P_Dta_8 <> "" Then
                    Yxis += 22
                    e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
                    e.Graphics.DrawString(P_Dta_8, Ft8b, Brushes.Black, (270) - GetSize(e, P_Dta_8, Ft8b), Yxis)
                End If
                Yxis += 22
            End If

            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft12b, Brushes.Black, 90, Yxis)
            e.Graphics.DrawString(P_Dta_5, Ft14b, Brushes.Black, (270) - GetSize(e, P_Dta_5, Ft14b), Yxis)
            If x_CrPrintStyle = "Normal" Then
                Yxis += 27
                e.Graphics.DrawString(P_lbl_6 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                e.Graphics.DrawString(P_Dta_6, Ft8, Brushes.Black, (270) - GetSize(e, P_Dta_6, Ft8), Yxis)

                If P_lbl_7 <> "" Then
                    Yxis += 22
                    e.Graphics.DrawString(P_lbl_7 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                    e.Graphics.DrawString(P_Dta_7, Ft8, Brushes.Black, (270) - GetSize(e, P_Dta_7, Ft8), Yxis)
                Else
                    If P_Dta_10 <> "" Then
                        Yxis += 22
                        e.Graphics.DrawString(P_lbl_10 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                        e.Graphics.DrawString(P_Dta_10, Ft8, Brushes.Black, (270) - GetSize(e, P_Dta_10, Ft8), Yxis)
                    End If
                End If
                Yxis += 22
            Else
                Yxis += 35
            End If

            Yxis += 20 * MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 0, Yxis, Ft8)
            Yxis += 30
            Yxis += 20 * MeasureStringWidthMenu(e, x_VrIn3inRemarkStr & Fr_Ft, 280, 0, Yxis, Ft8)
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 90, Yxis)
        End If

    End Sub
    Private Sub Inc2Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 40, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 80, 10, DWidth, DHeight)
            End Select
            yy = 100
        End If

        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 33 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 220, Yxis, Ft12b, 33)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft12b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 33
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 220, Yxis, Ft9b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft9b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 220, Yxis, Ft8, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft8, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SPhNo <> "" Then
            MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 30
        End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 25
        End If
        e.Graphics.DrawString(Vr_Banner_Vr & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & C_Address & Fr_Ft, 210, 2, Yxis, Ft8)
        End If

        If C_Ph <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Ph. No. " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Cashier & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If x_CrPrintStyle = "Normal" Then
            Yxis += 30
            e.Graphics.DrawString(Vr_Titlte_Slip2, Ft8b, Brushes.Black, 0, Yxis - 25)
            e.Graphics.DrawLine(Pens.Black, 0, Yxis, 200, Yxis)
        End If

        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            Dim Amount As String = Prt_Vr_DGV.Rows(i).Cells(4).Value
            If x_CrPrintStyle <> "Simple 2" Then
                MeasureStringWidth(e, Prt_Vr_DGV.Rows(i).Cells(2).Value & " " & Prt_Vr_DGV.Rows(i).Cells(7).Value & Fr_Ft, 55, 105, Yxis, Ft8b)
            End If
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft, Ft8, Brushes.Black, 1, Yxis)
            e.Graphics.DrawString(Amount, Ft8b, Brushes.Black, (190) - GetSize(e, Amount, Ft8b), Yxis)
            Yxis += 25
            If Prt_Vr_DGV.Rows(i).Cells(7).Value.ToString = "£" Then Yxis += 5
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 220, Yxis)
        If StatusA5 = True Then
            Yxis += 10
            If x_CrPrintStyle = "Normal" Then
                e.Graphics.DrawString(P_lbl_1 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                e.Graphics.DrawString(P_Dta_1, Ft8, Brushes.Black, (190) - GetSize(e, P_Dta_1, Ft8), Yxis)
                Yxis += 22
                e.Graphics.DrawString(P_lbl_2 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                e.Graphics.DrawString(P_Dta_2, Ft8, Brushes.Black, (190) - GetSize(e, P_Dta_2, Ft8), Yxis)

                If P_Dta_8 <> "" Then
                    Yxis += 22
                    e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft8b, Brushes.Black, 45, Yxis)
                    e.Graphics.DrawString(P_Dta_8, Ft8b, Brushes.Black, (190) - GetSize(e, P_Dta_8, Ft8b), Yxis)
                End If
                Yxis += 22
            End If

            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft9b, Brushes.Black, 45, Yxis)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (190) - GetSize(e, P_Dta_5, Ft12b), Yxis)
            If x_CrPrintStyle = "Normal" Then
                Yxis += 26
                e.Graphics.DrawString(P_lbl_6 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                e.Graphics.DrawString(P_Dta_6, Ft8, Brushes.Black, (190) - GetSize(e, P_Dta_6, Ft8), Yxis)

                If P_lbl_7 <> "" Then
                    Yxis += 22
                    e.Graphics.DrawString(P_lbl_7 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                    e.Graphics.DrawString(P_Dta_7, Ft8, Brushes.Black, (190) - GetSize(e, P_Dta_7, Ft8), Yxis)
                Else
                    If P_Dta_10 <> "" Then
                        Yxis += 22
                        e.Graphics.DrawString(P_lbl_10 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                        e.Graphics.DrawString(P_Dta_10, Ft8, Brushes.Black, (190) - GetSize(e, P_Dta_10, Ft8), Yxis)
                    End If
                End If
                Yxis += 25
            Else
                Yxis += 40
            End If

            Yxis += 20 * MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 220, 0, Yxis, Ft8)
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 40, Yxis)
        End If

    End Sub
    Public Sub MeasureStringWidthCentA5(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        Dim xx As Integer = (((StrSize) - (stringSize.Width)) / 2) - 100
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2)
    End Sub
    Public Sub MeasureStringWidth(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2)
    End Sub
    Public Function MeasureStringWidthMenu(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font) As Integer
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        If gk = 1 Then
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2 + (25 * PlusYx))
        Else
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, x1, x2 + (25 * PlusYx))
        End If
        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function
    Public Function MeasureStringWidthMenuCustom(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font, ByVal lineSpl As Integer) As Integer
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        If gk = 1 Then
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2 + (lineSpl * PlusYx))
        Else
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, x1, x2 + (lineSpl * PlusYx))
        End If

        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function
    Public Function MeasureStringWidthMenuCustomCtr(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font, ByVal lineSpl As Integer) As Integer
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        If gk = 1 Then
            Dim xx As Integer = (((StrSize) - (stringSize.Width)) / 2)
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx + x1, x2 + (lineSpl * PlusYx))
            'e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2 + (lineSpl * PlusYx))
        Else
            Dim xx As Integer = (((StrSize) - (stringSize.Width)) / 2)
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, xx + x1, x2 + (lineSpl * PlusYx))
            'e.Graphics.DrawString(strNew, stringFont, Brushes.Black, x1, x2 + (lineSpl * PlusYx))
        End If

        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function
    Public Function MeasureStringWidthCentMultiLine(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font, ByVal yHeight As Integer) As Integer
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        If gk = 1 Then
            Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2 + (yHeight * PlusYx))
        Else
            Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, xx, x2 + (yHeight * PlusYx))
        End If
        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function

    Public Sub MeasureStringWidthCent(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2)
    End Sub

    Public Function GetSize(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal Ft As Font) As Double
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, Ft, stringWidth)
        Return stringSize.Width
    End Function

    Private Sub A4_AndroidPrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 20
        Dim yy As Integer = 110
        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width '760
            Dim iHeight As Integer = A4img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 760 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 760
            End If
            If iHeight < 143 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 143
            End If
            e.Graphics.DrawImage(A4img_vr, 25, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 25, 185, 805 - Xx, 185)
            e.Graphics.DrawLine(Pens.Black, 25, 186, 805 - Xx, 186)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990, 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990, 80, Ft16b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990, 115, Ft14b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990, 150, Ft11b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25, 235)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585, 195)
        e.Graphics.DrawString("Ph.", Ft11, Brushes.Black, 540, 235)
        e.Graphics.DrawLine(Pens.LightGray, 585, 250, 805 - Xx, 250)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft11, Brushes.Black, 585, 230)
        e.Graphics.DrawLine(Pens.LightGray, 85, 215, 270, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355, 215, 525, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585, 215, 805 - Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 85, 250, 525, 250)
        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85, 195)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85, 230)

        e.Graphics.DrawLine(Pens.Black, 25, 260, 805 - Xx, 260)
        e.Graphics.DrawLine(Pens.Black, 25, 310, 805 - Xx, 310)

        e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1140 - yy)
        e.Graphics.FillRectangle(Brushes.LightGray, 25 + 1, 235 + 1 + 25, (805 - Xx) - 25 - 2, 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35, 270)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft11b, Brushes.Black, 728 - Xx, 270)

        e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 245, 270)
        e.Graphics.DrawString(Vr_Title_Qty_A4, Ft11b, Brushes.Black, 485, 260)
        e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 485, 285)
        e.Graphics.DrawString(Vr_Title_Unit, Ft11b, Brushes.Black, 525, 285)

        e.Graphics.DrawLine(Pens.Black, 480, 285, 580, 285)
        If StatusA5 = True Then
            e.Graphics.DrawLine(Pens.Black, 520, 285, 520, 990 - yy + UdLine6)
        Else
            e.Graphics.DrawLine(Pens.Black, 520, 285, 520, 1147 - yy)
        End If
        e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 625 - Xx, 270)
        e.Graphics.DrawLine(Pens.Black, 580, 260, 580, 990 - yy + UdLine6)
        e.Graphics.DrawLine(Pens.Black, 700 - Xx, 260, 700 - Xx, 1140 - yy)

        Dim LastLine As Integer
        Dim DCount As Integer
        If StatusA5 = True Then
            LastLine = 990 - yy + UdLine6
            e.Graphics.DrawLine(Pens.Black, 25, 990 - yy + UdLine6, 805 - Xx, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 25, 260, 25, 990 - yy + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 70, 260, 70, 990 - yy + UdLine6)

            e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1140 - yy)
            If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 480, 1020 - yy, 805 - Xx, 1020 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1050 - yy, 805 - Xx, 1050 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1080 - yy, 805 - Xx, 1080 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1110 - yy, 805 - Xx, 1110 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1140 - yy, 805 - Xx, 1140 - yy)

            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & ", " & P_Dta_Qty & Fr_Ft, Ft11b, Brushes.Black, 25, 1000 - yy + UdLine6)
            MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 450, 25, 1030 - yy + UdLine6, Ft10b)

            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by____________________  Received by____________________" & Fr_Ft, Ft9b, Brushes.Black, 25, 1085 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_1, Ft11, Brushes.Black, 483, 995 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_1, Ft11, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_1, Ft11) - 0), 995 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_2, Ft11, Brushes.Black, 483, 1025 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_2, Ft11, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_2, Ft11) - 0), 1025 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft12b, Brushes.Black, 483, 1050 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_5, Ft12b) + 0), 1050 - yy + UdLine6)

            e.Graphics.DrawString(P_lbl_6, Ft11, Brushes.Black, 483, 1085 - yy + UdLine6)
            e.Graphics.DrawString(P_Dta_6, Ft11, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_6, Ft11) - 0), 1085 - yy + UdLine6)
            'If UdLine6 = 0 Then
            '    If P_lbl_10 <> "" Then
            '        e.Graphics.DrawString(P_lbl_10, Ft11, Brushes.Black, 483, 1115 - yy)
            '        e.Graphics.DrawString(P_Dta_10, Ft11, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_10, Ft11) - 0), 1115 - yy)
            '    Else
            e.Graphics.DrawString(P_lbl_7, Ft11, Brushes.Black, 483, 1115 - yy)
            e.Graphics.DrawString(P_Dta_7, Ft11, Brushes.Black, (800 - Xx) - (GetSize(e, P_Dta_7, Ft11) - 0), 1115 - yy)
            '    End If
            'End If
            DCount = Prt_Vr_DGV.RowCount - 1
            e.Graphics.DrawString("End Page", Ft11, Brushes.Black, 405, 1167 - yy)
        Else
            LastLine = 1140 - yy + 7
            e.Graphics.DrawLine(Pens.Black, 700 - Xx, 260, 700 - Xx, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 805 - Xx, 260, 805 - Xx, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 25, 1147 - yy, 805 - Xx, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 25, 260, 25, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 70, 260, 70, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 580, 990 - yy, 580, 1147 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 260, 480, 1147 - yy)

            e.Graphics.DrawString("Page " & (StatusA5Pn / (A4Line)) + 1, Ft11, Brushes.Black, 405, 1160 - yy + 7)
            If Prt_Vr_DGV.RowCount - 1 > A4Line Then
                DCount = StatusA5Pn + (A4Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If
        Dim Dhigh As Integer = 287
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 29
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft11, Brushes.Black, 35, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, Ft11, Brushes.Black, 75, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 485, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft11, Brushes.Black, 522, Dhigh + 3)
                e.Graphics.DrawString(S1, Ft11, Brushes.Black, (700 - Xx) - GetSize(e, S1, Ft11), Dhigh)
                e.Graphics.DrawString(S3, Ft11, Brushes.Black, (800 - Xx) - GetSize(e, S3, Ft11) + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + 29, 805 + -Xx, Dhigh + 29)
                End If
            End If
        Next
        If x_A5LineHide = 0 Then
            If ((LastLine - 29) - Dhigh) > 29 Then
                Dim nLCount As Integer = ((LastLine - 29) - Dhigh) / 29
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 25, Dhigh + (j * 29) + 29, 805 + -Xx, Dhigh + (j * 29) + 29)
                Next
            End If
        End If
        If P_Dta_8 <> "" And StatusA5 = True Then
            Dhigh += 29
            e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft11b, Brushes.Black, 75, Dhigh)
            e.Graphics.DrawString(P_Dta_8, Ft11b, Brushes.Black, (800 - Xx) - GetSize(e, P_Dta_8, Ft11), Dhigh)
        End If
    End Sub
    Private Sub A5AndroidPrint(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 96
        Dim Hildr As Integer = 96
        If x_A5Middle = 0 Then
            Hildr = -55
            Xx = -20
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 130 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 130
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft16b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 200 + Xx, 170)
        e.Graphics.DrawLine(Pens.LightGray, 220 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 220 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 190 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)


        e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 155 + Xx, 235)
        e.Graphics.DrawString(Vr_Title_Qty_A4, Ft10b, Brushes.Black, 292 + Xx, 225)

        e.Graphics.DrawString(Vr_Title_Qty_A5, Ft10b, Brushes.Black, 290 + Xx, 250)
        e.Graphics.DrawString(Vr_Title_Unit, Ft10b, Brushes.Black, 327 + Xx, 250)
        e.Graphics.DrawLine(Pens.Black, 290 + Xx, 250, 375 + Xx, 250)
        If StatusA5 = True Then
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 250, 320 + Xx, 780)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 465 + Xx, 225, 465 + Xx, 780)
        Else
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 250, 320 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 465 + Xx, 225, 465 + Xx, 770)
        End If

        e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 400 + Xx, 235)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 495 + Xx, 235)
        e.Graphics.DrawLine(Pens.Black, 290 + Xx, 225, 290 + Xx, 630 + UdLine6)
        e.Graphics.DrawLine(Pens.Black, 375 + Xx, 225, 375 + Xx, 630 + UdLine6)

        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, 770)

        Dim DCount As Integer
        Dim LastLine As Integer
        If StatusA5 = True Then

            If UdLine6 = 0 Then e.Graphics.DrawLine(Pens.Black, 320 + Xx, 660, 565 + Xx, 660)
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 690, 565 + Xx, 690)
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 720, 565 + Xx, 720)
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 750, 565 + Xx, 750)
            e.Graphics.DrawLine(Pens.Black, 320 + Xx, 780, 565 + Xx, 780)

            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & ", " & P_Dta_Qty & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, 640 + UdLine6)
            If St_VrInDis = 0 Then
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + Xx, 670 + UdLine6, Ft9b)
            Else
                MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 310, 30 + Xx, 670 + UdLine6, Ft9b)
            End If

            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, 726 + UdLine6)
            e.Graphics.DrawString("End Page", Ft8, Brushes.Black, 35 + Xx, 785)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 630 + UdLine6, 565 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 630 + UdLine6)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, 780)
            LastLine = 630 + UdLine6
            e.Graphics.DrawString(P_lbl_1, Ft10, Brushes.Black, 320 + Xx, 670 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_1, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_1, Ft10)) + Xx, 670 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_2, Ft10, Brushes.Black, 320 + Xx, 700 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_2, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_2, Ft10)) + Xx, 700 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_5, Ft10b, Brushes.Black, 320 + Xx, 726 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_5, Ft11b, Brushes.Black, (565) - (GetSize(e, P_Dta_5, Ft11b)) + Xx, 726 - 34 + UdLine6)

            e.Graphics.DrawString(P_lbl_6, Ft10, Brushes.Black, 320 + Xx, 760 - 34 + UdLine6)
            e.Graphics.DrawString(P_Dta_6, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_6, Ft10)) + Xx, 760 - 34 + UdLine6)

            'If UdLine6 = 0 Then
            '    If P_Dta_10 <> "" Then
            '        e.Graphics.DrawString(P_lbl_10, Ft10, Brushes.Black, 320 + Xx + UnLbl, 790 - 34)
            '        e.Graphics.DrawString(P_Dta_10, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_10, Ft10)) + Xx, 790 - 34)
            '    Else
            e.Graphics.DrawString(P_lbl_7, Ft10, Brushes.Black, 320 + Xx, 790 - 34)
            e.Graphics.DrawString(P_Dta_7, Ft10, Brushes.Black, (565) - (GetSize(e, P_Dta_7, Ft10)) + Xx, 790 - 34)
            '    End If
            'End If

            DCount = Prt_Vr_DGV.RowCount - 1
        Else

            e.Graphics.DrawLine(Pens.Black, 375 + Xx, 620, 375 + Xx, 770)
            LastLine = 770
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 770, 565 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, 770)

            e.Graphics.DrawString("Page " & (StatusA5Pn / A5Line) + 1, Ft8, Brushes.Black, 35 + Xx, 775)
            If Prt_Vr_DGV.RowCount - 1 > A5Line Then
                DCount = StatusA5Pn + (A5Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If

        Dim Dhigh As Integer = 250
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 290 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 322 + Xx, Dhigh)
                e.Graphics.DrawString(S1, Ft10, Brushes.Black, (465 - GetSize(e, S1, Ft10)) + Xx, Dhigh)
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (565) - GetSize(e, S3, Ft10) + Xx + 0, Dhigh)
                If i <> DCount And x_A5LineHide = 0 Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + 25, 565 + Xx, Dhigh + 25)
                End If
            End If
        Next
        If x_A5LineHide = 0 Then
            If ((LastLine - 25) - Dhigh) > 25 Then
                Dim nLCount As Integer = ((LastLine - 25) - Dhigh) / 25
                For j As Integer = 0 To nLCount - 1
                    e.Graphics.DrawLine(Pens.Gray, 30 + Xx, Dhigh + (j * 25) + 25, 565 + Xx, Dhigh + (j * 25) + 25)
                Next
            End If
        End If
        If P_Dta_8 <> "" And StatusA5 = True Then
            Dhigh += 25
            e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft10b, Brushes.Black, 70 + Xx, Dhigh)
            e.Graphics.DrawString(P_Dta_8, Ft10b, Brushes.Black, (565) - GetSize(e, P_Dta_8, Ft10b) + Xx, Dhigh)
        End If
    End Sub

End Module
