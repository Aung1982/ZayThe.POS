Imports System
Imports System.IO
Imports System.Text
Imports System.Security.Cryptography

Module Encryption
    Public Class RijndaelSimple
        Public Shared Function Encrypt(ByVal plainText As String, ByVal passPhrase As String, ByVal saltValue As String, ByVal hashAlgorithm As String, ByVal passwordIterations As Integer, ByVal initVector As String, ByVal keySize As Integer) As String
            Dim initVectorBytes As Byte()
            initVectorBytes = Encoding.ASCII.GetBytes(initVector)
            Dim saltValueBytes As Byte()
            saltValueBytes = Encoding.ASCII.GetBytes(saltValue)
            Dim plainTextBytes As Byte()
            plainTextBytes = Encoding.UTF8.GetBytes(plainText)
            Dim password As PasswordDeriveBytes
            password = New PasswordDeriveBytes(passPhrase,
                                               saltValueBytes,
                                               hashAlgorithm,
                                               passwordIterations)
            Dim keyBytes As Byte()
            keyBytes = password.GetBytes(keySize / 8)
            Dim symmetricKey As RijndaelManaged
            symmetricKey = New RijndaelManaged()
            symmetricKey.Mode = CipherMode.CBC
            Dim encryptor As ICryptoTransform
            encryptor = symmetricKey.CreateEncryptor(keyBytes, initVectorBytes)
            Dim memoryStream As MemoryStream
            memoryStream = New MemoryStream()
            Dim cryptoStream As CryptoStream
            cryptoStream = New CryptoStream(memoryStream,
                                            encryptor,
                                            CryptoStreamMode.Write)
            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length)
            cryptoStream.FlushFinalBlock()
            Dim cipherTextBytes As Byte()
            cipherTextBytes = memoryStream.ToArray()
            memoryStream.Close()
            cryptoStream.Close()
            Dim cipherText As String
            cipherText = Convert.ToBase64String(cipherTextBytes)
            Encrypt = cipherText
        End Function

        Public Shared Function Decrypt(ByVal cipherText As String, ByVal passPhrase As String,
                                       ByVal saltValue As String, ByVal hashAlgorithm As String, ByVal passwordIterations As Integer, ByVal initVector As String, ByVal keySize As Integer) As String
            Dim initVectorBytes As Byte()
            initVectorBytes = Encoding.ASCII.GetBytes(initVector)
            Dim saltValueBytes As Byte()
            saltValueBytes = Encoding.ASCII.GetBytes(saltValue)
            Dim cipherTextBytes As Byte()
            cipherTextBytes = Convert.FromBase64String(cipherText)
            Dim password As PasswordDeriveBytes
            password = New PasswordDeriveBytes(passPhrase,
                                               saltValueBytes,
                                               hashAlgorithm,
                                               passwordIterations)
            Dim keyBytes As Byte()
            keyBytes = password.GetBytes(keySize / 8)
            Dim symmetricKey As RijndaelManaged
            symmetricKey = New RijndaelManaged()
            symmetricKey.Mode = CipherMode.CBC
            Dim decryptor As ICryptoTransform
            decryptor = symmetricKey.CreateDecryptor(keyBytes, initVectorBytes)
            Dim memoryStream As MemoryStream
            memoryStream = New MemoryStream(cipherTextBytes)
            Dim cryptoStream As CryptoStream
            cryptoStream = New CryptoStream(memoryStream,
                                            decryptor,
                                            CryptoStreamMode.Read)
            Dim plainTextBytes As Byte()
            ReDim plainTextBytes(cipherTextBytes.Length)
            Dim decryptedByteCount As Integer
            decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length)
            memoryStream.Close()
            cryptoStream.Close()
            Dim plainText As String
            plainText = Encoding.UTF8.GetString(plainTextBytes,
                                                0,
                                                decryptedByteCount)
            Decrypt = plainText
        End Function
    End Class

End Module

'Sub Main()
'    Dim plainText As String
'    Dim cipherText As String
'    Dim passPhrase As String
'    Dim saltValue As String
'    Dim hashAlgorithm As String
'    Dim passwordIterations As Integer
'    Dim initVector As String
'    Dim keySize As Integer
'    plainText = "Hello, World!"    ' original plaintext
'    passPhrase = "eXCELLENT@2021"        ' can be any string
'    saltValue = "gETvALUES@"        ' can be any string
'    hashAlgorithm = "SHA1"             ' can be "MD5"
'    passwordIterations = 2                  ' can be any number
'    initVector = "@1B2c3D4e5F6g7H8" ' must be 16 bytes
'    keySize = 128                ' can be 192 or 128
'    Console.WriteLine(String.Format("Plaintext : {0}", plainText))
'    cipherText = RijndaelSimple.Encrypt(plainText, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
'    Console.WriteLine(String.Format("Encrypted : {0}", cipherText))
'    plainText = RijndaelSimple.Decrypt(cipherText, passPhrase, saltValue, hashAlgorithm, passwordIterations, initVector, keySize)
'    Console.WriteLine(String.Format("Decrypted : {0}", plainText))
'End Sub

