namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Financeiro;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarTituloFinanceiroJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_Situação_Diferente_De_Julgado_Ou_Apresentar_Recurso_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Processo_Administrativo_Esteja_Com_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Ativo_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_A_Situação_Da_Penalidade_Do_Último_Julgamento_Ativo_Não_Seja_Grau_máximo_Ou_Manter_em_grau_mínimo_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Título_Financeiro_Do_Último_Julgamento_Ativo_Já_Tenha_Sido_Gerado_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.TituloID = 1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Em_Que_O_Título_Financeiro_Gerado_Esteja_Inválido_Não_Deve_Permitir_Gerar_Título_Financeiro()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var tituloFinanceiro = TituloFinanceiro();
            tituloFinanceiro.EhValido = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(tituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_TituloID_Do_Último_Julgamento_Ativo_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ProcessoAIJulgamentoValido.TituloID.HasValue);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Título_Financeiro_Gerado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Título_Financeiro_Gerado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado, processoAutoInfracao.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dada_Uma_Geração_De_Título_Financeiro_Realizada_O_Campo_ProcessoAIJulgamentoID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_ProcessoAIJulgamentoID_Do_Último_Julgamento_Ativo()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _geraTituloProcessoAIService.Setup(_ => _.Gerar(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(TituloFinanceiro);

            processoAutoInfracao = _service.GerarTituloFinanceiro(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID, processoAutoInfracao.Historicos.Last().ProcessoAIJulgamentoID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj(CpfCnpjInteressado)
                .ComNome($"Interessado {CpfCnpjInteressado}")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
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
        private Titulo TituloFinanceiro()
        {
            return TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .Criar();
        }
    }
}