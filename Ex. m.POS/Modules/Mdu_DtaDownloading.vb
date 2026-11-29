Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Text

Module Mdu_DtaDownloading
    Private WithEvents _myBackgroundWorker As BackgroundWorker
    'Public Up_Timer As Timer
    Public Sub InitializeBackgroundWorker()
        _myBackgroundWorker = New BackgroundWorker
        With _myBackgroundWorker
            '    .WorkerReportsProgress = True
            .WorkerSupportsCancellation = True
        End With
    End Sub
    Public Sub RunWorkerAsync() 'ByVal inputData As Integer)
        'Form1.Start_Button.Enabled = False
        'Form2.Show()
        _myBackgroundWorker.RunWorkerAsync() 'inputData)
    End Sub
    Public Sub CancelWorker()
        _myBackgroundWorker.CancelAsync()
    End Sub
    Public Sub OnStartUploading()
        'Form1.lblCloudtoSlite.Text = "downloading....."
        InitializeBackgroundWorker()
        _myBackgroundWorker.RunWorkerAsync()
        'Up_Timer.Start()
        'AddHandler Up_Timer.Tick, AddressOf Timer1_Tick
    End Sub
    Private Sub MyBackgroundWorker_DoWork(ByVal sender As Object, ByVal e As DoWorkEventArgs) Handles _myBackgroundWorker.DoWork

    End Sub
    Private Sub MyBackgroundWorker_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles _myBackgroundWorker.RunWorkerCompleted
        'Form1.lblCloudtoSlite.Text = ""
    End Sub
End Module
