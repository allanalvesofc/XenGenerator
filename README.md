# XenGenerator

**XenGenerator** is a Windows Forms application written in VB.NET that generates standalone encrypted launchers using **AES-256/CBC** and **HMAC-SHA256** with streaming. It securely packages any file (e.g., executables, DLLs, or data) into a password-protected launcher, which decrypts and releases the original content only upon correct password input.

---

## 🔐 Key Features

- **AES-256/CBC encryption** with secure random IV and salt
- **HMAC-SHA256 authentication** to verify integrity and password correctness
- **PBKDF2-SHA256** for key derivation with user-defined iteration count
- **Streaming encryption/decryption** (no full file load in memory)
- Embeds encrypted payload as a **resource** in the launcher
- Dynamically compiles a **standalone executable launcher**
- Simple and intuitive **WinForms GUI**

---

## 🖥️ User Interface

| Field | Description |
|-------|-------------|
| **File** | Select the file to encrypt and package |
| **Password** | Used to derive encryption and HMAC keys |
| **PBKDF2 Iterations** | Increase for better security (default: 150,000) |
| **Launcher Name** | Output executable filename (e.g., `launcher.exe`) |

---

## 🚀 How It Works

1. You select a file and provide a password.
2. A salt and IV are randomly generated.
3. Two 256-bit keys are derived using **PBKDF2 (SHA-256)**: one for AES encryption, one for HMAC.
4. The file is encrypted via **AES-256/CBC** using streams (chunked I/O).
5. A **HMAC-SHA256** tag is computed over `IV || ciphertext`.
6. The encrypted data is embedded as a **resource** in a newly generated launcher.
7. The launcher source code is compiled at runtime into a standalone executable.

When executed, the launcher asks for the password. If the HMAC check passes, the file is decrypted and written to disk.

---

## 🔐 Security Notice

Even though the launcher source code is written in **VB.NET** and dynamically generated using the **.NET framework**:

- The encrypted payload is protected using **industry-grade cryptography**.
- **Debugging, reverse engineering, or code inspection will not reveal the file**, because:
  - The encrypted data is never stored in plaintext.
  - Decryption only happens at runtime after a correct password is provided.
  - The HMAC check ensures tamper-proof integrity and validates the correct key.

> 💡 **No valid password = no decrypted file.**  
> Attempting to analyze or reverse engineer the launcher is useless without knowing the correct password.

---

## 🛠️ Requirements

- Windows with .NET Framework 4.7 or higher
- Visual Studio (for development/debugging purposes)
- No external dependencies required to run the generated launchers

---

## 📦 Project Structure

- `XenGenerator.vb` — Main application source code (WinForms + crypto logic)
- Contains utility methods for:
  - AES encryption and decryption via streaming
  - HMAC computation and verification
  - PBKDF2 key derivation
  - Dynamic launcher source code generation
  - On-the-fly compilation with embedded resources

---

## 🧪 Example Usage

1. Run `XenGenerator.exe`
2. Choose the file to protect
3. Enter a secure password
4. Optionally change PBKDF2 iteration count
5. Set the launcher output name (e.g., `secret_launcher.exe`)
6. Click **"Generate Launcher"**

The resulting `.exe` will:

- Prompt the user for the password
- Verify the HMAC
- If valid, decrypt the original file to disk
- Otherwise, refuse access

---

## ⚠️ Important Notes

- The launcher **does not load the full file into memory**, ensuring performance and stability even with large files.
- The encryption and authentication process are fully compliant with secure cryptographic practices.
- However, **this tool is not a DRM system** — it does not prevent file distribution, only secure access.

---

## 📖 License

This project is licensed under the **MIT License**.  
See the `LICENSE` file for more details.

---

## 👤 Author

Created by Allan Silva Dev (ig: allan.alvesofc)  
Feel free to open issues or pull requests if you have suggestions or improvements.

---

