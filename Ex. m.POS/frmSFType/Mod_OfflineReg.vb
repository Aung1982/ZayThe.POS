Imports System.Data.SqlClient
Imports System.Management

Module Mod_OfflineReg

    'Public Function ChkDboff_Str(ByVal v1 As String) As Boolean
    '    Try
    '        Dim sqladp As SqlDataAdapter = New SqlDataAdapter(v1, conn)
    '        Dim ds As New DataSet
    '        sqladp.Fill(ds, "Table")
    '        If ds.Tables("Table").Rows.Count > 0 Then
    '            If ds.Tables("Table").Rows(0).Item(0).ToString <> "" Then
    '                Return True
    '            Else
    '                Return False
    '            End If
    '        Else
    '            Return False
    '        End If
    '    Catch ex As Exception
    '        Return False
    '    End Try
    'End Function


    Public Function PWDFMB(ByVal j As String) As String
        Dim t As String = ""
        Dim i As Byte = 0
        For i = 1 To Len(CStr(j))
            Select Case Microsoft.VisualBasic.Mid(CStr(j), i, 1)
                Case " "
                    t = t & "8"
                Case Else
                    t = t & Microsoft.VisualBasic.Mid(CStr(j), i, 1)
            End Select
        Next i
        PWDFMB = t
    End Function
End Module
