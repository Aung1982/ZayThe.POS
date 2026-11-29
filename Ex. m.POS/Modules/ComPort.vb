Option Strict Off
Option Explicit On
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.Common
Module Comport
    Public Const API_COM As Boolean = False
    Public Declare Function com_init Lib "api_com.dll" (ByVal com As Integer, ByVal baud As Integer) As Boolean
    Public Declare Function com_send Lib "api_com.dll" (ByVal buf As String, ByVal lens As Long) As Boolean
    Public Declare Function com_rest Lib "api_com.dll" () As Boolean
End Module
