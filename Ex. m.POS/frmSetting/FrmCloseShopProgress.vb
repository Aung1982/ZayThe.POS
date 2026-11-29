Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Windows.Input
Imports Newtonsoft.Json.Linq

Public Class FrmCloseShopProgress
    Private Async Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Await UpdatingStockAsync()
    End Sub
    Private Async Function UpdatingStockAsync() As Task
        Try
            'Dim Store_ As String = LoginStore.Replace("/", "^").Replace("+", "§")
            'Dim url_ As String =
            '$"http://{SrvIPAddress}:8090/api/RptData/ClosingShopInAdjustStock/{wSrvAddress}/{wSrvPassword}/{wDbName}/{RegKey}/{Store_}"
            '' 🔥 async call
            'Dim dt_get As DataTable = Await Task.Run(Function() Api_DtTable(url_))

            Dim dt_get As DataTable
            Dim jsonObject As New JObject()
            jsonObject("rkey") = RegKey
            jsonObject("Store") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = Await PostJsonToApi_DT("Updated/ClosingShopInAdjustStock", jsonToSend)
            If api.Success Then
                dt_get = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                dt_get = Nothing
            End If

        Catch ex As Exception
            Invoke(Sub()
                       MsgBox("Error : " & ex.Message)
                   End Sub)
        End Try
    End Function
    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        ProgressBar1.Value = e.ProgressPercentage
    End Sub
    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        MsgBox("Complete!")
        Me.Close()
    End Sub
    Private Sub FrmExportToExcelProgrss_Load(sender As Object, e As EventArgs) Handles Me.Load
        BackgroundWorker1.RunWorkerAsync()
    End Sub
    '    Public Async Sub UpdCurrentStock()
    '        Try
    '            '######################
    '            Dim str As String = "WITH DistinctItems AS (SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM      TblSale
    '                                              WHERE   (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM     TblPurchase
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM     TblUsgDmg
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, FrmStore AS Store, rKey
    '                                              FROM     TblStockTranfer
    '                                              WHERE  (rKey = '" & RegKey & "') AND (FrmStore = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, ToStore AS Store, rKey
    '                                              FROM     TblStockTranfer AS TblStockTranfer_3
    '                                              WHERE  (rKey = '" & RegKey & "') AND (ToStore = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT BCode AS Barcode, Store, rKey
    '                                              FROM     TblSSaveDraft
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (BCode <> '') AND (OdType = 1)
    '                                              UNION
    '                                              SELECT DISTINCT SName AS Barcode, Store, rKey
    '                                              FROM     TblPurchasePrice
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (SName <> '')                                              
    '                                              ), StockQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStock
    '     GROUP BY Barcode, Store, rKey), PurchaseQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblPurchase AS TblPurchase_1
    '     GROUP BY Barcode, Store, rKey), TransferInQty AS
    '    (SELECT Barcode, ToStore AS Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStockTranfer AS TblStockTranfer_2
    '     GROUP BY Barcode, ToStore, rKey), TransferOutQty AS
    '    (SELECT Barcode, FrmStore AS Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStockTranfer AS TblStockTranfer_1
    '     GROUP BY Barcode, FrmStore, rKey), SaleQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblSale AS TblSale_1
    '     GROUP BY Barcode, Store, rKey), UsgDmgQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblUsgDmg AS TblUsgDmg_1
    '     GROUP BY Barcode, Store, rKey),PurchasePriceQty AS
    '    (SELECT SName AS Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblPurchasePrice AS TblPurchasePrice_1
    '     GROUP BY SName, Store, rKey), DraftQty AS
    '    (SELECT BCode AS Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblSSaveDraft AS TblSSaveDraft_1
    '     WHERE   (OdType = 1)
    '     GROUP BY BCode, Store, rKey)
    '    SELECT D.Barcode, D.Store, D.rKey, ISNULL(SQ.Qty, 0) AS Quantity, (ISNULL(PQ.Qty, 0) + ISNULL(TIQ.Qty, 0)) - (ISNULL(TOQ.Qty, 0) + ISNULL(SaQ.Qty, 0) + ISNULL(UDQ.Qty, 0) + ISNULL(DQ.Qty, 0))  AS EQQty, ISNULL(PPQ.Qty, 
    '                      0) AS PPQty    FROM     DistinctItems AS D LEFT OUTER JOIN
    '                      StockQty AS SQ ON D.Barcode = SQ.Barcode AND D.Store = SQ.Store AND D.rKey = SQ.rKey LEFT OUTER JOIN
    '                      PurchaseQty AS PQ ON D.Barcode = PQ.Barcode AND D.Store = PQ.Store AND D.rKey = PQ.rKey LEFT OUTER JOIN
    '                      TransferInQty AS TIQ ON D.Barcode = TIQ.Barcode AND D.Store = TIQ.Store AND D.rKey = TIQ.rKey LEFT OUTER JOIN
    '                      TransferOutQty AS TOQ ON D.Barcode = TOQ.Barcode AND D.Store = TOQ.Store AND D.rKey = TOQ.rKey LEFT OUTER JOIN
    '                      SaleQty AS SaQ ON D.Barcode = SaQ.Barcode AND D.Store = SaQ.Store AND D.rKey = SaQ.rKey LEFT OUTER JOIN
    '                      UsgDmgQty AS UDQ ON D.Barcode = UDQ.Barcode AND D.Store = UDQ.Store AND D.rKey = UDQ.rKey LEFT OUTER JOIN
    '                      PurchasePriceQty AS PPQ ON D.Barcode = PPQ.Barcode AND D.Store = PPQ.Store AND D.rKey = PPQ.rKey LEFT OUTER JOIN
    '                      DraftQty AS DQ ON D.Barcode = DQ.Barcode AND D.Store = DQ.Store AND D.rKey = DQ.rKey
    '    ORDER BY D.Barcode"
    '            If (St_StockAdj = 1) Then
    '                str = "WITH DistinctItems AS (SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM      TblSale
    '                                              WHERE   (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM     TblPurchase
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM     TblUsgDmg
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, FrmStore AS Store, rKey
    '                                              FROM     TblStockTranfer
    '                                              WHERE  (rKey = '" & RegKey & "') AND (FrmStore = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, ToStore AS Store, rKey
    '                                              FROM     TblStockTranfer AS TblStockTranfer_3
    '                                              WHERE  (rKey = '" & RegKey & "') AND (ToStore = N'" & LoginStore & "') AND (Barcode <> '')
    '                                              UNION
    '                                              SELECT DISTINCT BCode AS Barcode, Store, rKey
    '                                              FROM     TblSSaveDraft
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (BCode <> '') AND (OdType = 1)
    '                                              UNION
    '                                              SELECT DISTINCT SName AS Barcode, Store, rKey
    '                                              FROM     TblPurchasePrice
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (SName <> '')
    '                                              UNION
    '                                              SELECT DISTINCT Barcode, Store, rKey
    '                                              FROM     TblStkAdj
    '                                              WHERE  (rKey = '" & RegKey & "') AND (Store = N'" & LoginStore & "') AND (Barcode <> '')), StockQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStock
    '     GROUP BY Barcode, Store, rKey), PurchaseQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblPurchase AS TblPurchase_1
    '     GROUP BY Barcode, Store, rKey), TransferInQty AS
    '    (SELECT Barcode, ToStore AS Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStockTranfer AS TblStockTranfer_2
    '     GROUP BY Barcode, ToStore, rKey), TransferOutQty AS
    '    (SELECT Barcode, FrmStore AS Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblStockTranfer AS TblStockTranfer_1
    '     GROUP BY Barcode, FrmStore, rKey), SaleQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblSale AS TblSale_1
    '     GROUP BY Barcode, Store, rKey), UsgDmgQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblUsgDmg AS TblUsgDmg_1
    '     GROUP BY Barcode, Store, rKey), AdjQty AS
    '    (SELECT Barcode, Store, rKey, ROUND(SUM(ISNULL(dfQty, 0)), 5) AS Qty
    '     FROM      TblStkAdj AS TblStkAdj_1
    '     GROUP BY Barcode, Store, rKey), PurchasePriceQty AS
    '    (SELECT SName AS Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblPurchasePrice AS TblPurchasePrice_1
    '     GROUP BY SName, Store, rKey), DraftQty AS
    '    (SELECT BCode AS Barcode, Store, rKey, ROUND(SUM(ISNULL(Qty, 0)), 5) AS Qty
    '     FROM      TblSSaveDraft AS TblSSaveDraft_1
    '     WHERE   (OdType = 1)
    '     GROUP BY BCode, Store, rKey)
    '    SELECT D.Barcode, D.Store, D.rKey, ISNULL(SQ.Qty, 0) AS Quantity, (ISNULL(PQ.Qty, 0) + ISNULL(TIQ.Qty, 0)) - (ISNULL(TOQ.Qty, 0) + ISNULL(SaQ.Qty, 0) + ISNULL(UDQ.Qty, 0) + ISNULL(DQ.Qty, 0)) + ISNULL(AQ.Qty, 0) AS EQQty, ISNULL(PPQ.Qty, 
    '                      0) AS PPQty
    '    FROM     DistinctItems AS D LEFT OUTER JOIN
    '                      StockQty AS SQ ON D.Barcode = SQ.Barcode AND D.Store = SQ.Store AND D.rKey = SQ.rKey LEFT OUTER JOIN
    '                      PurchaseQty AS PQ ON D.Barcode = PQ.Barcode AND D.Store = PQ.Store AND D.rKey = PQ.rKey LEFT OUTER JOIN
    '                      TransferInQty AS TIQ ON D.Barcode = TIQ.Barcode AND D.Store = TIQ.Store AND D.rKey = TIQ.rKey LEFT OUTER JOIN
    '                      TransferOutQty AS TOQ ON D.Barcode = TOQ.Barcode AND D.Store = TOQ.Store AND D.rKey = TOQ.rKey LEFT OUTER JOIN
    '                      SaleQty AS SaQ ON D.Barcode = SaQ.Barcode AND D.Store = SaQ.Store AND D.rKey = SaQ.rKey LEFT OUTER JOIN
    '                      UsgDmgQty AS UDQ ON D.Barcode = UDQ.Barcode AND D.Store = UDQ.Store AND D.rKey = UDQ.rKey LEFT OUTER JOIN
    '                      AdjQty AS AQ ON D.Barcode = AQ.Barcode AND D.Store = AQ.Store AND D.rKey = AQ.rKey LEFT OUTER JOIN
    '                      PurchasePriceQty AS PPQ ON D.Barcode = PPQ.Barcode AND D.Store = PPQ.Store AND D.rKey = PPQ.rKey LEFT OUTER JOIN
    '                      DraftQty AS DQ ON D.Barcode = DQ.Barcode AND D.Store = DQ.Store AND D.rKey = DQ.rKey
    '    ORDER BY D.Barcode"
    '            End If

    '            Dim Exq_ As String = ""
    '            Dim da As SqlDataAdapter
    '            Dim ds As New DataSet
    '            'Dim conn_t As New SqlConnection()
    '            'conn_t.ConnectionString = "DATA SOURCE=150.95.90.22,1433;  Initial Catalog = 09968066766(New); User Id =sa; Password = 2ndServerForExcellent@2024;MultipleActiveResultSets=true;"

    '            da = New SqlDataAdapter(str, conn)
    '            da.Fill(ds, "E")
    '            Dim rw As Integer = ds.Tables("E").Rows().Count
    '            If rw > 0 Then
    '                For j As Integer = 0 To rw - 1
    '                    If ds.Tables("E").Rows(j).Item("Quantity") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                        Exq_ = Exq_ & "UPDATE TblStock  set Qty = '" & ds.Tables("E").Rows(j).Item("EQQty") & "' where  Barcode = N'" & ds.Tables("E").Rows(j).Item("Barcode").ToString & "' and Store = N'" & ds.Tables("E").Rows(j).Item("Store").ToString & "'  and rKey = '" & RegKey & "';"
    '                    End If
    '                    'If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                    If ds.Tables("E").Rows(j).Item("PPQty") <> ds.Tables("E").Rows(j).Item("EQQty") Then
    '                        Exq_ = Exq_ & JustPPrice_off(ds.Tables("E").Rows(j).Item("Barcode").ToString, ds.Tables("E").Rows(j).Item("EQQty"), ds.Tables("E").Rows(j).Item("Store").ToString)
    '                    End If
    '                    If (j Mod 100) = 0 Then
    '                        If Exq_ <> "" Then
    '                            If CreateTBL(Exq_) Then
    '                                Exq_ = ""
    '                            End If
    '                        End If
    '                    End If
    '                    If rw <> 1 Then
    '                        Dim Pc As Integer = (j * 200) / (rw - 1)
    '                        If Pc <= 100 Then BackgroundWorker1.ReportProgress(Pc)
    '                    Else
    '                        BackgroundWorker1.ReportProgress(100)
    '                    End If
    '                Next
    '            End If
    '            'End If
    '            Exq_ = Exq_ & "Update TblStore Set AdjDay = '" & Today.Day & "' Where Store = N'" & LoginStore & "'  and rKey = '" & RegKey & "';"
    '            ' If Exq_ <> "" Then
    '            Await CreateTBLAsync(Exq_)

    '        Catch ex As Exception

    '        End Try
    '        ' End If
    '        Dim n As String = ";WITH Base AS (SELECT Barcode, Store, rKey
    '    FROM TblStock  WHERE rKey = 'mPosReg7044'  AND Store = N'Main Store'   AND Barcode <> ''),
    'Agg AS( SELECT      B.Barcode, B.Store,B.rKey,
    '        -- Stock Qty
    '        ISNULL(SUM(S.Qty),0) AS StockQty,
    '        -- Purchase
    '        ISNULL(SUM(P.Qty),0) AS PurchaseQty,
    '        -- Transfer In
    '        ISNULL(SUM(TI.Qty),0) AS TransferInQty,
    '        -- Transfer Out
    '        ISNULL(SUM(TOU.Qty),0) AS TransferOutQty,
    '        -- Sale
    '        ISNULL(SUM(SA.Qty),0) AS SaleQty,
    '        -- Damage
    '        ISNULL(SUM(U.Qty),0) AS UsgDmgQty,
    '        -- Adjust
    '        ISNULL(SUM(A.dfQty),0) AS AdjQty,
    '        -- Draft
    '        ISNULL(SUM(D.Qty),0) AS DraftQty,
    '        -- Purchase Price Qty
    '        ISNULL(SUM(PP.Qty),0) AS PPQty
    '    FROM Base B
    '    LEFT JOIN TblStock S 
    '        ON B.Barcode=S.Barcode AND B.Store=S.Store AND B.rKey=S.rKey
    '    LEFT JOIN TblPurchase P 
    '        ON B.Barcode=P.Barcode AND B.Store=P.Store AND B.rKey=P.rKey
    '    LEFT JOIN TblStockTranfer TI 
    '        ON B.Barcode=TI.Barcode AND B.Store=TI.ToStore AND B.rKey=TI.rKey
    '    LEFT JOIN TblStockTranfer TOU 
    '        ON B.Barcode=TOU.Barcode AND B.Store=TOU.FrmStore AND B.rKey=TOU.rKey
    '    LEFT JOIN TblSale SA 
    '        ON B.Barcode=SA.Barcode AND B.Store=SA.Store AND B.rKey=SA.rKey
    '    LEFT JOIN TblUsgDmg U 
    '        ON B.Barcode=U.Barcode AND B.Store=U.Store AND B.rKey=U.rKey
    '    LEFT JOIN TblStkAdj A 
    '        ON B.Barcode=A.Barcode AND B.Store=A.Store AND B.rKey=A.rKey
    '    LEFT JOIN TblSSaveDraft D 
    '        ON B.Barcode=D.BCode AND B.Store=D.Store AND B.rKey=D.rKey AND D.OdType=1
    '    LEFT JOIN TblPurchasePrice PP 
    '        ON B.Barcode=PP.SName AND B.Store=PP.Store AND B.rKey=PP.rKey
    '    GROUP BY B.Barcode, B.Store, B.rKey)
    'SELECT    Barcode,Store, rKey, StockQty AS Quantity,
    '    (PurchaseQty + TransferInQty)   - (TransferOutQty + SaleQty + UsgDmgQty + DraftQty)   + AdjQty AS EQQty,
    '    PPQty FROM Agg ORDER BY Barcode;"

    '        Dim adj As String = ""
    '    End Sub
    '    Private Function GetQuery() As String
    '        Dim r As String = ";WITH Base AS(
    '    SELECT Barcode, Store, rKey
    '    FROM TblStock
    '    WHERE rKey = 'mPosReg7044'
    '      AND Store = N'Main Store'
    '      AND Barcode <> ''),
    'StockAgg AS (
    '    SELECT Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblStock
    '    GROUP BY Barcode, Store, rKey),
    'PurchaseAgg AS (
    '    SELECT Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblPurchase
    '    GROUP BY Barcode, Store, rKey),
    'TransferInAgg AS (
    '    SELECT Barcode, ToStore AS Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblStockTranfer
    '    GROUP BY Barcode, ToStore, rKey),
    'TransferOutAgg AS (
    '    SELECT Barcode, FrmStore AS Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblStockTranfer
    '    GROUP BY Barcode, FrmStore, rKey),
    'SaleAgg AS (
    '    SELECT Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblSale
    '    GROUP BY Barcode, Store, rKey),
    'UsgDmgAgg AS (
    '    SELECT Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblUsgDmg
    '    GROUP BY Barcode, Store, rKey),
    'AdjAgg AS (
    '    SELECT Barcode, Store, rKey, SUM(ISNULL(dfQty,0)) AS Qty
    '    FROM TblStkAdj
    '    GROUP BY Barcode, Store, rKey),
    'DraftAgg AS (
    '    SELECT BCode AS Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblSSaveDraft
    '    WHERE OdType = 1
    '    GROUP BY BCode, Store, rKey),
    'PPAgg AS (
    '    SELECT SName AS Barcode, Store, rKey, SUM(ISNULL(Qty,0)) AS Qty
    '    FROM TblPurchasePrice
    '    GROUP BY SName, Store, rKey)
    'SELECT 
    '    B.Barcode,
    '    B.Store,
    '    B.rKey,
    '    ISNULL(S.Qty,0) AS Quantity,
    '    (ISNULL(P.Qty,0) + ISNULL(TI.Qty,0))
    '    - (ISNULL(TOU.Qty,0) + ISNULL(SA.Qty,0) + ISNULL(U.Qty,0) + ISNULL(D.Qty,0))
    '    + ISNULL(A.Qty,0) AS EQQty,
    '    ISNULL(PP.Qty,0) AS PPQty
    '	FROM Base B
    '	LEFT JOIN StockAgg S   ON B.Barcode=S.Barcode AND B.Store=S.Store AND B.rKey=S.rKey
    '	LEFT JOIN PurchaseAgg P ON B.Barcode=P.Barcode AND B.Store=P.Store AND B.rKey=P.rKey
    '	LEFT JOIN TransferInAgg TI ON B.Barcode=TI.Barcode AND B.Store=TI.Store AND B.rKey=TI.rKey
    '	LEFT JOIN TransferOutAgg TOU ON B.Barcode=TOU.Barcode AND B.Store=TOU.Store AND B.rKey=TOU.rKey
    '	LEFT JOIN SaleAgg SA ON B.Barcode=SA.Barcode AND B.Store=SA.Store AND B.rKey=SA.rKey
    '	LEFT JOIN UsgDmgAgg U ON B.Barcode=U.Barcode AND B.Store=U.Store AND B.rKey=U.rKey
    '	LEFT JOIN AdjAgg A ON B.Barcode=A.Barcode AND B.Store=A.Store AND B.rKey=A.rKey
    '	LEFT JOIN DraftAgg D ON B.Barcode=D.Barcode AND B.Store=D.Store AND B.rKey=D.rKey
    '	LEFT JOIN PPAgg PP ON B.Barcode=PP.Barcode AND B.Store=PP.Store AND B.rKey=PP.rKey
    '	ORDER BY B.Barcode;"
    '    End Function

    'Public Function JustPPrice_off(ByVal SName As String, ByVal sQty As Double, ByVal Sro As String) As String
    '    Dim Rtn As String = ""
    '    Dim RemainingQty As Double = sQty
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    Dim Sq_ As String = "SELECT Qty, AID FROM TblPurchasePrice WHERE SName = N'" & SName & "' AND rKey = '" & RegKey & "' AND Store = N'" & Sro & "' ORDER BY AID ASC"
    '    da1 = New SqlDataAdapter(Sq_, conn)
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows.Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            Dim RowQty As Double = CDbl(ds1.Tables("F").Rows(i).Item("Qty"))
    '            Dim RowAID As String = ds1.Tables("F").Rows(i).Item("AID").ToString()
    '            If RemainingQty <= 0 Then
    '                Exit For
    '            End If

    '            If RowQty > RemainingQty Then
    '                ' Partial deduction
    '                Rtn &= "UPDATE TblPurchasePrice SET Qty = Qty - " & RemainingQty & " WHERE AID = '" & RowAID & "' AND rKey = '" & RegKey & "';"
    '                RemainingQty = 0
    '            Else
    '                ' Remove this row
    '                Rtn &= "DELETE FROM TblPurchasePrice WHERE AID = '" & RowAID & "' AND rKey = '" & RegKey & "';"
    '                RemainingQty -= RowQty
    '            End If
    '        Next
    '    End If

    '    If RemainingQty > 0 Then
    '        ' Need to insert new purchase price for the remaining qty
    '        Dim P_Price As Double = GetString_to_Double("SELECT TOP(1) Price FROM TblPurchase WHERE Barcode = N'" & SName & "' AND rKey = '" & RegKey & "' AND Price > 0 ORDER BY AID DESC")
    '        Rtn &= "INSERT INTO TblPurchasePrice (SName, Qty, Price, Store, rKey) VALUES (N'" & SName & "', " & RemainingQty & ", " & P_Price & ", N'" & Sro & "', '" & RegKey & "');"
    '    End If

    '    Return Rtn
    'End Function

End Class