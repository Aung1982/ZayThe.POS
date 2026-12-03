Option Strict On
Option Explicit On
Option Infer On

Imports System
Imports System.Data
Imports System.Data.SQLite
Imports System.IO
Imports System.Linq
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

' Existing TblStock cache, one customer database per SQLite file.
' Run from the existing download worker; do not share its connection with the UI.
Public Module StockCacheSync
    Private ReadOnly Fields As String() =
        ("AID Barcode StockName Catg Qty Reorder UName Store PackSize CrStd " &
         "SPrice1 SPrice2 SPrice3 SPrice4 D1 D2 D3 D4 FSPrice1 FSPrice2 FSPrice3 FSPrice4 " &
         "PkSale1 PkSale2 PkSale3 PkSale4 FPkSale1 FPkSale2 FPkSale3 FPkSale4 " &
         "Price FPrice DSP1 DSP2 DSP3 DSP4 SrtSName").Split(" "c)

    Public Sub SyncStock(connectionString As String, rKey As String, store As String, fetchJson As Func(Of JObject, String), makeSearchName As Func(Of String, String))
        If String.IsNullOrWhiteSpace(rKey) OrElse String.IsNullOrWhiteSpace(store) Then
            Throw New ArgumentException("Stock sync requires rKey and store.")
        End If

        Using cn As New SQLiteConnection(connectionString)
            cn.Open()
            Using cmd As New SQLiteCommand(
                "CREATE TABLE IF NOT EXISTS StockCacheCheckpoint (" &
                "rKey TEXT NOT NULL, Store TEXT NOT NULL, LastVersion INTEGER NOT NULL, " &
                "PRIMARY KEY(rKey,Store));", cn)
                cmd.ExecuteNonQuery()
                cmd.CommandText = "CREATE INDEX IF NOT EXISTS IX_StockCache_Store_AID ON TblStock(Store,AID);"
                cmd.ExecuteNonQuery()
            End Using

            Dim previous = ReadVersion(cn, Nothing, rKey, store)
            Dim request As New JObject From {
                {"rkey", New JValue(rKey)}, {"store", New JValue(store)},
                {"lastVersion", If(previous.HasValue, New JValue(previous.GetValueOrDefault()), JValue.CreateNull())}
            }

            ' Fetch before opening a write transaction. Preserve text that looks like dates.
            Dim reply As JObject
            Using input As New StringReader(fetchJson(request))
                Using reader As New JsonTextReader(input)
                    reader.DateParseHandling = DateParseHandling.None
                    reply = JObject.Load(reader)
                End Using
            End Using

            Dim mode = CStr(reply("mode"))
            Dim versionToken = reply("nextVersion")
            Dim rows = TryCast(reply("rows"), JArray)
            Dim ids = reply("currentIds")
            If (mode <> "full" AndAlso mode <> "delta") OrElse rows Is Nothing OrElse
                versionToken Is Nothing OrElse versionToken.Type <> JTokenType.Integer OrElse
                ids Is Nothing OrElse (ids.Type <> JTokenType.Array AndAlso ids.Type <> JTokenType.Null) Then
                Throw New InvalidDataException("Invalid stock sync response.")
            End If

            Dim nextVersion = CLng(versionToken)
            If nextVersion < 0 OrElse (mode = "delta" AndAlso
                (Not previous.HasValue OrElse nextVersion < previous.GetValueOrDefault())) Then
                Throw New InvalidDataException("Invalid stock sync version.")
            End If

            Using tx = cn.BeginTransaction()
                ' A second download may have finished while this HTTP request was in flight.
                If Not Nullable.Equals(ReadVersion(cn, tx, rKey, store), previous) Then
                    Throw New InvalidOperationException("Stock cache changed during download. Retry sync.")
                End If
                If mode = "full" Then
                    Using cmd As New SQLiteCommand("DELETE FROM TblStock WHERE Store=@store", cn, tx)
                        cmd.Parameters.AddWithValue("@store", store)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
                If rows.Count > 0 Then SaveRows(cn, tx, store, rows, mode = "full", makeSearchName)
                If ids.Type = JTokenType.Array Then RemoveMissing(cn, tx, store, DirectCast(ids, JArray))

                If Not previous.HasValue OrElse nextVersion <> previous.GetValueOrDefault() Then
                    Using cmd As New SQLiteCommand(
                        "INSERT OR REPLACE INTO StockCacheCheckpoint(rKey,Store,LastVersion) " &
                        "VALUES(@key,@store,@version)", cn, tx)
                        cmd.Parameters.AddWithValue("@key", rKey)
                        cmd.Parameters.AddWithValue("@store", store)
                        cmd.Parameters.AddWithValue("@version", nextVersion)
                        cmd.ExecuteNonQuery()
                    End Using
                End If
                tx.Commit()
            End Using
        End Using
    End Sub

    Private Function ReadVersion(cn As SQLiteConnection, tx As SQLiteTransaction,
                                 rKey As String, store As String) As Long?
        Using cmd As New SQLiteCommand(
            "SELECT LastVersion FROM StockCacheCheckpoint WHERE rKey=@key AND Store=@store", cn, tx)
            cmd.Parameters.AddWithValue("@key", rKey)
            cmd.Parameters.AddWithValue("@store", store)
            Dim value = cmd.ExecuteScalar()
            If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
            Return Convert.ToInt64(value)
        End Using
    End Function

    Private Sub SaveRows(cn As SQLiteConnection, tx As SQLiteTransaction, store As String,
                         rows As JArray, full As Boolean, makeSearchName As Func(Of String, String))
        Dim insertSql = "INSERT INTO TblStock (" & String.Join(",", Fields) & ") VALUES (" &
                        String.Join(",", Fields.Select(Function(f) "@" & f)) & ")"
        Dim assignments = Fields.Where(Function(f) f <> "Store" AndAlso f <> "AID").
                                 Select(Function(f) f & "=@" & f)
        Dim updateSql = "UPDATE TblStock SET " & String.Join(",", assignments) & " WHERE Store=@Store AND AID=@AID"
        Using ins As New SQLiteCommand(insertSql, cn, tx), upd As New SQLiteCommand(updateSql, cn, tx)
            For Each field In Fields
                ins.Parameters.Add(New SQLiteParameter("@" & field))
                upd.Parameters.Add(New SQLiteParameter("@" & field))
            Next
            For Each item In rows
                Dim row = TryCast(item, JObject)
                If row Is Nothing OrElse row("AID") Is Nothing OrElse row("AID").Type <> JTokenType.Integer OrElse
                    Not String.Equals(CStr(row("Store")), store, StringComparison.OrdinalIgnoreCase) Then
                    Throw New InvalidDataException("Invalid stock AID or store.")
                End If
                For Each field In Fields
                    Dim value As Object
                    Select Case field
                        Case "SrtSName"
                            value = makeSearchName(If(CStr(row("StockName")), ""))
                        Case "Store"
                            value = store
                        Case Else
                            Dim token = TryCast(row(field), JValue)
                            If token Is Nothing Then Throw New InvalidDataException("Missing stock field: " & field)
                            value = token.Value
                    End Select
                    ins.Parameters("@" & field).Value = If(value, DBNull.Value)
                    If Not full Then upd.Parameters("@" & field).Value = If(value, DBNull.Value)
                Next
                If full OrElse upd.ExecuteNonQuery() = 0 Then ins.ExecuteNonQuery()
            Next
        End Using
    End Sub

    Private Sub RemoveMissing(cn As SQLiteConnection, tx As SQLiteTransaction, store As String, ids As JArray)
        ' currentIds is an array of objects, e.g. [{"AID":529596}].
        Using cmd As New SQLiteCommand(
            "CREATE TEMP TABLE IF NOT EXISTS StockKeepIds(AID INTEGER PRIMARY KEY)", cn, tx)
            cmd.ExecuteNonQuery()
            cmd.CommandText = "DELETE FROM temp.StockKeepIds"
            cmd.ExecuteNonQuery()
            cmd.CommandText = "INSERT INTO temp.StockKeepIds(AID) VALUES(@id)"
            cmd.Parameters.Add("@id", DbType.Int64)
            For Each item In ids
                Dim obj = TryCast(item, JObject)
                If obj Is Nothing OrElse obj("AID") Is Nothing OrElse obj("AID").Type <> JTokenType.Integer Then
                    Throw New InvalidDataException("Invalid AID in currentIds.")
                End If
                cmd.Parameters("@id").Value = CLng(obj("AID"))
                cmd.ExecuteNonQuery()
            Next
            cmd.Parameters.Clear()
            cmd.CommandText = "DELETE FROM TblStock WHERE Store=@store AND NOT EXISTS " &
                              "(SELECT 1 FROM temp.StockKeepIds AS k WHERE k.AID=TblStock.AID)"
            cmd.Parameters.AddWithValue("@store", store)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
End Module
