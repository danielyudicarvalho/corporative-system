# Comandos para Configuração Manual

## 1. Restaurar Pacotes NuGet
```bash
nuget restore eCrea.sln
# OU
msbuild eCrea.sln /t:restore
```

## 2. Criar Banco de Dados
```sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE eCreaLocal"
```

## 3. Compilar Projeto
```bash
msbuild eCrea.sln /p:Configuration=Debug
```

## 4. Atualizar Web.config
Edite manualmente `Web/Web.config`:

```xml
<!-- Connection String -->
<add name="eCreaEntities" 
     connectionString="Server=(localdb)\MSSQLLocalDB;Database=eCreaLocal;Integrated Security=true;MultipleActiveResultSets=True" />

<!-- URL da Aplicação -->
<add key="EnderecoDaAplicacao" value="http://localhost:3330" />

<!-- Tipo de Publicação -->
<add key="TipoPublicacao" value="DESENVOLVIMENTO" />
```

## 5. Executar
```bash
# Via IIS Express
"C:\Program Files\IIS Express\iisexpress.exe" /path:"Web" /port:3330

# OU abrir no Visual Studio e pressionar F5
```