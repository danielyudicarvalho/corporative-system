namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.RevisaoDecisaoAI
{
    using System;
    using System.Linq;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.Financeiro;
    using Test.Logic.Builders.Fiscalizacao.Ficha;
    using Test.Logic.Builders.Processo.Administrativo;
    using Test.Logic.Builders.DividaAtiva;
    using Test.Logic.Builders.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using static System.DateTime;

    [TestFixture]
    public class RevisaoDecisaoAIDividaAtivaTest : BaseServiceTest
    {
        private readonly IGerarProcessoDividaAtivaAutoInfracaoService service;
        private readonly Mock<IFeriadoRepository> feriadoRepository;
        private readonly Mock<IDividaAtivaRepository> repository;
        private readonly Mock<IINPCService> inpcService;
        private readonly Mock<IReceberProcessoAdministrativoService> receberProcessoAdministrativoService;
        private readonly Mock<IProcessoAutoInfracaoService> processoAutoInfracaoService;
        private readonly Mock<IProcessoAutoInfracaoRepository> processoAutoInfracaoRepository;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;
        private readonly Mock<IRestricaoRepository> restricaoRepository;


        public RevisaoDecisaoAIDividaAtivaTest()
        {
            repository = new Mock<IDividaAtivaRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);
            feriadoRepository = new Mock<IFeriadoRepository>();
            inpcService = new Mock<IINPCService>();

            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();
            receberProcessoAdministrativoService = new Mock<IReceberProcessoAdministrativoService>();
            processoAutoInfracaoService = new Mock<IProcessoAutoInfracaoService>();
            processoAutoInfracaoRepository = new Mock<IProcessoAutoInfracaoRepository>();
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            restricaoRepository = new Mock<IRestricaoRepository>();

            service = new GerarProcessoDividaAtivaAutoInfracaoService(repository.Object,feriadoRepository.Object,inpcService.Object,
                receberProcessoAdministrativoService.Object,processoAutoInfracaoService.Object,processoAutoInfracaoRepository.Object,criterioCobrancaRepository.Object,restricaoRepository.Object,calculoDataTermoInicialDividaAtivaAIService.Object);
        }
        
        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_De_Julgamento_E_Nao_For_Possivel_Obter_A_Divida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido,divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_De_Julgamento_E_A_Situacao_Da_Divida_Nao_For_Reanalise_Realizada_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada();
            dividaBD.SituacaoValorID = ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_O_Tipo_Do_Processo_Nao_For_Auto_De_Infracao_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada();
            dividaBD.TipoProcessoValorID = ETipoProcessoDividaAtiva.Termo_de_Confissão;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Do_Julgamento_For_Arquivamento_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada();
            dividaBD.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID =
                ESituacaoPenalidade.Arquivamento;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());

        }


        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Do_Julgamento_For_Cancelamento_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada();
            dividaBD.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Cancelamento;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Do_Julgamento_For_Nulidade_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada();
            dividaBD.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID = ESituacaoPenalidade.Nulidade;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_A_Divida_Deve_Retornar_Para_Situacao_Anterior_A_Devolvida_Pela_Divida_Ativa()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA, divida.SituacaoValorID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_As_Cobrancas_Anteriores_Devem_Continuar_Ativas()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.Cobrancas.All(t=>t.SituacaoValorID == ESituacaoDividaAtivaCobranca.ATIVA));
        }


        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_O_Ultimo_Historico_Deve_Ser_Atualiza_Situacao()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação,historico.AcaoValorID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_O_Ultimo_Historico_O_Usuario_Deveve_Ser_O_Logado()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_O_Ultimo_Historico_A_Data_De_Cadastro_Deve_Ser_A_Atual()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, historico.DataCadastro.Date);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Nao_Sofreu_Alteracao_O_Ultimo_Historico_A_Situacao_Deve_Ser_Igual_A_Da_Divida()
        {
            var dividaBD = DividaReanaliseRealizada();
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(divida.SituacaoValorID, historico.SituacaoValorID);
        }



        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_E_O_Valor_Da_Multa_For_Igual_Retornar_Quebra_De_Regra()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);
            var criterio = CriterioCobranca();
            criterio.Valor = dividaBD.DividaAtivaAI.ValorAnteriorOriginal;
            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(dividaBD.DividaAtivaAI.ValorDevido - dividaBD.DividaAtivaAI.ValorOriginal);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterio);

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
            
        }


        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_A_Divida_Deve_Retornar_Para_Situacao_Gerada()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            
            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, divida.SituacaoValorID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_As_Cobrancas_Anteriores_Devem_Ser_Canceladas()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.Cobrancas.All(x=>x.SituacaoValorID == ESituacaoDividaAtivaCobranca.CANCELADA));
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_O_Ultimo_Historico_Deve_Ser_Da_Acao_Revisão_Da_Decisão()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Revisão_da_decisão________Alteração_da_penalidade,historico.AcaoValorID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_O_Ultimo_Historico_O_Usuario_De_Cadastro_Deve_Ser_O_Logado()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_O_Ultimo_Historico_A_Data_De_Cadastro_Deve_Ser_A_Atual()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, historico.DataCadastro.Date);
        }

        [Test]
        public void Ao_Dar_Andamento_Na_Revisao_Do_Julgamento_E_A_Situacao_Da_Penalidade_Sofreu_Alteracao_O_Ultimo_Historico_A_Situacao_Deve_Ser_Igual_A_Da_Divida()
        {
            var dividaBD = DividaReanaliseRealizada(ESituacaoPenalidade.Grau_máximo);
            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
            criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var divida = service.RevisaoDecisao(1, _usuarioLogado);

            var historico = divida.Historicos.Last();

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(divida.SituacaoValorID, historico.SituacaoValorID);
        }



        private DividaAtiva DividaReanaliseRealizada(ESituacaoPenalidade situacaoPenalidade = ESituacaoPenalidade.Manter_em_grau_mínimo)
        {

            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(situacaoPenalidade)
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.REANÁLISE_REALIZADA)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .AdicionarHistorico(DividaAtivaHistoricoBuilder.CriarUmNovoHistorico()
                    .ComDividaAtivaHistoricoID(1)
                    .ComAcaoValorID(EAcaoDividaAtiva.Gerado)
                    .ComSituacaoValorID(ESituacaoDividaAtiva.GERADO)
                    .Criar())
                .AdicionarHistorico(DividaAtivaHistoricoBuilder.CriarUmNovoHistorico()
                    .ComDividaAtivaHistoricoID(2)
                    .ComAcaoValorID(EAcaoDividaAtiva.Notificação_de_Inscrição_Gerada)
                    .ComSituacaoValorID(ESituacaoDividaAtiva.NOTIFICAÇÃO_GERADA)
                    .Criar())
                .AdicionarHistorico(DividaAtivaHistoricoBuilder.CriarUmNovoHistorico()
                    .ComDividaAtivaHistoricoID(3)
                    .ComAcaoValorID(EAcaoDividaAtiva.Atualizar_o_Andamento)
                    .Criar())
                .AdicionarHistorico(DividaAtivaHistoricoBuilder.CriarUmNovoHistorico()
                    .ComDividaAtivaHistoricoID(4)
                    .ComAcaoValorID(EAcaoDividaAtiva.Atualizar_Situação)
                    .ComSituacaoValorID(ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                    .Criar())
                .AdicionarHistorico(DividaAtivaHistoricoBuilder.CriarUmNovoHistorico()
                        .ComDividaAtivaHistoricoID(5)
                        .ComAcaoValorID(EAcaoDividaAtiva.Atualizar_Situação)
                        .ComSituacaoValorID(ESituacaoDividaAtiva.REANÁLISE_REALIZADA)
                        .Criar())

                .AdicionarCobranca(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComDividaAtivaCobrancaID(2)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .Criar())
                .ComDividaAtivaCobrancaValidaID(5)
                .AdicionarCobranca(DividaAtivaCobrancaBuilder
                    .CriarUmaNovaDividaAtivaCobranca()
                    .ComDividaAtivaCobrancaID(5)
                    .ComTipoCobranca(ETipoCobrancaDividaAtiva.Notificação_de_Inscrição)
                    .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                    .Criar())
                .ComDividaAtivaAI(DividaAtivaAIBuilder
                    .CriarUmaNovaDividaAtivaAI()
                    .ComDataTermoInicial(Today.AddMonths(-5))
                    .ComValorDevido(150)
                    .ComValorOriginal(100)
                    .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                    .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                    .Criar())
                .ComProcessoAutoInfracao(ProcessoAutoInfracaoBuilder
                    .CriarUmNovoProcessoAutoInfracao()
                    .ComDataAutuacao(Today.AddYears(-2))
                    .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA)
                    .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Revel)
                    .ComIrregularidadeFiscalizada(IrregularidadeFiscalizadaBuilder
                        .CriarUmaNovaIrregularidadeFiscalizada()
                        .ComIrregularidadeFiscalizadaID(1)
                        .ComNome("Irregularidade")
                        .ComDescricao("Irregularidade")
                        .ComPenalidade(PenalidadeBuilder
                            .CriarUmaNovaPenalidade()
                            .ComNome("Penalidade")
                            .ComSituacao(ESituacao.ATIVO)
                            .ComTipoCriterioCobrancaProcessoAIMaximoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF.Processo_AI________PF________Alínea_A________Grau_Máximo)
                            .ComTipoCriterioCobrancaProcessoAIMaximoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ.Processo_AI________PJ________Alínea_A________Grau_Máximo)
                            .ComTipoCriterioCobrancaProcessoAIMinimoPessoaFisica(ETipoCriterioCobrancaProcessoAutoInfracaoPF.Processo_AI________PF________Alínea_A________Grau_Mínimo)
                            .ComTipoCriterioCobrancaProcessoAIMinimoPessoaJuridica(ETipoCriterioCobrancaProcessoAutoInfracaoPJ.Processo_AI________PJ________Alínea_A________Grau_Mínimo)
                            .Criar())
                        .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                        .Criar())
                    .ComProcessoAdministrativo(ProcessoAdministrativoBuilder
                        .CriarUmNovoProcessoAdministrativo()
                        .ComProcessoAdministrativoID(157)
                        .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                        .AdicionarInteressado(ProcessoAdmInteressadoBuilder
                            .CriarUmNovoProcessoAdmInteressado()
                            .ComCpfCnpj("26155136211")
                            .ComNome("Interessado")
                            .ComSituacao(ESituacao.ATIVO)
                            .ComProcessoAdmInteressadoID(1)
                            .ComPessoaID(65)
                            .ComPessoa(PessoaFisicaBuilder
                                .CriarUmaNovaPessoaFisica()
                                .ComPessoa(PessoaBuilder
                                    .CriarUmaNovaPessoa()
                                    .ComCpfCnpj("26155136211")
                                    .ComNome("Interessado")
                                    .ComSituacao(ESituacaoPessoa.ATIVO)
                                    .ComPessoaID(_usuarioLogado.PessoaID)
                                    .Criar())
                                .Criar())
                            .Criar())
                        .Criar())
                    .AdicionarJulgamento(julgamento)
                    .ComProcessoAIJulgamentoValido(julgamento)
                    .Criar())
                .Criar();
        }

        private CriterioCobranca CriterioCobranca()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComValor(200)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .Criar();
        }
    }
}
