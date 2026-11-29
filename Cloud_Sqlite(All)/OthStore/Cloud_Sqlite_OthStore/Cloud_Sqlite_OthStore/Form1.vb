Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class Form1
    'Dim StoreList As String

    Public Sub SqLite_IniCopy(ByVal tp As String)

        Dim comp1 As String = ""
        Dim comp2 As String = ""

        Dim SrvC As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";"
        Dim SConn As New SqlConnection(SrvC)

        Dim Str() As String = tp.Split("£")

        For k As Integer = 0 To Str.Count - 1
            If Str(k) <> "" Then comp2 = comp2 & FillCopy_SqLite_Stock("TblStock", RegKey, SConn, Str(k)) & "£"
        Next

        comp1 = comp1 & FillCopy_SqLite_PPrice("TblPurchasePrice", RegKey, SConn) '& "£"
        If comp1 <> "" Then
            FillCopy_SqLite_PPrice_Sp("TblPurchasePrice", RegKey, SConn)
        End If

        If comp2 <> "" Then
            Dim RtnSt() As String = comp2.Split("£")
            For k As Integer = 0 To RtnSt.Count - 1
                If RtnSt(k) <> "" Then
                    FillCopy_SqLite_Stock_Sp("TblStock", RegKey, SConn, RtnSt(k))
                End If
            Next
        End If
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        SqLite_IniCopy(e.Argument)
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        End
    End Sub
    Public Function FillCopy_SqLite_Stock_Sp(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal st As String) As String
        ' Dim qylite As String = " Where Store = '" & st & "'"
        Dim qySql As String = " and Store = N'" & st & "'"
        'exec Get_Stock 700,1,'',N'Main Store'
        Try
            Dim rCount As Integer = GetString_to_IDConn("Select Count(AID) From TblStock Where rKey = '" & rkey & "'" + qySql, conn_)
            Dim pg As Integer = rCount \ 2000
            Dim ck As Double = rCount Mod 2000
            If ck > 0 Then pg += 1
            For g As Integer = 0 To pg - 1
                'If g = 0 Then
                '    If CreateTBL_Off("Delete From " & TblName & qylite) = False Then
                '        Return ""
                '    End If
                'End If
                Dim sql_cmnd As SqlCommand = New SqlCommand("Get_Stock", conn_)
                sql_cmnd.CommandType = CommandType.StoredProcedure
                sql_cmnd.Parameters.AddWithValue("@pagesize", SqlDbType.Int).Value = 2000
                sql_cmnd.Parameters.AddWithValue("@pagenum", SqlDbType.Int).Value = g + 1
                sql_cmnd.Parameters.AddWithValue("@rky", SqlDbType.NVarChar).Value = rkey
                sql_cmnd.Parameters.AddWithValue("@stro", SqlDbType.NVarChar).Value = st
                Dim sa As New SqlDataAdapter(sql_cmnd)

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sql_cmnd)
                da.Fill(ds, "A")
                Dim dt As DataTable = ds.Tables("A")
                If dt.Rows.Count > 0 Then
                    '  CreateTBL_Off("Delete From " & TblName & qylite)
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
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
                    'Else
                    '  CreateTBL_Off("Delete From " & TblName & qylite)
                End If
            Next
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try

    End Function
    Public Function FillCopy_SqLite_PPrice_Sp(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection) As String
        Try
            CreateTBL_Off("Delete From " & TblName)
            Dim rCount As Integer = GetString_to_IDConn("Select Count(AID) From TblPurchasePrice Where rKey = '" & rkey & "'", conn_)
            Dim pg As Integer = rCount \ 2000
            Dim ck As Double = rCount Mod 2000
            If ck > 0 Then pg += 1
            For g As Integer = 0 To pg - 1
                Dim sql_cmnd As SqlCommand = New SqlCommand("Get_PPrice", conn_)
                sql_cmnd.CommandType = CommandType.StoredProcedure
                sql_cmnd.Parameters.AddWithValue("@pagesize", SqlDbType.Int).Value = 2000
                sql_cmnd.Parameters.AddWithValue("@pagenum", SqlDbType.Int).Value = g + 1
                sql_cmnd.Parameters.AddWithValue("@rky", SqlDbType.NVarChar).Value = rkey
                sql_cmnd.Parameters.AddWithValue("@stro", SqlDbType.NVarChar).Value = ""
                Dim sa As New SqlDataAdapter(sql_cmnd)

                Dim ds As New DataSet
                ds = New DataSet()
                Dim da As SqlDataAdapter
                da = New SqlDataAdapter(sql_cmnd)
                da.Fill(ds, "A")
                Dim dt As DataTable = ds.Tables("A")
                If dt.Rows.Count > 0 Then

                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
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
                End If
            Next
            Return ""
        Catch Ex As Exception
            Return TblName
        End Try

    End Function
    Public Function FillCopy_SqLite_Stock(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection, ByVal Sto As String) As String
        Dim qLite As String = " Where Store = '" & Sto & "'"
        Dim sqQy As String = " and Store = N'" & Sto & "'"
        'Dim DelSq As String = "Delete From " & TblName & qLite
        'If CreateTBL_Off(DelSq) = True Then
        Try
            Dim QQ As String = "AID,Barcode,StockName,Catg,Qty,Reorder,UName,Store,PackSize,CrStd,"
            QQ = QQ + "SPrice1,SPrice2,SPrice3,SPrice4,"
            QQ = QQ + "ISNULL(D1,0) As D1,ISNULL(D2,0) As D2,ISNULL(D3,0) As D3,ISNULL(D4,0) As D4,"
            QQ = QQ + "FSPrice1,FSPrice2,FSPrice3,FSPrice4,"
            QQ = QQ + "PkSale1,PkSale2,PkSale3,PkSale4,"
            QQ = QQ + "FPkSale1,FPkSale2,FPkSale3,FPkSale4,"
            'QQ = QQ + "0 As Price,"
            QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and D.Store = S.Store and rKey = '" + rkey + "' Order By AID DESC),0) As Price,"
            QQ = QQ + "0 As FPrice,"
            QQ = QQ + "DSP1,DSP2,DSP3,DSP4,ISNULL(PkUName,'') as PkUName"
            Dim str As String = "Select  " + QQ + " From TblStock As S Where rKey = '" & rkey & "'" & sqQy
            'QQ = QQ + "ISNULL((Select Top(1) D.Price from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + rkey + "' Order By AID DESC),0) As Price,"
            'QQ = QQ + "ISNULL((Select Top(1) D.FPrice from TblPurchase As D where D.Barcode = S.Barcode and rKey = '" + rkey + "'  Order By AID DESC),0) As FPrice,"
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(str, conn_)
            da.Fill(ds, "A")
            Dim dt As DataTable = ds.Tables("A")
            Dim DelSq As String = "Delete From " & TblName & qLite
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
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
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
                End If
            End If
            Return ""
        Catch Ex As Exception
            Return Sto
        End Try
        'Else
        '    Return ""
        'End If
    End Function
    Public Function FillCopy_SqLite_PPrice(ByVal TblName As String, ByVal rkey As String, ByVal conn_ As SqlConnection) As String
        'Dim DelSq As String = "Delete From " & TblName & " Where Store = '" & Sto & "'"
        'If CreateTBL_Off(DelSq) = True Then
        Try
            Dim str As String = "Select AID,SName,Qty,Price,Store From TblPurchasePrice Where rKey = '" + rkey + "'" ' and Store = N'" & Sto & "'"
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(str, conn_)
            da.Fill(ds, "A")
            Dim dt As DataTable = ds.Tables("A")
            Dim DelSq As String = "Delete From " & TblName '& " Where Store = '" & Sto & "'"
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
                    Dim Ins_1 As String = "Insert Into " & TblName & " (" & ClmName & ") values "
                    For k As Integer = 0 To dt.Rows.Count - 1
                        Dim Add_Dta As String = "("
                        For j As Integer = 0 To Clm_Count
                            With dt
                                If j = Clm_Count Then
                                    Add_Dta = Add_Dta & "'" & .Rows(k).Item(j) & "'"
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
                End If
            End If
            Return ""
            Catch Ex As Exception
            Return "Err"
        End Try
        'Else
        '    Return ""
        'End If
    End Function
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.WindowState = FormWindowState.Minimized
        LoadRegXml()
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
            LoadRegDemoXml()
        End If
        If RegKey = "" Or DbName = "" Or SrvAddress = "" Or SrvPassword = "" Then
            End
        End If
        SrvIPAddress = SrvAddress.Replace("-", ".")
        Dim StoreList As String = ChkOwner()
        BackgroundWorker2.RunWorkerAsync(StoreList)
        '"Counter-10£Counter-Z8£Counter-Z9£ငွေဖြည့်ကဒ်  (လက်လီ )£ငွေဖြည့်ကဒ်  (လက္ကား)£Memory Card (လက်လီ)£Power Bank  လက်လီ £ဘားတိုင်(လက်လီ)£Battery (လက်လီ)£Fan(လက်လီ)£Phone Accessary Modelစုံ£Phone Stand(လက်လီ)£ှSingtech£ကြွက်မှီးတိုင်/ကြိုးဖုန်းပလပ်ကြိုး(လက်လီ)£Camera(လက်လီ)£TRI POD(လက်လီ)£ဒုတိယထပ် Remax အရောင်း£Cover/စာအုပ်အိတ်(လက်လီ)£ခါးချိတ်အိတ်/Golar အိတ်(လက်လီ)£မှန်မကွဲ(လက်လီ)£Mytel Sim Card (အရောင်း)£ဆိုင်ပေး လက်ဆောင်များ£Computer£ှSelfie Stick(လက်လီ)£ှှSpeaker(လက်လီ)£Bluetooth(လက်လီ)£Chargerစုံ(လက်လီ)£နားကြပ်စုံ(လက်လီ)£Gift box(ဗူးစုံ)£Counter - Mi(အခွန်မပါ)£Counter -  Realme  £Counter -  i phone£Counter -  Honor£Counter -  Vivo£Counter -  Huawei£Counter -  Oppo£Counter -  Samsung£Counter -  Mi£Counter -  Meizu£Counter -  Singtech£Counter -  Nokia£Counter -  Mi (Official)£Counter -  TECNO+GIONEE£Counter-Itel£Counter-Infinix£Shop 2£ရေလုံအိတ်(လက်လီ)£Ooredoo Sim Card(အရောင်း)£Telenor Sim Card(အရောင်း)£MEC Sim Card(အရောင်း)£MPT Sim Card (အရောင်း)£Counter -  Huawei£")
        '
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA
    End Function

End Class
