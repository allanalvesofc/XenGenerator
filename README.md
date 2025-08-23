# XenGenerator

**XenGenerator** é uma aplicação Windows Forms (VB.NET) que gera *launchers* criptografados com AES-256/CBC e autenticados com HMAC-SHA256. Ele permite proteger qualquer arquivo (como executáveis, DLLs, ou outros dados) com senha, e gerar um *launcher* autônomo que descriptografa o conteúdo sob demanda, diretamente do disco, utilizando técnicas de streaming.

---

## ✨ Funcionalidades

- 🔐 Criptografia simétrica usando **AES-256/CBC**
- 🧪 Autenticação via **HMAC-SHA256** (verificação de integridade e senha)
- 🔁 Derivação de chave usando **PBKDF2** (personalizável)
- 💾 Arquivo criptografado armazenado como recurso no launcher
- 📦 Geração de launcher standalone via compilação dinâmica
- ⚙️ Interface simples e intuitiva (WinForms)

---

## 🖥️ Interface do Usuário

| Campo | Descrição |
|-------|-----------|
| **Arquivo** | Selecione o arquivo que será criptografado |
| **Senha** | Senha usada para derivar as chaves criptográficas |
| **Iterações PBKDF2** | Ajuste o número de iterações para PBKDF2 (quanto maior, mais seguro) |
| **Nome do launcher** | Nome do executável de saída gerado |

---

## 🚀 Como Funciona

1. **Entrada do usuário**: Escolhe um arquivo, define uma senha e ajusta o número de iterações para PBKDF2.
2. **Criptografia**: O arquivo é criptografado em **streaming** com AES-256/CBC.
3. **Autenticação**: Um **HMAC-SHA256** é gerado sobre `IV || dados`.
4. **Empacotamento**: O arquivo criptografado é inserido como recurso no launcher.
5. **Geração do launcher**: Um executável em VB.NET é criado dinamicamente, contendo todo o código necessário para descriptografar e verificar os dados em tempo de execução.

---

## 🔐 Segurança

- As chaves de criptografia e autenticação são derivadas da senha do usuário via PBKDF2 com SHA-256.
- O número de iterações pode ser personalizado (recomenda-se >= 150.000).
- O arquivo é criptografado e autenticado em disco, sem carregar tudo na memória.
- O launcher verifica a integridade dos dados via HMAC antes de descriptografar.

---

## 🛠️ Requisitos

- .NET Framework 4.7+ (ou equivalente)
- Sistema Windows
- Visual Studio (para desenvolvimento e depuração, se necessário)

---

## 📁 Estrutura do Projeto

- `XenGenerator.vb` — Código principal da aplicação WinForms
- Funções auxiliares para:
  - Criptografia AES em streaming
  - Geração de HMAC
  - Compilação dinâmica do launcher
  - Serialização de vetores de bytes
- Interface gráfica para facilitar a geração dos launchers

---

## 📦 Exemplo de Uso

1. Execute o `XenGenerator.exe`
2. Selecione o arquivo que deseja proteger
3. Digite uma senha segura
4. Ajuste (se necessário) o número de iterações PBKDF2
5. Escolha o nome do launcher (por exemplo: `meu_launcher.exe`)
6. Clique em **Gerar launcher**

O programa criará um launcher criptografado que pedirá a senha para liberar o arquivo original.

---

## 🛡️ Observações Importantes

- O launcher gerado **não carrega o arquivo inteiro em RAM**, sendo ideal para arquivos grandes.
- A segurança depende fortemente da senha usada e do número de iterações PBKDF2.
- O projeto é apenas um exemplo educacional e **não deve ser usado para proteger informações sensíveis em ambientes críticos** sem auditoria e revisão de segurança adequadas.

---

## 📖 Licença

Este projeto é distribuído sob a licença **MIT**. Veja o arquivo `LICENSE` para mais detalhes.

---

## ✍️ Autor

Desenvolvido por Allan Silva Dev (ig: allan.alvesofc)

---

