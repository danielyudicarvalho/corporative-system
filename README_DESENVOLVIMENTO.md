# eCrea - Ambiente de Desenvolvimento

## 🚀 Início Rápido

### Opção 1: Script Automatizado (Recomendado)

```powershell
# Execute como Administrador
.\setup-local.ps1
```

### Opção 2: Configuração Manual

1. **Restaurar pacotes NuGet**:
   ```bash
   nuget restore eCrea.sln
   ```

2. **Configurar banco de dados**:
   - Instalar SQL Server LocalDB
   - Executar: `sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "CREATE DATABASE eCreaLocal"`

3. **Compilar e executar**:
   ```bash
   msbuild eCrea.sln
   .\start-ecrea.bat
   ```

## 🔧 Configuração da Nova Funcionalidade

### Trechos Específicos de Passagem Aérea

A nova funcionalidade permite solicitar cotação de apenas um trecho (ida ou volta):

#### 1. **Arquivos Modificados/Criados**:

**Domain Layer:**
- `Domain/Logic/ConstantTypes/Diaria/ETipoTrechoPassagem.cs` - Enum para tipos de trecho
- `Domain/Logic/Entities/Diaria/Solicitacao/DiariaSolicitacaoRoteiro.cs` - Entidade modificada
- `Domain/Logic/Services/Diaria/TrechoPassagemService.cs` - Service para lógicas específicas

**Web Layer:**
- `Web/Controllers/Diaria/Solicitacao/TrechoPassagemController.cs` - Controller para API
- `Web/Models/Diaria/Solicitacao/DiariaSolicitacaoRoteiroTrechoViewModel.cs` - ViewModel
- `Web/Views/Diaria/Solicitacao/_SelecionarTipoTrechoPassagem.cshtml` - Partial view
- `Web/Scripts/Diaria/trecho-passagem.js` - JavaScript para frontend

#### 2. **Como Testar a Funcionalidade**:

1. **Acesse a solicitação de diária**:
   ```
   http://localhost:3330/Diaria/Solicitacao
   ```

2. **Crie um roteiro com transporte aéreo**

3. **Selecione o tipo de trecho**:
   - Ida e Volta (padrão)
   - Apenas Ida
   - Apenas Volta

4. **Preencha a justificativa** (obrigatória para trechos específicos)

5. **Teste as validações**:
   - Compatibilidade entre tipo de trecho e campo "Retorno"
   - Justificativa obrigatória
   - Cálculo de economia

#### 3. **Endpoints da API**:

```javascript
// Validar configuração de trecho
POST /Diaria/TrechoPassagem/ValidarTrecho

// Obter sugestões de justificativa
GET /Diaria/TrechoPassagem/ObterSugestoesJustificativa?tipoTrecho=Apenas_Ida

// Calcular economia estimada
GET /Diaria/TrechoPassagem/CalcularEconomia?solicitacaoId=1&valorMedioPassagem=1000

// Gerar relatório de trechos
GET /Diaria/TrechoPassagem/GerarRelatorioTrechos?solicitacaoId=1
```

## 🗄️ Banco de Dados

### Modificações Necessárias

Para implementar completamente a funcionalidade, execute o seguinte script SQL:

```sql
-- Adicionar coluna para tipo de trecho na tabela de roteiros
ALTER TABLE DiariaSolicitacaoRoteiro 
ADD TipoTrechoPassagemValorID INT NOT NULL DEFAULT 1000;

-- Comentário da coluna
EXEC sp_addextendedproperty 
    @name = N'MS_Description',
    @value = N'Tipo de trecho de passagem: 1000=Ida e Volta, 1001=Apenas Ida, 1002=Apenas Volta',
    @level0type = N'SCHEMA', @level0name = N'dbo',
    @level1type = N'TABLE', @level1name = N'DiariaSolicitacaoRoteiro',
    @level2type = N'COLUMN', @level2name = N'TipoTrechoPassagemValorID';

-- Índice para performance
CREATE INDEX IX_DiariaSolicitacaoRoteiro_TipoTrechoPassagem 
ON DiariaSolicitacaoRoteiro (TipoTrechoPassagemValorID);
```

### Dados de Teste

```sql
-- Inserir dados de exemplo para teste
INSERT INTO DiariaSolicitacao (Nome, Objetivo, TipoBeneficiarioValorID, TipoParticipacaoValorID, SituacaoValorID, UsuarioCadastroID, DataCadastro, Id)
VALUES ('João Silva', 'Participação em evento técnico', 1, 835, 1, 1, GETDATE(), NEWID());

DECLARE @SolicitacaoID INT = SCOPE_IDENTITY();

INSERT INTO DiariaSolicitacaoRoteiro (DiariaSolicitacaoID, Numero, DataHoraInicio, MunicipioOrigemID, DataHoraFim, MunicipioDestinoID, MeioTransporteValorID, TipoTrechoPassagemValorID, SituacaoValorID, UsuarioCadastroID, DataCadastro)
VALUES (@SolicitacaoID, 1, DATEADD(day, 7, GETDATE()), 1, DATEADD(day, 9, GETDATE()), 2, 866, 1001, 1, 1, GETDATE());
```

## 🧪 Testes

### Testes Manuais

1. **Teste de Validação**:
   - Selecionar "Apenas Ida" e marcar como "Retorno" → Deve dar erro
   - Selecionar "Apenas Volta" sem marcar "Retorno" → Deve forçar marcação

2. **Teste de Interface**:
   - Verificar se alertas aparecem corretamente
   - Testar sugestões de justificativa
   - Verificar contador de caracteres

3. **Teste de API**:
   ```javascript
   // No console do navegador
   fetch('/Diaria/TrechoPassagem/ValidarTrecho', {
       method: 'POST',
       headers: { 'Content-Type': 'application/json' },
       body: JSON.stringify({
           TipoTrechoPassagemValorID: 1001,
           Retorno: false,
           MeioTransporteValorID: 866
       })
   }).then(r => r.json()).then(console.log);
   ```

### Testes Unitários (Futuro)

Estrutura sugerida para testes:

```csharp
[TestClass]
public class TrechoPassagemServiceTests
{
    [TestMethod]
    public void ValidarConfiguracaoTrecho_ApenasIda_ComRetorno_DeveRetornarErro()
    {
        // Arrange
        var service = new TrechoPassagemService();
        var roteiro = new DiariaSolicitacaoRoteiro
        {
            TipoTrechoPassagemValorID = ETipoTrechoPassagem.Apenas_Ida,
            Retorno = true,
            MeioTransporteValorID = EMeioTransporte.Aéreo
        };

        // Act
        var erros = service.ValidarConfiguracaoTrecho(roteiro);

        // Assert
        Assert.IsTrue(erros.Any());
        Assert.IsTrue(erros.Any(e => e.Contains("Apenas Ida") && e.Contains("retorno")));
    }
}
```

## 📊 Monitoramento

### Logs Importantes

Os logs são salvos em `C:\temp\logs\ecrea\`:

- `eCrea-YYYY-MM-DD.log` - Log geral
- `eCrea-errors-YYYY-MM-DD.log` - Apenas erros
- `eCrea-debug-YYYY-MM-DD.log` - Debug detalhado
- `eCrea-performance-YYYY-MM-DD.log` - Performance
- `eCrea-audit-YYYY-MM-DD.log` - Auditoria

### Métricas a Acompanhar

1. **Uso da funcionalidade**:
   ```sql
   SELECT 
       TipoTrechoPassagemValorID,
       COUNT(*) as Quantidade,
       AVG(CASE WHEN TipoTrechoPassagemValorID != 1000 THEN 500 ELSE 0 END) as EconomiaMedia
   FROM DiariaSolicitacaoRoteiro 
   WHERE MeioTransporteValorID = 866 -- Aéreo
   GROUP BY TipoTrechoPassagemValorID;
   ```

2. **Performance das APIs**:
   - Tempo de resposta dos endpoints
   - Frequência de uso das sugestões
   - Taxa de erro nas validações

## 🔍 Troubleshooting

### Problemas Comuns

1. **Erro: "TipoTrechoPassagemValorID não existe"**
   - Execute o script SQL de migração
   - Verifique se a coluna foi adicionada corretamente

2. **JavaScript não funciona**
   - Verifique se o arquivo `trecho-passagem.js` está sendo carregado
   - Abra o console do navegador para ver erros

3. **Validações não funcionam**
   - Verifique se o controller está registrado corretamente
   - Teste os endpoints diretamente

4. **Banco de dados não conecta**
   - Verifique se o SQL Server LocalDB está rodando
   - Teste a connection string manualmente

### Debug Avançado

1. **Habilitar logs detalhados**:
   ```xml
   <!-- No Web.config -->
   <add key="LogLevel" value="Debug" />
   ```

2. **Usar SQL Profiler** para monitorar queries

3. **Usar Fiddler** para monitorar requisições HTTP

## 📈 Próximos Passos

1. **Implementar testes automatizados**
2. **Adicionar métricas de uso**
3. **Criar documentação para usuários finais**
4. **Implementar notificações por email**
5. **Adicionar relatórios de economia**

## 🤝 Contribuição

Para contribuir com melhorias:

1. **Crie uma branch** para sua feature
2. **Implemente testes** para novas funcionalidades
3. **Documente** mudanças significativas
4. **Teste** em ambiente local antes de submeter

---

**Dúvidas?** Consulte a documentação completa em `GUIA_EXECUCAO_LOCAL.md`