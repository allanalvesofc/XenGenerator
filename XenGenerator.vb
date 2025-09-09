Imports System
Imports System.IO
Imports System.Text
Imports System.Windows.Forms
Imports System.Security.Cryptography
Imports System.CodeDom.Compiler
Imports System.Resources
Imports System.Reflection
Imports Microsoft.VisualBasic

Public Class Form1
    Inherits Form

    Private txtArquivo As TextBox
    Private txtSenha As TextBox
    Private txtSaida As TextBox
    Private prg As ProgressBar
    Private lblStatus As Label
    Private nudIter As NumericUpDown

    Public Sub New()
        Me.Text = "XenGenerator - Gerador de Launcher AES+HMAC (streaming)"
        Me.MinimumSize = New Drawing.Size(660, 330)
        Me.StartPosition = FormStartPosition.CenterScreen
        InitializeComponents()
    End Sub

    Private Sub InitializeComponents()
        Dim layout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 7,
            .Padding = New Padding(12),
            .AutoSize = True
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))

        ' Linha 0: Arquivo
        Dim lblArquivo As New Label() With {.Text = "Arquivo:", .AutoSize = True, .Anchor = AnchorStyles.Left}
        txtArquivo = New TextBox() With {.ReadOnly = True, .Anchor = AnchorStyles.Left Or AnchorStyles.Right}
        Dim btnSel As New Button() With {.Text = "Selecionar...", .AutoSize = True, .Anchor = AnchorStyles.Right}
        AddHandler btnSel.Click, Sub()
                                     Using ofd As New OpenFileDialog()
                                         ofd.Title = "Selecione o arquivo"
                                         ofd.CheckFileExists = True
                                         If ofd.ShowDialog() = DialogResult.OK Then
                                             txtArquivo.Text = ofd.FileName
                                         End If
                                     End Using
                                 End Sub

        ' Linha 1: Senha
        Dim lblSenha As New Label() With {.Text = "Senha:", .AutoSize = True, .Anchor = AnchorStyles.Left}
        txtSenha = New TextBox() With {.UseSystemPasswordChar = True, .Anchor = AnchorStyles.Left Or AnchorStyles.Right}

        ' Linha 2: Iterações PBKDF2
        Dim lblIter As New Label() With {.Text = "Iterações PBKDF2:", .AutoSize = True, .Anchor = AnchorStyles.Left}
        nudIter = New NumericUpDown() With {
            .Minimum = 10000, .Maximum = 2000000, .Increment = 1000, .Value = 150000,
            .Anchor = AnchorStyles.Left
        }
        Dim tip As New ToolTip()
        tip.SetToolTip(nudIter, "Mais iterações = mais seguro, porém mais lento (padrão: 150.000)")

        ' Linha 3: Nome do executável de saída
        Dim lblSaida As New Label() With {.Text = "Nome do launcher:", .AutoSize = True, .Anchor = AnchorStyles.Left}
        txtSaida = New TextBox() With {.Text = "launcher.exe", .Anchor = AnchorStyles.Left Or AnchorStyles.Right}

        ' Linha 4: Botão Gerar
        Dim btnGerar As New Button() With {.Text = "Gerar launcher", .AutoSize = True, .Anchor = AnchorStyles.Right}
        AddHandler btnGerar.Click, AddressOf BtnGerar_Click

        ' Linha 5: ProgressBar
        prg = New ProgressBar() With {.Style = ProgressBarStyle.Continuous, .Dock = DockStyle.Fill, .Height = 20}

        ' Linha 6: Status
        lblStatus = New Label() With {.Text = "Pronto.", .AutoSize = True, .Anchor = AnchorStyles.Left}

        ' Adiciona controles
        layout.Controls.Add(lblArquivo, 0, 0)
        layout.Controls.Add(txtArquivo, 1, 0)
        layout.Controls.Add(btnSel, 2, 0)

        layout.Controls.Add(lblSenha, 0, 1)
        layout.Controls.Add(txtSenha, 1, 1)
        layout.SetColumnSpan(txtSenha, 2)

        layout.Controls.Add(lblIter, 0, 2)
        layout.Controls.Add(nudIter, 1, 2)

        layout.Controls.Add(lblSaida, 0, 3)
        layout.Controls.Add(txtSaida, 1, 3)
        layout.SetColumnSpan(txtSaida, 2)

        layout.Controls.Add(btnGerar, 2, 4)
        layout.Controls.Add(prg, 0, 5)
        layout.SetColumnSpan(prg, 3)

        layout.Controls.Add(lblStatus, 0, 6)
        layout.SetColumnSpan(lblStatus, 3)

        Me.Controls.Add(layout)
    End Sub

    Private Sub BtnGerar_Click(sender As Object, e As EventArgs)
        Try
            prg.Value = 0
            lblStatus.Text = "Validando entrada..."
            Application.DoEvents()

            If String.IsNullOrWhiteSpace(txtArquivo.Text) OrElse Not File.Exists(txtArquivo.Text) Then
                MessageBox.Show("Selecione um arquivo válido.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            If String.IsNullOrWhiteSpace(txtSenha.Text) Then
                MessageBox.Show("Digite uma senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim outName = If(String.IsNullOrWhiteSpace(txtSaida.Text), "launcher.exe", txtSaida.Text.Trim())
            If Not outName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) Then
                outName &= ".exe"
            End If

            Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
            Dim outPath = Path.Combine(baseDir, outName)

            Dim tempDir = Path.Combine(Path.GetTempPath(), "XenGen_" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tempDir)
            Dim tempEnc = Path.Combine(tempDir, "payload.enc")
            Dim tempRes = Path.Combine(tempDir, "Payload.resources")

            Dim fileNameOnly = Path.GetFileName(txtArquivo.Text)

            ' --- Criptografia por STREAMS ---
            lblStatus.Text = "Gerando salt e IV..."
            Application.DoEvents()
            Dim salt = RandomBytes(16)
            Dim iv = RandomBytes(16)
            prg.Value = 10

            lblStatus.Text = "Derivando chaves (PBKDF2)..."
            Application.DoEvents()
            Dim iters As Integer = CInt(nudIter.Value)
            Dim encKey As Byte() = Nothing, macKey As Byte() = Nothing
            DeriveKeys(txtSenha.Text, salt, iters, encKey, macKey)
            prg.Value = 25

            lblStatus.Text = "Criptografando (AES-256/CBC) via streams..."
            Application.DoEvents()
            AesCbcEncryptStream(txtArquivo.Text, tempEnc, encKey, iv)
            prg.Value = 55

            lblStatus.Text = "Gerando HMAC-SHA256 (streaming)..."
            Application.DoEvents()
            Dim tag As Byte() = ComputeHmacOverIvAndFile(macKey, iv, tempEnc)
            prg.Value = 70

            lblStatus.Text = "Empacotando recurso (sem carregar em RAM)..."
            Application.DoEvents()
            CreateResourcesWithStream(tempRes, tempEnc) ' adiciona "cipher" como Stream
            prg.Value = 80

            lblStatus.Text = "Montando código do launcher..."
            Application.DoEvents()
            Dim src As String = BuildLauncherSource(
                originalFileName:=fileNameOnly,
                iterations:=iters,
                salt:=salt,
                iv:=iv,
                tag:=tag,
                resourceBaseName:="Payload",    ' baseName do .resources sem extensão
                resourceEntryName:="cipher"     ' nome do recurso dentro do .resources
            )

            lblStatus.Text = "Compilando launcher..."
            Application.DoEvents()
            Dim errosCompilador As String = ""
            Dim ok = CompileVbSourceWithResource(src, outPath, tempRes, lblErros:=errosCompilador)
            If Not ok Then
                MessageBox.Show("Falha ao compilar o launcher:" & Environment.NewLine & errosCompilador,
                                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            prg.Value = 100
            lblStatus.Text = "Concluído! Launcher gerado em: " & outPath
            MessageBox.Show("Launcher gerado com sucesso em:" & Environment.NewLine & outPath, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Limpeza
            Try
                Directory.Delete(tempDir, recursive:=True)
            Catch
            End Try

        Catch ex As Exception
            lblStatus.Text = "Erro: " & ex.Message
            MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ---------- Funções auxiliares (GERADOR) ----------

    Private Sub DeriveKeys(password As String, salt As Byte(), iterations As Integer, ByRef encKey As Byte(), ByRef macKey As Byte())
        Using kdf As New Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
            Dim all = kdf.GetBytes(64)
            encKey = New Byte(31) {}
            macKey = New Byte(31) {}
            Buffer.BlockCopy(all, 0, encKey, 0, 32)
            Buffer.BlockCopy(all, 32, macKey, 0, 32)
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
                        fsIn.CopyTo(crypto, 64 * 1024) ' buffer de 64 KiB
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Function ComputeHmacOverIvAndFile(macKey As Byte(), iv As Byte(), filePath As String) As Byte()
        Using h As New HMACSHA256(macKey)
            ' Primeiro IV
            h.TransformBlock(iv, 0, iv.Length, Nothing, 0)
            ' Depois o arquivo criptografado em streaming
            Dim buffer(64 * 1024 - 1) As Byte
            Using fs As New FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                While True
                    Dim n = fs.Read(buffer, 0, buffer.Length)
                    If n <= 0 Then Exit While
                    h.TransformBlock(buffer, 0, n, Nothing, 0)
                End While
            End Using
            h.TransformFinalBlock(Array.Empty(Of Byte)(), 0, 0)
            Return h.Hash
        End Using
    End Function

    Private Sub CreateResourcesWithStream(resourcesPath As String, encryptedFilePath As String)
        ' Cria um .resources contendo um recurso de nome "cipher" do tipo Stream
        Using rw As New ResourceWriter(resourcesPath)
            Using fs As New FileStream(encryptedFilePath, FileMode.Open, FileAccess.Read, FileShare.Read)
                rw.AddResource("cipher", fs) ' AddResource(Stream) evita carregar tudo em memória
                rw.Generate()
            End Using
        End Using
    End Sub

    Private Function ToByteArrayLiteral(b As Byte()) As String
        ' usado só para salt/iv/tag (pequenos)
        Return "New Byte() {" & String.Join(",", b.Select(Function(x) x.ToString())) & "}"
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

        ' O launcher é um console app simples, tudo por streams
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
        Console.WriteLine(""Launcher AES-256/CBC + HMAC-SHA256 (streaming)"")
        Console.Write(""Digite a senha: "")
        Dim senha As String = Console.ReadLine()

        Dim salt As Byte() = {saltStr}
        Dim iv As Byte() = {ivStr}
        Dim tag As Byte() = {tagStr}
        Dim iterations As Integer = {iterations}

        Try
            Dim encKey As Byte(), macKey As Byte()
            DeriveKeys(senha, salt, iterations, encKey, macKey)

            ' Carrega stream do recurso incorporado (Payload.resources -> ""cipher"")
            Dim rm As New ResourceManager(""{resourceBaseName}"", Assembly.GetExecutingAssembly())
            Using cipherStream As Stream = rm.GetStream(""{resourceEntryName}"", System.Globalization.CultureInfo.InvariantCulture)
                If cipherStream Is Nothing Then Throw New IOException(""Recurso criptografado não encontrado."")

                ' 1) Verifica HMAC em streaming (HMAC( IV || CIPHER ))
                If Not VerifyHmacStream(macKey, iv, cipherStream, tag) Then
                    Throw New CryptographicException(""Senha incorreta ou dados corrompidos."")
                End If

                ' 2) Volta ao início para decriptar
                cipherStream.Position = 0

                ' 3) Decripta em streaming para disco
                Dim outPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ""{safeName}"")
                AesCbcDecryptStream(cipherStream, encKey, iv, outPath)

                Console.WriteLine(""Arquivo liberado em: "" & outPath)
            End Using

        Catch ex As CryptographicException
            Console.WriteLine(""Falha criptográfica: "" & ex.Message)
        Catch ex As Exception
            Console.WriteLine(""Erro: "" & ex.Message)
        End Try

        Console.WriteLine(""Pressione qualquer tecla para sair..."")
        Console.ReadKey()
    End Sub

    Private Sub DeriveKeys(password As String, salt As Byte(), iterations As Integer, ByRef encKey As Byte(), ByRef macKey As Byte())
        Using kdf As New Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256)
            Dim all = kdf.GetBytes(64)
            encKey = New Byte(31) {{}}
            macKey = New Byte(31) {{}}
            Buffer.BlockCopy(all, 0, encKey, 0, 32)
            Buffer.BlockCopy(all, 32, macKey, 0, 32)
        End Using
    End Sub

    Private Function VerifyHmacStream(macKey As Byte(), iv As Byte(), cipher As Stream, expectedTag As Byte()) As Boolean
        Using h As New HMACSHA256(macKey)
            ' IV primeiro
            h.TransformBlock(iv, 0, iv.Length, Nothing, 0)
            ' Cipher em blocos
            Dim buffer(64 * 1024 - 1) As Byte
            Dim n As Integer
            Dim initialPos As Long = 0
            If cipher.CanSeek Then
                initialPos = cipher.Position
                cipher.Position = 0
            End If
            While True
                n = cipher.Read(buffer, 0, buffer.Length)
                If n <= 0 Then Exit While
                h.TransformBlock(buffer, 0, n, Nothing, 0)
            End While
            h.TransformFinalBlock(Array.Empty(Of Byte)(), 0, 0)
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

    Private Function CompileVbSourceWithResource(source As String, outputPath As String, resourcesPath As String, ByRef lblErros As String) As Boolean
        Dim provider As New Microsoft.VisualBasic.VBCodeProvider()
        Dim cp As New CompilerParameters()

        cp.GenerateExecutable = True
        cp.OutputAssembly = outputPath
        cp.CompilerOptions = "/target:exe /platform:anycpu"
        cp.TreatWarningsAsErrors = False

        ' Referências necessárias
        cp.ReferencedAssemblies.Add("System.dll")
        cp.ReferencedAssemblies.Add("System.Core.dll")
        cp.ReferencedAssemblies.Add("System.Windows.Forms.dll")
        cp.ReferencedAssemblies.Add("System.Drawing.dll")
        cp.ReferencedAssemblies.Add("mscorlib.dll")
        cp.ReferencedAssemblies.Add("System.Security.dll")
        cp.ReferencedAssemblies.Add("System.Resources.ResourceManager.dll")

        ' Embute o .resources no assembly
        cp.EmbeddedResources.Add(resourcesPath)

        Dim res = provider.CompileAssemblyFromSource(cp, source)
        If res.Errors.HasErrors Then
            Dim sb As New StringBuilder()
            For Each er As CompilerError In res.Errors
                sb.AppendLine(er.ToString())
            Next
            lblErros = sb.ToString()
            Console.Error.WriteLine(lblErros)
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

End Class
