Imports System.Configuration
Imports System.Xml

Public Class ChangeLang
    'Public Shared Sub LangThreading()
    '    Dim language = ConfigurationManager.AppSettings("language")
    '    System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo(language)
    '    System.Threading.Thread.CurrentThread.CurrentUICulture = New System.Globalization.CultureInfo(language)
    'End Sub
    'Public Shared Sub changeLang(key As String, value As String)
    '    Dim xmlDoc = New XmlDocument()
    '    xmlDoc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
    '    For Each xmlElement As XmlElement In xmlDoc.DocumentElement
    '        If xmlElement.Name.Equals("appSettings") Then
    '            For Each xNode As XmlNode In xmlElement.ChildNodes
    '                If xNode.Attributes(0).Value.Equals(key) Then
    '                    xNode.Attributes(1).Value = value
    '                End If
    '            Next
    '        End If
    '    Next
    '    ConfigurationManager.RefreshSection("appSettings")
    '    xmlDoc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile)
    'End Sub
End Class
