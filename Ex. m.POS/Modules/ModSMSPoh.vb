Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks
Module ModSMSPoh
    Private Sub Main() 'ByVal args As String())
        Dim t = Task.Run(Function() SendMessageSmsPoh(New Uri("https://smspoh.com/api/v2/send")))
        t.Wait()
        Console.WriteLine(t.Result)
        Console.ReadLine()
    End Sub
    Public Async Function SendMessageSmsPoh(ByVal u As Uri) As Task(Of String)
        Dim DATA As String = "{""recipients"":""09961116111"",""message"":""Hello SMSPoh 123""}"
        Dim response = String.Empty
        '"76LgjH2m5c8emE66pjdExmgep47BAdKTrCJ7tVEGioLOUIv8HvTQCsG45pg"
        Using client = New HttpClient()
            client.DefaultRequestHeaders.Authorization = New AuthenticationHeaderValue("key", "")
            Dim content As HttpContent = New StringContent(DATA)
            Dim result As HttpResponseMessage = Await client.PostAsync(u, content)
            If result.IsSuccessStatusCode Then
                response = Await result.Content.ReadAsStringAsync()
            End If
        End Using

        Return response
    End Function
End Module
