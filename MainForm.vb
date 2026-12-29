Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Printing
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private Const WindowRadius As Integer = 14
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2

    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function

    <DllImport("user32.dll", CharSet:=CharSet.Auto)>
    Private Shared Function SendMessage(hWnd As IntPtr, msg As Integer, wParam As IntPtr, lParam As IntPtr) As IntPtr
    End Function

    <DllImport("dwmapi.dll")>
    Private Shared Function DwmSetWindowAttribute(hwnd As IntPtr, attr As Integer, ByRef value As Integer, size As Integer) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Shared Function DestroyIcon(hIcon As IntPtr) As Boolean
    End Function

    Private ReadOnly header As New HeaderPanel()
    Private ReadOnly dropDown As New ModernDropdown()
    Private ReadOnly btnRefresh As New GhostButton()
    Private ReadOnly dropZone As New FileDropZone()
    Private ReadOnly btnPrint As New AccentButton()
    Private ReadOnly banner As New StatusBanner()
    Private ReadOnly btnMin As New GhostButton()
    Private ReadOnly btnClose As New GhostButton()
    Private ReadOnly cardPrinter As New CardPanel()
    Private ReadOnly cardFile As New CardPanel()
    Private ReadOnly lblDefault As New Label()
    Private ReadOnly toolTip As New ToolTip()

    Private ReadOnly _footerFont As New Font("Segoe UI", 8.0F)

    Private _prefs As UserPrefs
    Private _defaultPrinter As String = ""
    Private _iconHandle As IntPtr = IntPtr.Zero

    Public Sub New()
        _prefs = SettingsStore.Load()

        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        Text = "PRN Printer"
        StartPosition = FormStartPosition.CenterScreen
        FormBorderStyle = FormBorderStyle.None
        MaximizeBox = False
        MinimizeBox = False
        KeyPreview = True
        ClientSize = New Size(640, 628)
        BackColor = Theme.AppBack
        Font = New Font("Segoe UI", 9.0F)
        DoubleBuffered = True
        AllowDrop = True

        ' --- Header + window chrome buttons ----------------------------------------
        btnMin.Glyph = Theme.GlyphMinimize
        btnMin.GlyphSize = 8.5F
        btnMin.OnDark = True
        btnMin.TabStop = False
        btnMin.Size = New Size(36, 30)
        btnMin.Location = New Point(header.Width - 90, 12)
        btnMin.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnMin.Click, Sub() WindowState = FormWindowState.Minimized

        btnClose.Glyph = Theme.GlyphClose
        btnClose.GlyphSize = 9.0F
        btnClose.OnDark = True
        btnClose.TabStop = False
        btnClose.Size = New Size(36, 30)
        btnClose.Location = New Point(header.Width - 48, 12)
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        AddHandler btnClose.Click, Sub() Close()

        header.Controls.Add(btnMin)
        header.Controls.Add(btnClose)
        AddHandler header.MouseDown, AddressOf Header_MouseDown

        ' --- Printer card ---------------------------------------------------------
        cardPrinter.Location = New Point(28, 122)
        cardPrinter.Size = New Size(584, 108)

        Dim lblPrinter As New Label With {
            .Text = "PRINTER",
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = Theme.TextMuted,
            .BackColor = Color.White,
            .AutoSize = True,
            .Location = New Point(22, 16)
        }

        lblDefault.Text = "WINDOWS DEFAULT"
        lblDefault.Font = New Font("Segoe UI", 7.5F, FontStyle.Bold)
        lblDefault.ForeColor = Theme.Accent
        lblDefault.BackColor = Color.White
        lblDefault.AutoSize = True
        lblDefault.Location = New Point(cardPrinter.Width - 22 - lblDefault.PreferredWidth, 17)
        lblDefault.Visible = False

        dropDown.Location = New Point(22, 38)
        dropDown.Size = New Size(490, 42)
        dropDown.TabIndex = 0
        AddHandler dropDown.SelectedIndexChanged, AddressOf dropDown_SelectedIndexChanged

        btnRefresh.Glyph = Theme.GlyphRefresh
        btnRefresh.GlyphSize = 11.5F
        btnRefresh.Location = New Point(522, 38)
        btnRefresh.Size = New Size(40, 42)
        btnRefresh.TabIndex = 1
        AddHandler btnRefresh.Click, AddressOf btnRefresh_Click

        cardPrinter.Controls.AddRange({lblPrinter, lblDefault, dropDown, btnRefresh})

        ' --- PRN file card --------------------------------------------------------
        cardFile.Location = New Point(28, 244)
        cardFile.Size = New Size(584, 208)

        Dim lblFile As New Label With {
            .Text = "PRN FILE",
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Bold),
            .ForeColor = Theme.TextMuted,
            .BackColor = Color.White,
            .AutoSize = True,
            .Location = New Point(22, 16)
        }

        dropZone.Location = New Point(22, 38)
        dropZone.Size = New Size(540, 150)
        dropZone.TabIndex = 2
        AddHandler dropZone.BrowseClicked, Sub(s, e) BrowseFile()
        AddHandler dropZone.RemoveClicked, Sub(s, e) ClearFile()
        AddHandler dropZone.FileDropped, Sub(s, droppedFile) SetFile(droppedFile)

        cardFile.Controls.AddRange({lblFile, dropZone})

        ' --- Print button + status banner -----------------------------------------
        btnPrint.Glyph = Theme.GlyphPrint
        btnPrint.GlyphSize = 12.5F
        btnPrint.Text = "Print"
        btnPrint.Location = New Point(28, 470)
        btnPrint.Size = New Size(584, 52)
        btnPrint.TabIndex = 3
        AddHandler btnPrint.Click, AddressOf btnPrint_Click

        banner.Location = New Point(28, 536)
        banner.Size = New Size(584, 46)
        banner.TabStop = False

        Controls.AddRange({cardPrinter, cardFile, btnPrint, banner, header})

        ' --- Tooltips -------------------------------------------------------------
        toolTip.InitialDelay = 350
        toolTip.ReshowDelay = 150
        toolTip.SetToolTip(btnRefresh, "Refresh printer list (F5)")
        toolTip.SetToolTip(btnMin, "Minimize")
        toolTip.SetToolTip(btnClose, "Close")
        toolTip.SetToolTip(btnPrint, "Send the PRN file to the selected printer (Ctrl+Enter)")

        ' --- Drag & drop anywhere on the window -------------------------------------
        AddHandler Me.DragEnter, AddressOf Form_DragEnter
        AddHandler Me.DragDrop, AddressOf Form_DragDrop
        AddHandler Me.KeyDown, AddressOf MainForm_KeyDown
        AddHandler Me.FormClosed, AddressOf MainForm_FormClosed
    End Sub

    Protected Overrides Sub OnLoad(e As EventArgs)
        MyBase.OnLoad(e)

        ' Taskbar / Alt-Tab icon drawn at runtime so no .ico asset is needed.
        Try
            Icon = CreateAppIcon()
        Catch
            ' Icon is cosmetic only.
        End Try

        SetStatus(StatusKind.Neutral, "Select a printer and a PRN file to begin.")
        LoadPrinters(_prefs.LastPrinter)

        If dropDown.Items.Count = 0 Then
            SetStatus(StatusKind.Error, "No printers are installed on this PC.")
            Return
        End If

        If Not String.IsNullOrEmpty(_prefs.LastFile) AndAlso File.Exists(_prefs.LastFile) Then
            dropZone.FilePath = _prefs.LastFile
            SetStatus(StatusKind.Neutral, "Ready to print.")
        End If
    End Sub

    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            If Environment.OSVersion.Version.Build < 22000 Then
                cp.ClassStyle = cp.ClassStyle Or &H20000 ' CS_DROPSHADOW (older Windows)
            End If
            Return cp
        End Get
    End Property

    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Environment.OSVersion.Version.Build >= 22000 Then
            Try
                Dim roundPreference As Integer = 2 ' DWMWCP_ROUND
                DwmSetWindowAttribute(Handle, 33, roundPreference, 4)
            Catch
                ' Not Windows 11: fall back to a rounded region.
            End Try
        End If
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If Environment.OSVersion.Version.Build < 22000 AndAlso Width > 0 AndAlso Height > 0 Then
            Dim old As Region = Region
            Region = New Region(Theme.RoundedRect(ClientRectangle, WindowRadius))
            If old IsNot Nothing Then old.Dispose()
        End If
    End Sub

    Private Function CreateAppIcon() As Icon
        Dim bmp As New Bitmap(32, 32)
        Using g = Graphics.FromImage(bmp)
            g.SmoothingMode = SmoothingMode.AntiAlias
            Using path = Theme.RoundedRect(New RectangleF(0, 0, 32, 32), 8)
                Using b As New LinearGradientBrush(New Rectangle(0, 0, 32, 32), Theme.Accent, Theme.AccentAlt, 45.0F)
                    g.FillPath(b, path)
                End Using
            End Using
            Using f As New Font(Theme.IconFont, 13.0F)
                TextRenderer.DrawText(g, Theme.GlyphPrint, f, New Rectangle(0, 0, 32, 32), Color.White, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
            End Using
        End Using
        _iconHandle = bmp.GetHicon()
        bmp.Dispose()
        Return Icon.FromHandle(_iconHandle)
    End Function

    Private Sub MainForm_FormClosed(sender As Object, e As FormClosedEventArgs)
        If _iconHandle <> IntPtr.Zero Then
            DestroyIcon(_iconHandle)
            _iconHandle = IntPtr.Zero
        End If
    End Sub

    ' --- Window painting / dragging --------------------------------------------------

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        ' Footer shortcuts hint
        TextRenderer.DrawText(g, "RAW spooler output   ·   Ctrl+O browse   ·   F5 refresh printers   ·   Ctrl+Enter print", _footerFont, New Rectangle(0, ClientSize.Height - 36, ClientSize.Width, 22), Theme.TextFaint, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub

    ' Drag the borderless window by its header.
    Private Sub Header_MouseDown(sender As Object, e As MouseEventArgs)
        If e.Button = MouseButtons.Left Then
            ReleaseCapture()
            SendMessage(Handle, WM_NCLBUTTONDOWN, CType(HTCAPTION, IntPtr), IntPtr.Zero)
        End If
    End Sub

    ' --- Printer list ---------------------------------------------------------------

    Private Sub LoadPrinters(keepSelection As String)
        Dim names As New List(Of String)()
        For Each name As String In PrinterSettings.InstalledPrinters
            names.Add(name)
        Next

        Try
            _defaultPrinter = New PrinterSettings().PrinterName
        Catch
            _defaultPrinter = ""
        End Try

        If names.Count = 0 Then
            dropDown.SetItems(names, Nothing)
            dropDown.Enabled = False
            btnPrint.Enabled = False
            UpdateDefaultBadge()
            Return
        End If

        Dim target As String = keepSelection
        If String.IsNullOrEmpty(target) OrElse Not names.Contains(target) Then target = _prefs.LastPrinter
        If String.IsNullOrEmpty(target) OrElse Not names.Contains(target) Then target = _defaultPrinter
        If String.IsNullOrEmpty(target) OrElse Not names.Contains(target) Then target = names(0)

        dropDown.SetItems(names, target)
        dropDown.Enabled = True
        btnPrint.Enabled = True
        UpdateDefaultBadge()
    End Sub

    Private Sub UpdateDefaultBadge()
        Dim selected As String = dropDown.SelectedItem
        lblDefault.Visible = (selected IsNot Nothing AndAlso selected = _defaultPrinter)
    End Sub

    Private Sub RefreshPrinters()
        LoadPrinters(dropDown.SelectedItem)
        If dropDown.Items.Count = 0 Then
            SetStatus(StatusKind.Error, "No printers are installed on this PC.")
        Else
            SetStatus(StatusKind.Neutral, "Printer list refreshed.")
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        RefreshPrinters()
    End Sub

    Private Sub dropDown_SelectedIndexChanged(sender As Object, e As EventArgs)
        UpdateDefaultBadge()
        Dim selected As String = dropDown.SelectedItem
        If selected IsNot Nothing Then
            _prefs.LastPrinter = selected
            SettingsStore.Save(_prefs)
        End If
    End Sub

    ' --- File selection -------------------------------------------------------------

    Private Sub BrowseFile()
        Using dlg As New OpenFileDialog()
            dlg.Title = "Select a PRN file"
            dlg.Filter = "PRN files (*.prn)|*.prn|All files (*.*)|*.*"
            dlg.CheckFileExists = True

            Dim current As String = dropZone.FilePath
            If current.Length > 0 AndAlso File.Exists(current) Then
                dlg.InitialDirectory = Path.GetDirectoryName(current)
                dlg.FileName = Path.GetFileName(current)
            ElseIf Not String.IsNullOrEmpty(_prefs.LastFolder) AndAlso Directory.Exists(_prefs.LastFolder) Then
                dlg.InitialDirectory = _prefs.LastFolder
            End If

            If dlg.ShowDialog(Me) = DialogResult.OK Then
                _prefs.LastFolder = Path.GetDirectoryName(dlg.FileName)
                SetFile(dlg.FileName)
            End If
        End Using
    End Sub

    Private Sub SetFile(filePath As String)
        If String.IsNullOrWhiteSpace(filePath) Then Return
        If Not File.Exists(filePath) Then
            SetStatus(StatusKind.Error, "That file could not be found: " & filePath)
            Return
        End If

        dropZone.FilePath = filePath
        _prefs.LastFile = filePath
        _prefs.LastFolder = Path.GetDirectoryName(filePath)
        SettingsStore.Save(_prefs)
        SetStatus(StatusKind.Neutral, "Ready to print.")
    End Sub

    Private Sub ClearFile()
        dropZone.FilePath = ""
        _prefs.LastFile = ""
        SettingsStore.Save(_prefs)
        SetStatus(StatusKind.Neutral, "Select a printer and a PRN file to begin.")
    End Sub

    Private Sub Form_DragEnter(sender As Object, e As DragEventArgs)
        If e.Data IsNot Nothing AndAlso e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        Else
            e.Effect = DragDropEffects.None
        End If
    End Sub

    Private Sub Form_DragDrop(sender As Object, e As DragEventArgs)
        If e.Data Is Nothing Then Return
        Dim files As String() = TryCast(e.Data.GetData(DataFormats.FileDrop), String())
        If files IsNot Nothing AndAlso files.Length > 0 Then
            e.Effect = DragDropEffects.Copy
            SetFile(files(0))
        End If
    End Sub

    ' --- Printing -------------------------------------------------------------------

    Private Async Sub btnPrint_Click(sender As Object, e As EventArgs)
        Dim printerName As String = dropDown.SelectedItem
        If String.IsNullOrEmpty(printerName) Then
            SetStatus(StatusKind.Error, "Please select a printer first.")
            Return
        End If

        Dim filePath As String = dropZone.FilePath
        If filePath.Length = 0 Then
            SetStatus(StatusKind.Error, "Please choose a PRN file first.")
            Return
        End If
        If Not File.Exists(filePath) Then
            SetStatus(StatusKind.Error, "The selected PRN file no longer exists. Please choose another file.")
            Return
        End If

        Dim fileName As String = Path.GetFileName(filePath)
        SetBusy(True)
        SetStatus(StatusKind.Busy, "Sending '" & fileName & "' to " & printerName & "...")
        Try
            Await Task.Run(Sub() RawPrinterHelper.SendFileToPrinter(printerName, filePath))
            SetStatus(StatusKind.Success, "Sent '" & fileName & "' to " & printerName & ".")
            _prefs.LastPrinter = printerName
            _prefs.LastFile = filePath
            SettingsStore.Save(_prefs)
        Catch ex As Exception
            SetStatus(StatusKind.Error, "Print failed: " & ex.Message)
        Finally
            SetBusy(False)
        End Try
    End Sub

    Private Sub SetBusy(busy As Boolean)
        btnPrint.Enabled = Not busy AndAlso dropDown.Items.Count > 0
        btnPrint.Text = If(busy, "Sending...", "Print")
        btnPrint.Glyph = If(busy, Theme.GlyphSync, Theme.GlyphPrint)
        dropZone.Enabled = Not busy
        btnRefresh.Enabled = Not busy
        dropDown.Enabled = Not busy AndAlso dropDown.Items.Count > 0
    End Sub

    Private Sub SetStatus(kind As StatusKind, message As String)
        banner.SetStatus(kind, message)
        toolTip.SetToolTip(banner, message)
    End Sub

    ' --- Keyboard shortcuts -----------------------------------------------------------

    Private Sub MainForm_KeyDown(sender As Object, e As KeyEventArgs)
        If e.Control AndAlso e.KeyCode = Keys.O Then
            e.Handled = True
            e.SuppressKeyPress = True
            If btnPrint.Enabled Then BrowseFile()
        ElseIf e.Control AndAlso e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            If btnPrint.Enabled Then btnPrint.PerformClick()
        ElseIf e.KeyCode = Keys.F5 Then
            e.Handled = True
            e.SuppressKeyPress = True
            If btnRefresh.Enabled Then RefreshPrinters()
        End If
    End Sub

End Class
