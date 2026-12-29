Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.IO
Imports System.Windows.Forms

' Shared colors, fonts and drawing helpers for the flat, modern look.
Public Module Theme
    Public ReadOnly Accent As Color = Color.FromArgb(79, 70, 229)        ' indigo #4F46E5
    Public ReadOnly AccentDark As Color = Color.FromArgb(67, 56, 202)    ' #4338CA
    Public ReadOnly AccentPressed As Color = Color.FromArgb(55, 48, 163) ' #3730A3
    Public ReadOnly AccentAlt As Color = Color.FromArgb(124, 58, 237)    ' violet #7C3AED
    Public ReadOnly AccentSoft As Color = Color.FromArgb(238, 242, 255)  ' #EEF2FF
    Public ReadOnly AppBack As Color = Color.FromArgb(244, 246, 251)     ' #F4F6FB
    Public ReadOnly CardBorder As Color = Color.FromArgb(229, 231, 235)  ' #E5E7EB
    Public ReadOnly FieldBorder As Color = Color.FromArgb(209, 213, 219) ' #D1D5DB
    Public ReadOnly TextPrimary As Color = Color.FromArgb(17, 24, 39)    ' #111827
    Public ReadOnly TextMuted As Color = Color.FromArgb(107, 114, 128)   ' #6B7280
    Public ReadOnly TextFaint As Color = Color.FromArgb(156, 163, 175)   ' #9CA3AF
    Public Const IconFont As String = "Segoe MDL2 Assets"

    ' Glyphs from the Segoe MDL2 Assets font.
    Public Const GlyphPrint As String = ChrW(&HE749)
    Public Const GlyphRefresh As String = ChrW(&HE72C)
    Public Const GlyphClose As String = ChrW(&HE711)
    Public Const GlyphMinimize As String = ChrW(&HE921)
    Public Const GlyphCheck As String = ChrW(&HE73E)
    Public Const GlyphError As String = ChrW(&HE783)
    Public Const GlyphInfo As String = ChrW(&HE946)
    Public Const GlyphSync As String = ChrW(&HE895)
    Public Const GlyphOpenFile As String = ChrW(&HE8E5)
    Public Const GlyphDocument As String = ChrW(&HE8A5)
    Public Const GlyphChevronDown As String = ChrW(&HE70D)

    Public Function RoundedRect(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Single = Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height))
        If d <= 0.0F Then
            path.AddRectangle(rect)
            Return path
        End If
        path.AddArc(rect.X, rect.Y, d, d, 180.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0.0F, 90.0F)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90.0F, 90.0F)
        path.CloseFigure()
        Return path
    End Function

    Public Function RoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Return RoundedRect(New RectangleF(rect.X, rect.Y, rect.Width, rect.Height), radius)
    End Function

    Public Function Pixels(dpi As Integer, value As Single) As Integer
        Return CInt(Math.Round(value * dpi / 96.0F))
    End Function
End Module

' Gradient title bar with the app badge and title text.
Public Class HeaderPanel
    Inherits Panel

    Private ReadOnly _titleFont As New Font("Segoe UI Semibold", 17.0F)
    Private ReadOnly _subtitleFont As New Font("Segoe UI", 9.5F)
    Private ReadOnly _iconFont As New Font(Theme.IconFont, 17.0F)

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Theme.Accent
        Dock = DockStyle.Top
        Height = 100
    End Sub

    Protected Overrides Sub OnPaintBackground(pe As PaintEventArgs)
        Dim g = pe.Graphics
        Dim rect As New Rectangle(0, 0, Width, Height)
        Using b As New LinearGradientBrush(rect, Theme.Accent, Theme.AccentAlt, LinearGradientMode.Horizontal)
            g.FillRectangle(b, rect)
        End Using

        g.SmoothingMode = SmoothingMode.AntiAlias
        ' Soft decorative circles on the right side
        Using b As New SolidBrush(Color.FromArgb(20, 255, 255, 255))
            g.FillEllipse(b, Width - 170, -96, 250, 250)
            g.FillEllipse(b, Width - 64, 46, 108, 108)
        End Using
        Using b As New SolidBrush(Color.FromArgb(14, 255, 255, 255))
            g.FillEllipse(b, Width - 300, 40, 150, 150)
        End Using
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' Logo badge
        Using badgePath = Theme.RoundedRect(New RectangleF(28, 26, 48, 48), 12)
            Using b As New SolidBrush(Color.FromArgb(48, 255, 255, 255))
                g.FillPath(b, badgePath)
            End Using
            Using p As New Pen(Color.FromArgb(70, 255, 255, 255), 1.0F)
                g.DrawPath(p, badgePath)
            End Using
        End Using
        TextRenderer.DrawText(g, Theme.GlyphPrint, _iconFont, New Rectangle(28, 26, 48, 48), Color.White, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

        TextRenderer.DrawText(g, "PRN Printer", _titleFont, New Rectangle(90, 22, Width - 180, 32), Color.White, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(g, "Send a raw PRN file directly to a Windows printer", _subtitleFont, New Rectangle(90, 53, Width - 150, 22), Color.FromArgb(222, 231, 255), TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _titleFont.Dispose()
            _subtitleFont.Dispose()
            _iconFont.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class

' White rounded card with a thin border.
Public Class CardPanel
    Inherits Panel

    Public Property CornerRadius As Integer = 12
    Public Property BorderColor As Color = Theme.CardBorder

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = Color.White
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.AppBack))
        Dim rect As New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F)
        Using path = Theme.RoundedRect(rect, CornerRadius)
            Using b As New SolidBrush(BackColor)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(BorderColor, 1.0F)
                g.DrawPath(p, path)
            End Using
        End Using
    End Sub
End Class

' Big filled call-to-action button.
Public Class AccentButton
    Inherits Control

    Private _hover As Boolean
    Private _pressed As Boolean
    Private _glyph As String = ""
    Private _glyphFont As Font

    Public Property CornerRadius As Integer = 10

    Public Property Glyph As String
        Get
            Return _glyph
        End Get
        Set(value As String)
            _glyph = If(value, "")
            Invalidate()
        End Set
    End Property

    Public Property GlyphSize As Single = 12.0F

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
        TabStop = True
        Cursor = Cursors.Hand
        Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        _glyphFont = New Font(Theme.IconFont, GlyphSize)
    End Sub

    Public Sub PerformClick()
        If Enabled Then OnClick(EventArgs.Empty)
    End Sub

    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        _hover = False
        _pressed = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _pressed = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left Then
            _pressed = True
            Focus()
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        Dim wasPressed As Boolean = _pressed
        _pressed = False
        Invalidate()
        If wasPressed AndAlso Enabled AndAlso e.Button = MouseButtons.Left AndAlso ClientRectangle.Contains(e.Location) Then
            OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        MyBase.OnKeyUp(e)
        If e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter Then
            If e.Modifiers = Keys.None Then OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.AppBack))

        Dim back As Color
        Dim fore As Color = Color.White
        If Not Enabled Then
            back = Color.FromArgb(224, 231, 255)
            fore = Theme.Accent
        ElseIf _pressed Then
            back = Theme.AccentPressed
        ElseIf _hover Then
            back = Theme.AccentDark
        Else
            back = Theme.Accent
        End If

        Using path = Theme.RoundedRect(New RectangleF(0, 0, Width, Height), CornerRadius)
            Using b As New SolidBrush(back)
                g.FillPath(b, path)
            End Using
            If Focused AndAlso Enabled Then
                Dim ring As RectangleF = New RectangleF(3.0F, 3.0F, Width - 6.0F, Height - 6.0F)
                Using ringPath = Theme.RoundedRect(ring, Math.Max(1, CornerRadius - 3))
                    Using p As New Pen(Color.FromArgb(190, 255, 255, 255), 2.0F)
                        g.DrawPath(p, ringPath)
                    End Using
                End Using
            End If
        End Using

        Dim textSize As Size = TextRenderer.MeasureText(g, Text, Font, New Size(Integer.MaxValue, Integer.MaxValue), TextFormatFlags.NoPadding)
        Dim glyphSize As Size = Size.Empty
        If _glyph.Length > 0 Then
            glyphSize = TextRenderer.MeasureText(g, _glyph, _glyphFont, New Size(100, 100), TextFormatFlags.NoPadding)
        End If
        Dim gap As Integer = If(_glyph.Length > 0, 10, 0)
        Dim totalWidth As Integer = glyphSize.Width + gap + textSize.Width
        Dim x As Integer = Math.Max(0, (Width - totalWidth) \ 2)
        If _glyph.Length > 0 Then
            TextRenderer.DrawText(g, _glyph, _glyphFont, New Rectangle(x, 0, glyphSize.Width + 4, Height), fore, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding)
            x += glyphSize.Width + gap
        End If
        TextRenderer.DrawText(g, Text, Font, New Rectangle(x, 0, textSize.Width + 8, Height), fore, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso _glyphFont IsNot Nothing Then _glyphFont.Dispose()
        MyBase.Dispose(disposing)
    End Sub
End Class

' Small icon-only button (used on the header and for refresh).
Public Class GhostButton
    Inherits Control

    Private _hover As Boolean
    Private _pressed As Boolean
    Private _glyph As String = ""
    Private _onDark As Boolean
    Private _glyphFont As Font
    Private _glyphSize As Single = 11.0F

    Public Property CornerRadius As Integer = 8

    Public Property Glyph As String
        Get
            Return _glyph
        End Get
        Set(value As String)
            _glyph = If(value, "")
            Invalidate()
        End Set
    End Property

    Public Property GlyphSize As Single
        Get
            Return _glyphSize
        End Get
        Set(value As Single)
            _glyphSize = value
            If _glyphFont IsNot Nothing Then _glyphFont.Dispose()
            _glyphFont = New Font(Theme.IconFont, value)
            Invalidate()
        End Set
    End Property

    ' When True the button sits on the gradient header and lets its parent paint behind it.
    Public Property OnDark As Boolean
        Get
            Return _onDark
        End Get
        Set(value As Boolean)
            _onDark = value
            BackColor = If(_onDark, Color.Transparent, Color.White)
            Invalidate()
        End Set
    End Property

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable Or ControlStyles.SupportsTransparentBackColor, True)
        TabStop = True
        Cursor = Cursors.Hand
        BackColor = Color.White
        _glyphFont = New Font(Theme.IconFont, _glyphSize)
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        _hover = False
        _pressed = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _pressed = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left Then
            _pressed = True
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        Dim wasPressed As Boolean = _pressed
        _pressed = False
        Invalidate()
        If wasPressed AndAlso Enabled AndAlso e.Button = MouseButtons.Left AndAlso ClientRectangle.Contains(e.Location) Then
            OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        MyBase.OnKeyUp(e)
        If Enabled AndAlso (e.KeyCode = Keys.Space OrElse e.KeyCode = Keys.Enter) Then
            OnClick(EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        If Not _onDark Then
            ' On the header the transparent BackColor already shows the parent gradient.
            g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
        End If

        If Enabled AndAlso (_hover OrElse _pressed) Then
            Dim back As Color
            If _onDark Then
                back = If(_pressed, Color.FromArgb(72, 255, 255, 255), Color.FromArgb(44, 255, 255, 255))
            Else
                back = If(_pressed, Color.FromArgb(224, 231, 255), Theme.AccentSoft)
            End If
            Using path = Theme.RoundedRect(New RectangleF(0, 0, Width, Height), CornerRadius)
                Using b As New SolidBrush(back)
                    g.FillPath(b, path)
                End Using
            End Using
        End If

        Dim fore As Color
        If Not Enabled Then
            fore = If(_onDark, Color.FromArgb(120, 255, 255, 255), Color.FromArgb(180, 186, 196))
        ElseIf _onDark Then
            fore = Color.White
        ElseIf _hover OrElse Focused Then
            fore = Theme.Accent
        Else
            fore = Theme.TextMuted
        End If

        TextRenderer.DrawText(g, _glyph, _glyphFont, New Rectangle(0, 0, Width, Height), fore, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

        If Focused AndAlso Enabled AndAlso Not _onDark Then
            Using p As New Pen(Color.FromArgb(120, Theme.Accent), 1.5F)
                Using path = Theme.RoundedRect(New RectangleF(1.0F, 1.0F, Width - 2.0F, Height - 2.0F), CornerRadius)
                    g.DrawPath(p, path)
                End Using
            End Using
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing AndAlso _glyphFont IsNot Nothing Then _glyphFont.Dispose()
        MyBase.Dispose(disposing)
    End Sub
End Class

' Owner-drawn dropdown with a rounded field and a shadowed popup list.
Public Class ModernDropdown
    Inherits Control

    Private ReadOnly _items As New List(Of String)()
    Private _selectedIndex As Integer = -1
    Private _hover As Boolean
    Private _popup As ToolStripDropDown
    Private _chevronFont As Font
    Private _closedAtTick As Long = Long.MinValue \ 2

    Public Event SelectedIndexChanged As EventHandler

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
        TabStop = True
        Cursor = Cursors.Hand
        Font = New Font("Segoe UI", 10.5F)
        _chevronFont = New Font(Theme.IconFont, 8.5F)
    End Sub

    <Browsable(False)>
    Public ReadOnly Property Items As IReadOnlyList(Of String)
        Get
            Return _items
        End Get
    End Property

    Public Property SelectedIndex As Integer
        Get
            Return _selectedIndex
        End Get
        Set(value As Integer)
            Dim newIndex As Integer = value
            If newIndex < -1 OrElse newIndex >= _items.Count Then newIndex = -1
            If _selectedIndex <> newIndex Then
                _selectedIndex = newIndex
                Invalidate()
                RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
            End If
        End Set
    End Property

    Public Property SelectedItem As String
        Get
            If _selectedIndex >= 0 AndAlso _selectedIndex < _items.Count Then Return _items(_selectedIndex)
            Return Nothing
        End Get
        Set(value As String)
            SelectedIndex = _items.IndexOf(value)
        End Set
    End Property

    Public Sub SetItems(items As IEnumerable(Of String), selectItem As String)
        _items.Clear()
        _items.AddRange(items)
        Dim idx As Integer = -1
        If selectItem IsNot Nothing Then idx = _items.IndexOf(selectItem)
        _selectedIndex = idx
        Invalidate()
        RaiseEvent SelectedIndexChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub OpenPopup()
        If _popup IsNot Nothing OrElse _items.Count = 0 OrElse Not Enabled Then Return

        Dim itemHeight As Integer = Theme.Pixels(DeviceDpi, 34)
        Dim checkFont As New Font(Theme.IconFont, 8.5F)

        Dim lb As New ListBox()
        lb.BorderStyle = BorderStyle.None
        lb.DrawMode = DrawMode.OwnerDrawFixed
        lb.ItemHeight = itemHeight
        lb.IntegralHeight = False
        lb.Font = Font
        lb.BackColor = Color.White
        lb.ForeColor = Theme.TextPrimary
        For Each item As String In _items
            lb.Items.Add(item)
        Next
        Dim visibleCount As Integer = Math.Min(_items.Count, 6)
        lb.Size = New Size(Width - 2, itemHeight * visibleCount + 2)

        Dim popup As New ToolStripDropDown()
        popup.AutoClose = True
        popup.DropShadowEnabled = True
        popup.Padding = Padding.Empty
        popup.Margin = Padding.Empty
        popup.BackColor = Color.White

        Dim host As New ToolStripControlHost(lb)
        host.Margin = Padding.Empty
        host.Padding = Padding.Empty
        host.AutoSize = False
        host.Size = lb.Size
        popup.Items.Add(host)

        Dim hoverIndex As Integer = _selectedIndex

        AddHandler lb.DrawItem,
            Sub(s, de)
                If de.Index < 0 Then Return
                Dim g2 = de.Graphics
                Dim isHot As Boolean = (de.Index = hoverIndex)
                Using b As New SolidBrush(If(isHot, Theme.AccentSoft, Color.White))
                    g2.FillRectangle(b, de.Bounds)
                End Using
                Dim textRect As New Rectangle(de.Bounds.X + 14, de.Bounds.Y, de.Bounds.Width - 48, de.Bounds.Height)
                TextRenderer.DrawText(g2, lb.Items(de.Index).ToString(), lb.Font, textRect, If(isHot, Theme.Accent, Theme.TextPrimary), TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
                If de.Index = _selectedIndex Then
                    TextRenderer.DrawText(g2, Theme.GlyphCheck, checkFont, New Rectangle(de.Bounds.Right - 34, de.Bounds.Y, 22, de.Bounds.Height), Theme.Accent, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                End If
            End Sub

        AddHandler lb.MouseMove,
            Sub(s, me2)
                Dim idx As Integer = lb.IndexFromPoint(me2.Location)
                If idx >= 0 AndAlso idx <> hoverIndex Then
                    hoverIndex = idx
                    lb.Invalidate()
                End If
            End Sub

        AddHandler lb.MouseLeave,
            Sub(s, me2)
                If hoverIndex <> _selectedIndex Then
                    hoverIndex = _selectedIndex
                    lb.Invalidate()
                End If
            End Sub

        AddHandler lb.MouseUp,
            Sub(s, me2)
                If me2.Button = MouseButtons.Left Then
                    Dim idx As Integer = lb.IndexFromPoint(me2.Location)
                    If idx >= 0 Then
                        SelectedIndex = idx
                        ClosePopup()
                    End If
                End If
            End Sub

        AddHandler lb.KeyDown,
            Sub(s, ke)
                If ke.KeyCode = Keys.Down Then
                    If hoverIndex < _items.Count - 1 Then hoverIndex += 1
                    ScrollTo(lb, hoverIndex)
                    lb.Invalidate()
                    ke.Handled = True
                ElseIf ke.KeyCode = Keys.Up Then
                    If hoverIndex > 0 Then hoverIndex -= 1
                    ScrollTo(lb, hoverIndex)
                    lb.Invalidate()
                    ke.Handled = True
                ElseIf ke.KeyCode = Keys.Enter Then
                    If hoverIndex >= 0 Then SelectedIndex = hoverIndex
                    ClosePopup()
                    ke.Handled = True
                ElseIf ke.KeyCode = Keys.Escape Then
                    ClosePopup()
                    ke.Handled = True
                End If
            End Sub

        AddHandler popup.Closed,
            Sub(s, ce)
                If _popup Is popup Then _popup = Nothing
                _closedAtTick = Environment.TickCount64
                Invalidate()

                ' Disposing synchronously here breaks WinForms' ModalMenuFilter: it
                ' still closes the active dropdown right after this event and throws
                ' ObjectDisposedException if the popup is already gone. Defer disposal
                ' until the current message has been fully processed.
                Dim cleanup As Action =
                    Sub()
                        Try
                            checkFont.Dispose()
                            popup.Dispose()
                        Catch
                        End Try
                    End Sub
                If IsHandleCreated AndAlso Not IsDisposed Then
                    Try
                        BeginInvoke(cleanup)
                    Catch
                        cleanup()
                    End Try
                Else
                    cleanup()
                End If

                If Not IsDisposed AndAlso CanFocus Then Focus()
            End Sub

        _popup = popup
        popup.Show(Me, New Point(0, Height + 4))
        If _selectedIndex >= 0 AndAlso _selectedIndex < lb.Items.Count Then
            lb.SelectedIndex = _selectedIndex
        End If
        lb.Focus()
        Invalidate()
    End Sub

    Private Shared Sub ScrollTo(lb As ListBox, index As Integer)
        If index < 0 OrElse index >= lb.Items.Count Then Return
        Dim top As Integer = lb.TopIndex
        Dim visible As Integer = Math.Max(1, lb.ClientSize.Height \ lb.ItemHeight)
        If index < top Then
            lb.TopIndex = index
        ElseIf index >= top + visible Then
            lb.TopIndex = index - visible + 1
        End If
    End Sub

    Private Sub ClosePopup()
        If _popup IsNot Nothing Then _popup.Close()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        If Not Enabled Then ClosePopup()
        Cursor = If(Enabled, Cursors.Hand, Cursors.Default)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        If e.Button = MouseButtons.Left AndAlso Enabled Then
            Focus()
            If _popup IsNot Nothing Then
                ClosePopup()
            ElseIf Environment.TickCount64 - _closedAtTick >= 250 Then
                ' A click that just dismissed the popup must not reopen it.
                OpenPopup()
            End If
        End If
    End Sub

    Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
        MyBase.OnMouseWheel(e)
        If _popup Is Nothing AndAlso _items.Count > 0 Then
            Dim stepDir As Integer = If(e.Delta > 0, -1, 1)
            Dim idx As Integer = _selectedIndex + stepDir
            If idx >= 0 AndAlso idx < _items.Count Then SelectedIndex = idx
        End If
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)
        If e.KeyCode = Keys.Down OrElse e.KeyCode = Keys.Up OrElse e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space Then
            e.Handled = True
            e.SuppressKeyPress = True
            If _popup Is Nothing Then OpenPopup()
        End If
    End Sub

    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))

        Dim isOpen As Boolean = (_popup IsNot Nothing)
        Dim bg As Color = If(Enabled, Color.White, Color.FromArgb(249, 250, 251))
        Dim border As Color = Theme.FieldBorder
        Dim borderWidth As Single = 1.0F
        If Enabled AndAlso (isOpen OrElse Focused) Then
            border = Theme.Accent
            borderWidth = 1.6F
        ElseIf Enabled AndAlso _hover Then
            border = Color.FromArgb(165, 180, 252)
        End If

        Dim rect As New RectangleF(0.8F, 0.8F, Width - 1.6F, Height - 1.6F)
        Using path = Theme.RoundedRect(rect, 8)
            Using b As New SolidBrush(bg)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(border, borderWidth)
                g.DrawPath(p, path)
            End Using
        End Using

        Dim text As String = If(SelectedItem, "")
        Dim textColor As Color
        If Not Enabled Then
            textColor = Theme.TextFaint
        ElseIf text.Length = 0 Then
            textColor = Theme.TextFaint
        Else
            textColor = Theme.TextPrimary
        End If
        TextRenderer.DrawText(g, text, Font, New Rectangle(14, 0, Width - 50, Height), textColor, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(g, Theme.GlyphChevronDown, _chevronFont, New Rectangle(Width - 34, 0, 22, Height), If(Enabled, Theme.TextMuted, Theme.TextFaint), TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            ClosePopup()
            If _chevronFont IsNot Nothing Then _chevronFont.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class

' Dashed drop area that turns into a file summary once a PRN is chosen.
Public Class FileDropZone
    Inherits Control

    Public Event BrowseClicked As EventHandler
    Public Event RemoveClicked As EventHandler
    Public Event FileDropped As EventHandler(Of String)

    Private _filePath As String = ""
    Private _hover As Boolean
    Private _dragOver As Boolean
    Private _hoverRemove As Boolean
    Private ReadOnly _iconFont As New Font(Theme.IconFont, 24.0F)
    Private ReadOnly _docFont As New Font(Theme.IconFont, 18.0F)
    Private ReadOnly _xFont As New Font(Theme.IconFont, 9.0F)
    Private ReadOnly _titleFont As New Font("Segoe UI Semibold", 10.5F)
    Private ReadOnly _nameFont As New Font("Segoe UI Semibold", 11.0F)
    Private ReadOnly _metaFont As New Font("Segoe UI", 8.5F)

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
        AllowDrop = True
        TabStop = True
        Cursor = Cursors.Hand
        Font = New Font("Segoe UI", 9.0F)
    End Sub

    Public Property FilePath As String
        Get
            Return _filePath
        End Get
        Set(value As String)
            _filePath = If(value, "")
            _hoverRemove = False
            Invalidate()
        End Set
    End Property

    Private Function RemoveRect() As Rectangle
        Return New Rectangle(Width - Theme.Pixels(DeviceDpi, 46), Theme.Pixels(DeviceDpi, 12), Theme.Pixels(DeviceDpi, 30), Theme.Pixels(DeviceDpi, 30))
    End Function

    Private Shared Function FormatSize(bytes As Long) As String
        If bytes < 1024 Then Return bytes.ToString() & " B"
        If bytes < 1024L * 1024L Then Return (bytes / 1024.0).ToString("0.0") & " KB"
        Return (bytes / (1024.0 * 1024.0)).ToString("0.0") & " MB"
    End Function

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        _hover = False
        _hoverRemove = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        _hover = True
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _hover = False
        _hoverRemove = False
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
        MyBase.OnMouseMove(e)
        Dim hovRemove As Boolean = Enabled AndAlso _filePath.Length > 0 AndAlso RemoveRect().Contains(e.Location)
        If hovRemove <> _hoverRemove Then
            _hoverRemove = hovRemove
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        If e.Button <> MouseButtons.Left OrElse Not Enabled Then Return
        If _filePath.Length > 0 AndAlso RemoveRect().Contains(e.Location) Then
            RaiseEvent RemoveClicked(Me, EventArgs.Empty)
        ElseIf ClientRectangle.Contains(e.Location) Then
            RaiseEvent BrowseClicked(Me, EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnKeyUp(e As KeyEventArgs)
        MyBase.OnKeyUp(e)
        If Enabled AndAlso (e.KeyCode = Keys.Enter OrElse e.KeyCode = Keys.Space) Then
            RaiseEvent BrowseClicked(Me, EventArgs.Empty)
        End If
    End Sub

    Protected Overrides Sub OnDragEnter(drgevent As DragEventArgs)
        MyBase.OnDragEnter(drgevent)
        If drgevent.Data IsNot Nothing AndAlso drgevent.Data.GetDataPresent(DataFormats.FileDrop) Then
            drgevent.Effect = DragDropEffects.Copy
            If Not _dragOver Then
                _dragOver = True
                Invalidate()
            End If
        Else
            drgevent.Effect = DragDropEffects.None
        End If
    End Sub

    Protected Overrides Sub OnDragOver(drgevent As DragEventArgs)
        MyBase.OnDragOver(drgevent)
        If drgevent.Data IsNot Nothing AndAlso drgevent.Data.GetDataPresent(DataFormats.FileDrop) Then
            drgevent.Effect = DragDropEffects.Copy
        Else
            drgevent.Effect = DragDropEffects.None
        End If
    End Sub

    Protected Overrides Sub OnDragLeave(e As EventArgs)
        MyBase.OnDragLeave(e)
        If _dragOver Then
            _dragOver = False
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnDragDrop(drgevent As DragEventArgs)
        MyBase.OnDragDrop(drgevent)
        _dragOver = False
        Invalidate()
        If drgevent.Data Is Nothing Then Return
        Dim files As String() = TryCast(drgevent.Data.GetData(DataFormats.FileDrop), String())
        If files IsNot Nothing AndAlso files.Length > 0 Then
            drgevent.Effect = DragDropEffects.Copy
            RaiseEvent FileDropped(Me, files(0))
        End If
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))

        Dim active As Boolean = _dragOver AndAlso Enabled
        Dim bg As Color
        Dim border As Color
        If Not Enabled Then
            bg = Color.FromArgb(249, 250, 251)
            border = Theme.CardBorder
        ElseIf active Then
            bg = Theme.AccentSoft
            border = Theme.Accent
        ElseIf _hover OrElse Focused Then
            bg = Color.FromArgb(248, 250, 255)
            border = Color.FromArgb(129, 140, 248)
        Else
            bg = Color.FromArgb(250, 251, 253)
            border = Color.FromArgb(203, 213, 225)
        End If

        Using path = Theme.RoundedRect(New RectangleF(1.0F, 1.0F, Width - 2.0F, Height - 2.0F), 10)
            Using b As New SolidBrush(bg)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(border, If(active, 2.0F, 1.25F))
                If Not active Then p.DashStyle = DashStyle.Dash
                g.DrawPath(p, path)
            End Using
        End Using

        If _filePath.Length = 0 Then
            PaintEmpty(g, active)
        Else
            PaintFilled(g)
        End If
    End Sub

    Private Sub PaintEmpty(g As Graphics, active As Boolean)
        Dim iconColor As Color = If(Enabled, Theme.Accent, Theme.TextFaint)
        TextRenderer.DrawText(g, Theme.GlyphOpenFile, _iconFont, New Rectangle(0, 24, Width, 42), iconColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

        Dim title As String = If(active, "Drop to select this PRN file", "Drag & drop your PRN file here")
        Dim subtitle As String = If(active, "Release the mouse button", "or click to browse")
        TextRenderer.DrawText(g, title, _titleFont, New Rectangle(0, 71, Width, 24), If(Enabled, Theme.TextPrimary, Theme.TextFaint), TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(g, subtitle, Font, New Rectangle(0, 96, Width, 22), Theme.TextMuted, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)
    End Sub

    Private Sub PaintFilled(g As Graphics)
        Dim iconBox As New Rectangle(24, (Height - 52) \ 2, 52, 52)
        Using iconPath = Theme.RoundedRect(iconBox, 12)
            Using b As New SolidBrush(If(Enabled, Theme.AccentSoft, Color.FromArgb(243, 244, 246)))
                g.FillPath(b, iconPath)
            End Using
        End Using
        TextRenderer.DrawText(g, Theme.GlyphDocument, _docFont, iconBox, If(Enabled, Theme.Accent, Theme.TextFaint), TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)

        Dim textLeft As Integer = 92
        Dim textWidth As Integer = Math.Max(40, Width - textLeft - 62)
        TextRenderer.DrawText(g, Path.GetFileName(_filePath), _nameFont, New Rectangle(textLeft, 36, textWidth, 26), If(Enabled, Theme.TextPrimary, Theme.TextFaint), TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
        TextRenderer.DrawText(g, _filePath, Font, New Rectangle(textLeft, 63, textWidth, 20), Theme.TextMuted, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)

        Dim meta As String
        Try
            If File.Exists(_filePath) Then
                Dim info As New FileInfo(_filePath)
                meta = FormatSize(info.Length) & "   ·   Click to choose another file"
            Else
                meta = "File not found   ·   Click to choose another file"
            End If
        Catch
            meta = "Click to choose another file"
        End Try
        TextRenderer.DrawText(g, meta, _metaFont, New Rectangle(textLeft, 86, textWidth, 20), If(Enabled, Theme.TextMuted, Theme.TextFaint), TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix)

        ' Remove (x) button
        If Enabled Then
            Dim r As Rectangle = RemoveRect()
            If _hoverRemove Then
                Using b As New SolidBrush(Color.FromArgb(254, 226, 226))
                    Using removePath = Theme.RoundedRect(r, r.Width \ 2)
                        g.FillPath(b, removePath)
                    End Using
                End Using
            End If
            TextRenderer.DrawText(g, Theme.GlyphClose, _xFont, r, If(_hoverRemove, Color.FromArgb(220, 38, 38), Theme.TextMuted), TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        End If
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then
            _iconFont.Dispose()
            _docFont.Dispose()
            _xFont.Dispose()
            _titleFont.Dispose()
            _nameFont.Dispose()
            _metaFont.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub
End Class

Public Enum StatusKind
    Neutral
    Busy
    Success
    [Error]
End Enum

' Slim status strip below the Print button.
Public Class StatusBanner
    Inherits Control

    Private _kind As StatusKind = StatusKind.Neutral
    Private _message As String = ""
    Private ReadOnly _iconFont As New Font(Theme.IconFont, 11.0F)

    Public Sub New()
        SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        Font = New Font("Segoe UI", 9.0F)
    End Sub

    Public ReadOnly Property FullMessage As String
        Get
            Return _message
        End Get
    End Property

    Public Sub SetStatus(kind As StatusKind, message As String)
        _kind = kind
        _message = If(message, "")
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(If(Parent IsNot Nothing, Parent.BackColor, Theme.AppBack))

        Dim bg As Color
        Dim border As Color
        Dim fore As Color
        Dim glyph As String
        Select Case _kind
            Case StatusKind.Busy
                bg = Theme.AccentSoft
                border = Color.FromArgb(199, 210, 254)
                fore = Theme.AccentPressed
                glyph = Theme.GlyphSync
            Case StatusKind.Success
                bg = Color.FromArgb(236, 253, 245)
                border = Color.FromArgb(167, 243, 208)
                fore = Color.FromArgb(6, 95, 70)
                glyph = Theme.GlyphCheck
            Case StatusKind.Error
                bg = Color.FromArgb(254, 242, 242)
                border = Color.FromArgb(254, 202, 202)
                fore = Color.FromArgb(153, 27, 27)
                glyph = Theme.GlyphError
            Case Else
                bg = Color.White
                border = Theme.CardBorder
                fore = Color.FromArgb(55, 65, 81)
                glyph = Theme.GlyphInfo
        End Select

        Using path = Theme.RoundedRect(New RectangleF(0.5F, 0.5F, Width - 1.0F, Height - 1.0F), 10)
            Using b As New SolidBrush(bg)
                g.FillPath(b, path)
            End Using
            Using p As New Pen(border, 1.0F)
                g.DrawPath(p, path)
            End Using
        End Using

        TextRenderer.DrawText(g, glyph, _iconFont, New Rectangle(14, 0, 24, Height), fore, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
        TextRenderer.DrawText(g, _message, Font, New Rectangle(46, 0, Math.Max(10, Width - 60), Height), fore, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Protected Overrides Sub Dispose(disposing As Boolean)
        If disposing Then _iconFont.Dispose()
        MyBase.Dispose(disposing)
    End Sub
End Class
