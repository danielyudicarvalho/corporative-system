# Guia para Executar o Projeto eCrea Localmente

Este guia te ajudará a configurar e executar o projeto eCrea localmente no seu ambiente de desenvolvimento.

## 📋 Pré-requisitos

### 1. Software Necessário

- **Visual Studio 2019 ou superior** (Community, Professional ou Enterprise)
- **.NET Framework 4.7.2** (já incluído no Visual Studio)
- **SQL Server** (LocalDB, Express ou Developer Edition)
- **MySQL Server** (para conexões com banco legado)
- **IIS Express** (incluído no Visual Studio)

### 2. Extensões Recomendadas do Visual Studio

- Web Essentials
- NuGet Package Manager
- Entity Framework Tools

## 🚀 Passos para Configuração

### Passo 1: Clonar/Baixar o Projeto

Se você ainda não tem o projeto localmente:
```bash
# Se usando Git
git clone [URL_DO_REPOSITORIO]

# Ou baixe e extraia o ZIP do projeto
```

### Passo 2: Restaurar Pacotes NuGet

1. Abra o **Visual Studio**
2. Abra o arquivo `eCrea.sln`
3. Clique com botão direito na **Solution** → **Restore NuGet Packages**
4. Aguarde o download de todas as dependências

### Passo 3: Configurar Banco de Dados

#### 3.1 SQL Server (Principal)

1. **Instalar SQL Server LocalDB** (se não tiver):
   ```bash
   # Via Chocolatey
   choco install sql-server-express-localdb
   
   # Ou baixe do site da Microsoft
   ```

2. **Criar banco de dados local**:
   ```sql
   -- Conecte no SQL Server Management Studio ou Visual Studio
   -- Server: (localdb)\MSSQLLocalDB
   
   CREATE DATABASE eCreaLocal;
   ```

3. **Atualizar connection string** no `Web.config`:
   ```xml
   <connectionStrings>
     <add name="eCreaEntities" 
          providerName="System.Data.SqlClient" 
          connectionString="Server=(localdb)\MSSQLLocalDB;Database=eCreaLocal;Integrated Security=true;MultipleActiveResultSets=True" />
   </connectionStrings>
   ```

#### 3.2 MySQL (Opcional - para dados legados)

1. **Instalar MySQL**:
   ```bash
   # Via Chocolatey
   choco install mysql
   
   # Ou baixe do site oficial
   ```

2. **Criar banco de dados**:
   ```sql
   CREATE DATABASE galera_local;
   CREATE USER 'ecrea_user'@'localhost' IDENTIFIED BY 'senha123';
   GRANT ALL PRIVILEGES ON galera_local.* TO 'ecrea_user'@'localhost';
   ```

3. **Atualizar connection string MySQL** no `Web.config`:
   ```xml
   <add name="galeraInformaticaEntities" 
        providerName="MySql.Data.MySqlClient" 
        connectionString="Server=localhost;port=3306;Database=galera_local;uid=ecrea_user;Password=senha123;Allow Zero Datetime=True;Convert Zero Datetime=True;AutoEnlist=false" />
   ```

### Passo 4: Configurar Aplicação Web

1. **Definir projeto de inicialização**:
   - Clique com botão direito no projeto **Web** (MVC)
   - Selecione **Set as StartUp Project**

2. **Configurar IIS Express**:
   - Clique com botão direito no projeto **Web**
   - **Properties** → **Web**
   - Selecione **IIS Express**
   - Defina a URL: `http://localhost:3330` (ou outra porta disponível)

3. **Atualizar configurações no Web.config**:
   ```xml
   <appSettings>
     <add key="EnderecoDaAplicacao" value="http://localhost:3330" />
     <add key="TipoPublicacao" value="DESENVOLVIMENTO" />
     <!-- Outras configurações... -->
   </appSettings>
   ```

### Passo 5: Executar Migrações do Entity Framework

1. **Abrir Package Manager Console**:
   - **Tools** → **NuGet Package Manager** → **Package Manager Console**

2. **Executar comandos**:
   ```powershell
   # Definir projeto padrão como Data ou Repository
   Default-Project Data
   
   # Executar migrações (se existirem)
   Update-Database
   
   # Ou criar migração inicial se necessário
   Add-Migration InitialCreate
   Update-Database
   ```

### Passo 6: Configurar Dados Iniciais (Seed)

Se o projeto tiver dados iniciais, você pode precisar:

1. **Executar scripts SQL** na pasta `Scripts` ou `Database`
2. **Executar seeders** se configurados no Entity Framework
3. **Importar dados de exemplo** se disponíveis

## ▶️ Executando o Projeto

### Método 1: Via Visual Studio

1. **Pressione F5** ou clique em **Start Debugging**
2. O IIS Express será iniciado automaticamente
3. O navegador abrirá em `http://localhost:3330`

### Método 2: Via Command Line

```bash
# Navegar até a pasta do projeto Web
cd Web

# Restaurar pacotes
nuget restore

# Compilar
msbuild MVC.csproj

# Executar com IIS Express
"C:\Program Files\IIS Express\iisexpress.exe" /path:C:\caminho\para\seu\projeto\Web /port:3330
```

## 🔧 Configurações Adicionais

### Configurar HTTPS (Opcional)

1. **Gerar certificado local**:
   ```bash
   # No PowerShell como Administrador
   New-SelfSignedCertificate -DnsName "localhost" -CertStoreLocation "cert:\LocalMachine\My"
   ```

2. **Configurar no IIS Express**:
   - Editar `applicationhost.config`
   - Adicionar binding HTTPS na porta 44300

### Configurar Email (Desenvolvimento)

Para testar funcionalidades de email localmente:

```xml
<system.net>
  <mailSettings>
    <smtp deliveryMethod="SpecifiedPickupDirectory">
      <specifiedPickupDirectory pickupDirectoryLocation="C:\temp\emails\" />
    </smtp>
  </mailSettings>
</system.net>
```

### Configurar Logs

1. **Criar pasta de logs**:
   ```bash
   mkdir C:\temp\logs\ecrea
   ```

2. **Verificar configuração NLog** em `NLog\Desenvolvimento.config`

## 🐛 Solução de Problemas Comuns

### Erro: "Could not load file or assembly"

**Solução**:
```bash
# Limpar e recompilar
Clean Solution → Rebuild Solution
```

### Erro: "Connection string not found"

**Solução**:
- Verificar se o nome da connection string no `Web.config` corresponde ao usado no código
- Verificar se o SQL Server está rodando

### Erro: "Package restore failed"

**Solução**:
```bash
# Limpar cache do NuGet
nuget locals all -clear

# Restaurar novamente
nuget restore
```

### Erro: "Port already in use"

**Solução**:
- Alterar a porta no projeto Web Properties
- Ou matar o processo que está usando a porta:
```bash
netstat -ano | findstr :3330
taskkill /PID [PID_NUMBER] /F
```

### Erro de Banco de Dados

**Solução**:
1. Verificar se o SQL Server está rodando:
   ```bash
   # Verificar serviços
   services.msc
   # Procurar por SQL Server (MSSQLSERVER) ou SQL Server (SQLEXPRESS)
   ```

2. Testar conexão:
   ```bash
   # Via SQL Server Management Studio
   # Server: (localdb)\MSSQLLocalDB
   # Authentication: Windows Authentication
   ```

## 📁 Estrutura de Pastas Importante

```
eCrea/
├── Web/                    # Projeto principal MVC
├── Domain/                 # Entidades e lógica de negócio
├── Data/                   # Contexto Entity Framework
├── Business/               # Regras de negócio
├── Repository/             # Repositórios de dados
├── Commons/                # Utilitários comuns
├── CrossCutting/           # Funcionalidades transversais
└── packages/               # Pacotes NuGet
```

## 🔑 Usuários Padrão (se existirem)

Após configurar o banco, você pode precisar criar um usuário administrador:

```sql
-- Exemplo de inserção de usuário (adapte conforme sua estrutura)
INSERT INTO Usuario (Nome, Email, Senha, Ativo) 
VALUES ('Admin', 'admin@local.com', 'senha_hash', 1);
```

## 📞 Suporte

Se encontrar problemas:

1. **Verificar logs** em `Web/logs/`
2. **Consultar documentação** do projeto
3. **Verificar issues** no repositório
4. **Contatar equipe** de desenvolvimento

## 🎯 Próximos Passos

Após executar com sucesso:

1. **Testar funcionalidades** básicas
2. **Configurar dados de teste**
3. **Executar testes unitários** (se existirem)
4. **Configurar ambiente de desenvolvimento** completo

---

**Nota**: Este guia assume uma configuração padrão. Ajuste conforme necessário para seu ambiente específico.