namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.Postagem;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using FluentDateTime;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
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
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarProcessoDividaAtivaAutoInfracaoServiceTest : BaseServiceTest
    {
        private const decimal _valorInpc = 10;
        protected const string _numeroAR = "AR123456789BR";
        private readonly IGerarProcessoDividaAtivaAutoInfracaoService _service;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<IINPCService> _inpcService;
        private readonly Mock<IReceberProcessoAdministrativoService> _receberProcessoAdministrativoService;
        private readonly Mock<IProcessoAutoInfracaoService> _processoAutoInfracaoService;
        private readonly Mock<IProcessoAutoInfracaoRepository> _processoAutoInfracaoRepository;
        private readonly Mock<ICriterioCobrancaRepository> _criterioCobrancaRepository;
        private readonly Mock<IRestricaoRepository> _restricaoRepository;

        public GerarProcessoDividaAtivaAutoInfracaoServiceTest()
        {
            _usuarioLogado.PessoaAreas.Clear();
            _usuarioLogado.PessoaAreas.Add(new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = _usuarioLogado.PessoaID });

            var repository = new Mock<IDividaAtivaRepository>();
            var calculoDataTermoInicialDividaAtivaAIService = new Mock<ICalculoDataTermoInicialDividaAtivaAIService>();

            _feriadoRepository = new Mock<IFeriadoRepository>();
            _inpcService = new Mock<IINPCService>();
            _processoAutoInfracaoService = new Mock<IProcessoAutoInfracaoService>();
            _receberProcessoAdministrativoService = new Mock<IReceberProcessoAdministrativoService>();
            _processoAutoInfracaoRepository = new Mock<IProcessoAutoInfracaoRepository>();
            _criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _restricaoRepository = new Mock<IRestricaoRepository>();

            repository.Setup(_ => _.Inserir(It.IsAny<DividaAtiva>())).Returns(true);
            repository.Setup(_ => _.InserirComProxy(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new GerarProcessoDividaAtivaAutoInfracaoService(repository.Object, _feriadoRepository.Object, _inpcService.Object, _receberProcessoAdministrativoService.Object,
                _processoAutoInfracaoService.Object, _processoAutoInfracaoRepository.Object, _criterioCobrancaRepository.Object, _restricaoRepository.Object, calculoDataTermoInicialDividaAtivaAIService.Object);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.Gerar(1, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Do_Processo_De_Auto_De_Infração_Seja_Diferente_De_Encaminhar_Para_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Não_Possua_Julgamento_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.Clear();
            processoAutoInfracao.ProcessoAIJulgamentoValido = null;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = null;
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_Sem_A_Situação_Da_Penalidade_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = null);
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_Sem_ProcessoAdmPostagem_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.Postagem = null);
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_Com_ProcessoAdmPostagem_Sem_DataPublicacao_Ou_DataRecebimentoAR_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j =>
            {
                j.Postagem.DataPublicacao = null;
                j.Postagem.UltimoControlePostagem.DataRecebimento = null;
            });
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_Com_A_Situação_Da_Penalidade_Diferente_De_Grau_Máximo_Ou_Mínimo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = ESituacaoPenalidade.Cancelamento);
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_De_Auto_De_Infração_Possua_Julgamento_Ativo_Com_Título_Financeiro_Gerado_E_Com_Pagamento_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComBoletoID(157)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .Criar();
            var tituloMovimentoGuiaParc1 = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boleto.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComNumeroDeParcela(1)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(Today.Year)
                .ComBoleto(boleto)
                .AdicionarMovimento(tituloMovimentoGuiaParc1)
                .Criar();
            tituloMovimentoGuiaParc1.Guia = guia;
            boleto.Guias.Add(guia);
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .AdicionarMovimento(tituloMovimentoGuiaParc1)
                .Criar();
            tituloMovimentoGuiaParc1.Titulo = tituloFinanceiro;
            guia.Titulo = tituloFinanceiro;
            guia.TituloID = tituloFinanceiro.TituloID;
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo = tituloFinanceiro;
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Autuado_Do_Processo_De_Auto_De_Infração_Possua_Restrição_Decisão_Judicial_Impede_Inscrição_Cobrança_Em_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComDataFinal(Today.AddYears(1))
                .ComDataInicio(Today.AddYears(-1))
                .ComRestricaoID(10)
                .ComSituacao(ESituacaoRestricao.ATIVO)
                .ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa)
                .Criar();
            processoAutoInfracao.ObterAutuado().Pessoa.Restricoes.Add(restricao);
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Um_Processo_De_Auto_De_Infração_Que_Possua_Julgamento_Ativo_Com_Termo_De_Confissão_Válido_Com_Pagamento_E_Sem_Parcelas_Vencidas_Deve_Retornar_Quebra_De_Regra()
        //{
        //    var processoAutoInfracao = ProcessoAutoInfracaoValido();
        //    processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo = null;
        //    processoAutoInfracao.ProcessoAIJulgamentoValido.TituloID = null;
        //    processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t =>
        //    {
        //        t.TotalParcelaPaga = 1;
        //        t.ParcelasAtivas.Where(p => !p.ParcelaEstaPaga).ToList().ForEach(p => p.DataVencimento = Today);
        //    });
        //    _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
        //    _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
        //    _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
        //    _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
        //    _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
        //    _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
        //   _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualAtiva(It.IsAny<DateTime>()));

        //    var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

        //    Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Termo_Inicial_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, MinValue, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Termo_Inicial_Não_Seja_Dia_Útil_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(false);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Termo_Inicial_Esteja_No_Intervalor_Da_Restirção_Do_Tipo_Interrompe_Prazo_Processual_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var dataTermoInicial = DataTermoInicialValida(processoAutoInfracao);
            var restricao = RestricaoBuilder
                .CriarUmaNovaRestricao()
                .ComTipoRestricao(ETipoRestricao.Interrompe_prazo_processual)
                .ComDataInicio(dataTermoInicial.AddDays(-10))
                .ComDataFinal(dataTermoInicial.AddDays(10))
                .ComSituacao(ESituacaoRestricao.FINALIZADO)
                .Criar();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>())).Returns(restricao);

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, dataTermoInicial, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Termo_Inicial_Seja_Menor_Que_A_Data_Da_Autuação_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(false);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, Today, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_De_Um_Julgamento_Com_Título_Financeiro_O_Título_Financeiro_Não_Deve_Possuir_Guias_Ativas_E_Nem_Boletos_Pendentes()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .ComBoletoID(157)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComNumeroDeParcela(1)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(Today.Year)
                .ComBoleto(boleto)
                .Criar();
            boleto.Guias.Add(guia);
            var tituloFinanceiro = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(159)
                .AdicionarGuia(guia)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .Criar();
            guia.Titulo = tituloFinanceiro;
            guia.TituloID = tituloFinanceiro.TituloID;
            processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo = tituloFinanceiro;
            var processoAutoInfracaoEmDividaAtiva = processoAutoInfracao;
            processoAutoInfracaoEmDividaAtiva.ConfissoesDeDivida.Clear();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoEmDividaAtiva);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.GuiasAtivas.Any());
            Assert.False(dividaAtiva.ProcessoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Guias.Any(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE));
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_De_Um_Processo_Com_Termo_De_Confissão_As_Parcelas_Do_Termo_Não_Devem_Possuir_Guias_Ativas_E_Nem_Boletos_Pendentes()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var processoAutoInfracaoEmDividaAtiva = processoAutoInfracao;
            processoAutoInfracaoEmDividaAtiva.ProcessoAIJulgamentoValido.Titulo = null;
            processoAutoInfracaoEmDividaAtiva.ProcessoAIJulgamentoValido.TituloID = null;
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoEmDividaAtiva);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.ProcessoAutoInfracao.ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto().ParcelasAtivas.Any(p => p.Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO)));
            Assert.False(dividaAtiva.ProcessoAutoInfracao.ObterUltimaConfissaoDeDividaAtivaValidaComPagamentoEComParcelasEmAberto().ParcelasAtivas.Any(p => p.Guias.Any(g => g.Boleto.SituacaoValorID == ESituacaoBoleto.PENDENTE)));
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_O_Processo_Administrativo_Deve_Ser_Recebido_Pelo_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            _receberProcessoAdministrativoService.Verify(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>()));
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Situação_Da_Dívida_Ativa_Deve_Ser_Gerado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.GERADO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Dívida_Ativa_Deve_Possuir_Histórico()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.Any());
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Situação_Do_Histórico_Deve_Ser_A_Situação_Da_Dívida_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Data_De_Recebimento_Da_Dívida_Ativa_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.DataRecebimento.Date);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Fase_Da_Dívida_Ativa_Deve_Ser_Administrativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EFaseDividaAtiva.Administrativa, dividaAtiva.FaseValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_O_Tipo_Do_Processo_Da_Dívida_Ativa_Deve_Ser_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoDividaAtiva.Auto_de_infração, dividaAtiva.TipoProcessoValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Dívida_Ativa_Deve_Possuir_Dívida_Ativa_AI_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaAI.ATIVA, dividaAtiva.DividaAtivaAI.SituacaoValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Data_Do_Termo_Inicial_Da_Dívida_Ativa_AI_Deve_Ser_A_Informada_Pelo_Usuário()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.DividaAtivaAI.DataTermoInicial, DataTermoInicialValida(processoAutoInfracao));
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Data_Da_Prescrição_Da_Dívida_Ativa_AI_Deve_Ser_A_Data_Do_Termo_Inicial_Da_Dívida_Ativa_AI_Acrescida_De_5_Anos()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(DataTermoInicialValida(processoAutoInfracao).CalcularPrazoPrescricional(), dividaAtiva.DividaAtivaAI.DataPrescricao);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Data_De_Início_De_Juros_Da_Dívida_Ativa_AI_Deve_Ser_A_Data_Do_Termo_Inicial_Da_Dívida_Ativa_AI_Acrescida_De_46_Dias()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.DividaAtivaAI.DataTermoInicial.AddDays(46), dividaAtiva.DividaAtivaAI.DataInicioJuros);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_Os_Campos_Da_Dívida_Ativa_AI_Devem_Corresponder_As_Informações_Do_Processo_De_Auto_De_Infração_E_Julgamento()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.Clear();
            var criterioCobranca = CriterioCobranca();
            var valorOriginal = decimal.Round(criterioCobranca.Valor ?? 0, 4);
            var valorAtualizadoMulta = decimal.Round(valorOriginal + _valorInpc, 4);
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(criterioCobranca);
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAutoInfracao.ProcessoAdministrativoID, dividaAtiva.ProcessoAdministrativoID);
            Assert.AreEqual(processoAutoInfracao.ProcessoAutoInfracaoID, dividaAtiva.ProcessoAutoInfracaoID);
            Assert.AreEqual(processoAutoInfracao.Endereco.Bairro, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Bairro);
            Assert.AreEqual(processoAutoInfracao.Endereco.CaixaPostal, dividaAtiva.DividaAtivaAI.EnderecoAutuado.CaixaPostal);
            Assert.AreEqual(processoAutoInfracao.Endereco.Cep, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Cep);
            Assert.AreEqual(processoAutoInfracao.Endereco.Complemento, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Complemento);
            Assert.AreEqual(processoAutoInfracao.Endereco.Logradouro, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Logradouro);
            Assert.AreEqual(processoAutoInfracao.Endereco.MunicipioID, dividaAtiva.DividaAtivaAI.EnderecoAutuado.MunicipioID);
            Assert.AreEqual(processoAutoInfracao.Endereco.Numero, dividaAtiva.DividaAtivaAI.EnderecoAutuado.Numero);
            Assert.AreEqual(processoAutoInfracao.DataAutuacao, dividaAtiva.DividaAtivaAI.DataAutuacao);
            Assert.AreEqual(processoAutoInfracao.TipoProcessoValorID, dividaAtiva.DividaAtivaAI.TipoProcessoValorID);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIInstanciaJulgadoraID, dividaAtiva.DividaAtivaAI.ProcessoAIInstanciaJulgadoraID);
            Assert.AreEqual(valorOriginal, dividaAtiva.DividaAtivaAI.ValorOriginal);
            Assert.AreEqual(valorAtualizadoMulta, dividaAtiva.DividaAtivaAI.ValorDevido);
            Assert.AreEqual(processoAutoInfracao.IrregularidadeFiscalizadaID, dividaAtiva.DividaAtivaAI.IrregularidadeFiscalizadaID);
            Assert.AreEqual(processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID, (ESituacaoPenalidade)dividaAtiva.DividaAtivaAI.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Dado_Gerar_Processo_De_Dívida_Ativa_Realizado_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Atualizada_Para_Dívida_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _processoAutoInfracaoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _feriadoRepository.Setup(_ => _.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(_valorInpc);
            _receberProcessoAdministrativoService.Setup(_ => _.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao.ProcessoAdministrativo);
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracao);
            _criterioCobrancaRepository.Setup(_ => _.ObterCriterioAtivoPorTipoEExercicio(It.IsAny<ETipoCriterioCobranca>(), It.IsAny<int>())).Returns(CriterioCobranca());
            _restricaoRepository.Setup(_ => _.ObterRestricaoInterrompePrazoProcessualFinalizada(It.IsAny<DateTime>()));

            var dividaAtiva = _service.Gerar(processoAutoInfracao.ProcessoAutoInfracaoID, DataTermoInicialValida(processoAutoInfracao), _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            _processoAutoInfracaoService.Verify(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>()));
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComControlePostagemID(159)
                .ComDataPostagem(Today.AddDays(-180))
                .ComDataRecebimento(Today.AddDays(-120))
                .ComNumeroAR(_numeroAR)
                .Criar();
            var processoAdmPostagem = ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComDataPublicacao(Today.AddDays(-120))
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Federal)
                .ComUltimoControlePostagem(controlePostagem)
                .AdicionarControlePostagem(controlePostagem)
                .Criar();
            var processoAIConfissaoDividaParcela1 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComValor(100)
                .ComDataVencimento(Today.AddMonths(-2))
                .ComValorPago(100)
                .ComDataPagamento(Today.AddMonths(-2))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDividaParcela2 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(2)
                .ComValor(100)
                .ComDataVencimento(Today.AddMonths(-1))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDividaParcela3 = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(3)
                .ComValor(100)
                .ComDataVencimento(Today.LastDayOfMonth())
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var processoAIConfissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComValor(300)
                .ComQuantidadeParcela(3)
                .ComTotalParcelaPaga(1)
                .AdicionarParcela(processoAIConfissaoDividaParcela1)
                .AdicionarParcela(processoAIConfissaoDividaParcela2)
                .AdicionarParcela(processoAIConfissaoDividaParcela3)
                .Criar();
            var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(1458)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Instância")
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAdmPostagem(processoAdmPostagem)
                .ComProcessoAIInstanciaJulgadora(processoAIInstanciaJulgadora)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("26155136211")
                .ComNome("Interessado")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("26155136211")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(65)
                .ComPessoa(pessoaFisica)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(157)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .AdicionarInteressado(interessado)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(159)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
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
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComDataAutuacao(controlePostagem.DataRecebimento.Value.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .ComJustificativa(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA.Descricao())
                .ComProcessoMotivoID(10)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Revel)
                .ComProcessoAIInstanciaJulgadora(processoAIInstanciaJulgadora)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .AdicionarConfissaoDivida(processoAIConfissaoDivida)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComEnderecoAutuado(enderecoAutuado)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
        }
        private DateTime DataTermoInicialValida(ProcessoAutoInfracao processoAutoInfracao)
        {
            return processoAutoInfracao.Julgamentos.Last().ObterDataRecebimentoAROuDataPublicacaoDiarioOficial().AddDays(61);
        }
        private CriterioCobranca CriterioCobranca()
        {
            return CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComValor(100)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .Criar();
        }
    }
}