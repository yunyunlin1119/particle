VERSION 5.00
Object = "{248DD890-BB45-11CF-9ABC-0080C7E7B78D}#1.0#0"; "MSWINSCK.OCX"
Object = "{65E121D4-0C60-11D2-A9FC-0000F8754DA1}#2.0#0"; "MSCHRT20.OCX"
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
      Top             =   90
      Width           =   10365
      Begin VB.Frame Frame3 
         Caption         =   "Stocker Name"
         Height          =   975
         Left            =   2880
         TabIndex        =   36
         Top             =   1800
         Width           =   1575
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
         Left            =   5040
         TabIndex        =   30
         Top             =   1080
         Width           =   855
      End
      Begin VB.Label Label12 
         Height          =   255
         Left            =   5040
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
         Left            =   150
         TabIndex        =   7
         Top             =   975
         Width           =   1215
      End
      Begin VB.Label lblClientStatus 
         Caption         =   "Not Connected"
         Height          =   255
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
Public cnt_03, cnt_05, cnt_01 As Integer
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


If lblClientStatus <> "Connected." Then
Combo1.Enabled = True
'index = Combo1.ListIndex
Select Case Combo1.List(Combo1.ListIndex)
Case "SA03":
      txtClientIP = "192.168.1.103"
     ' Alarm_csv = Mid(CTGetProfileString(PD_ini, "common", "Alarm_File_Path"), 1, 26) + "_" + Combo1.List(Combo1.ListIndex) + ".csv"
Case "SA04":
      txtClientIP = "192.168.1.104"
Case "SA05":
      txtClientIP = "192.168.1.99"
Case "SA06":
      txtClientIP = "192.168.2.106"
Case "SA07":
      txtClientIP = "192.168.1.107"
Case "SA08":
      txtClientIP = "192.168.2.108"
Case "SA09":
      txtClientIP = "192.168.2.109"
Case "SA10":
      txtClientIP = "192.168.4.110"
Case "SA11":
      txtClientIP = "192.168.4.99"
Case "SA12":
      txtClientIP = "192.168.4.112"
Case "SA13":
      txtClientIP = "192.168.4.113"
Case "SA14":
      txtClientIP = "192.168.2.114"
Case "AGV":
      txtClientIP = "192.168.1.104"

End Select
Else

'Combo1.ListIndex = index

MsgBox "狀態為連線中,請斷開連線後再進行更改!"
End If
 Alarm_csv = Mid(CTGetProfileString(PD_ini, "common", "Alarm_File_Path"), 1, 26) + "_" + Combo1.List(Combo1.ListIndex) + ".csv"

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
lblClientStatus = "Not Connected"
Combo1.Enabled = True
End Sub



Private Sub Form_Load()
    ' 使用 TCP Protocol
    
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
    Combo1.AddItem "AGV"
    Combo1.AddItem "CST"
    Combo1.ListIndex = 0
    
   
    
    
    PD_log = App.Path & "\particle.log"
    PD_ini = App.Path & "\PD.ini"
    Alarm_csv = CTGetProfileString(PD_ini, "common", "Alarm_File_Path")
    
    
    
    
    
    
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
    lblClientStatus = "Connecting."
   ' cmdConnect.Enabled = False
End Sub




Private Sub Frame1_DragDrop(Source As Control, X As Single, Y As Single)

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
End If

End Sub

Private Sub WskClient_Connect()
    Timer1.Enabled = False
    
    If Timer1.Enabled = False Then
       Timer2.Enabled = True
    End If
    
    lblClientStatus = "Connected."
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
    tx03.Text = CInt(cnt_03)
    
    If CInt(cnt_03) > tx03_spc Then
    Shape1(0).FillColor = &HFF&
    Else
    Shape1(0).FillColor = &HFF00&
    End If
    
    cnt_05 = "&H" & Mid(Text1.Text, 47, 8)
    tx05.Text = CInt(cnt_05)
    
    If CInt(cnt_05) > tx05_spc Then
    Shape1(1).FillColor = &HFF&
    Else
    Shape1(1).FillColor = &HFF00&
    End If
    
    cnt_01 = "&H" & Mid(Text1.Text, 55, 8)
    tx10.Text = CInt(cnt_01)
    
    If CInt(cnt_01) > tx10_spc Then
    Shape1(2).FillColor = &HFF&
    Else
    Shape1(2).FillColor = &HFF00&
    End If
    
    PD_csv = App.Path & "\PD_" & Format(Now(), "yyyymmdd") & ".csv"
    Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CInt(cnt_03) & "," & CInt(cnt_05) & "," & CInt(cnt_01), PD_csv
    
    PD_csv = App.Path & "\PD_" & Format(Now(), "yyyymmdd") & "_" & Combo1.List(Combo1.ListIndex) & ".csv"
    
    'Output_Log Now() & " 0.3um :" & CInt(cnt_03) & " 0.5um :" & CInt(cnt_05) & " 1.0um :" & CInt(cnt_01), PD_log
    Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CInt(cnt_03) & "," & CInt(cnt_05) & "," & CInt(cnt_01), PD_csv
    
    '==============================================
    'Add alarm signal by ck 2020/01/13
    '==============================================
    If CInt(cnt_03) >= 35 And Dir(Alarm_csv) = "" Then
     '  Alarm_csv = "D:\BmsHmi\BmsData\PD_Alarm.csv"
       Output_Log Format(Now(), "yyyy/mm/dd hh:mm:ss") & "," & CInt(cnt_03) & "," & CInt(cnt_05) & "," & CInt(cnt_01), Alarm_csv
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
         frmClient.MSChart1.Data = CInt(cnt_03)
         frmClient.MSChart1.Column = 2
         frmClient.MSChart1.ColumnLabel = "0.5um"
         frmClient.MSChart1.Data = CInt(cnt_05)
         frmClient.MSChart1.Column = 3
         frmClient.MSChart1.ColumnLabel = "1.0um"
         frmClient.MSChart1.Data = CInt(cnt_01)
        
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
        lblClientStatus = "Closing Connection."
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
     lblClientStatus = "Not Connected."
     
End Sub
