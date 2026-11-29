Imports System.IO

Public Class UCShopOut
    Public Shared U As UCShopOut
    'Dim UC_WebChat As UCWebChat = New UCWebChat
    Public Shared btn_ChatWeb As Button
    Public Shared btn_ChatExc As Button
    Public Shared lbl_Chatweb As Label
    Public Shared lbl_ChatExc As Label

    Private Sub UCShopOut_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try
            Dim Path_ As String = Application.StartupPath & "\InfoBanner" & "\" & Banner_Img
            If File.Exists(Path_) Then
                Dim imgInfo As Image = System.Drawing.Image.FromFile(Path_)
                picInfo.BackgroundImage = imgInfo
            End If
        Catch ex As Exception

        End Try


    End Sub

End Class
