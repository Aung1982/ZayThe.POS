Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Net
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json
Imports System.Threading.Tasks
Imports System.IO
Imports Microsoft.VisualBasic.FileIO
Imports System.Net.WebRequestMethods
Imports File = System.IO.File
Imports System.IO.Compression
Imports Newtonsoft.Json.Linq

Public Class Form1
    Public sf_SrvPcPwd As String
    Public New_fileName As String
    Private Item_row_limit As Integer = 0

    Public Sub SqLite_IniCopy(ByVal tp As String)

        Dim RtnStr As String = FillCopy_SqLite_Stock("TblStock", tp)
        If RtnStr <> "" Then
            RtnStr = FillCopy_SqLite_Stock("TblStock", tp)
        End If
        'End If
        'LogoutApiSession()
        'Application.Exit()
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        SqLite_IniCopy(e.Argument)
    End Sub
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted

        LogoutApiSession()
        Application.Exit()
    End Sub

    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal st As String) As String
        Try
            Dim jsonObject As New JObject()
            jsonObject("rkey") = RegKey
            jsonObject("qy") = " Where S.rKey = '" & RegKey & "' and S.Store = N'" & st & "'"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Updated/getStock", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                Return ""
            End If
            Dim DelSq As String = "Delete From " & TblName '& qylite
            If CreateTBL_Off(DelSq) = True Then
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    ClmName = ClmName & ",SrtSName"
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "','" & MMWords(.Rows(k).Item("StockName")) & "'"
                                Else
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "',"
                                End If
                            End With
                        Next
                        If k = dt.Rows.Count - 1 Then
                            Add_Dta = Add_Dta & ");"
                        Else
                            Add_Dta = Add_Dta & "),"
                        End If
                        Ins_1 = Ins_1 & Add_Dta
                    Next
                    CreateTBL_Off(Ins_1)
                Else
                    ' Dim DelSq As String = "Delete From " & TblName & qylite
                    CreateTBL_Off(DelSq)
                End If
            End If
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try
        'Else
        '    Return ""
        'End If
    End Function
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
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        Me.WindowState = FormWindowState.Minimized

        Dim g_ = ChkOwner()
        Dim App_D() As String = g_.Split("£")
        Dim Store As String = App_D(0)
        RegKey = App_D(1)
        'PublicSessionKey = App_D(2)
        HttpPrefix = App_D(3)
        DbName = App_D(4)
        'Item_row_limit = ChangeNumber(App_D(2))
        Dim apiKey As ApiResult = StartupApiSession() ' အသစ်ထည့်ထား  get seasion Key
        If Not apiKey.Success Then
            MsgBox(apiKey.Message)
            Exit Sub
        End If
        BackgroundWorker2.RunWorkerAsync(Store)
        'SqLite_IniCopy(Store)
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return "Main Store£mPosReg1033£B92956190C2C0B7599BE082914803E344073B54BC2BC9E4958EB17E45156C604£https://tharapi.zaythe.shop£Ex_mPOS2021116_185158"

    End Function

End Class
