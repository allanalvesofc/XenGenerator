Imports System
Imports System.IO
Imports System.Text
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Security.Cryptography
Imports System.CodeDom.Compiler
Imports System.Resources
Imports System.Reflection
Imports System.Linq
Imports Microsoft.VisualBasic

Public Class Form1
    Inherits Form

    Private txtArquivo As TextBox
    Private txtSenha As TextBox
    Private txtSaida As TextBox
    Private cmbTipoSaida As ComboBox
    Private prg As ModernProgressBar
    Private lblStatus As Label
    Private nudIter As NumericUpDown

    ' Paleta de cores escura (Dark Modern Palette)
    Private ReadOnly colFormBg As Color = Color.FromArgb(25, 28, 34)
    Private ReadOnly colInputBg As Color = Color.FromArgb(34, 39, 48)
    Private ReadOnly colBorder As Color = Color.FromArgb(60, 68, 82)
    Private ReadOnly colTextPrimary As Color = Color.FromArgb(238, 242, 246)
    Private ReadOnly colTextSecondary As Color = Color.FromArgb(160, 172, 188)
    Private ReadOnly colBtnBg As Color = Color.FromArgb(38, 45, 56)
    Private ReadOnly colBtnHover As Color = Color.FromArgb(52, 62, 78)

    Public Sub New()
        Me.Text = "XenGenerator - AES-256+HMAC Generator & Restorer (Streaming)"
        Me.MinimumSize = New Size(700, 390)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = colFormBg
        Me.ForeColor = colTextPrimary
        Me.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        InitializeComponents()
    End Sub

    Private Sub InitializeComponents()
        Dim layout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 8,
            .Padding = New Padding(18),
            .BackColor = colFormBg,
            .AutoSize = True
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        ' Linha 0: File
        Dim lblArquivo As New Label() With {
            .Text = "File:",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 7, 12, 7)
        }
        txtArquivo = CreateDarkTextBox()
        txtArquivo.ReadOnly = True

        Dim btnSel As Button = CreateDarkButton("Browse...")
        AddHandler btnSel.Click, Sub()
                                     Using ofd As New OpenFileDialog()
                                         ofd.Title = "Select source file"
                                         ofd.CheckFileExists = True
                                         If ofd.ShowDialog() = DialogResult.OK Then
                                             txtArquivo.Text = ofd.FileName
                                         End If
                                     End Using
                                 End Sub

        ' Linha 1: Password
        Dim lblSenha As New Label() With {
            .Text = "Password:",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 7, 12, 7)
        }
        txtSenha = CreateDarkTextBox()
        txtSenha.UseSystemPasswordChar = True

        ' Linha 2: PBKDF2 Iterations
        Dim lblIter As New Label() With {
            .Text = "PBKDF2 Iterations:",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 7, 12, 7)
        }
        nudIter = New NumericUpDown() With {
            .Minimum = 10000,
            .Maximum = 2000000,
            .Increment = 1000,
            .Value = 150000,
            .Anchor = AnchorStyles.Left,
            .Width = 140,
            .BackColor = colInputBg,
            .ForeColor = colTextPrimary,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(0, 5, 0, 5)
        }
        Dim tip As New ToolTip()
        tip.SetToolTip(nudIter, "Higher iterations = stronger brute-force resistance, but slower runtime (Default: 150,000)")

        ' Linha 3: Output Type
        Dim lblTipo As New Label() With {
            .Text = "Output Type:",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 7, 12, 7)
        }
        cmbTipoSaida = New ComboBox() With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Anchor = AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = colInputBg,
            .ForeColor = colTextPrimary,
            .FlatStyle = FlatStyle.Flat,
            .DrawMode = DrawMode.OwnerDrawFixed,
            .ItemHeight = 22,
            .Margin = New Padding(0, 5, 0, 5)
        }
        cmbTipoSaida.Items.Add("Executable (.exe) [Self-contained Launcher]")
        cmbTipoSaida.Items.Add("Extensionless File [Encrypted Container]")
        cmbTipoSaida.SelectedIndex = 0

        AddHandler cmbTipoSaida.DrawItem, Sub(s, e)
                                              If e.Index < 0 Then Return
                                              Dim isSelected = (e.State And DrawItemState.Selected) = DrawItemState.Selected
                                              Dim bg = If(isSelected, Color.FromArgb(48, 56, 70), colInputBg)
                                              Using brushBg As New SolidBrush(bg)
                                                  e.Graphics.FillRectangle(brushBg, e.Bounds)
                                              End Using
                                              TextRenderer.DrawText(e.Graphics, cmbTipoSaida.Items(e.Index).ToString(), Me.Font, e.Bounds, colTextPrimary, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
                                          End Sub

        AddHandler cmbTipoSaida.SelectedIndexChanged, Sub()
                                                          If cmbTipoSaida.SelectedIndex = 0 Then
                                                              If Not txtSaida.Text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) Then
                                                                  txtSaida.Text &= ".exe"
                                                              End If
                                                          Else
                                                              If txtSaida.Text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) Then
                                                                  txtSaida.Text = txtSaida.Text.Substring(0, txtSaida.Text.Length - 4)
                                                              End If
                                                          End If
                                                      End Sub

        ' Linha 4: Output Name
        Dim lblSaida As New Label() With {
            .Text = "Output Name:",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 7, 12, 7)
        }
        txtSaida = CreateDarkTextBox()
        txtSaida.Text = "launcher.exe"

        ' Linha 5: Botões de Ação
        Dim pnlBotoes As New FlowLayoutPanel() With {
            .FlowDirection = FlowDirection.RightToLeft,
            .Dock = DockStyle.Fill,
            .AutoSize = True,
            .Margin = New Padding(0, 10, 0, 8)
        }
        Dim btnGerar As Button = CreateDarkButton("Generate Output")
        AddHandler btnGerar.Click, AddressOf BtnGerar_Click

        Dim btnDecriptar As Button = CreateDarkButton("Decrypt File")
        AddHandler btnDecriptar.Click, AddressOf BtnDecriptar_Click

        pnlBotoes.Controls.Add(btnGerar)
        pnlBotoes.Controls.Add(btnDecriptar)

        ' Linha 6: ProgressBar Moderna
        prg = New ModernProgressBar() With {
            .Dock = DockStyle.Fill,
            .Height = 22,
            .Margin = New Padding(0, 8, 0, 8)
        }

        ' Linha 7: Status
        lblStatus = New Label() With {
            .Text = "Ready.",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .ForeColor = colTextSecondary,
            .Margin = New Padding(0, 5, 0, 0)
        }

        ' Montagem do layout
        layout.Controls.Add(lblArquivo, 0, 0)
        layout.Controls.Add(txtArquivo, 1, 0)
        layout.Controls.Add(btnSel, 2, 0)

        layout.Controls.Add(lblSenha, 0, 1)
        layout.Controls.Add(txtSenha, 1, 1)
        layout.SetColumnSpan(txtSenha, 2)

        layout.Controls.Add(lblIter, 0, 2)
        layout.Controls.Add(nudIter, 1, 2)

        layout.Controls.Add(lblTipo, 0, 3)
        layout.Controls.Add(cmbTipoSaida, 1, 3)
        layout.SetColumnSpan(cmbTipoSaida, 2)

        layout.Controls.Add(lblSaida, 0, 4)
        layout.Controls.Add(txtSaida, 1, 4)
        layout.SetColumnSpan(txtSaida, 2)

        layout.Controls.Add(pnlBotoes, 1, 5)
        layout.SetColumnSpan(pnlBotoes, 2)

        layout.Controls.Add(prg, 0, 6)
        layout.SetColumnSpan(prg, 3)

        layout.Controls.Add(lblStatus, 0, 7)
        layout.SetColumnSpan(lblStatus, 3)

        Me.Controls.Add(layout)
    End Sub

    Private Function CreateDarkTextBox() As TextBox
        Return New TextBox() With {
            .Anchor = AnchorStyles.Left Or AnchorStyles.Right,
            .BackColor = colInputBg,
            .ForeColor = colTextPrimary,
            .BorderStyle = BorderStyle.FixedSingle,
            .Margin = New Padding(0, 5, 0, 5)
        }
    End Function

    Private Function CreateDarkButton(text As String) As Button
        Dim btn As New Button() With {
            .Text = text,
            .AutoSize = True,
            .Padding = New Padding(10, 4, 10, 4),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = colBtnBg,
            .ForeColor = colTextPrimary,
            .Cursor = Cursors.Hand,
            .Margin = New Padding(6, 0, 0, 0)
        }
        btn.FlatAppearance.BorderSize = 1
        btn.FlatAppearance.BorderColor = colBorder
        btn.FlatAppearance.MouseOverBackColor = colBtnHover
        btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(28, 33, 42)
        Return btn
    End Function

    ' ---------- GERAÇÃO / CRIPTOGRAFIA ----------

    Private Sub BtnGerar_Click(sender As Object, e As EventArgs)
        Try
            prg.Value = 0
            lblStatus.Text = "Validating input..."
            Application.DoEvents()

            If String.IsNullOrWhiteSpace(txtArquivo.Text) OrElse Not File.Exists(txtArquivo.Text) Then
                MessageBox.Show("Please select a valid file.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If String.IsNullOrWhiteSpace(txtSenha.Text) Then
                MessageBox.Show("Please enter a password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim isExe = (cmbTipoSaida.SelectedIndex = 0)
            Dim outName = If(String.IsNullOrWhiteSpace(txtSaida.Text), If(isExe, "launcher.exe", "encrypted_container"), txtSaida.Text.Trim())
            If isExe AndAlso Not outName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) Then
                outName &= ".exe"
            End If

            ' Obtém a pasta de origem do arquivo selecionado
            Dim baseDir = Path.GetDirectoryName(txtArquivo.Text)
            Dim outPath = Path.Combine(baseDir, outName)
            Dim iters As Integer = CInt(nudIter.Value)

            lblStatus.Text = "Generating Salt & IV..."
            Application.DoEvents()
            Dim salt = RandomBytes(16)
            Dim iv = RandomBytes(16)
            prg.Value = 15

            lblStatus.Text = "Deriving cryptographic keys (PBKDF2)..."
            Application.DoEvents()
            Dim encKey As Byte() = Nothing, macKey As Byte() = Nothing
            DeriveKeys(txtSenha.Text, salt, iters, encKey, macKey)
            prg.Value = 30

            If Not isExe Then
                ' --- MODE 1: Extensionless Standalone Encrypted Container ---
                lblStatus.Text = "Encrypting file in streaming mode..."
                Application.DoEvents()
                EncryptToStandaloneFile(txtArquivo.Text, outPath, encKey, macKey, salt, iv, iters)
                prg.Value = 100
                lblStatus.Text = "Completed! File generated at: " & outPath
                MessageBox.Show("Standalone encrypted container generated successfully at:" & Environment.NewLine & outPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' --- MODE 2: Executable (.exe) [Self-contained Launcher] ---
                Dim tempDir = Path.Combine(Path.GetTempPath(), "XenGen_" & Guid.NewGuid().ToString("N"))
                Directory.CreateDirectory(tempDir)
                Dim tempEnc = Path.Combine(tempDir, "payload.enc")
                Dim tempRes = Path.Combine(tempDir, "Payload.resources")
                Dim fileNameOnly = Path.GetFileName(txtArquivo.Text)

                lblStatus.Text = "Encrypting temporary payload..."
                Application.DoEvents()
                AesCbcEncryptStream(txtArquivo.Text, tempEnc, encKey, iv)
                prg.Value = 50

                lblStatus.Text = "Calculating HMAC-SHA256 authentication tag..."
                Application.DoEvents()
                Dim tag As Byte() = ComputeHmacOverHeaderAndFile(macKey, salt, iv, iters, tempEnc)
                prg.Value = 65

                lblStatus.Text = "Packaging .resources container..."
                Application.DoEvents()
                Using rw As New ResourceWriter(tempRes)
                    Using fs As New FileStream(tempEnc, FileMode.Open, FileAccess.Read, FileShare.Read)
                        rw.AddResource("cipher", fs)
                        rw.Generate()
                    End Using
                End Using
                prg.Value = 75

                lblStatus.Text = "Building launcher source code..."
                Application.DoEvents()
                Dim src As String = BuildLauncherSource(
                    originalFileName:=fileNameOnly,
                    iterations:=iters,
                    salt:=salt,
                    iv:=iv,
                    tag:=tag,
                    resourceBaseName:="Payload",
                    resourceEntryName:="cipher"
                )

                lblStatus.Text = "Compiling standalone launcher (.exe)..."
                Application.DoEvents()
                Dim errosCompilador As String = ""
                Dim ok = CompileVbSourceWithResource(src, outPath, tempRes, lblErros:=errosCompilador)
                If Not ok Then
                    MessageBox.Show("Failed to compile launcher:" & Environment.NewLine & errosCompilador, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                prg.Value = 100
                lblStatus.Text = "Completed! Launcher created at: " & outPath
                MessageBox.Show("Launcher created successfully at:" & Environment.NewLine & outPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Try
                    Directory.Delete(tempDir, recursive:=True)
                Catch
                End Try
            End If

        Catch ex As Exception
            lblStatus.Text = "Error: " & ex.Message
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- DESCRIPTOGRAFIA DO ARQUIVO SEM EXTENSÃO ----------

    Private Sub BtnDecriptar_Click(sender As Object, e As EventArgs)
        Try
            prg.Value = 0
            lblStatus.Text = "Validating target..."
            Application.DoEvents()

            If String.IsNullOrWhiteSpace(txtArquivo.Text) OrElse Not File.Exists(txtArquivo.Text) Then
                MessageBox.Show("Please select the encrypted container file you want to decrypt.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If String.IsNullOrWhiteSpace(txtSenha.Text) Then
                MessageBox.Show("Please enter the decryption password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
            Dim outPath As String = ""
            Dim outName = txtSaida.Text.Trim()

            If String.IsNullOrWhiteSpace(outName) OrElse outName.Equals("launcher.exe", StringComparison.OrdinalIgnoreCase) OrElse outName.Equals("encrypted_container", StringComparison.OrdinalIgnoreCase) Then
                Using sfd As New SaveFileDialog()
                    sfd.Title = "Save decrypted file as..."
                    sfd.FileName = Path.GetFileNameWithoutExtension(txtArquivo.Text) & ".restored"
                    If sfd.ShowDialog() <> DialogResult.OK Then Return
                    outPath = sfd.FileName
                End Using
            Else
                outPath = Path.Combine(baseDir, outName)
            End If

            lblStatus.Text = "Reading header and authenticating..."
            Application.DoEvents()
            prg.Value = 30

            DecryptStandaloneFile(txtArquivo.Text, outPath, txtSenha.Text)

            prg.Value = 100
            lblStatus.Text = "Completed! File restored at: " & outPath
            MessageBox.Show("File decrypted successfully at:" & Environment.NewLine & outPath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As CryptographicException
            prg.Value = 0
            lblStatus.Text = "Cryptographic failure: " & ex.Message
            MessageBox.Show(ex.Message, "Authentication Failure", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            prg.Value = 0
            lblStatus.Text = "Error: " & ex.Message
            MessageBox.Show(ex.Message, "Decryption Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub DecryptStandaloneFile(inputEncryptedPath As String, outputPath As String, password As String)
        Using fsIn As New FileStream(inputEncryptedPath, FileMode.Open, FileAccess.Read, FileShare.Read)
            If fsIn.Length < 68 Then
                Throw New CryptographicException("The selected file is not a valid encrypted container.")
            End If

            Dim salt(15) As Byte
            Dim iv(15) As Byte
            Dim itBytes(3) As Byte

            If fsIn.Read(salt, 0, 16) <> 16 OrElse fsIn.Read(iv, 0, 16) <> 16 OrElse fsIn.Read(itBytes, 0, 4) <> 4 Then
                Throw New CryptographicException("Error reading container header.")
            End If

            Dim iterations = BitConverter.ToInt32(itBytes, 0)
            If iterations < 10000 OrElse iterations > 5000000 Then
                Throw New CryptographicException("Corrupted or invalid iteration counter in container header.")
            End If

            Dim encKey As Byte() = Nothing, macKey As Byte() = Nothing
            DeriveKeys(password, salt, iterations, encKey, macKey)

            Dim expectedTag(31) As Byte
            fsIn.Seek(fsIn.Length - 32, SeekOrigin.Begin)
            If fsIn.Read(expectedTag, 0, 32) <> 32 Then
                Throw New CryptographicException("Error reading authentication tag.")
            End If

            Dim cipherLen As Long = fsIn.Length - 36 - 32
            fsIn.Seek(36, SeekOrigin.Begin)

            Using h As New HMACSHA256(macKey)
                h.TransformBlock(salt, 0, salt.Length, Nothing, 0)
                h.TransformBlock(iv, 0, iv.Length, Nothing, 0)
                h.TransformBlock(itBytes, 0, itBytes.Length, Nothing, 0)
                Dim readBuf(64 * 1024 - 1) As Byte
                Dim remaining As Long = cipherLen

                While remaining > 0
                    Dim toRead = CInt(Math.Min(CLng(readBuf.Length), remaining))
                    Dim n = fsIn.Read(readBuf, 0, toRead)
                    If n <= 0 Then Exit While
                    h.TransformBlock(readBuf, 0, n, Nothing, 0)
                    remaining -= n
                End While
                h.TransformFinalBlock(New Byte() {}, 0, 0)

                If Not ConstTimeEquals(h.Hash, expectedTag) Then
                    Throw New CryptographicException("Incorrect password or the encrypted file has been tampered with.")
                End If
            End Using

            fsIn.Seek(36, SeekOrigin.Begin)
            Using subStream As New SubReadStream(fsIn, cipherLen)
                AesCbcDecryptStream(subStream, encKey, iv, outputPath)
            End Using
        End Using
    End Sub

    ' ---------- Funções Auxiliares (.NET 4.7.2) ----------

    Private Sub DeriveKeys(password As String, salt As Byte(), iterations As Integer, ByRef encKey As Byte(), ByRef macKey As Byte())
        Using kdf As New Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
            Dim allBytes = kdf.GetBytes(64)
            encKey = New Byte(31) {}
            macKey = New Byte(31) {}
            System.Buffer.BlockCopy(allBytes, 0, encKey, 0, 32)
            System.Buffer.BlockCopy(allBytes, 32, macKey, 0, 32)
        End Using
    End Sub

    Private Sub AesCbcEncryptStream(inputPath As String, outputPath As String, key As Byte(), iv As Byte())
        Using aes As Aes = Aes.Create()
            aes.KeySize = 256
            aes.Key = key
            aes.IV = iv
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            Using fsIn As New FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read)
                Using fsOut As New FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None)
                    Using crypto As New CryptoStream(fsOut, aes.CreateEncryptor(), CryptoStreamMode.Write)
                        fsIn.CopyTo(crypto, 64 * 1024)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Sub AesCbcDecryptStream(cipher As Stream, key As Byte(), iv As Byte(), outputPath As String)
        Using aes As Aes = Aes.Create()
            aes.KeySize = 256
            aes.Key = key
            aes.IV = iv
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            Using decryptor = aes.CreateDecryptor()
                Using cryptoStream As New CryptoStream(cipher, decryptor, CryptoStreamMode.Read)
                    Using fsOut As New FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None)
                        cryptoStream.CopyTo(fsOut, 64 * 1024)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Function ComputeHmacOverHeaderAndFile(macKey As Byte(), salt As Byte(), iv As Byte(), iterations As Integer, filePath As String) As Byte()
        Using h As New HMACSHA256(macKey)
            Dim itBytes As Byte() = BitConverter.GetBytes(iterations)
            h.TransformBlock(salt, 0, salt.Length, Nothing, 0)
            h.TransformBlock(iv, 0, iv.Length, Nothing, 0)
            h.TransformBlock(itBytes, 0, itBytes.Length, Nothing, 0)

            Dim readBuf(64 * 1024 - 1) As Byte
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                While True
                    Dim n = fs.Read(readBuf, 0, readBuf.Length)
                    If n <= 0 Then Exit While
                    h.TransformBlock(readBuf, 0, n, Nothing, 0)
                End While
            End Using
            h.TransformFinalBlock(New Byte() {}, 0, 0)
            Return h.Hash
        End Using
    End Function

    Private Sub EncryptToStandaloneFile(inputPath As String, outputPath As String, encKey As Byte(), macKey As Byte(), salt As Byte(), iv As Byte(), iterations As Integer)
        Dim tempEnc = Path.GetTempFileName()
        Try
            AesCbcEncryptStream(inputPath, tempEnc, encKey, iv)
            Dim tag = ComputeHmacOverHeaderAndFile(macKey, salt, iv, iterations, tempEnc)

            Using fsOut As New FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None)
                fsOut.Write(salt, 0, salt.Length)
                fsOut.Write(iv, 0, iv.Length)
                Dim itBytes = BitConverter.GetBytes(iterations)
                fsOut.Write(itBytes, 0, itBytes.Length)

                Using fsTemp As New FileStream(tempEnc, FileMode.Open, FileAccess.Read, FileShare.Read)
                    fsTemp.CopyTo(fsOut, 64 * 1024)
                End Using

                fsOut.Write(tag, 0, tag.Length)
            End Using
        Finally
            If File.Exists(tempEnc) Then
                Try
                    File.Delete(tempEnc)
                Catch
                End Try
            End If
        End Try
    End Sub

    Private Function ConstTimeEquals(a As Byte(), b As Byte()) As Boolean
        If a Is Nothing OrElse b Is Nothing OrElse a.Length <> b.Length Then Return False
        Dim diff As Integer = 0
        For i As Integer = 0 To a.Length - 1
            diff = diff Or (a(i) Xor b(i))
        Next
        Return diff = 0
    End Function

    Private Function BuildLauncherSource(originalFileName As String,
                                           iterations As Integer,
                                           salt As Byte(),
                                           iv As Byte(),
                                           tag As Byte(),
                                           resourceBaseName As String,
                                           resourceEntryName As String) As String
        Dim saltStr = ToByteArrayLiteral(salt)
        Dim ivStr = ToByteArrayLiteral(iv)
        Dim tagStr = ToByteArrayLiteral(tag)
        Dim safeName = originalFileName.Replace("""", """""")

        Dim src As String =
$"
Imports System
Imports System.IO
Imports System.Security.Cryptography
Imports System.Resources
Imports System.Reflection
Imports System.Text

Module Launcher
    Sub Main()
        Console.WriteLine(""====================================================="")
        Console.WriteLine("" XenGenerator Launcher - AES-256 + HMAC-SHA256"")
        Console.WriteLine(""====================================================="")
        Console.Write(""Enter password: "")
        Dim senha As String = Console.ReadLine()

        Dim salt As Byte() = {saltStr}
        Dim iv As Byte() = {ivStr}
        Dim tag As Byte() = {tagStr}
        Dim iterations As Integer = {iterations}

        Try
            Dim encKey As Byte(), macKey As Byte()
            DeriveKeys(senha, salt, iterations, encKey, macKey)

            Dim rm As New ResourceManager(""{resourceBaseName}"", Assembly.GetExecutingAssembly())
            Using cipherStream As Stream = rm.GetStream(""{resourceEntryName}"", System.Globalization.CultureInfo.InvariantCulture)
                If cipherStream Is Nothing Then Throw New IOException(""Encrypted payload resource not found."")

                If Not VerifyHmacStream(macKey, salt, iv, iterations, cipherStream, tag) Then
                    Throw New CryptographicException(""Incorrect password or corrupted authentication tag."")
                End If

                cipherStream.Position = 0

                Dim outPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ""{safeName}"")
                AesCbcDecryptStream(cipherStream, encKey, iv, outPath)

                Console.WriteLine(""File successfully restored to: "" & outPath)
            End Using

        Catch ex As CryptographicException
            Console.WriteLine(""Authentication Error: "" & ex.Message)
        Catch ex As Exception
            Console.WriteLine(""General Error: "" & ex.Message)
        End Try

        Console.WriteLine(""Press any key to exit..."")
        Console.ReadKey()
    End Sub

    Private Sub DeriveKeys(password As String, salt As Byte(), iterations As Integer, ByRef encKey As Byte(), ByRef macKey As Byte())
        Using kdf As New Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
            Dim allBytes = kdf.GetBytes(64)
            encKey = New Byte(31) {{}}
            macKey = New Byte(31) {{}}
            System.Buffer.BlockCopy(allBytes, 0, encKey, 0, 32)
            System.Buffer.BlockCopy(allBytes, 32, macKey, 0, 32)
        End Using
    End Sub

    Private Function VerifyHmacStream(macKey As Byte(), salt As Byte(), iv As Byte(), iterations As Integer, cipher As Stream, expectedTag As Byte()) As Boolean
        Using h As New HMACSHA256(macKey)
            Dim itBytes As Byte() = BitConverter.GetBytes(iterations)
            h.TransformBlock(salt, 0, salt.Length, Nothing, 0)
            h.TransformBlock(iv, 0, iv.Length, Nothing, 0)
            h.TransformBlock(itBytes, 0, itBytes.Length, Nothing, 0)
            Dim readBuf(64 * 1024 - 1) As Byte
            Dim n As Integer
            Dim initialPos As Long = 0
            If cipher.CanSeek Then
                initialPos = cipher.Position
                cipher.Position = 0
            End If
            While True
                n = cipher.Read(readBuf, 0, readBuf.Length)
                If n <= 0 Then Exit While
                h.TransformBlock(readBuf, 0, n, Nothing, 0)
            End While
            h.TransformFinalBlock(New Byte() {{}}, 0, 0)
            If cipher.CanSeek Then cipher.Position = initialPos
            Dim tagCalc = h.Hash
            Return ConstTimeEquals(tagCalc, expectedTag)
        End Using
    End Function

    Private Sub AesCbcDecryptStream(cipher As Stream, key As Byte(), iv As Byte(), outputPath As String)
        Using aes As Aes = Aes.Create()
            aes.KeySize = 256
            aes.Key = key
            aes.IV = iv
            aes.Mode = CipherMode.CBC
            aes.Padding = PaddingMode.PKCS7
            Using decryptor = aes.CreateDecryptor()
                Using cryptoStream As New CryptoStream(cipher, decryptor, CryptoStreamMode.Read)
                    Using fsOut As New FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None)
                        cryptoStream.CopyTo(fsOut, 64 * 1024)
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Function ConstTimeEquals(a As Byte(), b As Byte()) As Boolean
        If a Is Nothing OrElse b Is Nothing OrElse a.Length <> b.Length Then Return False
        Dim diff As Integer = 0
        For i As Integer = 0 To a.Length - 1
            diff = diff Or (a(i) Xor b(i))
        Next
        Return diff = 0
    End Function
End Module
"
        Return src
    End Function

    Private Function ToByteArrayLiteral(b As Byte()) As String
        Return "New Byte() {" & String.Join(",", b.Select(Function(x) x.ToString())) & "}"
    End Function

    Private Function CompileVbSourceWithResource(source As String, outputPath As String, resourcesPath As String, ByRef lblErros As String) As Boolean
        Dim provider As New Microsoft.VisualBasic.VBCodeProvider()
        Dim cp As New CompilerParameters()

        cp.GenerateExecutable = True
        cp.OutputAssembly = outputPath
        cp.CompilerOptions = "/target:exe /platform:anycpu"
        cp.TreatWarningsAsErrors = False

        cp.ReferencedAssemblies.Add("System.dll")
        cp.ReferencedAssemblies.Add("System.Core.dll")
        cp.ReferencedAssemblies.Add("System.Windows.Forms.dll")
        cp.ReferencedAssemblies.Add("System.Drawing.dll")
        cp.ReferencedAssemblies.Add("mscorlib.dll")
        cp.ReferencedAssemblies.Add("System.Security.dll")

        cp.EmbeddedResources.Add(resourcesPath)

        Dim res = provider.CompileAssemblyFromSource(cp, source)
        If res.Errors.HasErrors Then
            Dim sb As New StringBuilder()
            For Each er As CompilerError In res.Errors
                sb.AppendLine(er.ToString())
            Next
            lblErros = sb.ToString()
            Return False
        End If
        Return True
    End Function

    Private Function RandomBytes(n As Integer) As Byte()
        Dim b(n - 1) As Byte
        Using rng = RandomNumberGenerator.Create()
            rng.GetBytes(b)
        End Using
        Return b
    End Function

    ' ---------- SubReadStream ----------

    Private Class SubReadStream
        Inherits Stream

        Private ReadOnly _baseStream As Stream
        Private _remaining As Long

        Public Sub New(baseStream As Stream, length As Long)
            _baseStream = baseStream
            _remaining = length
        End Sub

        Public Overrides ReadOnly Property CanRead As Boolean
            Get
                Return _baseStream.CanRead
            End Get
        End Property

        Public Overrides ReadOnly Property CanSeek As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property CanWrite As Boolean
            Get
                Return False
            End Get
        End Property

        Public Overrides ReadOnly Property Length As Long
            Get
                Return _remaining
            End Get
        End Property

        Public Overrides Property Position As Long
            Get
                Throw New NotSupportedException()
            End Get
            Set(value As Long)
                Throw New NotSupportedException()
            End Set
        End Property

        Public Overrides Sub Flush()
        End Sub

        Public Overrides Function Seek(offset As Long, origin As SeekOrigin) As Long
            Throw New NotSupportedException()
        End Function

        Public Overrides Sub SetLength(value As Long)
            Throw New NotSupportedException()
        End Sub

        Public Overrides Sub Write(buffer() As Byte, offset As Integer, count As Integer)
            Throw New NotSupportedException()
        End Sub

        Public Overrides Function Read(buffer() As Byte, offset As Integer, count As Integer) As Integer
            If _remaining <= 0 Then Return 0
            Dim toRead As Integer = CInt(Math.Min(CLng(count), _remaining))
            Dim bytesRead As Integer = _baseStream.Read(buffer, offset, toRead)
            _remaining -= bytesRead
            Return bytesRead
        End Function
    End Class

    ' ---------- Custom Modern ProgressBar (Cyan/Teal Gradient) ----------

    Public Class ModernProgressBar
        Inherits Control

        Private _value As Integer = 0
        Private _maximum As Integer = 100

        Public Sub New()
            Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer, True)
            Me.Height = 22
            Me.Font = New Font("Segoe UI", 8.25F, FontStyle.Bold)
        End Sub

        Public Property Value As Integer
            Get
                Return _value
            End Get
            Set(val As Integer)
                _value = Math.Max(0, Math.Min(_maximum, val))
                Me.Invalidate()
            End Set
        End Property

        Public Property Maximum As Integer
            Get
                Return _maximum
            End Get
            Set(val As Integer)
                If val > 0 Then _maximum = val
                Me.Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect = Me.ClientRectangle

            ' Fundo da barra
            Using bgBrush As New SolidBrush(Color.FromArgb(20, 23, 28))
                e.Graphics.FillRectangle(bgBrush, rect)
            End Using

            ' Borda externa
            Using borderPen As New Pen(Color.FromArgb(48, 55, 68), 1)
                e.Graphics.DrawRectangle(borderPen, 0, 0, rect.Width - 1, rect.Height - 1)
            End Using

            ' Preenchimento com gradiente Cyan / Teal
            Dim fillWidth = CInt((rect.Width - 2) * (_value / CSng(_maximum)))
            If fillWidth > 0 Then
                Dim fillRect As New Rectangle(1, 1, fillWidth, rect.Height - 2)
                Using gradBrush As New LinearGradientBrush(fillRect, Color.FromArgb(0, 168, 204), Color.FromArgb(56, 189, 248), LinearGradientMode.Horizontal)
                    e.Graphics.FillRectangle(gradBrush, fillRect)
                End Using
            End If

            ' Texto de porcentagem centralizado
            Dim text = String.Format("{0}%", _value)
            Dim textColor = If(_value > 50, Color.FromArgb(15, 23, 42), Color.FromArgb(220, 230, 242))
            TextRenderer.DrawText(e.Graphics, text, Me.Font, rect, textColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End Sub
    End Class

End Class
