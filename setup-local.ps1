# Script PowerShell para configurar o projeto eCrea localmente
# Execute como Administrador

param(
    [string]$ProjectPath = ".",
    [string]$DatabaseName = "eCreaLocal",
    [int]$Port = 3330,
    [switch]$SkipDatabase,
    [switch]$Help
)

if ($Help) {
    Write-Host @"
Script de Configuração do Projeto eCrea

USO:
    .\setup-local.ps1 [OPÇÕES]

OPÇÕES:
    -ProjectPath    Caminho para o projeto (padrão: diretório atual)
    -DatabaseName   Nome do banco de dados (padrão: eCreaLocal)
    -Port          Porta para IIS Express (padrão: 3330)
    -SkipDatabase  Pular configuração do banco de dados
    -Help          Mostrar esta ajuda

EXEMPLOS:
    .\setup-local.ps1
    .\setup-local.ps1 -Port 8080 -DatabaseName "MeueCrea"
    .\setup-local.ps1 -SkipDatabase
"@
    exit 0
}

Write-Host "🚀 Configurando projeto eCrea localmente..." -ForegroundColor Green
Write-Host "Caminho do projeto: $ProjectPath" -ForegroundColor Yellow
Write-Host "Banco de dados: $DatabaseName" -ForegroundColor Yellow
Write-Host "Porta: $Port" -ForegroundColor Yellow

# Função para verificar se um comando existe
function Test-Command($cmdname) {
    return [bool](Get-Command -Name $cmdname -ErrorAction SilentlyContinue)
}

# Função para verificar se uma porta está disponível
function Test-Port($port) {
    $listener = [System.Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners()
    return -not ($listener | Where-Object { $_.Port -eq $port })
}

# Verificar pré-requisitos
Write-Host "`n📋 Verificando pré-requisitos..." -ForegroundColor Cyan

# Verificar .NET Framework
try {
    $dotnetVersion = Get-ItemProperty "HKLM:SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\" -Name Release -ErrorAction Stop
    if ($dotnetVersion.Release -ge 461808) {
        Write-Host "✅ .NET Framework 4.7.2+ encontrado" -ForegroundColor Green
    } else {
        Write-Host "❌ .NET Framework 4.7.2+ necessário" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Não foi possível verificar .NET Framework" -ForegroundColor Red
    exit 1
}

# Verificar Visual Studio ou MSBuild
if (Test-Command "msbuild") {
    Write-Host "✅ MSBuild encontrado" -ForegroundColor Green
} else {
    Write-Host "❌ MSBuild não encontrado. Instale Visual Studio ou Build Tools" -ForegroundColor Red
    exit 1
}

# Verificar NuGet
if (Test-Command "nuget") {
    Write-Host "✅ NuGet encontrado" -ForegroundColor Green
} else {
    Write-Host "⚠️ NuGet não encontrado no PATH. Tentando usar o do Visual Studio..." -ForegroundColor Yellow
}

# Verificar se a porta está disponível
if (Test-Port $Port) {
    Write-Host "✅ Porta $Port disponível" -ForegroundColor Green
} else {
    Write-Host "❌ Porta $Port já está em uso" -ForegroundColor Red
    $newPort = Read-Host "Digite uma nova porta"
    if ($newPort -match '^\d+$' -and [int]$newPort -gt 1024 -and [int]$newPort -lt 65536) {
        $Port = [int]$newPort
        Write-Host "✅ Nova porta definida: $Port" -ForegroundColor Green
    } else {
        Write-Host "❌ Porta inválida" -ForegroundColor Red
        exit 1
    }
}

# Navegar para o diretório do projeto
Set-Location $ProjectPath

# Verificar se é um projeto válido
if (-not (Test-Path "eCrea.sln")) {
    Write-Host "❌ Arquivo eCrea.sln não encontrado. Verifique o caminho do projeto." -ForegroundColor Red
    exit 1
}

Write-Host "✅ Projeto eCrea encontrado" -ForegroundColor Green

# Restaurar pacotes NuGet
Write-Host "`n📦 Restaurando pacotes NuGet..." -ForegroundColor Cyan

try {
    if (Test-Command "nuget") {
        & nuget restore eCrea.sln
    } else {
        # Tentar usar o NuGet do Visual Studio
        $vsNuget = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2019\*\MSBuild\Microsoft\VisualStudio\v16.0\NuGet\NuGet.exe"
        $nugetPath = Get-ChildItem $vsNuget -ErrorAction SilentlyContinue | Select-Object -First 1
        if ($nugetPath) {
            & $nugetPath.FullName restore eCrea.sln
        } else {
            Write-Host "⚠️ Usando MSBuild para restaurar pacotes..." -ForegroundColor Yellow
            & msbuild eCrea.sln /t:restore
        }
    }
    Write-Host "✅ Pacotes NuGet restaurados" -ForegroundColor Green
} catch {
    Write-Host "❌ Erro ao restaurar pacotes NuGet: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Configurar banco de dados
if (-not $SkipDatabase) {
    Write-Host "`n🗄️ Configurando banco de dados..." -ForegroundColor Cyan
    
    # Verificar SQL Server LocalDB
    try {
        $localDbInfo = & sqllocaldb info MSSQLLocalDB 2>$null
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ SQL Server LocalDB encontrado" -ForegroundColor Green
            
            # Criar banco de dados
            $connectionString = "Server=(localdb)\MSSQLLocalDB;Database=$DatabaseName;Integrated Security=true;MultipleActiveResultSets=True"
            
            try {
                $sqlCmd = "IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '$DatabaseName') BEGIN CREATE DATABASE [$DatabaseName] END"
                & sqlcmd -S "(localdb)\MSSQLLocalDB" -Q $sqlCmd
                Write-Host "✅ Banco de dados '$DatabaseName' criado/verificado" -ForegroundColor Green
            } catch {
                Write-Host "⚠️ Erro ao criar banco de dados: $($_.Exception.Message)" -ForegroundColor Yellow
            }
            
        } else {
            Write-Host "❌ SQL Server LocalDB não encontrado" -ForegroundColor Red
            Write-Host "Instale SQL Server LocalDB ou configure manualmente" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "⚠️ Não foi possível verificar SQL Server LocalDB" -ForegroundColor Yellow
    }
}

# Atualizar Web.config
Write-Host "`n⚙️ Atualizando configurações..." -ForegroundColor Cyan

$webConfigPath = "Web\Web.config"
if (Test-Path $webConfigPath) {
    try {
        [xml]$webConfig = Get-Content $webConfigPath
        
        # Atualizar connection string
        if (-not $SkipDatabase) {
            $connectionString = "Server=(localdb)\MSSQLLocalDB;Database=$DatabaseName;Integrated Security=true;MultipleActiveResultSets=True"
            $connectionNode = $webConfig.configuration.connectionStrings.add | Where-Object { $_.name -eq "eCreaEntities" }
            if ($connectionNode) {
                $connectionNode.connectionString = $connectionString
                Write-Host "✅ Connection string atualizada" -ForegroundColor Green
            }
        }
        
        # Atualizar URL da aplicação
        $appSettingsNode = $webConfig.configuration.appSettings.add | Where-Object { $_.key -eq "EnderecoDaAplicacao" }
        if ($appSettingsNode) {
            $appSettingsNode.value = "http://localhost:$Port"
            Write-Host "✅ URL da aplicação atualizada para http://localhost:$Port" -ForegroundColor Green
        }
        
        # Definir como desenvolvimento
        $tipoPublicacaoNode = $webConfig.configuration.appSettings.add | Where-Object { $_.key -eq "TipoPublicacao" }
        if ($tipoPublicacaoNode) {
            $tipoPublicacaoNode.value = "DESENVOLVIMENTO"
            Write-Host "✅ Tipo de publicação definido como DESENVOLVIMENTO" -ForegroundColor Green
        }
        
        # Salvar alterações
        $webConfig.Save((Resolve-Path $webConfigPath))
        Write-Host "✅ Web.config atualizado" -ForegroundColor Green
        
    } catch {
        Write-Host "⚠️ Erro ao atualizar Web.config: $($_.Exception.Message)" -ForegroundColor Yellow
    }
} else {
    Write-Host "❌ Web.config não encontrado em $webConfigPath" -ForegroundColor Red
}

# Compilar projeto
Write-Host "`n🔨 Compilando projeto..." -ForegroundColor Cyan

try {
    & msbuild eCrea.sln /p:Configuration=Debug /p:Platform="Any CPU" /v:minimal
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Projeto compilado com sucesso" -ForegroundColor Green
    } else {
        Write-Host "❌ Erro na compilação" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Erro ao compilar: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Criar pastas necessárias
Write-Host "`n📁 Criando pastas necessárias..." -ForegroundColor Cyan

$folders = @(
    "C:\temp\logs\ecrea",
    "C:\temp\emails",
    "Web\App_Data"
)

foreach ($folder in $folders) {
    if (-not (Test-Path $folder)) {
        New-Item -ItemType Directory -Path $folder -Force | Out-Null
        Write-Host "✅ Pasta criada: $folder" -ForegroundColor Green
    } else {
        Write-Host "✅ Pasta já existe: $folder" -ForegroundColor Green
    }
}

# Criar script de inicialização
Write-Host "`n📝 Criando script de inicialização..." -ForegroundColor Cyan

$startScript = @"
@echo off
echo Iniciando eCrea em modo de desenvolvimento...
echo URL: http://localhost:$Port
echo.

cd /d "%~dp0Web"
"C:\Program Files\IIS Express\iisexpress.exe" /path:"%~dp0Web" /port:$Port

pause
"@

$startScript | Out-File -FilePath "start-ecrea.bat" -Encoding ASCII
Write-Host "✅ Script start-ecrea.bat criado" -ForegroundColor Green

# Resumo final
Write-Host "`n🎉 Configuração concluída!" -ForegroundColor Green
Write-Host @"

📋 RESUMO DA CONFIGURAÇÃO:
   • Projeto: eCrea
   • URL: http://localhost:$Port
   • Banco: $DatabaseName (LocalDB)
   • Ambiente: DESENVOLVIMENTO

🚀 PRÓXIMOS PASSOS:
   1. Execute: start-ecrea.bat
   2. Ou abra o projeto no Visual Studio e pressione F5
   3. Acesse: http://localhost:$Port

📁 ARQUIVOS CRIADOS:
   • start-ecrea.bat - Script para iniciar o projeto
   • Web.config atualizado com configurações locais

⚠️ IMPORTANTE:
   • Certifique-se de que o SQL Server LocalDB está rodando
   • Execute migrações do Entity Framework se necessário
   • Configure dados iniciais conforme necessário

"@ -ForegroundColor Cyan

Write-Host "✨ Setup concluído com sucesso!" -ForegroundColor Green