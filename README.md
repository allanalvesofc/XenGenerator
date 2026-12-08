# XenGenerator

**XenGenerator** é uma aplicação Windows Forms desenvolvida em VB.NET que gera executáveis autônomos criptografados (`.exe`) e containers criptografados sem extensão utilizando **AES-256/CBC** e **HMAC-SHA256** em modo streaming[cite: 2]. A ferramenta empacota qualquer arquivo (executáveis, DLLs, documentos ou dados binários) com derivação de chaves baseada em senha, validando a integridade tanto do cabeçalho quanto do conteúdo antes de restaurar o arquivo original[cite: 2].

---

## 🔐 Principais Recursos

- **Criptografia AES-256/CBC** com IV de 16 bytes e salt de 16 bytes gerados de forma criptograficamente segura[cite: 2]
- **Autenticação HMAC-SHA256 de cabeçalho completo** (`SALT || IV || ITERATIONS || CIPHERTEXT`) com comparação em tempo constante para detectar qualquer adulteração nos parâmetros ou nos dados[cite: 2]
- **Derivação de chaves PBKDF2-SHA256** com número de iterações configurável (de 10.000 a 2.000.000; padrão: 150.000)[cite: 2]
- **Dois Modos de Saída**:
  - **Executável (`.exe`)**: Compila dinamicamente um launcher autônomo com o payload criptografado embutido como recurso (`.resources`)[cite: 2]
  - **Container Criptografado sem Extensão**: Gera um arquivo binário portátil que pode ser descriptografado diretamente pelo próprio XenGenerator[cite: 2]
- **Criptografia e descriptografia em streaming** (processa arquivos em blocos de 64 KB sem carregar o arquivo inteiro na memória RAM)[cite: 2]
- **Interface gráfica (WinForms) em tema escuro** com barra de progresso customizada[cite: 2]

---

## 🖥️ Interface do Usuário

| Campo / Controle | Descrição |
|------------------|-----------|
| **File** | Seleciona o arquivo de origem para criptografar ou o container para descriptografar[cite: 2] |
| **Password** | Senha secreta usada para derivar as chaves independentes de 256 bits (criptografia e MAC)[cite: 2] |
| **PBKDF2 Iterations** | Quantidade de iterações para resistência contra força bruta (padrão: `150.000`)[cite: 2] |
| **Output Type** | Escolhe entre `Executable (.exe) [Self-contained Launcher]` ou `Extensionless File [Encrypted Container]`[cite: 2] |
| **Output Name** | Nome do arquivo de saída gerado (ex.: `launcher.exe` ou `encrypted_container`)[cite: 2] |
| **Decrypt File** | Autentica e restaura um container criptografado sem extensão para o arquivo original[cite: 2] |
| **Generate Output** | Criptografa o arquivo selecionado e gera a saída no formato escolhido[cite: 2] |

---

## 🚀 Como Funciona

1. Você seleciona um arquivo, define uma senha, ajusta o número de iterações e escolhe o tipo de saída[cite: 2].
2. Um **salt de 16 bytes** e um **IV de 16 bytes** aleatórios são gerados via `RandomNumberGenerator`[cite: 2].
3. Duas chaves independentes de **256 bits** (`encKey` e `macKey`) são derivadas usando **PBKDF2-HMAC-SHA256**[cite: 2].
4. O arquivo é criptografado via **AES-256/CBC (PKCS7)** em blocos de 64 KB[cite: 2].
5. Uma tag **HMAC-SHA256** é calculada sobre toda a estrutura autenticada (`SALT || IV || ITERATIONS || CIPHERTEXT`)[cite: 2].
6. De acordo com o modo escolhido:
   - **Modo Launcher (`.exe`)**: O payload criptografado é empacotado em um arquivo `.resources` e compilado em tempo de execução em um `.exe` independente[cite: 2].
   - **Modo Container**: O cabeçalho, o texto cifrado e a tag HMAC são gravados sequencialmente em disco[cite: 2].

### Estrutura Binária do Container

| Posição (Bytes) | Tamanho | Campo | Descrição |
|-----------------|---------|-------|-----------|
| `0 – 15` | 16 bytes | `SALT` | Salt aleatório usado na derivação PBKDF2 |
| `16 – 31` | 16 bytes | `IV` | Vetor de inicialização aleatório do AES-CBC |
| `32 – 35` | 4 bytes | `ITERATIONS` | Inteiro de 32 bits com sinal (Little-Endian)[cite: 2] |
| `36 – (N - 33)` | Variável | `CIPHERTEXT` | Conteúdo criptografado em AES-256/CBC |
| `(N - 32) – (N - 1)` | 32 bytes | `HMAC` | Tag HMAC-SHA256 sobre `SALT \|\| IV \|\| ITERATIONS \|\| CIPHERTEXT` |

---

## 🔐 Arquitetura de Segurança

- **Encrypt-then-MAC com Cabeçalho Autenticado**: Incluir `SALT`, `IV` e `ITERATIONS` no cálculo do HMAC impede adulterações silenciosas ou ataques de manipulação de parâmetros no cabeçalho do arquivo[cite: 2].
- **Comparação em Tempo Constante**: Evita vazamentos por canal lateral (*timing attacks*) durante a validação da tag HMAC[cite: 2].
- **Resistência à Análise Estática e Engenharia Reversa**: Mesmo que um atacante abra o `.exe` gerado em descompiladores .NET (como o dnSpy) e extraia o salt, IV, número de iterações e texto cifrado, **o conteúdo permanece inacessível sem a senha correta**:
  - Nenhum dado original é armazenado em texto claro dentro do executável[cite: 2].
  - Alterar o número de iterações no código ou qualquer byte do arquivo invalida tanto as chaves derivadas quanto a verificação HMAC[cite: 2].
  - Sem a senha, a única abordagem possível é força bruta offline contra o PBKDF2-SHA256.

---

## 🛠️ Requisitos

- Windows com **.NET Framework 4.7.2** ou superior[cite: 2]
- Visual Studio (para compilar ou modificar o código-fonte)
- Nenhuma dependência externa necessária para executar os launchers `.exe` gerados

---

## 📦 Estrutura do Projeto

- `Form1.vb` — Interface WinForms, motor de criptografia/descriptografia AES-256 + HMAC-SHA256 em streaming, restaurador de containers e compilador dinâmico de launchers VB.NET[cite: 2].

---

## 🧪 Exemplo de Uso

### Gerando um Arquivo Protegido
1. Execute o `XenGenerator.exe`[cite: 2].
2. Clique em **Browse...** e selecione o arquivo que deseja proteger[cite: 2].
3. Digite uma senha forte e ajuste **PBKDF2 Iterations** se desejar[cite: 2].
4. Escolha o **Output Type** (launcher `.exe` ou container sem extensão) e defina o **Output Name**[cite: 2].
5. Clique em **Generate Output**[cite: 2].

### Descriptografando
- **No modo Launcher (`.exe`)**: Execute o `.exe` gerado e informe a senha no terminal. Se a verificação HMAC passar, o arquivo original será restaurado na mesma pasta[cite: 2].
- **No modo Container sem Extensão**: Abra o `XenGenerator.exe`, selecione o container criptografado, digite a senha e clique em **Decrypt File**[cite: 2].

---

## ⚠️ Notas Importantes

- Tanto a criptografia quanto a descriptografia operam em **blocos de 64 KB**, garantindo baixo consumo de memória mesmo com arquivos grandes[cite: 2].
- **Não é um sistema de DRM**: O XenGenerator protege a confidencialidade e a integridade dos dados em repouso, mas não impede a cópia ou redistribuição do arquivo criptografado.

---

## 📖 Licença

Este projeto está licenciado sob a **Licença MIT**.  
Consulte o arquivo `LICENSE` para mais detalhes.

---

## 👤 Autor

Criado por **Allan Silva Dev**  
Sinta-se à vontade para abrir *issues* ou *pull requests* com sugestões e melhorias.







# XenGenerator

**XenGenerator** is a Windows Forms application written in VB.NET that generates self-contained encrypted launchers (`.exe`) and standalone encrypted containers using **AES-256/CBC** and **HMAC-SHA256** in streaming mode[cite: 2]. It securely packages any file (executables, DLLs, documents, or raw data) with password-based key derivation, verifying both header and payload integrity before decrypting and restoring the original file[cite: 2].

---

## 🔐 Key Features

- **AES-256/CBC encryption** with cryptographically secure random 16-byte IV and 16-byte salt[cite: 2]
- **Full-header HMAC-SHA256 authentication** (`SALT || IV || ITERATIONS || CIPHERTEXT`) with constant-time verification to detect any tampering in parameters or payload[cite: 2]
- **PBKDF2-SHA256** key derivation with configurable iteration count (10,000 to 2,000,000; default: 150,000)[cite: 2]
- **Dual Output Modes**:
  - **Executable (`.exe`)**: Dynamically compiles a standalone launcher with the encrypted payload embedded as a `.resources` stream[cite: 2]
  - **Extensionless Encrypted Container**: Generates a portable binary container that can be decrypted directly through XenGenerator[cite: 2]
- **Streaming I/O encryption/decryption** (processes data in 64 KB chunks without loading the entire file into memory)[cite: 2]
- **Dark-themed WinForms GUI** with custom progress indicator[cite: 2]

---

## 🖥️ User Interface

| Field / Control | Description |
|-----------------|-------------|
| **File** | Select the source file to encrypt or the encrypted container to decrypt[cite: 2] |
| **Password** | Secret password used to derive independent 256-bit encryption and MAC keys[cite: 2] |
| **PBKDF2 Iterations** | Iteration count for brute-force resistance (default: `150,000`)[cite: 2] |
| **Output Type** | Choose between `Executable (.exe) [Self-contained Launcher]` or `Extensionless File [Encrypted Container]`[cite: 2] |
| **Output Name** | Target filename for the generated output (e.g., `launcher.exe` or `encrypted_container`)[cite: 2] |
| **Decrypt File** | Authenticates and restores an extensionless encrypted container back to its original file[cite: 2] |
| **Generate Output** | Encrypts the input file and builds the selected output format[cite: 2] |

---

## 🚀 How It Works

1. You select a file, enter a password, and choose the iteration count and output mode[cite: 2].
2. A random **16-byte salt** and **16-byte IV** are generated via `RandomNumberGenerator`[cite: 2].
3. Two independent **256-bit keys** (`encKey` and `macKey`) are derived using **PBKDF2-HMAC-SHA256**[cite: 2].
4. The file is encrypted via **AES-256/CBC (PKCS7)** using 64 KB streaming chunks[cite: 2].
5. An **HMAC-SHA256** tag is computed across the entire authenticated structure (`SALT || IV || ITERATIONS || CIPHERTEXT`)[cite: 2].
6. Depending on the selected mode:
   - **Launcher Mode (`.exe`)**: The encrypted payload is packed into a `.resources` file and compiled at runtime into a standalone `.exe`[cite: 2].
   - **Container Mode**: The header, ciphertext, and HMAC tag are written sequentially to disk[cite: 2].

### Container Binary Layout

| Byte Offset | Size | Field | Description |
|-------------|------|-------|-------------|
| `0 – 15` | 16 bytes | `SALT` | Random salt for PBKDF2 key derivation |
| `16 – 31` | 16 bytes | `IV` | Random initialization vector for AES-CBC |
| `32 – 35` | 4 bytes | `ITERATIONS` | 32-bit signed integer (Little-Endian)[cite: 2] |
| `36 – (N - 33)` | Variable | `CIPHERTEXT` | AES-256/CBC encrypted payload |
| `(N - 32) – (N - 1)` | 32 bytes | `HMAC` | HMAC-SHA256 over `SALT \|\| IV \|\| ITERATIONS \|\| CIPHERTEXT` |

---

## 🔐 Security Design

- **Encrypt-then-MAC with Authenticated Header**: Including `SALT`, `IV`, and `ITERATIONS` inside the HMAC calculation prevents parameter-tampering or downgrade modifications on the file header[cite: 2].
- **Constant-Time Tag Comparison**: Prevents timing side-channel leaks during HMAC verification[cite: 2].
- **Inspection & Reverse Engineering Resistance**: While an attacker can inspect a compiled `.exe` launcher using .NET decompilers (such as dnSpy) to view the public salt, IV, iteration count, and ciphertext, **the payload remains inaccessible without the password**:
  - Plaintext data is never written inside the executable[cite: 2].
  - Modifying the iteration count or any byte in the binary invalidates both the derived keys and the HMAC check[cite: 2].
  - Without the password, an attacker is restricted to offline brute-force against PBKDF2-SHA256.

---

## 🛠️ Requirements

- Windows with **.NET Framework 4.7.2** or higher[cite: 2]
- Visual Studio (for building/modifying the source code)
- No external dependencies required to run generated `.exe` launchers

---

## 📦 Project Structure

- `Form1.vb` — Main WinForms interface, streaming AES-256/HMAC-SHA256 engine, container restorer, and dynamic VB.NET launcher compiler[cite: 2].

---

## 🧪 Example Usage

### Generating an Encrypted Output
1. Run `XenGenerator.exe`[cite: 2].
2. Click **Browse...** to choose the file to protect[cite: 2].
3. Enter a strong password and adjust **PBKDF2 Iterations** if desired[cite: 2].
4. Select the **Output Type** (`.exe` launcher or extensionless container) and set the **Output Name**[cite: 2].
5. Click **Generate Output**[cite: 2].

### Decrypting
- **If `.exe` Launcher**: Run the generated executable and enter the password in the console prompt. If the HMAC check succeeds, the original file is restored to the same directory[cite: 2].
- **If Extensionless Container**: Open `XenGenerator.exe`, select the encrypted container, enter the password, and click **Decrypt File**[cite: 2].

---

## ⚠️ Important Notes

- Both encryption and decryption stream data in **64 KB blocks**, maintaining low memory usage even on large files[cite: 2].
- **Not a DRM solution**: XenGenerator protects confidentiality and integrity at rest, but does not restrict copying or redistributing the encrypted file itself.

---

## 📖 License

This project is licensed under the **MIT License**.  
See the `LICENSE` file for more details.

---

## 👤 Author

Created by **Allan Silva Dev**  
Feel free to open issues or pull requests with suggestions or improvements.
