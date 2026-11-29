Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Module SqLite_Function
    Public SqLiteconnString As String = "Data Source={0};Version=3;"
    Public con_off As New SQLiteConnection(SqLiteconnString)

    Dim UC_Shop As UCShop = New UCShop
    Dim UC_SaleOut As UCSaleOut = New UCSaleOut
    Dim UC_Fix As UCFix = New UCFix
    Dim UC_RtnRcd As UCRtnRcd = New UCRtnRcd
    Dim UC_RptBalance As UCRptBalance = New UCRptBalance
    Dim UC_RptInOut As UCRptInOut = New UCRptInOut
    Dim UC_RptPS As UCRpt_PS = New UCRpt_PS

    Dim UC_IOIn As UCOthIn = New UCOthIn
    Public Store_Table As DataTable = Nothing

    Public Store_TableForTransfer As DataTable = Nothing
    Public Store_AccLogin As String = ""
    Dim UC_Pur As UC_P2 = New UC_P2

    Public Function SaveOfflineSale(json As String, ByVal tbl As String) As Boolean
        Try
            Dim jobj As JObject = JObject.Parse(json)

            Dim vno As String = ""
            If jobj("P_Vrlist") IsNot Nothing AndAlso jobj("P_Vrlist").Count() > 3 Then
                vno = jobj("P_Vrlist")(3)("Label").ToString()
            End If

            If String.IsNullOrWhiteSpace(vno) Then
                MsgBox("VrNo မရှိပါ")
                Return False
            End If

            If con_off.State = ConnectionState.Closed Then con_off.Open()
            Using cmd As New SQLiteCommand("INSERT INTO " & tbl & " (IDate,VrNo,SvData) VALUES (@IDate,@VrNo,@SvData)", con_off)
                cmd.Parameters.AddWithValue("@IDate", DateTime.Now.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@VrNo", vno)
                cmd.Parameters.AddWithValue("@SvData", jobj.ToString(Newtonsoft.Json.Formatting.None))
                Dim rows As Integer = cmd.ExecuteNonQuery()
                Return rows > 0
            End Using

        Catch ex As Exception
            MsgBox("SqLite Er. " & ex.Message)
            Return False

        Finally
            If con_off.State = ConnectionState.Open Then con_off.Close()
        End Try
    End Function
    Public Function AllLoadCust() As DataTable
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select CName From TblCProfile", conn)
            '    da.Fill(ds, "E")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
                da.Fill(ds, "E")
            'End If

            Dim R As DataRow = ds.Tables("E").NewRow
            R("CName") = ""
            ds.Tables("E").Rows.InsertAt(R, 0)

            Return ds.Tables("E")

        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Function AllLoadSupplier() As DataTable
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select SName From TblSProfile", conn)
            '    da.Fill(ds, "E")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
                da.Fill(ds, "E")
            'End If

            Dim R As DataRow = ds.Tables("E").NewRow
            R("SName") = ""
            ds.Tables("E").Rows.InsertAt(R, 0)

            'FrmFindOutAmt.cboSup.DataSource = ds.Tables("E")
            'FrmFindOutAmt.cboSup.DisplayMember = "SName"
            Return ds.Tables("E")
        Catch ex As Exception
            Return Nothing
        End Try
    End Function
    Public Sub StoreTransferLoad()
        Dim ds As New DataSet
        ds = New DataSet()
        'If SrvCloud = "f" Then
        '    Dim da As SqlDataAdapter
        '    da = New SqlDataAdapter("Select Store From TblStore", conn)
        '    da.Fill(ds, "A")
        'Else
        Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
            da.Fill(ds, "A")
        'End If

        Dim R_ As DataRow = ds.Tables("A").NewRow
        R_("Store") = ""
        ds.Tables("A").Rows.InsertAt(R_, 0)
        Store_TableForTransfer = ds.Tables("A")
    End Sub
    Public Sub AllStoreLoad()
        If Store_AccLogin = "" Then
            Dim ds As New DataSet
            ds = New DataSet()
            'If SrvCloud = "f" Then
            '    Dim da As SqlDataAdapter
            '    da = New SqlDataAdapter("Select Store From TblStore", conn)
            '    da.Fill(ds, "A")
            'Else
            Dim da As SQLiteDataAdapter
                da = New SQLiteDataAdapter("Select Store From TblStore", con_off)
                da.Fill(ds, "A")
            'End If

            Dim R As DataRow = ds.Tables("A").NewRow
            R("Store") = ""
            ds.Tables("A").Rows.InsertAt(R, 0)
            Store_Table = ds.Tables("A")
        Else
            Dim dt_Src As New DataTable()
            dt_Src.Columns.AddRange(New DataColumn() {
              New DataColumn("Store", GetType(String))})
            Dim StDta() As String = Store_AccLogin.Split("£")
            For i As Integer = 0 To StDta.Length - 1
                dt_Src.Rows.Add(StDta(i))
            Next
            Dim R As DataRow = dt_Src.NewRow
            R("Store") = ""
            dt_Src.Rows.InsertAt(R, 0)
            Store_Table = dt_Src
        End If
        StoreTransferLoad()
        FrmFindInAmt.cboStation.DataSource = Store_Table ' ds.Tables("A")
        FrmFindInAmt.cboStation.DisplayMember = "Store"

        FrmFindOutAmt.cboStation.DataSource = Store_Table ' ds.Tables("A")
        FrmFindOutAmt.cboStation.DisplayMember = "Store"

        frmFindFix.cboStation.DataSource = Store_Table ' ds.Tables("A")
        frmFindFix.cboStation.DisplayMember = "Store"

        FrmInEditAmt.cboStation.DataSource = Store_Table 'ds.Tables("A")
        FrmInEditAmt.cboStation.DisplayMember = "Store"

        FrmOutEditAmt.cboStation.DataSource = Store_Table 'ds.Tables("A")
        FrmOutEditAmt.cboStation.DisplayMember = "Store"

        FrmFindPVrNo.cboStore.DataSource = Store_Table ' ds.Tables("A")
        FrmFindPVrNo.cboStore.DisplayMember = "Store"

        FrmFindSVrNo.cboStore.DataSource = Store_Table
        FrmFindSVrNo.cboStore.DisplayMember = "Store"

        FrmFindRePrintVr.cboStore.DataSource = Store_Table
        FrmFindRePrintVr.cboStore.DisplayMember = "Store"
        'Store_Table = Store_Table 'ds.Tables("A")
    End Sub
    Public Sub create_sqlite_database()
        Dim PosDb As String = Application.StartupPath & "\ExPosOffile.db3"
        If Not My.Computer.FileSystem.FileExists(PosDb) Then
            Try
                ' Create the SQLite database
                SQLiteConnection.CreateFile(PosDb)
                '  MessageBox.Show("Database Created...")
            Catch ex As Exception
                MessageBox.Show("Database Created Failed...")
            End Try
        End If
    End Sub

    Public Function CreateTBL_Off(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            If con_off.State = ConnectionState.Open Then con_off.Close()
            If ex.Message = "unable to open database file" Then
                create_sqlite_database()
            End If
            Return False
        End Try
    End Function
    Public Function Chk_Db_Off(ByVal v1 As String) As Boolean
        Try
            Dim sqladp As SQLiteDataAdapter = New SQLiteDataAdapter(v1, con_off)
            Dim ds As New DataSet
            sqladp.Fill(ds, "Table")
            If ds.Tables("Table").Rows.Count > 0 Then
                Return True
            Else
                Return True
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetString_to_ID_off(ByVal v1 As String) As Integer
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function GetString_to_Double_off(ByVal v1 As String) As Double
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ChangeNumber(ds.Tables("E").Rows(0).Item(0).ToString)
            Else
                Return 0
            End If
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Public Function GetID_to_String_off4val(ByVal v1 As String) As Array
        Dim Rtn() As String
        ReDim Rtn(3)
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Rtn(0) = ds.Tables("E").Rows(0).Item(0).ToString
                Rtn(1) = ds.Tables("E").Rows(0).Item(1).ToString
                Rtn(2) = ds.Tables("E").Rows(0).Item(2).ToString
                Rtn(3) = ds.Tables("E").Rows(0).Item(3).ToString
                Return Rtn
            Else
                Rtn(0) = ""
                Rtn(1) = ""
                Rtn(2) = ""
                Rtn(3) = ""

                Return Rtn
            End If
        Catch ex As Exception

            Rtn(0) = ""
            Rtn(1) = ""
            Rtn(2) = ""
            Rtn(3) = ""
            Return Rtn
        End Try
    End Function
    Public Function GetID_to_String_off(ByVal v1 As String) As String
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                Return ds.Tables("E").Rows(0).Item(0).ToString
            Else
                Return ""
            End If
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Sub FillCopy_SqLite_Dt(ByVal sLiteQry As String, ByVal tname As String, ByVal dt As DataTable)
        If CreateTBL_Off(sLiteQry) = True Then
            Try
                If dt.Rows.Count > 0 Then
                    Dim ClmName As String = ""
                    Dim Clm_Count As Integer = dt.Columns.Count - 1
                    For i As Integer = 0 To Clm_Count
                        ClmName = ClmName & dt.Columns(i).ColumnName
                        If i <> Clm_Count Then
                            ClmName = ClmName & ","
                        End If
                    Next
                    Dim Ins_1 As String = "Insert Into " & tname & " (" & ClmName & ") values "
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

            Catch Ex As Exception
                MsgBox("Copy " & tname & " Data to offline datebase error, Error Details: " & Ex.Message)
            End Try
        End If
        'End If
    End Sub

End Module
