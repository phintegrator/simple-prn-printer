Imports System.ComponentModel
Imports System.IO
Imports System.Runtime.InteropServices

' Sends the raw bytes of a PRN file straight to a Windows printer queue.
Public Class RawPrinterHelper

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure DOCINFOW
        <MarshalAs(UnmanagedType.LPWStr)> Public pDocName As String
        <MarshalAs(UnmanagedType.LPWStr)> Public pOutputFile As String
        <MarshalAs(UnmanagedType.LPWStr)> Public pDataType As String
    End Structure

    <DllImport("winspool.drv", EntryPoint:="OpenPrinterW", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function OpenPrinter(<MarshalAs(UnmanagedType.LPWStr)> pPrinterName As String, ByRef phPrinter As IntPtr, pDefault As IntPtr) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="ClosePrinter", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function ClosePrinter(hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="StartDocPrinterW", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function StartDocPrinter(hPrinter As IntPtr, level As Integer, ByRef di As DOCINFOW) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="EndDocPrinter", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function EndDocPrinter(hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="StartPagePrinter", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function StartPagePrinter(hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="EndPagePrinter", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function EndPagePrinter(hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.drv", EntryPoint:="WritePrinter", SetLastError:=True, CharSet:=CharSet.Unicode, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)>
    Private Shared Function WritePrinter(hPrinter As IntPtr, pBytes As IntPtr, dwCount As Integer, ByRef dwWritten As Integer) As Boolean
    End Function

    ' Reads a PRN file and sends its bytes to the named printer as a RAW job.
    Public Shared Sub SendFileToPrinter(printerName As String, filePath As String)
        Dim bytes As Byte() = File.ReadAllBytes(filePath)
        Dim di As New DOCINFOW With {
            .pDocName = Path.GetFileName(filePath),
            .pDataType = "RAW"
        }

        Dim hPrinter As IntPtr
        If Not OpenPrinter(printerName, hPrinter, IntPtr.Zero) Then
            Throw New Win32Exception(Marshal.GetLastWin32Error(), "Could not open printer '" & printerName & "'.")
        End If

        Try
            If Not StartDocPrinter(hPrinter, 1, di) Then
                Throw New Win32Exception(Marshal.GetLastWin32Error(), "Could not start print job.")
            End If

            Try
                If Not StartPagePrinter(hPrinter) Then
                    Throw New Win32Exception(Marshal.GetLastWin32Error(), "Could not start print page.")
                End If

                Try
                    Dim hMem As GCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned)
                    Try
                        Dim written As Integer
                        If Not WritePrinter(hPrinter, hMem.AddrOfPinnedObject(), bytes.Length, written) Then
                            Throw New Win32Exception(Marshal.GetLastWin32Error(), "Could not write data to the printer.")
                        End If
                    Finally
                        hMem.Free()
                    End Try
                Finally
                    EndPagePrinter(hPrinter)
                End Try
            Finally
                EndDocPrinter(hPrinter)
            End Try
        Finally
            ClosePrinter(hPrinter)
        End Try
    End Sub

End Class
