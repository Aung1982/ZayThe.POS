Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Threading
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Module Module1

    Public RegKey As String
    Public DbName As String

    Public HttpPrefix As String
    Public PublicSessionKey As String
    Public PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Public Function CreateTBL_Off(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            MsgBox("SqLite Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function


End Module

Public Class ApiResult
    Public Property Table As DataTable       'Return DataTable
    Public Property Message As String        'Return Message
    Public Property Success As Boolean       'Return Boolean
    Public Property val_1 As String         'Return Double
    Public Property val_2 As String         'Return Integer
    Public Property ErrorCode As Integer     'Return Error Code (optional)
    Public Property Extra As Object          'Return Any Object
    Public Property val_3 As String
End Class
