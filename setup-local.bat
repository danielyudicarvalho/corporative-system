@echo off
setlocal enabledelayedexpansion

echo.
echo ========================================
echo   Configuracao do Projeto eCrea Local
echo ========================================
echo.

:: Definir variaveis
set PROJECT_PATH=%~dp0
set DATABASE_NAME=eCreaLocal
set PORT=3330
set LOG_DIR=C:\temp\logs\ecrea
set EMAIL_DIR=C:\temp\emails

echo Caminho do projeto: %PROJECT_PATH%
echo Banco de dados: %DATABASE_NAME%
echo Porta: %PORT%
echo.

:: Verificar se e um projeto valido
if not exist "eCrea.sln" (
    echo [ERRO] Arquivo eCrea.sln nao encontrado!
    echo Verifique se voce esta no diretorio correto do projeto.
    pause
    exit /b 1
)

echo [OK] Projeto eCrea encontrado
echo.

:: Criar diretorios necessarios
echo Criando diretorios necessarios...
if not exist "%LOG_DIR%" mkdir "%LOG_DIR%"
if not exist "%EMAIL_DIR%" mkdir "%EMAIL_DIR%"
if not exist "Web\App_Data" mkdir "Web\App_Data"
echo [OK] Diretorios criados
echo.

:: Verificar NuGet
echo Verificando NuGet...
nuget >nul 2>&1
if %errorlevel% neq 0 (
    echo [AVISO] NuGet nao encontrado no PATH
    echo Tentando usar MSBuild para restaurar pacotes...
    set USE_MSBUILD=1
) else (
    echo [OK] NuGet encontrado
    set USE_MSBUILD=0
)
echo.

:: Restaurar pacotes NuGet
echo Restaurando pacotes NuGet...
if %USE_MSBUILD%==1 (
    msbuild eCrea.sln /t:restore /v:minimal
) else (
    nuget restore eCrea.sln
)

if %errorlevel% neq 0 (
    echo [ERRO] Falha ao restaurar pacotes NuGet
    pause
    exit /b 1
)
echo [OK] Pacotes NuGet restaurados
echo.

:: Verificar SQL Server LocalDB
echo Verificando SQL Server LocalDB...
sqllocaldb info MSSQLLocalDB >nul 2>&1
if %errorlevel% neq 0 (
    echo [AVISO] SQL Server LocalDB nao encontrado
    echo Voce precisara configurar o banco de dados manualmente
    set SKIP_DB=1
) else (
    echo [OK] SQL Server LocalDB encontrado
    set SKIP_DB=0
)
echo.

:: Criar banco de dados
if %SKIP_DB%==0 (
    echo Criando banco de dados %DATABASE_NAME%...
    sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '%DATABASE_NAME%') BEGIN CREATE DATABASE [%DATABASE_NAME%] END" >nul 2>&1
    if %errorlevel% neq 0 (
        echo [AVISO] Nao foi possivel criar o banco de dados automaticamente
    ) else (
        echo [OK] Banco de dados %DATABASE_NAME% criado/verificado
    )
    echo.
)

:: Atualizar Web.config
echo Atualizando Web.config...
if exist "Web\Web.config" (
    :: Fazer backup
    copy "Web\Web.config" "Web\Web.config.backup" >nul
    
    :: Usar PowerShell para atualizar XML (mesmo com politica restrita)
    powershell -Command "& {[xml]$config = Get-Content 'Web\Web.config'; $conn = $config.configuration.connectionStrings.add | Where-Object {$_.name -eq 'eCreaEntities'}; if($conn) {$conn.connectionString = 'Server=(localdb)\MSSQLLocalDB;Database=%DATABASE_NAME%;Integrated Security=true;MultipleActiveResultSets=True;App=EntityFramework'}; $app = $config.configuration.appSettings.add | Where-Object {$_.key -eq 'EnderecoDaAplicacao'}; if($app) {$app.value = 'http://localhost:%PORT%'}; $tipo = $config.configuration.appSettings.add | Where-Object {$_.key -eq 'TipoPublicacao'}; if($tipo) {$tipo.value = 'DESENVOLVIMENTO'}; $config.Save('Web\Web.config')}" 2>nul
    
    if %errorlevel% neq 0 (
        echo [AVISO] Nao foi possivel atualizar Web.config automaticamente
        echo Voce precisara atualizar manualmente:
        echo - Connection string para: Server=(localdb)\MSSQLLocalDB;Database=%DATABASE_NAME%;Integrated Security=true;MultipleActiveResultSets=True
        echo - EnderecoDaAplicacao para: http://localhost:%PORT%
        echo - TipoPublicacao para: DESENVOLVIMENTO
    ) else (
        echo [OK] Web.config atualizado
    )
) else (
    echo [ERRO] Web.config nao encontrado
)
echo.

:: Compilar projeto
echo Compilando projeto...
msbuild eCrea.sln /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal
if %errorlevel% neq 0 (
    echo [ERRO] Falha na compilacao
    pause
    exit /b 1
)
echo [OK] Projeto compilado com sucesso
echo.

:: Criar script de inicializacao
echo Criando script de inicializacao...
(
echo @echo off
echo echo Iniciando eCrea em modo de desenvolvimento...
echo echo URL: http://localhost:%PORT%
echo echo.
echo echo Pressione Ctrl+C para parar o servidor
echo echo.
echo cd /d "%%~dp0Web"
echo "C:\Program Files\IIS Express\iisexpress.exe" /path:"%%~dp0Web" /port:%PORT%
echo.
echo pause
) > start-ecrea.bat
echo [OK] Script start-ecrea.bat criado
echo.

:: Resumo final
echo ========================================
echo   CONFIGURACAO CONCLUIDA!
echo ========================================
echo.
echo RESUMO:
echo   - Projeto: eCrea
echo   - URL: http://localhost:%PORT%
echo   - Banco: %DATABASE_NAME% (LocalDB)
echo   - Ambiente: DESENVOLVIMENTO
echo.
echo PROXIMOS PASSOS:
echo   1. Execute: start-ecrea.bat
echo   2. Ou abra o projeto no Visual Studio e pressione F5
echo   3. Acesse: http://localhost:%PORT%
echo.
echo ARQUIVOS CRIADOS:
echo   - start-ecrea.bat (script para iniciar)
echo   - Web.config.backup (backup do config original)
echo.

if %SKIP_DB%==1 (
    echo IMPORTANTE:
    echo   - Configure o banco de dados manualmente
    echo   - Instale SQL Server LocalDB se necessario
    echo.
)

echo Pressione qualquer tecla para continuar...
pause >nul