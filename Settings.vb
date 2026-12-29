Imports System.IO
Imports System.Text.Json

' Remembers the last printer, file and folder between runs.
Public Class UserPrefs
    Public Property LastPrinter As String = ""
    Public Property LastFile As String = ""
    Public Property LastFolder As String = ""
End Class

Public Module SettingsStore
    Private ReadOnly FolderPath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SimplePrnPrinter")
    Private ReadOnly SettingsPath As String = Path.Combine(FolderPath, "settings.json")

    Public Function Load() As UserPrefs
        Try
            If File.Exists(SettingsPath) Then
                Dim prefs As UserPrefs = JsonSerializer.Deserialize(Of UserPrefs)(File.ReadAllText(SettingsPath))
                If prefs IsNot Nothing Then Return prefs
            End If
        Catch
            ' Corrupt or unreadable settings: fall back to defaults.
        End Try
        Return New UserPrefs()
    End Function

    Public Sub Save(prefs As UserPrefs)
        Try
            Directory.CreateDirectory(FolderPath)
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(prefs))
        Catch
            ' Saving preferences is best-effort only.
        End Try
    End Sub
End Module
