Imports System.Data.SqlClient
Imports System.Data.SQLite

Module Mud_OfflineToOnline

    Public Sub OfflineSaleOnline() 'ByVal TbAID As Integer)
        Try
            Dim ds As New DataSet
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select AID,SvData,VrNo From TblOffSale order by AID ASC", con_off) ''  Where VrNo IS NOT NULL
            da.Fill(ds, "E")
            If ds.Tables("E").Rows.Count > 0 Then
                For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
                    If ds.Tables("E").Rows(k).Item("VrNo").ToString <> "" And ds.Tables("E").Rows(k).Item("SvData").ToString <> "" Then
                        Dim jsonStr As String = ds.Tables("E").Rows(k).Item("SvData").ToString
                        Dim CompleteStd As Boolean = False
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/SaveSale", jsonStr)
                        'Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi_ForSale("Sale/SaveSale3", jsonStr, "1")
                        If responseDictnew.ContainsKey("message") Then
                            CompleteStd = responseDictnew("std")
                        End If
                        If CompleteStd = False Then
                            SaveOfflineSale(jsonStr, "TblErrLog")
                        End If
                        CreateTBL_Off("Delete From TblOffSale Where AID = '" & ds.Tables("E").Rows(k).Item("AID").ToString & "'")
                    End If

                Next
            End If
        Catch ex As Exception
            '   MsgBox("Error Offfline Sale to Online Sale. " & ex.Message)
        End Try
    End Sub

    'Public Sub OfflineSaleOnline() 'ByVal TbAID As Integer)
    '    Try
    '        Dim Exq As String = ""
    '        Dim ds As New DataSet
    '        Dim da As SQLiteDataAdapter
    '        da = New SQLiteDataAdapter("Select AID,SvData,SvData2,VrNo From TblOffSale order by AID ASC", con_off) ''  Where VrNo IS NOT NULL
    '        da.Fill(ds, "E")
    '        'Await Task.Run(Function() da.Fill(ds, "E"))
    '        If ds.Tables("E").Rows.Count > 0 Then
    '            For k As Integer = 0 To ds.Tables("E").Rows.Count - 1
    '                If ds.Tables("E").Rows(k).Item("VrNo").ToString <> "" Then
    '                    'Dim chk_On_VrNo As Integer = GetString_to_ID("Select Top(1) AID From TblSale Where VNo = N'" +
    '                    'ds.Tables("E").Rows(k).Item("VrNo").ToString + "' and rKey = '" + RegKey + "'")
    '                    'If chk_On_VrNo = 0 Then
    '                    Exq = Exq & ds.Tables("E").Rows(k).Item("SvData").ToString
    '                    If ds.Tables("E").Rows(k).Item("SvData2").ToString <> "" Then
    '                        Dim Exq_2Qury() As String = ds.Tables("E").Rows(k).Item("SvData2").ToString.Split("£")
    '                        For i As Integer = 0 To Exq_2Qury.Length - 1
    '                            If Exq_2Qury(i) <> "" Then
    '                                Dim Gt_() As String = Exq_2Qury(i).Split("§")
    '                                Exq = Exq & Gt_(0)
    '                                Exq = Exq & GetPPrice(Gt_(2), Gt_(1))
    '                            End If
    '                        Next
    '                    End If
    '                    'End If
    '                Else
    '                    'New Change
    '                    If ds.Tables("E").Rows(k).Item("SvData2").ToString = "" And ds.Tables("E").Rows(k).Item("SvData").ToString <> "" Then
    '                        Dim Exq_2Qury() As String = ds.Tables("E").Rows(k).Item("SvData2").ToString.Split("£")
    '                        For i As Integer = 0 To Exq_2Qury.Length - 1
    '                            If Exq_2Qury(i) <> "" Then
    '                                Dim Gt_() As String = Exq_2Qury(i).Split("§")
    '                                Exq = Exq & Gt_(0)
    '                                Exq = Exq & GetPPrice(Gt_(2), Gt_(1))
    '                            End If
    '                        Next
    '                    End If
    '                    'End Change
    '                    CreateTBL_Off("Delete From TblOffSale Where AID = '" &
    '                                  ds.Tables("E").Rows(k).Item("AID").ToString & "'")
    '                End If

    '                If Exq <> "" Then
    '                    If DoSaleProcedure(Exq, ds.Tables("E").Rows(k).Item("VrNo").ToString) = True Then
    '                        Exq = ""
    '                        If CreateTBL_Off("Delete From TblOffSale Where AID = '" &
    '                                         ds.Tables("E").Rows(k).Item("AID").ToString & "'") = False Then
    '                        End If
    '                    Else
    '                        Dim SqLiteSave As String = "INSERT INTO TblErrLog (IDate,SvData,SvData2) values ('" &
    '                            Today.Date & "',""" & Exq & """,'Sale')"
    '                        CreateTBL_Off(SqLiteSave)
    '                        Exq = ""
    '                    End If
    '                Else
    '                    If CreateTBL_Off("Delete From TblOffSale Where AID = '" &
    '                                     ds.Tables("E").Rows(k).Item("AID").ToString & "'") = False Then
    '                        '    MsgBox("Error.")
    '                    End If
    '                End If
    '                'End Excute
    '            Next
    '        End If
    '    Catch ex As Exception
    '        '   MsgBox("Error Offfline Sale to Online Sale. " & ex.Message)
    '    End Try
    'End Sub
    'Private Function GetPPrice(ByVal BCode As String, ByVal Qty As Double) As String
    '    Dim Rtn As String = ""
    '    Dim LoopCount As Integer = 0
    '    Dim OQty As Double = Qty
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    Dim Sq_ As String = "Select Qty,AID,Price from TblPurchasePrice Where SName = N'" & BCode & "' and rKey = '" & RegKey & "' and Qty > 0 Order By AID ASC"
    '    da1 = New SqlDataAdapter(Sq_, conn) ' and Store = N'" & St & "'
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    LoopCount += 1
    '                    If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = Qty - '" & OQty & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    Return Rtn
    '                Else
    '                    LoopCount += 1
    '                    OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
    '                    Rtn = Rtn & "Delete From TblPurchasePrice  WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If
    '    ' RtnLst(0) = 0
    '    'RtnLst(0) = ""
    '    Return Rtn
    'End Function
End Module
