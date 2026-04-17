VERSION 5.00
Object = "{248DD890-BB45-11CF-9ABC-0080C7E7B78D}#1.0#0"; "MSWINSCK.ocx"
Object = "{65E121D4-0C60-11D2-A9FC-0000F8754DA1}#2.0#0"; "mschrt20.ocx"
Begin VB.Form frmClient 
   BorderStyle     =   1  '單線固定
   Caption         =   "Particle Monitor Client V1.0"
   ClientHeight    =   7320
   ClientLeft      =   4260
   ClientTop       =   2820
   ClientWidth     =   10590
   LinkTopic       =   "Form1"
   MaxButton       =   0   'False
   ScaleHeight     =   7320
   ScaleWidth      =   10590
   Begin VB.Frame Frame2 
      Caption         =   "Monitor Chart"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   4095
      Left            =   120
      TabIndex        =   31
      Top             =   3120
      Width           =   10335
      Begin VB.PictureBox Picture1 
         Height          =   3735
         Left            =   120
         ScaleHeight     =   3675
         ScaleWidth      =   10035
         TabIndex        =   32
         Top             =   240
         Width           =   10095
      End
      Begin MSChart20Lib.MSChart MSChart1 
         Height          =   2895
         Left            =   4920
         OleObjectBlob   =   "frmClient.frx":0000
         TabIndex        =   33
         Top             =   480
         Width           =   3135
      End
   End
   Begin MSWinsockLib.Winsock WskClient 
      Left            =   9840
      Top             =   600
      _ExtentX        =   741
      _ExtentY        =   741
      _Version        =   393216
   End
   Begin VB.Timer Timer1 
      Enabled         =   0   'False
      Interval        =   5000
      Left            =   9360
      Top             =   600
   End
   Begin VB.Frame Frame1 
      Caption         =   "ZN-PD Particle Monitor"
      BeginProperty Font 
         Name            =   "MS Sans Serif"
         Size            =   8.25
         Charset         =   0
         Weight          =   700
         Underline       =   0   'False
         Italic          =   0   'False
         Strikethrough   =   0   'False
      EndProperty
      Height          =   2925
      Left            =   113
      TabIndex        =   3
      Top             =   120
      Width           =   10365
      Begin VB.Frame Frame3 
         Caption         =   "Stocker Name(A Bay)"
         Height          =   975
         Left            =   2880
         TabIndex        =   36
         Top             =   1800
         Width           =   1815
         Begin VB.ComboBox Combo1 
            Height          =   300
            Left            =   240
            TabIndex        =   37
            Text            =   " "
            Top             =   360
            Width           =   1095
         End
      End
      Begin VB.Timer Timer3 
         Left            =   7800
         Top             =   1800
      End
      Begin VB.TextBox tx10_s 
         Height          =   285
         Left            =   8040
         TabIndex        =   28
         Text            =   "1"
         Top             =   720
         Width           =   855
      End
      Begin VB.TextBox tx05_s 
         Height          =   285
         Left            =   8040
         TabIndex        =   27
         Text            =   "10"
         Top             =   480
         Width           =   855
      End
      Begin VB.TextBox tx03_s 
         Height          =   285
         Left            =   8040
         TabIndex        =   26
         Text            =   "30"
         Top             =   240
         Width           =   855
      End
      Begin VB.TextBox Text2 
         Height          =   285
         Left            =   4920
         TabIndex        =   21
         Text            =   "60000"
         Top             =   480
         Width           =   855
      End
      Begin VB.CommandButton Command2 
         Caption         =   "Connect Close"
         Height          =   375
         Left            =   1440
         TabIndex        =   18
         Top             =   1920
         Width           =   1215
      End
      Begin VB.Timer Timer2 
         Enabled         =   0   'False
         Interval        =   5000
         Left            =   9240
         Top             =   120
      End
      Begin VB.CommandButton Command1 
         Caption         =   "Timer Disable"
         Height          =   375
         Left            =   120
         TabIndex        =   17
         Top             =   1920
         Width           =   1215
      End
      Begin VB.TextBox tx10 
         Height          =   285
         Left            =   8880
         TabIndex        =   16
         Top             =   2520
         Width           =   855
      End
      Begin VB.TextBox tx05 
         Height          =   285
         Left            =   8880
         TabIndex        =   15
         Top             =   2160
         Width           =   855
      End
      Begin VB.TextBox tx03 
         Height          =   285
         Left            =   8880
         TabIndex        =   14
         Top             =   1800
         Width           =   855
      End
      Begin VB.TextBox Text1 
         Height          =   285
         Left            =   120
         TabIndex        =   10
         Top             =   1320
         Width           =   9975
      End
      Begin VB.CommandButton send 
         Caption         =   "Send"
         Height          =   375
         Left            =   120
         TabIndex        =   8
         Top             =   2400
         Width           =   1215
      End
      Begin VB.CommandButton cmdConnect 
         Caption         =   "Connect"
         Height          =   375
         Left            =   1440
         TabIndex        =   2
         Top             =   2400
         Width           =   1215
      End
      Begin VB.TextBox txtClientIP 
         Height          =   285
         Left            =   1470
         TabIndex        =   0
         Text            =   "192.168.1.99"
         Top             =   255
         Width           =   1935
      End
      Begin VB.TextBox txtClientPort 
         Height          =   285
         Left            =   1470
         TabIndex        =   1
         Text            =   "2323"
         Top             =   615
         Width           =   1935
      End
      Begin VB.Label lblClientStatus 
         Caption         =   "DB Not Connected"
         Height          =   255
         Index           =   1
         Left            =   5280
         TabIndex        =   39
         Top             =   960
         Width           =   1695
      End
      Begin VB.Label Label3 
         Caption         =   "DB Connect Status"
         Height          =   255
         Index           =   1
         Left            =   3720
         TabIndex        =   38
         Top             =   960
         Width           =   1455
      End
      Begin VB.Label Label15 
         Height          =   255
         Left            =   3000
         TabIndex        =   35
         Top             =   2400
         Width           =   1335
      End
      Begin VB.Label Label14 
         Height          =   255
         Left            =   3000
         TabIndex        =   34
         Top             =   1920
         Width           =   1335
      End
      Begin VB.Label Label13 
         Height          =   255
         Left            =   6600
         TabIndex        =   30
         Top             =   1080
         Width           =   855
      End
      Begin VB.Label Label12 
         Height          =   255
         Left            =   6600
         TabIndex        =   29
         Top             =   840
         Width           =   855
      End
      Begin VB.Label Label11 
         Caption         =   "1.0 um"
         Height          =   255
         Left            =   7440
         TabIndex        =   25
         Top             =   720
         Width           =   735
      End
      Begin VB.Label Label10 
         Caption         =   "0.5 um"
         Height          =   255
         Left            =   7440
         TabIndex        =   24
         Top             =   480
         Width           =   735
      End
      Begin VB.Label Label9 
         Caption         =   "0.3 um"
         Height          =   255
         Left            =   7440
         TabIndex        =   23
         Top             =   240
         Width           =   735
      End
      Begin VB.Label Label8 
         Caption         =   "Particle SPEC : "
         Height          =   255
         Left            =   6240
         TabIndex        =   22
         Top             =   240
         Width           =   1215
      End
      Begin VB.Shape Shape1 
         FillColor       =   &H0000FF00&
         FillStyle       =   0  '實心
         Height          =   255
         Index           =   2
         Left            =   9840
         Shape           =   3  '圓形
         Top             =   2520
         Width           =   255
      End
      Begin VB.Shape Shape1 
         FillColor       =   &H0000FF00&
         FillStyle       =   0  '實心
         Height          =   255
         Index           =   1
         Left            =   9840
         Shape           =   3  '圓形
         Top             =   2160
         Width           =   255
      End
      Begin VB.Shape Shape1 
         FillColor       =   &H0000FF00&
         FillStyle       =   0  '實心
         Height          =   255
         Index           =   0
         Left            =   9840
         Shape           =   3  '圓形
         Top             =   1800
         Width           =   255
      End
      Begin VB.Label Label6 
         Caption         =   "Timer Set (ms) :"
         Height          =   255
         Left            =   3720
         TabIndex        =   20
         Top             =   480
         Width           =   1215
      End
      Begin VB.Label Label7 
         Caption         =   "資料長度 :"
         Height          =   255
         Left            =   3720
         TabIndex        =   19
         Top             =   240
         Width           =   855
      End
      Begin VB.Label Label4 
         Caption         =   "1.0 um"
         Height          =   255
         Index           =   2
         Left            =   8250
         TabIndex        =   13
         Top             =   2520
         Width           =   615
      End
      Begin VB.Label Label4 
         Caption         =   "0.5 um"
         Height          =   255
         Index           =   1
         Left            =   8250
         TabIndex        =   12
         Top             =   2160
         Width           =   615
      End
      Begin VB.Label Label4 
         Caption         =   "0.3 um"
         Height          =   255
         Index           =   0
         Left            =   8250
         TabIndex        =   11
         Top             =   1800
         Width           =   615
      End
      Begin VB.Label Label5 
         Height          =   255
         Left            =   4680
         TabIndex        =   9
         Top             =   240
         Width           =   1215
      End
      Begin VB.Label Label3 
         Caption         =   "Status"
         Height          =   255
         Index           =   0
         Left            =   150
         TabIndex        =   7
         Top             =   975
         Width           =   1215
      End
      Begin VB.Label lblClientStatus 
         Caption         =   "Not Connected"
         Height          =   255
         Index           =   0
         Left            =   1470
         TabIndex        =   6
         Top             =   975
         Width           =   1935
      End
      Begin VB.Label Label1 
         Caption         =   "IP to connect to"
         Height          =   255
         Left            =   150
         TabIndex        =   5
         Top             =   255
         Width           =   1215
      End
      Begin VB.Label Label2 
         Caption         =   "Connect to Port"
         Height          =   255
         Left            =   150
         TabIndex        =   4
         Top             =   615
         Width           =   1215
      End
   End
End
Attribute VB_Name = "frmClient"
Attribute VB_GlobalNameSpace = False
Attribute VB_Creatable = False
Attribute VB_PredeclaredId = True
Attribute VB_Exposed = False
Public icount As Integer
Public rstr As String
Public k As Long
 
Public cmd, cmd1 As String
Public cnt_03, cnt_05, cnt_01 As Double
Public nmb As Integer
Public strData As String
Public PD_log As String
Public PD_ini As String
Public PD_csv As String
Public Alarm_csv As String
Public tx03_spc, tx05_spc, tx10_spc As Integer
Public interloop
Public tm_ck As Integer



Private Sub Combo1_Click()
Dim index As Integer


If lblClientStatus(0) <> "Connected." Then
Combo1.Enabled = True
'index = Combo1.ListIndex
Select Case Combo1.List(Combo1.ListIndex)
Case "SA01":
      txtClientIP = "192.168.1.111"
      Frame3.Caption = "Stocker Name(A Bay)"
Case "SA02":
      txtClientIP = "192.168.1.102"
      Frame3.Caption = "Stocker Name(A Bay)"
Case "SA03":
      txtClientIP = "192.168.1.113"
      Frame3.Caption = "Stocker Name(A Bay)"
     ' Alarm_csv = Mid(CTGetProfileString(PD_ini, "common", "Alarm_File_Path"), 1, 26) + "_" + Combo1.List(Combo1.ListIndex) + ".csv"
Case "SA04":
      txtClientIP = "192.168.1.104"
      Frame3.Caption = "Stocker Name(A Bay)"
Case "SA05":
      txtClientIP = "192.168.1.99"
      Frame3.Caption = "Stocker Name(A Bay)"
Case "SA06":
      txtClientIP = "192.168.2.106"
      Frame3.Caption = "Stocker Name(B Bay)"
Case "SA07":
      txtClientIP = "192.168.1.107"
      Frame3.Caption = "Stocker Name(A Bay)"
Case "SA08":
      txtClientIP = "192.168.2.108"
      Frame3.Caption = "Stocker Name(B Bay)"
Case "SA09":
      txtClientIP = "192.168.3.109"
      Frame3.Caption = "Stocker Name(C Bay)"
Case "SA10":
      txtClientIP = "192.168.4.110"
      Frame3.Caption = "Stocker Name(D Bay)"
Case "SA11":
      txtClientIP = "192.168.4.99"
      Frame3.Caption = "Stocker Name(D Bay)"
Case "SA12":
      txtClientIP = "192.168.3.112"
      Frame3.Caption = "Stocker Name(C Bay)"
Case "SA13":
      txtClientIP = "192.168.4.113"
      Frame3.Caption = "Stocker Name(D Bay)"
Case "SA14":
      txtClientIP = "192.168.2.114"
      Frame3.Caption = "Stocker Name(B Bay)"
Case "AGV_A":
      txtClientIP = "192.168.1.180"
      Frame3.Caption = "AGV (A Bay)"
Case "AGV_B":
      txtClientIP = "192.168.2.180"
      Frame3.Caption = "AGV (B Bay)"
Case "AGV_C":
      txtClientIP = "192.168.3.180"
      Frame3.Caption = "AGV (C Bay)"
Case "AGV_D":
      txtClientIP = "192.168.4.180"
      Frame3.Caption = "AGV (D Bay)"
Case "LIM":
      txtClientIP = "192.168.2.15"
      Frame3.Caption = "Stocker Name(B Bay)"
'Case "SF01":
'      txtClientIP = "192.168.68.201"
'      Frame3.Caption = "Stocker Name(A Line)"
'Case "SF02":
'      txtClientIP = "192.168.68.202"
'      Frame3.Caption = "Stocker Name(B Line)"
'Case "SF03":
'      txtClientIP = "192.168.68.203"
'      Frame3.Caption = "Stocker Name(C Line)"
      
Case "CST":
      txtClientIP = "192.168.1.106"
      Frame3.Caption = "Stocker Name(A Bay)"
      
Case "SA4_MGV":
      txtClientIP = "192.168.2.104"
      Frame3.Caption = "Stocker Name(B Bay)"
Case "SA7_MGV":
      txtClientIP = "192.168.2.107"
      Frame3.Caption = "Stocker Name(B Bay)"
      
Case "SA3_LS1":
      txtClientIP = "192.168.1.106"
      Frame3.Caption = "Stocker Name(A Bay)"
      
Case "SAC0":
      txtClientIP = "192.168.68.114"
      Frame3.Caption = "Stocker Name(Cell)"
      

End Select
Else

'Combo1.ListIndex = index

MsgBox "狀態為連線中,請斷開連線後再進行更改!"
End If
 Alarm_csv = Mid(CTGetProfileString(PD_ini, "common", "Alarm_File_Path"), 1, 26) + "PD_Alarm_" + Combo1.List(Combo1.ListIndex) + ".csv"

End Sub

Private Sub Form_QueryUnload(Cancel As Integer, UnloadMode As Integer)
If UnloadMode = 0 Then
   Cancel = 1
End If
End Sub


Private Sub Command1_Click()

If Timer2.Enabled Then
Timer2.Enabled = False
Command1.Caption = "Timer Enable"
Else

Timer2.Interval = Text2.Text
Timer2.Enabled = True
Command1.Caption = "Timer Disable"
End If

End Sub

Private Sub Command2_Click()
WskClient.Close
Timer2.Enabled = False
cmdConnect.Enabled = True
send.Enabled = False
'Command3.Enabled = False
lblClientStatus(0) = "Not Connected"
Combo1.Enabled = True
End Sub



 Sub Form_Load()
    ' 使用 TCP Protocol
    'mysql_w ("omron_pd_rawdata")
    
   ' Call sqlstr_make1("Daily")
    
    Combo1.AddItem "SA01"
    Combo1.AddItem "SA02"
    Combo1.AddItem "SA03"
    Combo1.AddItem "SA04"
    Combo1.AddItem "SA05" '192.168.1.99
    Combo1.AddItem "SA06"
    Combo1.AddItem "SA07"
    Combo1.AddItem "SA08"
    Combo1.AddItem "SA09"
    Combo1.AddItem "SA10"
    Combo1.AddItem "SA11" '192.168.4.99
    Combo1.AddItem "SA12"
    Combo1.AddItem "SA13" '192.168.4.113
    Combo1.AddItem "SA14"
    Combo1.AddItem "SAC0"
    Combo1.AddItem "AGV_A"
    Combo1.AddItem "AGV_B"
    Combo1.AddItem "AGV_C"
    Combo1.AddItem "AGV_D"
    Combo1.AddItem "LIM"
    Combo1.AddItem "SF01"
    Combo1.AddItem "SF02"
    Combo1.AddItem "SF03"
    Combo1.AddItem "CST"
    Combo1.AddItem "SA4_MGV"
    Combo1.AddItem "SA7_MGV"
    Combo1.AddItem "SA3_LS1"
    
    Combo1.ListIndex = 0
    
   
    
    
    PD_log = App.Path & "\particle.log"
    PD_ini = App.Path & "\PD.ini"
    'Alarm_csv = CTGetProfileString(PD_ini, "common", "Alarm_File_Path")
    
    
    
    
    
    
    WskClient.Protocol = sckTCPProtocol
    k = 0
    Timer2.Interval = Text2.Text
    
    icount = 0
    cnt_03 = 0
    cnt_05 = 0
    cnt_01 = 0
    
    tx03.Text = 0
    tx05.Text = 0
    tx10.Text = 0
    
    tx03_spc = tx03_s.Text
    tx05_spc = tx05_s.Text
    tx10_spc = tx10_s.Text
    Timer3.Interval = Text2.Text
    tm_ck = 0
    
    Text1.Text = ""
    
    cmd = "AA550AFF5100F0F0F0000000FF00" + vbCrLf
    wbyte = StrConv(cmd, vbFromUnicode)
    
    Dim n, n1 As Integer
    n = Len(cmd) - 1
    ReDim Preserve wbyte(n)
    Command2.Enabled = False
    send.Enabled = False
    Command1.Enabled = False
    'Command3.Enabled = False
         
    
End Sub

Private Sub cmdConnect_Click()
    Timer1.Enabled = True
    Command1.Enabled = True
    Command2.Enabled = True
    'Command3.Enabled = True
    send.Enabled = True
    
    k = 0
    icount = 0
    cnt_03 = 0
    cnt_05 = 0
    cnt_01 = 0
    
    tx03_spc = tx03_s.Text
    tx05_spc = tx05_s.Text
    tx10_spc = tx10_s.Text
    Timer3.Interval = Text2.Text
    tm_ck = 0
    
    Text1.Text = ""
    
    ' 設定欲連結 Server 的 Remote Host IP Address
    If LCase(txtClientIP) = "localhost" Then
        WskClient.RemoteHost = "127.0.0.1"
    Else
        
        WskClient.RemoteHost = txtClientIP
    End If
    
    ' 設定欲連結 Server 的 Remote Port
    WskClient.RemotePort = txtClientPort
    
    ' 檢查 Winsock 是否已經連結上 Server?
    If WskClient.State <> sckConnected Then
        ' 未連結上 Server
        WskClient.Connect
    Else
        ' 已連結上 Server
        MsgBox "Client is already connected!", vbCritical
        Exit Sub
    End If
    cmdConnect.Enabled = False
    lblClientStatus(0) = "Connecting."
   ' cmdConnect.Enabled = False
End Sub




Private Sub send_Click()
WskClient.SendData wbyte
End Sub

Private Sub Timer2_Timer()
 If WskClient.State = sckConnected Then
            intloop = 0
            WskClient.SendData wbyte
            
            Else
            Do While WskClient.State <> sckConnected And WskClient.State <> sckConnecting
            DoEvents
            If intloop > 1000 Then
            If WskClient.State <> sckClosed Then
             WskClient.Close
            End If
            If WskClient.State <> sckConnected Then
            ' 未連結上 Server
            WskClient.Connect
            End If
            
            
            Exit Do
            End If
            intloop = intloop + 1
            Label13.Caption = intloop
            Loop
            
    End If
 

End Sub

Private Sub Timer3_Timer()


If WskClient.State = sckConnected Then

If tm_ck > 70 Then
tm_ck = 0
End If
Label14.Caption = tm_ck
Label15.Caption = k
If tm_ck > k + 2 Or tm_ck < k - 2 Then
    WskClient.Close
    Call cmdConnect_Click
    tm_ck = 0
    k = 0
End If
tm_ck = tm_ck + 1

Else
 'If WskClient.State <> sckConnecting Or WskClient.State <> sckError Then
  WskClient.Close
  Call cmdConnect_Click  ' Auto Reconnected 20210627 modify by Ethan
 'End If
End If

End Sub

Private Sub WskClient_Connect()
    Timer1.Enabled = False
    
    If Timer1.Enabled = False Then
       Timer2.Enabled = True
    End If
    
    lblClientStatus(0) = "Connected."
    Combo1.Enabled = False

    
End Sub

Private Sub WskClient_DataArrival(ByVal bytesTotal As Long)
    Dim strData As String
    'Dim ExPD As New Excel.Application
   ' Dim k As Integer
    
    ' 取得 Server 端回傳的指令資料
    WskClient.GetData strData
    If Len(strData) <= 10 Then
    WskClient.Close
    Call cmdConnect_Click
    End If
    
    If Len(strData) > 95 Then
    'ExPD.Visible = True
    'ExPD.Workbooks.Add
    
    
    Text1.Text = strData
    Label5.Caption = Len(strData)
    cnt_03 = "&H" & Mid(Text1.Text, 39, 8)
    tx03.Text = CDbl(cnt_03)
    
    If CDbl(cnt_03) > tx03_spc Then
    Shape1(0).FillColor = &HFF&
    Else
    Shape1(0).FillColor = &HFF00&
    End If
    
    cnt_05 = "&H" & Mid(Text1.Text, 47, 8)
    tx05.Text = CDbl(cnt_05)
    
    If CDbl(cnt_05) > tx05_spc Then
    Shape1(1).FillColor = &HFF&
    Else
    Shape1(1).FillColor = &HFF00&
    End If
    
    cnt_01 = "&H" & Mid(Text1.Text, 55, 8)
    tx10.Text = CDbl(cnt_01)
    
    If CDbl(cnt_01) > tx10_spc Then
    Shape1(2).FillColor = &HFF&
    Else
    Shape1(2).FillColor = &HFF00&
    End If
    
    PD_csv = App.Path & "\PD_" & Format(Now(), "yyyymmdd") & ".csv"
    Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CDbl(cnt_03) & "," & CDbl(cnt_05) & "," & CDbl(cnt_01), PD_csv
    
    PD_csv = App.Path & "\PD_" & Format(Now(), "yyyymmdd") & "_" & Combo1.List(Combo1.ListIndex) & ".csv"
    
    'Output_Log Now() & " 0.3um :" & CInt(cnt_03) & " 0.5um :" & CInt(cnt_05) & " 1.0um :" & CInt(cnt_01), PD_log
    Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CDbl(cnt_03) & "," & CDbl(cnt_05) & "," & CDbl(cnt_01), PD_csv
    
    
    
    'insert my sql db
    Call mysql_w("omron_pd_rawdata", Format(Now(), "yyyy/mm/dd hh:mm:ss"), Combo1.List(Combo1.ListIndex), CDbl(cnt_03), CDbl(cnt_05), CDbl(cnt_01))
    
    
    '==============================================
    'Add alarm signal by ck 2020/01/13
    '==============================================
    If CDbl(cnt_03) >= 35 And Dir(Alarm_csv) = "" Then
     '  Alarm_csv = "D:\BmsHmi\BmsData\PD_Alarm.csv"
       Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CDbl(cnt_03) & "," & CDbl(cnt_05) & "," & CDbl(cnt_01), Alarm_csv
    Else
    
       If Dir(Alarm_csv) <> "" Then Call DeleteFile(Alarm_csv, True)
    
    End If
    '==============================================
    'Chart
    '==============================================

    Dim i As Long
    'Dim curI As Currency
    Label12.Caption = k
    'ReDim Prices(k, 4)
    If k >= 70 Then
    WskClient.Close
    Call cmdConnect_Click
    'k = 1
    End If
    If WindowState <> vbMinimized Then
        frmClient.MSChart1.Move 0, 0, frmClient.Frame2.Width, frmClient.Frame2.Height
        frmClient.Picture1.Move 0, 0, frmClient.Frame2.Width, frmClient.Frame2.Height
    End If

'     For I = 0 To k + 1
        'Prefix with space to make the values MSChart "string" values.  Anything
        'that resolves to a "number" will cause this to be a data series instead
        'of the X-axis label series:
         'frmClient.MSChart1.RowLabelIndex
         frmClient.MSChart1.RowCount = k + 1
         frmClient.MSChart1.Row = k + 1
         frmClient.MSChart1.RowLabel = CStr(Format(Now(), "hh:mm:ss"))
         frmClient.MSChart1.Column = 1
         frmClient.MSChart1.ColumnLabel = "0.3um"
         frmClient.MSChart1.data = CDbl(cnt_03)
         frmClient.MSChart1.Column = 2
         frmClient.MSChart1.ColumnLabel = "0.5um"
         frmClient.MSChart1.data = CDbl(cnt_05)
         frmClient.MSChart1.Column = 3
         frmClient.MSChart1.ColumnLabel = "1.0um"
         frmClient.MSChart1.data = CDbl(cnt_01)
        
'     Next
      k = k + 1
     
    With frmClient.MSChart1
         .ChartType = VtChChartType2dLine
         .RandomFill = True
      '  .ChartData = Prices1
     End With
      
      frmClient.MSChart1.Visible = True
      frmClient.MSChart1.EditCopy
      frmClient.Picture1.Visible = False
      'frmClient.Picture1.Picture = Clipboard.GetData
      'frmClient.Picture1.Picture = Clipboard.GetData
      
      
    '==============================================
    
    
    
    Else
    
    Text1.Text = strData
    Label5.Caption = "資料長度不足 !"
    
    End If

    ' 檢查 Server 端回傳指令是否為 "CLOSE"
    If UCase(strData) = "CLOSE" Then
        WskClient.Close
        lblClientStatus(0) = "Closing Connection."
        cmdConnect.Enabled = True
    End If
    
    'lblClientStatus = "Not Connected"
    
End Sub

Private Sub Timer1_Timer()
    ' 若無法連上 Server (Timer1.Interval = 5000) 則關閉連結
    Label5.Caption = "Client could not find server."
    'MsgBox "Client could not find server.", vbCritical
    
    ' 檢查 Winsock 是否已經關閉連結
    If WskClient.State <> sckClosed Then
        WskClient.Close
    End If
    
    cmdConnect.Enabled = True
    Timer1.Enabled = False
     lblClientStatus(0) = "Not Connected."
     
End Sub
Public Sub mysql_w(DB_NAM As String, ST_TM As String, stk As String, pd_03 As Integer, pd_05 As Integer, pd_10 As Integer)
    Dim mysql_con As New ADODB.Connection
    Dim mysql_rs As New ADODB.Recordset
    Dim Sql As String
    On Error Resume Next
    'Dim pd_03 As Integer
    'Dim pd_05 As Integer
    'Dim pd_10 As Integer
    'Dim stk As String
    'Dim ST_TM As String
    'ST_TM = Format(Now, "yyyy-mm-dd hh:mm:ss")
    'stk = "SA0120"
    mysql_con.ConnectionString = " Provider=MSDASQL.1;Persist Security Info=False;User ID=auto;Extended Properties= DRIVER={MySQL ODBC 5.1 Driver};DESC=;DATABASE=omron_pd;SERVER=10.84.121.164;UID=auto;PASSWORD=autoauto;PORT=;OPTION=;STMT=;"
    mysql_con.Open
    
    'Sql = "insert into test (VehicleID,ST_TM,EN_TM,EL_TM,ChargerID,Status,Cycle) " & _
          "values ('" & mytran(1).VehicleID & "','" & mytran(1).ST_TM & "','" & mytran(1).EN_TM & "','" & mytran(1).EL_TM & "','" & mytran(1).ChargerID & "','" & mytran(1).Status & "','" & mytran(1).Cycle & "')"
    If mysql_con.State = 1 Then 'fix DB connect error,don't write add by ethan 2022/04/07
     lblClientStatus(1).Caption = "DB Connected"
     Sql = "insert into " & DB_NAM & " (STK_NAME,m_time,pd_03,pd_05,pd_10) " & _
           "values ('" & stk & "','" & ST_TM & "','" & pd_03 & "','" & pd_05 & "','" & pd_10 & "')"
    
     mysql_con.Execute (Sql)
     mysql_con.Close
     
    Else
     lblClientStatus(1).Caption = "DB Not Connected"
     mysql_con.Close
    End If
    
End Sub


Sub sqlstr_make1(part As String)
Dim sql_column As String
Dim sql_str As String
Dim start_time As String
Dim end_time As String
'Dim db_name As String
Dim data(100) As String


sql_column = ""
db_name = "dbo.report_db"
start_time = Format(Now() - 1, "yyyy.mm.dd hh:mm:ss")
end_time = Format(Now(), "yyyy.mm.dd hh:mm:ss")

Select Case part
Case "Daily"
  For i = 1 To 10
    If i = 1 Then
     sql_column = sql_column + "AVG(tag" & i & ") as AVG_tag" & i
    Else
     sql_column = sql_column + ",AVG(tag" & i & ") as AVG_tag" & i
    End If
  Next
sqlstr_make = "select DATEPART(hour,dateandtime) as DateTime,Count(dateandtime) as Total_Count, " & sql_column & " from " & db_name
sqlstr_make = sqlstr_make + " where dateandtime between '" & start_time & "' and '" & end_time & "' group by DATEPART(hour,dateandtime) order by dateandtime"
 'add read db and copy to excel (hour AVG Data) and write to daily_table
  
   Call sqlDB_w("dbo.daily_db", Format(Now(), "yyyy/mm/dd hh:mm:ss"), data())
  
  
  
  'add read db and copy to excel(day AVG Data)
sql_column = ""
  For i = 1 To 10
    If i = 1 Then
     sql_column = sql_column + "MAX(tag" & i & ") as MAX_tag" & i + ",MIN(tag" & i & ") as MIN_tag" & i
    Else
     sql_column = sql_column + ",MAX(tag" & i & ") as MAX_tag" & i + ",MIN(tag" & i & ") as MIN_tag" & i
    End If
  Next
sqlstr_make = "select DATEPART(day,dateandtime) as DateTime,Count(dateandtime) as Total_Count, " & sql_column & " from " & db_name
sqlstr_make = sqlstr_make + " where dateandtime between '" & start_time & "' and '" & end_time & "' group by DATEPART(day,dateandtime) order by dateandtime"
 
 'call insert daily data to daily_db

 
 
 Case "Monly"
    For i = 1 To 10
    If i = 1 Then
     sql_column = sql_column + "AVG(tag" & i & ") as AVG_tag" & i
    Else
     sql_column = sql_column + ",AVG(tag" & i & ") as AVG_tag" & i
    End If
  Next
sqlstr_make = "select DATEPART(day,dateandtime) as DateTime,Count(dateandtime) as Total_Count, " & sql_column & " from " & db_name
sqlstr_make = sqlstr_make + " where dateandtime between '" & start_time & "' and '" & end_time & "' group by DATEPART(day,dateandtime) order by dateandtime"

Case "Yearly"
   For i = 1 To 10
    If i = 1 Then
     sql_column = sql_column + "AVG(tag" & i & ") as AVG_tag" & i
    Else
     sql_column = sql_column + ",AVG(tag" & i & ") as AVG_tag" & i
    End If
  Next
sqlstr_make = "select DATEPART(month,dateandtime) as DateTime,Count(dateandtime) as Total_Count, " & sql_column & " from " & db_name
sqlstr_make = sqlstr_make + " where dateandtime between '" & start_time & "' and '" & end_time & "' group by DATEPART(month,dateandtime) order by dateandtime"

   
End Select

End Sub

Public Sub sqlDB_w(DB_NAM As String, ST_TM As String, tag() As String)
    Dim mysql_con As New ADODB.Connection
    Dim mysql_rs As New ADODB.Recordset
    Dim Sql As String
    Dim str1 As String
    Dim str2 As String
    
    On Error Resume Next
    'Dim pd_03 As Integer
    'Dim pd_05 As Integer
    'Dim pd_10 As Integer
    'Dim stk As String
    'Dim ST_TM As String
    'ST_TM = Format(Now, "yyyy-mm-dd hh:mm:ss")
    'stk = "SA0120"
    mysql_con.ConnectionString = " Provider=MSDASQL.1;Persist Security Info=False;User ID=auto;Extended Properties= DRIVER={MySQL ODBC 5.1 Driver};DESC=;DATABASE=omron_pd;SERVER=10.84.121.164;UID=auto;PASSWORD=autoauto;PORT=;OPTION=;STMT=;"
    mysql_con.Open
    
    'Sql = "insert into test (VehicleID,ST_TM,EN_TM,EL_TM,ChargerID,Status,Cycle) " & _
          "values ('" & mytran(1).VehicleID & "','" & mytran(1).ST_TM & "','" & mytran(1).EN_TM & "','" & mytran(1).EL_TM & "','" & mytran(1).ChargerID & "','" & mytran(1).Status & "','" & mytran(1).Cycle & "')"
    If mysql_con.State = 1 Then 'fix DB connect error,don't write add by ethan 2022/04/07
     lblClientStatus(1).Caption = "DB Connected"
     
    For i = 1 To 10
      str1 = str1 + "," & "tag" & i
      str2 = str2 + ",'" & tag(i) & "'"
    Next
    
    str1 = "dateadntime" + str1
     
     Sql = "insert into " & DB_NAM & " (" & str1 & ") " & _
           "values ('" & ST_TM & str2 & ")"
    
     mysql_con.Execute (Sql)
     mysql_con.Close
     
    Else
     lblClientStatus(1).Caption = "DB Not Connected"
     mysql_con.Close
    End If
    
End Sub

