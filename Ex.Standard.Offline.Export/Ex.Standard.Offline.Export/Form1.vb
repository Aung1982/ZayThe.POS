Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Public Class Form1
    Public conn As New SqlConnection()
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Public RegKey As String
    Public SrvAddress As String
    Public SrvPassword As String

    Public DbName As String
    Public RegPhNo As String

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        'GetConfig_Reg()
        SrvAddress = txtSrv.Text
        SrvPassword = txtpwd.Text
        DbName = "ExcellentOfflinePOS"

        If DbName = "" Or SrvAddress = "" Then
            MsgBox("Empty Data!")
            End
        End If
        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
    End Sub
    Public Sub GetConfig_Reg()
        Dim isLoad As Boolean = True
        Try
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
                        If .Item("Title") = "SrvAddress" Then SrvAddress = DeCer(.Item("Valx"))
                        If .Item("Title") = "SrvPassword" Then SrvPassword = DeCer(.Item("Valx"))
                    End With
                Next
            End If
        Catch ex As Exception
            isLoad = False
        End Try
        If isLoad = False Then
            SrvAddress = txtSrv.Text
            SrvPassword = txtpwd.Text
            RegKey = ""
            DbName = "ExcellentOfflinePOS"
        End If
    End Sub

    Public Function DeCer(ByVal v1 As String) As String
        Dim passPhrase As String
        Dim saltValue As String
        Dim hashAlgorithm As String
        Dim passwordIterations As Integer
        Dim initVector As String
        Dim keySize As Integer
        passPhrase = "eXCELLENT@2021"        ' can be any string
        saltValue = "gETvALUES@"        ' can be any string
        hashAlgorithm = "SHA1"             ' can be "MD5"
        passwordIterations = 2                  ' can be any number
        initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
        keySize = 128                ' can be 192 or 128
        If v1 = "" Then
            Return v1
        Else
            Return RijndaelSimple.Decrypt(v1, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
        End If
    End Function

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SrvAddress = txtSrv.Text
        SrvPassword = txtpwd.Text
        DbName = "ExcellentOfflinePOS"
        conn.ConnectionString = "DATA SOURCE=" & SrvAddress & ",1433; Initial Catalog = " & DbName & "; User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;"
        LoadStock(RegKey)
    End Sub

    Private Sub LoadStock(ByVal rKey As String)
        Try
            Using SConn As New SqlConnection(conn.ConnectionString)
                Dim qry As String = "SELECT    ROW_NUMBER() OVER(ORDER BY S.StockName, S.Barcode) AS [No], " &
    "   S.Barcode AS [Item Code], " &
    "   S.StockName AS [Stock Name], " &
    "   S.Catg AS [Category], " &
        "   S.Barcode AS [Barcode], " &
             "ISNULL((SELECT TOP 1 Price From TblPurchase as J WHERE J.rKey = S.rKey  AND J.Store = S.Store and J.Barcode = S.Barcode ORDER BY J.AID DESC),0)  AS [Purchase Price]," &  '"   ISNULL(P.Price,0) AS [Purchase Price], " &
    "   S.Qty AS [Qty], " &
    "   S.Reorder AS [Reorder], " &
    "   S.UName AS [Unit], " &
    "   S.SPrice1 AS [Sale Price 1], " &
    "   S.SPrice2 AS [Sale Price 2], " &
    "   S.PkUName AS [Pack Unit], " &
    "   S.PackSize AS [Pack Size], " &
    "   S.PkSale1 AS [Pack Sale 1], " &
    "   S.PkSale2 AS [Pack Sale 2], " &
     "   S.Store AS [Store],'' AS [None]" &
    " FROM TblStock As S ORDER BY S.StockName, S.Barcode;"

                Dim ds2 As New DataSet
                Me.Cursor = Cursors.WaitCursor
                Using da2 As New SqlDataAdapter(qry, SConn)
                    'da2.SelectCommand.Parameters.Add("@rKey", SqlDbType.NVarChar, 50).Value = rKey
                    da2.Fill(ds2, "E")
                End Using
                Dim dt As DataTable = ds2.Tables("E")
                Dim dr As DataRow = dt.NewRow()
                dt.Rows.Add(dr)
                DGVStock.DataSource = dt
                Me.Cursor = Cursors.Arrow
            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If DGVStock.Rows.Count > 1 Then
                DGTOEXEL(DGVStock, "Stock", RegKey, " Date: " & Today.Date)
            End If
        Catch ex As Exception
        End Try
    End Sub
End Class
