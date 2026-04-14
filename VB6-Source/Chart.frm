VERSION 5.00
Object = "{65E121D4-0C60-11D2-A9FC-0000F8754DA1}#2.0#0"; "MSCHRT20.OCX"
Begin VB.Form Chart 
   Caption         =   "Monitor Chart "
   ClientHeight    =   4635
   ClientLeft      =   60
   ClientTop       =   345
   ClientWidth     =   7485
   LinkTopic       =   "Form1"
   ScaleHeight     =   4635
   ScaleWidth      =   7485
   StartUpPosition =   3  'Windows Default
   Begin VB.PictureBox Picture1 
      Height          =   4575
      Left            =   3840
      ScaleHeight     =   4515
      ScaleWidth      =   7395
      TabIndex        =   1
      Top             =   2520
      Width           =   7455
   End
   Begin MSChart20Lib.MSChart MSChart1 
      Height          =   4215
      Left            =   120
      OleObjectBlob   =   "Chart.frx":0000
      TabIndex        =   0
      Top             =   120
      Width           =   6495
   End
End
Attribute VB_Name = "Chart"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False


Private Sub Form_Load()
 If WindowState <> vbMinimized Then
        MSChart1.Move 0, 0, ScaleWidth, ScaleHeight
        Picture1.Move 0, 0, ScaleWidth, ScaleHeight
    End If
End Sub

Private Sub Form_Resize()

   If WindowState <> vbMinimized Then
        MSChart1.Move 0, 0, ScaleWidth, ScaleHeight
        Picture1.Move 0, 0, ScaleWidth, ScaleHeight
    End If
    
    
End Sub
