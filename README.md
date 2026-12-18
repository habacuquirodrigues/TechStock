# TechStock — Controle de Produtos e Estoque

Sistema desktop para **lojas de informática** desenvolvido em **C# (Windows Forms, .NET 8)** com banco de dados **MySQL/MariaDB (XAMPP)**.

![Tela principal do TechStock](docs/techstock-tela-principal.png)

*Tela principal do TechStock*

---

## Funcionalidades

- **Login** com verificação no banco de dados (usuário inicial: `admin` / `1234`).
- **Indicadores em tempo real**: total de produtos, itens em estoque, valor total do estoque (custo) e produtos com estoque baixo.
- **CRUD completo** de produtos: cadastrar, editar, excluir, buscar e limpar campos.
- **Cálculo automático de margem de lucro** e **preço de venda sugerido** a partir do custo.
- **Bloqueio de venda abaixo do custo** (não permite salvar preço de venda menor que o custo).
- **Alerta visual de estoque mínimo** (linhas destacadas quando o estoque está no limite ou abaixo).
- **Suporte a leitor de código de barras** (campo próprio + busca por código).
- **Ajuste de estoque** por movimentações de entrada/saída.
- **Relatório** de estoque com **exportação em CSV** (abre no Excel).
- **Tema escuro** inspirado em editores modernos, com animações suaves.

---

## Tecnologias

| Tecnologia | Uso |
| --- | --- |
| **C# / .NET 8** | Linguagem e runtime |
| **Windows Forms** | Interface gráfica desktop |
| **MySQL / MariaDB** | Banco de dados (via XAMPP) |
| **MySqlConnector** | Acesso ao banco (NuGet) |
| **Inno Setup** | Geração do instalador `TechStock_Setup.exe` |

---

## Estrutura do Projeto

```text
TechStock/
├── Program.cs              # Ponto de entrada (inicia pela tela de Login)
├── Form1.cs                # Tela principal (estoque, indicadores, relatório)
├── Form1.Designer.cs       # Layout da tela principal
├── Form1.resx              # Recursos da tela principal
├── TechStock.csproj        # Projeto .NET 8 (Windows Forms)
├── ConexaoBD.cs            # String de conexão com o MySQL
├── Banco_de_Dados.sql      # Script de criação do banco e das tabelas
├── TechStock_Installer.iss # Script do Inno Setup (instalador)
├── DAO/
│   ├── UsuarioDAO.cs       # Autenticação de usuários
│   └── ProdutoDAO.cs       # Operações SQL (Listar, Inserir, Atualizar, AtualizarEstoque, Excluir)
├── Models/
│   └── Produto.cs          # Modelo de produto
└── docs/
    └── techstock-tela-principal.png # Captura da tela principal
```

---

## Instalação Rápida (Instalador Pronto)

Se você quer apenas **instalar e usar** o TechStock no Windows (sem precisar abrir o Visual Studio nem compilar):

1. Garanta que o **MySQL** do **XAMPP** esteja ligado e que o script **`Banco_de_Dados.sql`** já tenha sido executado (veja a seção *"Como Executar pelo Código-Fonte"*, passos 1 e 2).
2. Baixe o instalador **`TechStock_Setup.exe`** na [release v1.0.0](https://github.com/ghigames10-png/TechStock/releases/tag/v1.0.0) e dê dois cliques nele.
3. Avance pelo assistente de instalação *(funciona mesmo sem permissão de Administrador e cria os atalhos na Área de Trabalho e no Menu Iniciar)*.
4. Ao concluir, abra o **TechStock** pelo atalho criado.

---

## Como Executar pelo Código-Fonte (Visual Studio)

### 1. Iniciar o banco de dados (XAMPP)

1. Abra o **XAMPP Control Panel**.
2. Clique em **Start** nos módulos **Apache** e **MySQL** (aguarde ambos ficarem verdes).

### 2. Criar o banco e a tabela

1. Acesse **`http://localhost/phpmyadmin`** no navegador (ou utilize o **MySQL Workbench**).
2. Abra a aba **SQL**, cole o conteúdo do arquivo **`Banco_de_Dados.sql`** e execute.
3. Isso criará o banco **`banco_produtos`**, a tabela **`produtos`** e 4 produtos iniciais de exemplo.

### 3. Conferir a conexão em `ConexaoBD.cs`

Para o padrão do **XAMPP** (porta `3306`, usuário `root` sem senha):

```csharp
"Server=127.0.0.1;Port=3306;Database=banco_produtos;Uid=root;Pwd=;SslMode=Disabled;Charset=utf8mb4;"
```

*(Caso utilize MySQL com senha ou outra porta, ajuste os campos `Port=` e `Pwd=` ou defina a variável de ambiente `TECHSTOCK_CONNECTION_STRING`.)*

### 4. Compilar e rodar no Visual Studio

1. Abra o arquivo **`TechStock.csproj`** (ou a solução `.sln`) no **Visual Studio**.
2. Caso necessário, restaure os pacotes NuGet (**Restaurar Pacotes NuGet**) e execute **Compilação → Recompilar Solução**.
3. Pressione **F5** para iniciar o aplicativo.

---

## Dica de Uso com o XAMPP

Sempre que for encerrar o trabalho ou desligar o computador, clique em **Stop** no módulo **MySQL** do XAMPP antes de fechar o painel para evitar corrupção dos arquivos de dados.

---

## Como Gerar o Instalador Novamente (`TechStock_Setup.exe`)

Caso faça alterações no código C# e precise atualizar o instalador:

1. Abra o terminal na pasta do projeto (onde está o `TechStock.csproj`) e publique a versão autônoma (já inclui o .NET 8 dentro do pacote):

   ```cmd
   dotnet publish -c Release -r win-x64 --self-contained true -o publish
   ```

2. Abra o **Inno Setup** (gratuito para Windows).
3. Abra o arquivo **`TechStock_Installer.iss`** e clique em **Build → Compile** (ou **Ctrl + F9**).
4. O instalador atualizado **`TechStock_Setup.exe`** será gerado na pasta de saída definida no script do Inno Setup.

> **Observação:** O instalador instala o sistema TechStock e cria os atalhos no Windows, mas o computador ainda precisa do **MySQL (XAMPP)** rodando e do banco criado pelo script **`Banco_de_Dados.sql`** para o sistema funcionar.
