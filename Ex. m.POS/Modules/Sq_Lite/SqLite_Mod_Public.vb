Imports System.Data.SQLite
Imports System.IO


Module SqLite_Mod_Public
    Public Sub Chk_SqliteDb()
        If Chk_Db_Off("SELECT  AID FROM TblErrLog Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblErrLog (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  AID FROM TblTopup Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblTopup " + "(AID INTEGER,IDate TEXT,InAmt float,OutAmt float,AccNo nvarchar(50),Remark TEXT,Abt TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblSOpening Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblSOpening (AID INTEGER,IDate TEXT,StName TEXT,Qty float,Amt float,Store TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblOffSale Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblOffSale (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID, SName, Qty, Price, Store, rKey From TblPurchasePrice
        If Chk_Db_Off("SELECT  AID FROM TblPurchasePrice Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblPurchasePrice (AID INTEGER,SName TEXT,Qty Float,Price Float,Store TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblServices Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblServices (AID INTEGER,SName TEXT,UName TEXT,Price Float,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        ' "Select DISTINCT Counter from TblCounter As S Where rKey = '" & RegKey & "'"
        If Chk_Db_Off("SELECT  AID FROM TblCounter Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCounter (AID INTEGER,Counter TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '"Select Top(1) Amt,AID From TblCurrency Where rKey = '" & RegKey & "' Order By AID DESC"
        If Chk_Db_Off("SELECT  AID FROM TblCurrency Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCurrency (AID INTEGER,Amt float)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID,Store,StoreStd,StoreDate,StartVrNo,StartNum
        '  From TblStore
        If Chk_Db_Off("SELECT  AID FROM TblStore Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStore (AID INTEGER,Store TEXT,StoreStd INTEGER,StoreDate TEXT,StartVrNo TEXT,StartNum INTEGER)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblCProfile Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblCProfile (AID INTEGER ,CName TEXT,PhNo TEXT,Address TEXT,OAmt float,Balance float)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT  AID FROM TblStock Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblStock (AID INTEGER AUTO INCREMENT, Barcode TEXT,StockName TEXT,Catg TEXT,Reorder float,UName TEXT,PackSize float,Store TEXT,CrStd INTEGER,"
            CrSql_ = CrSql_ & "SPrice1 float,SPrice2 float,SPrice3 float,SPrice4 float,FSPrice1 float,FSPrice2 float,FSPrice3 float,FSPrice4 float,PkSale1 float,PkSale2 float,PkSale3 float,PkSale4 float,"
            CrSql_ = CrSql_ & "FPkSale1 float,FPkSale2 float,FPkSale3 float,FPkSale4 float,D1 float,D2 float,D3 float,D4 float,Qty float,"
            CrSql_ = CrSql_ & "Price float,FPrice float,DSP1 float,DSP2 float,DSP3 float,DSP4 float)"
            '        'Price,FPrice,DSP1,DSP2,DSP3,DSP4
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'Select AID From TblStock_Table Limit 1
        'AID, UserName, Pwd, RegPhNo1, RegPhNo2, LoginType TblAccount
        If Chk_Db_Off("SELECT  AID FROM TblAccount Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblAccount (AID INTEGER ,UserName TEXT,Pwd TEXT,RegPhNo1 TEXT,RegPhNo2 TEXT,LoginType TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT AID FROM TblLogin LIMIT 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblLogin " + "(AID INTEGER,UserName TEXT,PWD TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If


        'SELECT TOP (200) AID,BCode,StockName,Catg,Qty,UName,Price,Discount,VrNo,Store,SaleType,Services,IDate,Time,CID,CrStd,pSize,DpyQty,Total,DpyPrice,CName
        'From TblSSaveDraft
        If Chk_Db_Off("SELECT AID FROM TblSSaveDraft LIMIT 1") = False Then
            Dim Qry As String = "(AID INTEGER,BCode TEXT,StockName TEXT,Catg TEXT,Qty float,UName TEXT,Price float,Discount float,VrNo TEXT,Store TEXT,SaleType TEXT,Services TEXT,IDate TEXT,Time TEXT,"
            Qry = Qry & "CID TEXT,CrStd INTEGER,pSize float,DpyQty float,Total float,DpyPrice float,CName TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off("CREATE TABLE TblSSaveDraft " & Qry) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT AID FROM TblCounterInOut Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCounterInOut " + "(AID INTEGER,IDate TEXT,CtrName TEXT,CasName TEXT,Store TEXT,InAmt float,OutAmt float,Abt TEXT,Remark TEXT,LoginTime TEXT,LogoutTime TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'SELECT TOP (200) AID, Catg, rKey         From TblCatg
        If Chk_Db_Off("SELECT AID FROM TblCatg Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCatg " + "(AID INTEGER,Catg TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        ' UName, rKey        From TblUnit

        If Chk_Db_Off("SELECT AID FROM TblUnit Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblUnit " + "(AID INTEGER,UName TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        ' '        'TblCtrBlc (IDate,CtrName,CasName,Store,OpAmt,InAmt,OutAmt,BlAmt,LoginTime,LogoutTime,rKey
        If Chk_Db_Off("SELECT AID FROM TblCtrBlc Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblCtrBlc " + "(AID INTEGER,IDate TEXT,CtrName TEXT,CasName TEXT,Store TEXT,OpAmt float,InAmt float,OutAmt float,BlAmt float,LoginTime TEXT,LogoutTime TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '        'TblBankAcc BName,AccNo,OAmt,rkey

        If Chk_Db_Off("SELECT AID FROM TblBankAcc Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblBankAcc " + "(AID INTEGER,BName TEXT,AccNo TEXT,OAmt float,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        'TblCounterInOut
        If Chk_Db_Off("SELECT CashType FROM TblCounterInOut Limit 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD CashType TEXT") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblCounterInOut Set CashType = 'CASH' Where CashType IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT VrNo FROM TblCounterInOut Limit 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD VrNo TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT CashType FROM TblCtrBlc Limit 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCtrBlc ADD CashType TEXT") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblCtrBlc Set CashType = 'CASH' Where CashType IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT ps_EdSale FROM TblLogin LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblLogin ADD ps_EdSale INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblLogin Set ps_EdSale = '0' Where ps_EdSale IS NULL")
            End If
        End If
        'AID INTEGER,UserName TEXT,PWD TEXT,ps_EdSale
        If Chk_Db_Off("SELECT limitAmt FROM TblCProfile LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCProfile ADD limitAmt float") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblCProfile Set limitAmt = '0' Where limitAmt IS NULL")
            End If
        End If

        '  'Currency,NumSale,NoItmBCode,St_SaleInDis,St_VrInDis,CashType,SalePPrice,St_StockQtyNoSale,St_SaleInSP,St_StockAdj
        If Chk_Db_Off("SELECT AID FROM TblAppSett Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblAppSett " + "(AID INTEGER,Currency TEXT,AccNo TEXT,NumSale INTEGER,NoItmBCode INTEGER,St_SaleInDis INTEGER,
St_VrInDis INTEGER,CashType INTEGER,SalePPrice INTEGER,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT St_StockAdj FROM TblAppSett LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblAppSett ADD St_StockAdj INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblAppSett Set St_StockAdj = '1' Where St_StockAdj IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT St_StockQtyNoSale FROM TblAppSett LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblAppSett ADD St_StockQtyNoSale INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblAppSett Set St_StockQtyNoSale = '1' Where St_StockQtyNoSale IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT St_SaleInSP FROM TblAppSett LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblAppSett ADD St_SaleInSP INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblAppSett Set St_SaleInSP = '0' Where St_SaleInSP IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT St_ProfitSys FROM TblAppSett LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblAppSett ADD St_ProfitSys INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblAppSett Set St_ProfitSys = '0' Where St_ProfitSys IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT SOpStd FROM TblCounterInOut LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD SOpStd INTEGER") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT OpAmt FROM TblCounterInOut LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD OpAmt float") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT ExtAmt FROM TblCounterInOut LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD ExtAmt float") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT Ctr_Section_AID FROM TblCounterInOut LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCounterInOut ADD Ctr_Section_AID INTEGER") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT Std FROM TblUnit LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblUnit ADD Std TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT PkUName FROM TblStock LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblStock ADD PkUName TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT AID FROM TblSaleInSP Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblSaleInSP " + "(AID INTEGER,SPName TEXT,PRIMARY KEY(AID AUTOINCREMENT))") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT SrtSName FROM TblStock LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblStock ADD SrtSName TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT  AID FROM TblOffSale2 Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblOffSale2 (AID INTEGER,IDate TEXT,SvData TEXT,SvData2 TEXT,PRIMARY KEY(AID AUTOINCREMENT))"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT VrNo FROM TblOffSale2 LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblOffSale2 ADD VrNo TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        If Chk_Db_Off("SELECT VrNo FROM TblOffSale LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblOffSale ADD VrNo TEXT") = False Then
                MsgBox("Erorr")
                End
            End If
        End If
        '  'Remark,AID,SName,PhNo,Address,OAmt,FAmt,Amt,FrAmt TblSProfile
        If Chk_Db_Off("SELECT AID FROM TblSProfile Limit 1") = False Then
            If CreateTBL_Off("CREATE TABLE TblSProfile  (AID INTEGER,Remark TEXT,SName TEXT,PhNo TEXT,Address TEXT,OAmt float,FAmt float,Amt float,FrAmt float)") = False Then
                MsgBox("Erorr")
                End
            End If
        End If

        If Chk_Db_Off("SELECT Town FROM TblCProfile LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCProfile ADD Town TEXT") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblCProfile Set Town = '' Where Town IS NULL")
            End If
        End If
        If Chk_Db_Off("SELECT Remark FROM TblCProfile LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblCProfile ADD Remark TEXT") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblCProfile Set Remark = '' Where Remark IS NULL")
            End If
        End If

        If Chk_Db_Off("SELECT ps_Order FROM TblLogin LIMIT 1") = False Then
            If CreateTBL_Off("ALTER TABLE TblLogin ADD ps_Order INTEGER") = False Then
                MsgBox("Erorr")
                End
            Else
                CreateTBL_Off("Update TblLogin Set ps_Order = '0' Where ps_Order IS NULL")
            End If
        End If
        If Chk_Db_Off("SELECT pb_SP_S FROM TblLogin Limit 1") = False Then
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_IO INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_PL INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Setting INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD ps_rePrint INTEGER")

            CreateTBL_Off("ALTER TABLE TblLogin ADD pp_Purchase INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pp_Draft INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pp_Supplier INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Return INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_Sale INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_Purchase INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_Edit INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_Record INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_InOut INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pio_In INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pio_Out INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pio_Fix INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Balance INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_SP INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_CS INTEGER")

            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Log INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Paid INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Per INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_SC_IO INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_SP_S_Prt INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_Record_BPrice INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pr_EditStkAdj INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD LoginType TEXT")
            CreateTBL_Off("ALTER TABLE TblLogin ADD Mac TEXT")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Sale INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD ps_Sale INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD ps_Draft INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD ps_Transfer INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Purchase INTEGER")

            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_SP_S INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_SP_P INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_SP_St INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_CS_C INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_CS_S INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_IO_In INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_IO_Out INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_PL_PL INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD pb_PL_BL INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Info INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Ac INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Add INTEGER")
            CreateTBL_Off("ALTER TABLE TblLogin ADD p_Set_Ptr INTEGER")
        End If

    End Sub

    Public Sub CreateConfig()
        If Chk_Db_Off("SELECT  AID FROM TblConfig Limit 1") = False Then
            Dim CrSql_ As String = "CREATE TABLE TblConfig (AID INTEGER AUTO INCREMENT,Title TEXT,Valx TEXT)"
            If CreateTBL_Off(CrSql_) = False Then
                MsgBox("Erorr: TblConfig")
                End
            Else

                LoadRegXml()
                LoadIniPrintXml()
                Dim SaveUPwd As String = "0"
                Dim uName As String = ""
                Dim Pwd As String = ""
                Try
                    If File.Exists(Application.StartupPath & "\Config.ini") Then
                        Dim IniFileConfig As New IniFile
                        IniFileConfig.Load(Application.StartupPath & "\Config.ini")
                        Try
                            SaveUPwd = IniFileConfig.GetSection("CONFIG").GetKey("SaveUPwd").Value
                            uName = IniFileConfig.GetSection("CONFIG").GetKey("UserName").Value
                            Pwd = IniFileConfig.GetSection("CONFIG").GetKey("Password").Value
                        Catch ex As Exception

                        End Try
                    End If
                Catch ex As Exception

                End Try

                'SrvCloud

                Dim q_ As String = "Insert Into TblConfig (Title,Valx) values ('RegKey','" & EnCer(RegKey) & "');" &
                     "Insert Into TblConfig (Title,Valx) values ('DbName','" & EnCer(DbName) & "');" &
                       "Insert Into TblConfig (Title,Valx) values ('RegPhNo','" & EnCer(RegPhNo) & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('RegPhNo2','" & EnCer(RegPhNo2) & "');" &
                          "Insert Into TblConfig (Title,Valx) values ('SrvCloud','');" &
                                           "Insert Into TblConfig (Title,Valx) values ('bC_NumRwBcode','" & bC_NumRwBcode & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('bC_LblPWidth','" & bC_LblPWidth & "');" &
                             "Insert Into TblConfig (Title,Valx) values ('bC_bWidth','" & bC_bWidth & "');" &
                                 "Insert Into TblConfig (Title,Valx) values ('bC_bHeight','" & bC_bHeight & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('bC_tMrgn','" & bC_tMrgn & "');" &
                                         "Insert Into TblConfig (Title,Valx) values ('bC_lMrgn','" & bC_lMrgn & "');" &
                                               "Insert Into TblConfig (Title,Valx) values ('bC_hMrgn','" & bC_hMrgn & "');" &
                                                 "Insert Into TblConfig (Title,Valx) values ('bC_vMrgn','" & bC_vMrgn & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('bT_bWidth','" & bT_bWidth & "');" &
"Insert Into TblConfig (Title,Valx) values ('bT_MxBc','" & bT_MxBc & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('x_VrInChange','" & x_VrInChange & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_VrInPoint','" & x_VrInPoint & "');" &
                            "Insert Into TblConfig (Title,Valx) values ('x_CrPrintStyle','" & x_CrPrintStyle & "');" &
                                  "Insert Into TblConfig (Title,Valx) values ('x_cPort','" & x_cPort & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_RptPrinter','" & x_RptPrinter & "');" &
                    "Insert Into TblConfig (Title,Valx) values ('x_ComPort','" & x_ComPort & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('x_BuadRate','" & x_BuadRate & "');" &
                           "Insert Into TblConfig (Title,Valx) values ('x_PrinterName','" & x_PrinterName & "');" &
                     "Insert Into TblConfig (Title,Valx) values ('x_A5Middle','" & x_A5Middle & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('x_SName','" & x_SName.Replace("'", "''") & "');" &
                             "Insert Into TblConfig (Title,Valx) values ('x_SType','" & x_SType.Replace("'", "''") & "');" &
                    "Insert Into TblConfig (Title,Valx) values ('x_SAddress','" & x_SAddress.Replace("'", "''") & "');" &
                        "Insert Into TblConfig (Title,Valx) values ('x_SPhNo','" & x_SPhNo.Replace("'", "''") & "');" &
                           "Insert Into TblConfig (Title,Valx) values ('x_SeMail','" & x_SeMail & "');" &
                              "Insert Into TblConfig (Title,Valx) values ('x_SRemark','" & x_SRemark.Replace("'", "''") & "');" &
                                     "Insert Into TblConfig (Title,Valx) values ('x_CrPrintVrSize','" & x_CrPrintVrSize & "');" &
            "Insert Into TblConfig (Title,Valx) values ('x_CrPrintPreview','" & x_CrPrintPreview & "');" &
                                                                      "Insert Into TblConfig (Title,Valx) values ('x_VrMyanmar','" & x_VrMyanmar & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('Config_JustifyPrinter','" & Config_JustifyPrinter & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('w_LogoStd','" & w_LogoStd & "');" &
                              "Insert Into TblConfig (Title,Valx) values ('x_VrPrtCopy','" & x_VrPrtCopy & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('x_SlipAllign','" & x_SlipAllign & "');" &
                 "Insert Into TblConfig (Title,Valx) values ('SaveUPwd','" & SaveUPwd & "');" &
                 "Insert Into TblConfig (Title,Valx) values ('UserName','" & uName & "');" &
                  "Insert Into TblConfig (Title,Valx) values ('Password','" & Pwd & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_Paper_Lansc','" & Paper_Lansc & "');" &
                                         "Insert Into TblConfig (Title,Valx) values ('x_VrIn3inRemark','" & x_VrIn3inRemark & "');" &
                   "Insert Into TblConfig (Title,Valx) values ('x_A5LineHide','" & x_A5LineHide & "');" &
                      "Insert Into TblConfig (Title,Valx) values ('x_A5SignHide','" & x_A5SignHide & "');" &
                         "Insert Into TblConfig (Title,Valx) values ('x_3inSlipinNo','" & x_3inSlipinNo & "');" &
                               "Insert Into TblConfig (Title,Valx) values ('SaleChkQty','1');" &
                                   "Insert Into TblConfig (Title,Valx) values ('SaleChkPrice','1');" &
                                    "Insert Into TblConfig (Title,Valx) values ('ShpName','" & x_ShpName & "');" &
                                       "Insert Into TblConfig (Title,Valx) values ('NotiCount','" & ChatCount & "');"
                '    ChatCount = IniFileConfig.GetSection("CONFIG").GetKey("NotiCount").Value
                'x_VrIn3inRemark,x_A5LineHide,x_A5SignHide,x_3inSlipinNo,
                If CreateTBL_Off(q_) Then
                    GetConfig()
                End If
            End If
        End If

    End Sub
    Public Function ConfigUpdate() As Boolean
        Dim q_ As String = "Update TblConfig Set  Valx = '" & bC_NumRwBcode & "' where Title = 'bC_NumRwBcode';" &
                   "Update TblConfig Set  Valx = '" & bC_LblPWidth & "' where Title = 'bC_LblPWidth';" &
                       "Update TblConfig Set  Valx = '" & bC_bWidth & "' where Title = 'bC_bWidth';" &
                           "Update TblConfig Set  Valx = '" & bC_bHeight & "' where Title = 'bC_bHeight';" &
                               "Update TblConfig Set  Valx = '" & bC_tMrgn & "' where Title = 'bC_tMrgn';" &
                                   "Update TblConfig Set  Valx = '" & bC_lMrgn & "' where Title = 'bC_lMrgn';" &
                                         "Update TblConfig Set  Valx = '" & bC_hMrgn & "' where Title = 'bC_hMrgn';" &
                                           "Update TblConfig Set  Valx = '" & bC_vMrgn & "' where Title = 'bC_vMrgn';" &
                                               "Update TblConfig Set  Valx = '" & bT_bWidth & "' where Title = 'bT_bWidth';" &
                                                       "Update TblConfig Set  Valx = '" & bT_MxBc & "' where Title = 'bT_MxBc';" &
                                        "Update TblConfig Set  Valx = '" & x_VrInPoint & "' where Title = 'x_VrInPoint';" &
                 "Update TblConfig Set  Valx = '" & x_CrPrintStyle & "' where Title = 'x_CrPrintStyle';" &
                            "Update TblConfig Set  Valx = '" & x_cPort & "' where Title = 'x_cPort';" &
                "Update TblConfig Set  Valx = '" & x_RptPrinter & "' where Title = 'x_RptPrinter';" &
              "Update TblConfig Set  Valx = '" & x_ComPort & "' where Title = 'x_ComPort';" &
                  "Update TblConfig Set  Valx = '" & x_BuadRate & "' where Title = 'x_BuadRate';" &
                     "Update TblConfig Set  Valx = '" & x_PrinterName & "' where Title = 'x_PrinterName';" &
               "Update TblConfig Set  Valx = '" & x_A5Middle & "' where Title = 'x_A5Middle';" &
                   "Update TblConfig Set  Valx = '" & x_SName.Replace("'", "''") & "' where Title = 'x_SName';" &
                       "Update TblConfig Set  Valx = '" & x_SType.Replace("'", "''") & "' where Title = 'x_SType';" &
              "Update TblConfig Set  Valx = '" & x_SAddress.Replace("'", "''") & "' where Title = 'x_SAddress';" &
                  "Update TblConfig Set  Valx = '" & x_SPhNo.Replace("'", "''") & "' where Title = 'x_SPhNo';" &
                     "Update TblConfig Set  Valx = '" & x_SeMail & "' where Title = 'x_SeMail';" &
                        "Update TblConfig Set  Valx = '" & x_SRemark.Replace("'", "''") & "' where Title = 'x_SRemark';" &
                      "Update TblConfig Set  Valx = '" & x_CrPrintVrSize & "' where Title = 'x_CrPrintVrSize';" &
"Update TblConfig Set  Valx = '" & x_CrPrintPreview & "' where Title = 'x_CrPrintPreview';" &
                   "Update TblConfig Set  Valx = '" & x_VrInChange & "' where Title = 'x_VrInChange';" &
               "Update TblConfig Set  Valx = '" & x_VrMyanmar & "' where Title = 'x_VrMyanmar';" &
                   "Update TblConfig Set  Valx = '" & Config_JustifyPrinter & "' where Title = 'Config_JustifyPrinter';" &
                                 "Update TblConfig Set  Valx = '" & w_LogoStd & "' where Title = 'w_LogoStd';" &
                        "Update TblConfig Set  Valx = '" & x_VrPrtCopy & "' where Title = 'x_VrPrtCopy';" &
                                 "Update TblConfig Set Valx = '" & x_SlipAllign & "' Where Title ='x_SlipAllign';" &
                                  "Update TblConfig Set Valx = '" & Paper_Lansc & "' Where Title ='x_Paper_Lansc';" &
        "Update TblConfig Set Valx = '" & x_VrIn3inRemark & "' Where Title ='x_VrIn3inRemark';" &
        "Update TblConfig Set Valx = '" & x_A5LineHide & "' Where Title ='x_A5LineHide';" &
        "Update TblConfig Set Valx = '" & x_A5SignHide & "' Where Title ='x_A5SignHide';" &
        "Update TblConfig Set Valx = '" & x_3inSlipinNo & "' Where Title ='x_3inSlipinNo';" &
              "Update TblConfig Set Valx = '" & x_ShpName & "' Where Title ='ShpName';" &
                "Update TblConfig Set Valx = '" & x_A5LeftMergin & "' Where Title ='x_A5LeftMergin';"
        Return CreateTBL_Off(q_)

    End Function
    Public Sub GetConfig()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "bC_NumRwBcode" Then bC_NumRwBcode = .Item("Valx")
                    If .Item("Title") = "bC_LblPWidth" Then bC_LblPWidth = .Item("Valx")
                    If .Item("Title") = "bC_bWidth" Then bC_bWidth = .Item("Valx")
                    If .Item("Title") = "bC_bHeight" Then bC_bHeight = .Item("Valx")
                    If .Item("Title") = "bC_tMrgn" Then bC_tMrgn = .Item("Valx")
                    If .Item("Title") = "bC_lMrgn" Then bC_lMrgn = .Item("Valx")
                    If .Item("Title") = "bC_hMrgn" Then bC_hMrgn = .Item("Valx")
                    If .Item("Title") = "bC_vMrgn" Then bC_vMrgn = .Item("Valx")
                    If .Item("Title") = "bT_bWidth" Then bT_bWidth = .Item("Valx")
                    If .Item("Title") = "bT_MxBc" Then bT_MxBc = .Item("Valx")
                    'If .Item("Title") = "x_Tooltip" Then x_Tooltip = .Item("Valx")
                    If .Item("Title") = "x_VrInPoint" Then x_VrInPoint = .Item("Valx")
                    If .Item("Title") = "x_CrPrintStyle" Then x_CrPrintStyle = .Item("Valx")
                    If .Item("Title") = "x_cPort" Then x_cPort = .Item("Valx")
                    If .Item("Title") = "x_RptPrinter" Then x_RptPrinter = .Item("Valx")
                    If .Item("Title") = "x_ComPort" Then x_ComPort = .Item("Valx")
                    If .Item("Title") = "x_BuadRate" Then x_BuadRate = .Item("Valx")
                    If .Item("Title") = "x_PrinterName" Then x_PrinterName = .Item("Valx")
                    If .Item("Title") = "x_A5Middle" Then x_A5Middle = .Item("Valx")
                    If .Item("Title") = "x_SName" Then x_SName = .Item("Valx")
                    If .Item("Title") = "x_SType" Then x_SType = .Item("Valx")
                    If .Item("Title") = "x_SAddress" Then x_SAddress = .Item("Valx")
                    If .Item("Title") = "x_SPhNo" Then x_SPhNo = .Item("Valx")
                    If .Item("Title") = "x_SeMail" Then x_SeMail = .Item("Valx")
                    If .Item("Title") = "x_SRemark" Then x_SRemark = .Item("Valx")
                    'If .Item("Title") = "x_Tooltip" Then x_Tooltip = .Item("Valx")
                    If .Item("Title") = "x_CrPrintVrSize" Then x_CrPrintVrSize = .Item("Valx")
                    If .Item("Title") = "x_CrPrintPreview" Then x_CrPrintPreview = .Item("Valx")
                    If .Item("Title") = "x_VrInChange" Then x_VrInChange = .Item("Valx")
                    If .Item("Title") = "x_VrMyanmar" Then x_VrMyanmar = .Item("Valx")
                    If .Item("Title") = "Config_JustifyPrinter" Then Config_JustifyPrinter = .Item("Valx")
                    If .Item("Title") = "w_LogoStd" Then w_LogoStd = .Item("Valx")
                    If .Item("Title") = "x_VrPrtCopy" Then x_VrPrtCopy = .Item("Valx")
                    If .Item("Title") = "x_SlipAllign" Then x_SlipAllign = .Item("Valx")
                    If .Item("Title") = "x_Paper_Lansc" Then Paper_Lansc = .Item("Valx")
                    If .Item("Title") = "x_VrIn3inRemark" Then x_VrIn3inRemark = .Item("Valx")
                    If .Item("Title") = "x_A5LineHide" Then
                        x_A5LineHide = .Item("Valx")
                    End If
                    If .Item("Title") = "x_A5SignHide" Then x_A5SignHide = .Item("Valx")
                    If .Item("Title") = "x_3inSlipinNo" Then x_3inSlipinNo = .Item("Valx")
                    If .Item("Title") = "ShpName" Then x_ShpName = .Item("Valx")
                    If .Item("Title") = "x_A5LeftMergin" Then
                        x_A5LeftMergin = .Item("Valx")
                    End If
                    'x_VrIn3inRemark,x_A5LineHide,x_A5SignHide,x_3inSlipinNo,
                End With
            Next
        End If
    End Sub
    Public Sub GetConfig_Reg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Title,Valx From TblConfig", con_off)
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(j)
                    If .Item("Title") = "RegKey" Then RegKey = DeCer(.Item("Valx"))
                    If .Item("Title") = "DbName" Then DbName = DeCer(.Item("Valx"))
                    If .Item("Title") = "SrvAddress" Then HttpPrefix = DeCer(.Item("Valx")) 'SrvIPAddress = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo" Then RegPhNo = DeCer(.Item("Valx"))
                    If .Item("Title") = "RegPhNo2" Then RegPhNo2 = DeCer(.Item("Valx"))
                    'If .Item("Title") = "SrvCloud" Then SrvCloud = .Item("Valx")
                End With
            Next
        End If
    End Sub
    Public Function SaveReg(ByVal rg_ph As String) As Boolean
        Dim q_ As String = "Update TblConfig Set  Valx = '" & EnCer(RegKey) & "' where Title = 'RegKey';" &
               "Update TblConfig Set  Valx = '" & EnCer(DbName) & "' where Title = 'DbName';" &
                    "Update TblConfig Set  Valx = '" & EnCer(rg_ph) & "' where Title = 'RegPhNo';" &
                  "Update TblConfig Set  Valx = '" & EnCer(rg_ph) & "' where Title = 'RegPhNo2';" &
                    "Update TblConfig Set  Valx = 'c' where Title = 'SrvCloud';"
        Return CreateTBL_Off(q_)
    End Function

End Module
