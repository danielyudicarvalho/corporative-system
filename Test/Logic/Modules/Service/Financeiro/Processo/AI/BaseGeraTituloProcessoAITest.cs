namespace Test.Logic.Modules.Service.Financeiro.Processo.AI
{
    using Builders.Cadastro;
    using Builders.Financeiro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using global::Domain.Logic.Services.Financeiro.Processo.AutoInfracao;
    using Moq;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class BaseGeraTituloProcessoAITest
    {
        protected decimal porcentagemMulta => 2;
        protected readonly IGeraTituloProcessoAIService _service;
        protected readonly Mock<ITituloFinanceiroRepository> _tituloFinanceiroRepository;
        protected readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        protected readonly Mock<IINPCService> _inpcService;
        protected readonly Mock<IFeriadoRepository> _feriadoRepository;
        protected readonly UsuarioLogado _usuarioLogado;

        public BaseGeraTituloProcessoAITest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                Nome = "João",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea
                    {
                        AreaID = 10,
                        PessoaID = 36
                    }
                }
            };
            _tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _inpcService = new Mock<IINPCService>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(30));

            _service = new GeraTituloProcessoAIService(_tituloFinanceiroRepository.Object, _criterioCobrancaRepository.Object, _inpcService.Object, _feriadoRepository.Object);
        }

        protected ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComProtocoloID(1)
                .ComNumeroProtocolo("20181321324546")
                .ComTipoProtocolo(ETipoProtocolo.Auto_de_Infração)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("26155136211")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(65)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .ComProtocolo(protocolo)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaProcessoAIMaximoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF.Processo_AI________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaProcessoAIMaximoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ.Processo_AI________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaProcessoAIMinimoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF.Processo_AI________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaProcessoAIMinimoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ.Processo_AI________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComDataAutuacao(Today.AddYears(-1))
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }

        protected CriterioCobranca CriterioCobranca(decimal valorCriterioCobranca,ETipoCriterioCobrancaProcessoAutoInfracao tipoCriterioCobrancaAutoInfracao, ETipoPessoa tipoPessoa)
        {
            return CriterioCobranca(valorCriterioCobranca, tipoCriterioCobrancaAutoInfracao, tipoPessoa, Today.Year);
        }

        protected CriterioCobranca CriterioCobranca(decimal valorCriterioCobranca, ETipoCriterioCobrancaProcessoAutoInfracao tipoCriterioCobrancaAutoInfracao, ETipoPessoa tipoPessoa,int ano)
        {
            var dataInicial = new DateTime(ano, 1, 1);
            var dataFinal = new DateTime(ano, 12, 31);

            var contaCredito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("123456")
                .ComPlanoContasContabilID(1)
                .ComCodigoResumido("123")
                .ComNomeConta("Conta Crédito")
                .Criar();
            var contaDebito = PlanoContasContabilBuilder
                .CriarUmNovoPlanoContasContabil()
                .ComSituacao(ESituacao.ATIVO)
                .ComCodigo("12345678")
                .ComPlanoContasContabilID(10)
                .ComCodigoResumido("1234")
                .ComNomeConta("Conta Débito")
                .Criar();
            var grupoParticionamento = GrupoParticionamentoBuilder
                .CriarUmNovoGrupoParticionamento()
                .ComNome("Grupo Particionamento")
                .ComGrupoParticionamentoID(1)
                .Criar();
            var naturezaFinanceira = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(1)
                .ComCreditoPlanoContasContabil(contaCredito)
                .ComDebitoPlanoContasContabil(contaDebito)
                .ComCreditoPlanoContasContabilOrcamentario(contaCredito)
                .ComDebitoPlanoContasContabilOrcamentario(contaDebito)
                .ComSituacao(ESituacao.ATIVO)
                .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                .ComGrupoParticionamento(grupoParticionamento)
                .Criar();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(2)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.INPC_PF : ETipoCriterioCobranca.INPC_PJ)
                .Criar();
            var criterioAtualizacaoMonetaria = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(3)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PF : ETipoCriterioCobranca.Atualização_Monetária_Sobre_Multas_De_Infrações_PJ)
                .Criar();
            var criterioMulta = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(4)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Multas_Sobre_Autos_De_Infrações_PF : ETipoCriterioCobranca.Multas_Sobre_Autos_De_Infrações_PJ)
                .Criar();
            var criterioJurus = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(6)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComTipoCriterioCobranca(tipoPessoa == ETipoPessoa.FÍSICA ? ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PF : ETipoCriterioCobranca.Juros_De_Mora_Sobre_Multas_De_Infrações_PJ)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComCriterio(criterioINPC)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var acrescimoDecrescimoAtualizacaoMonetaria = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(2)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(0)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Atualização_monetária)
                .ComCriterio(criterioAtualizacaoMonetaria)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .Criar();
            var acrescimoDecrescimoMulta = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(porcentagemMulta)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioMulta)
                .Criar();

            var acrescimoDecrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(dataFinal)
                .ComDataInicio(dataInicial)
                .ComPorcentagem(1)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioJurus)
                .Criar();

            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)tipoCriterioCobrancaAutoInfracao)
                .ComDescricao(tipoCriterioCobrancaAutoInfracao.Descricao())
                .ComTipoPessoa(tipoPessoa)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(ano)
                .ComQuantidadeDiasAVencer(15)
                .ComQuantidadeMaximaParcelamento(12)
                .ComValor(valorCriterioCobranca)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoAtualizacaoMonetaria)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoMulta)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoJuros)
                .Criar();

            return criterioCobranca;
        }
    }
}