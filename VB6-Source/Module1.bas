Attribute VB_Name = "Module1"
Public wbyte() As Byte
Public rbyte() As Byte
Public Prices() As Variant
Public Prices1() As Variant
'File Copy/Delete/Move/Rename
Public Const FO_MOVE = &H1
Public Const FO_COPY = &H2
Public Const FO_DELETE = &H3
Public Const FOF_NOCONFIRMATION = &H10
Public Const FOF_NOCONFIRMMKDIR = &H200
Public Const FOF_ALLOWUNDO = &H40
Public Const FO_RENAME = &H4
Public Declare Function SHFileOperation Lib "shell32.dll" Alias "SHFileOperationA" (lpFileOp As SHFILEOPSTRUCT) As Long
Public Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As Any, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Long, ByVal lpFileName As String) As Long


Public Type SHFILEOPSTRUCT
    hwnd As Long
    wFunc As Long
    pFrom As String
    pTo As String
    fFlags As Integer
    fAnyOperationsAborted As Long
    hNameMappings As Long
    lpszProgressTitle As String    '  only used if FOF_SIMPLEPROGRESS
End Type


Public Sub Output_Log(v_STR As String, Optional fname)
On Error Resume Next
Dim filenum
filenum = FreeFile
Open fname For Append As filenum
If Err <> 0 Then
Close filenum
Exit Sub
End If
Print #filenum, v_STR
Close filenum

End Sub

Public Sub DeleteFile(gFile As String, bAllowUndo As Boolean)
     Dim op As SHFILEOPSTRUCT
     With op
         .wFunc = FO_DELETE
         .pFrom = gFile
         If bAllowUndo = True Then
             .fFlags = FOF_ALLOWUNDO + FOF_NOCONFIRMATION
         End If
     End With
    SHFileOperation op
 End Sub
'CTGetProfileString
'讀取.INI檔中的一行設定
'
'.INI的結構為
'   [SectionName]
'   Key=Value
Public Function CTGetProfileString(sConfigFileName As String, sSection As String, sKey As String) As String
    Const BUFFER_LIMIT = 256
    Dim sBuffer As String * BUFFER_LIMIT
    Dim lResult As Long

    lResult = GetPrivateProfileString(sSection, sKey, "", sBuffer, 256#, sConfigFileName)
    CTGetProfileString = Mid(sBuffer, 1, InStr(sBuffer, Chr(0)) - 1)
End Function
