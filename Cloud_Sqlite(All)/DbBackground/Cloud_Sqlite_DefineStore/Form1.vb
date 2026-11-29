Imports System.ComponentModel
Imports System.Data.SqlClient

Public Class Form1
    Private SConn As New SqlConnection
    Private rAccNo As String
    Public Sub SqLite_IniCopy()

        Try
            Dim Q1 As String = ""
            Dim Q2 As String = ""
            Dim Qry_Login As String = "http://" & SrvIPAddress & ":8090/api/Global/getStockUpdate/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & rAccNo
            Dim dt As DataTable = Api_DtTable(Qry_Login)
            If dt.Rows().Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    With dt.Rows(j)
                        Dim tmp As String = .Item("Qry").ToString.Replace("£", "'")
                        Dim St() As String = tmp.Split("¢")
                        If St.Length >= 4 Then
                            Dim spl As Integer = St.Length \ 4
                            For g As Integer = 0 To spl - 1
                                If St(g * 4) <> "" And St((g * 4) + 1) <> "" And St((g * 4) + 2) <> "" And St((g * 4) + 3) <> "" Then
                                    If GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & St((g * 4) + 2) &
                                                           "') and UPPER(Store) = UPPER('" & St((g * 4) + 3) & "')") = "" Then
                                        Dim updQry As String = St((g * 4) + 0)
                                        If updQry <> "" Then CreateTBL_OffNonRtn(updQry)
                                        'CreateTBL_OffNonRtn(St((g * 4) + 0))
                                    Else
                                        Q1 = Q1 & St((g * 4) + 1)
                                    End If
                                End If
                            Next
                            'Dim spl As Integer = St.Length \ 4
                            'For g As Integer = 0 To spl - 1
                            '    If St(g * 4) <> "" And St((g * 4) + 1) <> "" And St((g * 4) + 2) <> "" And St((g * 4) + 3) <> "" Then
                            '        If GetID_to_String_off("Select StockName From TblStock Where UPPER(StockName) = UPPER('" & St((g * 4) + 2) &
                            '                               "') and UPPER(Store) = UPPER('" & St((g * 4) + 3) & "')") = "" Then
                            '            Dim updQry As String = St((g * 4) + 0)
                            '            If updQry <> "" Then CreateTBL_OffNonRtn(St((g * 4) + 0))
                            '        Else
                            '            Q1 = Q1 & St((g * 4) + 1)
                            '        End If
                            '    End If
                            'Next
                        Else
                            '"Cyrrency©0©" & M_
                            Dim St_SC() As String = tmp.Split("©")
                            Select Case St_SC.Length
                                Case 2
                                    Q1 = Q1 & St_SC(1)
                                Case 3
                                    If St_SC(0) = "Currency" Then
                                        CreateTBL_OffNonRtn(St_SC(2))
                                        Dim Max_AID As Integer = GetString_to_ID_off("Select AID From TblCurrency Order By AID DESC LIMIT 1")
                                        Dim Currency_Rate As Integer = GetString_to_ID_off("Select  Amt From TblCurrency  Order By AID DESC LIMIT 1")
                                        Q1 = Q1 & "INSERT INTO TblCurrency (AID,Amt) values ('" & Max_AID + 1 & "','" & Currency_Rate & "');"
                                    Else
                                        Q1 = Q1 & St_SC(2)
                                    End If
                                Case Else
                                    Q1 = Q1 & tmp
                            End Select

                        End If
                        Q2 = Q2 & "Delete From TblStockUpd Where AID = '" & .Item("AID").ToString & "';"
                    End With
                Next
            End If
            Try
                If Q1 <> "" Then
                    CreateTBL_OffNonRtn(Q1)
                End If
            Catch ex As Exception

            End Try
            Try
                If Q2 <> "" Then
                    CreateTBL(Q2, SConn)
                End If
            Catch ex As Exception

            End Try


        Catch ex As Exception

        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Timer1.Stop()
        SqLite_IniCopy()
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Timer1.Start()
    End Sub
    Private Function ChkOwner() As String
        Dim AA As String = Command()
        Return AA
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
        SrvIPAddress = SrvAddress.Replace("-", ".")
        wSrvAddress = KeyHide(SrvAddress).Replace("/", "£")
        wSrvPassword = KeyHide(SrvPassword).Replace("/", "£")
        wDbName = KeyHide(DbName).Replace("/", "£")

        Dim SrvC As String = "DATA SOURCE=" & SrvAddress & ",1433;Initial Catalog = " & DbName & ";User Id =sa; Password = " & SrvPassword & ";MultipleActiveResultSets=true;TrustServerCertificate=True;"
        SConn.ConnectionString = SrvC
        rAccNo = ChkOwner()
        Timer1.Start()
        'BackgroundWorker2.RunWorkerAsync()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        BackgroundWorker2.RunWorkerAsync()
    End Sub
End Class
