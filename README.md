# TechStock — Controle de Produtos

Sistema desktop de controle de estoque e gerenciamento de produtos desenvolvido em **C# Windows Forms (.NET 8)** integrado ao **MySQL / MariaDB (XAMPP)**.

---

## Funcionalidades

- **Dashboard com KPIs em tempo real:**
  - Total de itens cadastrados
  - Quantidade de produtos abaixo do estoque mínimo
  - Margem média de lucro (%)
  - Valor total em estoque (`R$`)
- **CRUD completo no MySQL:**
  - Cadastro, edição e exclusão de produtos com validação de campos e proteção contra código duplicado
  - Ajuste rápido de estoque diretamente na tabela (**`+1`**, **`-1`**) e atalho de edição (**`✎`**)
- **Pesquisa e filtros:**
  - Busca dinâmica por código ou nome do produto
  - Filtro por categoria (`Informática`, `Periféricos`, `Acessórios`, `Redes`, `Software`, `Outros`)
- **Alertas e indicadores:**
  - Destaque em vermelho nas linhas com estoque igual ou inferior ao mínimo
  - Cálculo automático de margem percentual no formulário de cadastro
  - Indicador visual de conexão com o MySQL no cabeçalho e no rodapé
- **Exportação:**
  - Exportação da listagem filtrada para arquivo `.csv` (separado por `;`, compatível com Excel)

---

## Tecnologias Utilizadas

- **Linguagem / Framework:** C# • .NET 8 (`net8.0-windows` • Windows Forms)
- **Banco de Dados:** MySQL / MariaDB (via **XAMPP** ou MySQL Server)
- **Conector:** `MySql.Data` (`9.0.0`)
- **Instalador Windows:** **Inno Setup** (`TechStock_Installer.iss` → `TechStock_Setup.exe`)
- **Arquitetura:** Separação em camadas (`Models`, `DAO`, `ConexaoBD` e `Form1`) com consultas SQL parametrizadas

---

## Estrutura do Projeto

```text
TechStock/
├── TechStock.csproj         # Configuração do projeto (.NET 8 + MySql.Data)
├── Program.cs               # Ponto de entrada (cultura pt-BR)
├── ConexaoBD.cs             # String de conexão e abertura de conexão com o MySQL
├── Form1.cs                 # Lógica da tela principal, eventos e KPIs
├── Form1.Designer.cs        # Interface gráfica (Windows Forms)
├── Banco_de_Dados.sql       # Script SQL para criação do banco, tabela e dados iniciais
├── TechStock_Installer.iss  # Script do Inno Setup para gerar o instalador Windows
├── Instalador/
│   └── TechStock_Setup.exe  # Instalador pronto para Windows (inclui .NET 8)
├── Models/
│   └── Produto.cs           # Modelo de domínio e regras de margem/estoque mínimo
└── DAO/
    └── ProdutoDAO.cs        # Operações SQL (Listar, Inserir, Atualizar, AtualizarEstoque, Excluir)
```

---

## Instalação Rápida (Instalador Pronto)

Se você quer apenas **instalar e usar** o TechStock no Windows (sem precisar abrir o Visual Studio nem instalar o .NET 8):

1. Garanta que o **MySQL** do **XAMPP** esteja ligado e que o script **`Banco_de_Dados.sql`** já tenha sido executado no `phpMyAdmin`.
2. Abra a pasta **`Instalador/`** e dê dois cliques em **`TechStock_Setup.exe`**.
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
4. O instalador atualizado **`TechStock_Setup.exe`** será gerado dentro da pasta **`Instalador\`**.

> **Observação:** O instalador instala o sistema TechStock e cria os atalhos no Windows, mas o computador onde ele for usado ainda precisa ter um servidor **MySQL/XAMPP** rodando com o script `Banco_de_Dados.sql` executado (ou conectado ao MySQL na rede).
