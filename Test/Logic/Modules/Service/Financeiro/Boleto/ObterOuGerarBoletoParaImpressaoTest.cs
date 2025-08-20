namespace Test.Logic.Modules.Service.Financeiro.Boleto
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Services.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ObterOuGerarBoletoParaImpressaoTest
    {
        private readonly IBoletoService _service;
        private readonly Mock<IBoletoRepository> _repository;
        private readonly Mock<IFeriadoRepository> _feriadoRepository;
        private readonly Mock<ICaixaRepository> _caixaRepository;
        private readonly Mock<IINPCService> _inpcService;
        private readonly Mock<ITituloFinanceiroRepository> _tituloFinanceiroRepository;
        private readonly Mock<ICriterioCobrancaRepository> criterioRepository;
        private readonly UsuarioLogado _usuarioLogado;
        private decimal _porcentagemINPC => 15;
        private int _numeroParcela => 1;

        public ObterOuGerarBoletoParaImpressaoTest()
        {
            _repository = new Mock<IBoletoRepository>();
            _feriadoRepository = new Mock<IFeriadoRepository>();
            _caixaRepository = new Mock<ICaixaRepository>();
            _inpcService = new Mock<IINPCService>();
            _tituloFinanceiroRepository = new Mock<ITituloFinanceiroRepository>();
            criterioRepository = new Mock<ICriterioCobrancaRepository>();
            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Usuario Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };
            ConfigurarMock();

            _service = new BoletoService(_repository.Object, _caixaRepository.Object, _feriadoRepository.Object, _inpcService.Object, _tituloFinanceiroRepository.Object,criterioRepository.Object);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Título_Financeiro_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Obter_Ou_Gerar_Boleto_Para_Impressão()
        {
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>()));

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Título_Financeiro_Não_Possua_Guias_Ativas_Com_O_Número_Informado_Não_Deve_Permitir_Obter_Ou_Gerar_Boleto_Para_Impressão()
        {
            var titulo = TituloValido();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g => g.SituacaoValorID = ESituacaoGuia.CANCELADO);
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Esteja_Vencido_Não_Deve_Permitir_Obter_Ou_Gerar_Boleto_Para_Impressão()
        {
            var titulo = TituloValido();
            var boletoGuia = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComValor(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Sum(g => g.SaldoGuia))
                .ComDataVencimento(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento.AddDays(-1))
                .Criar();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g =>
            {
                g.Boleto = boletoGuia;
                g.BoletoID = boletoGuia.BoletoID;
            });
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Esteja_Com_A_Situação_Diferente_De_Pendente_Não_Deve_Permitir_Obter_Ou_Gerar_Boleto_Para_Impressão()
        {
            var titulo = TituloValido();
            var boletoGuia = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComValor(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Sum(g => g.SaldoGuia))
                .ComDataVencimento(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento)
                .ComSituacao(ESituacaoBoleto.CANCELADO)
                .Criar();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g =>
            {
                g.Boleto = boletoGuia;
                g.BoletoID = boletoGuia.BoletoID;
            });
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Valor_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Corresponda_Ao_Valor_Das_Guias_Não_Deve_Permitir_Obter_Ou_Gerar_Boleto_Para_Impressão()
        {
            var titulo = TituloValido();
            var tipoCriterio = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Registro_PJ)
                .ComDescricao(ETipoCriterioCobranca.Registro_PJ.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Registro_PJ)
                .ComSituacao(ESituacao.ATIVO)
                .ComQuantidadeDiasAVencer(15)
                .ComTipoCriterioCobranca(tipoCriterio)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(50)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComNumeroDeParcela(_numeroParcela)
                .ComDataVencimento(Today.AddDays(-30))
                .ComTitulo(titulo)
                .Criar();
            var boletoGuia = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComValor(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Sum(g => g.SaldoGuia))
                .ComDataVencimento(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .Criar();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g =>
            {
                g.Boleto = boletoGuia;
                g.BoletoID = boletoGuia.BoletoID;
            });
            titulo.Guias.Add(guia);
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Esteja_Vencido_O_BoletoID_Deve_Ser_O_BoletoID_Da_Guia_Informada()
        {
            var titulo = TituloValido();
            var boletoGuia = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComValor(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Sum(g => g.SaldoGuia))
                .ComDataVencimento(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                
                .Criar();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g =>
            {
                g.Boleto = boletoGuia;
                g.BoletoID = boletoGuia.BoletoID;
            });

            boletoGuia.Guias = titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList();
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().BoletoID, boleto.BoletoID);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Exista_O_Boleto_Deve_Ser_Gerado()
        {
            var titulo = TituloValido();
            var boletoID = titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Select(x => x.BoletoID).First();
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(boletoID, boleto.BoletoID);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Tenha_Sido_Gerado_A_Mensagem_Deve_Corresponder_A_Descrição_Do_TipoCriterioCobranca_Do_CriterioCobranca_Principal_Concatenando_Com_O_Campo_MensagemBoleto_Do_Titulo()
        {
            var titulo = TituloValido();
            titulo.TotalParcelas = 1;
            var boletoID = titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Select(x => x.BoletoID).First();
            var mensagemBoleto = $"<br>{titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First(g => g.EhGuiaPrincipal).CriterioCobranca.TipoCriterioCobranca.Descricao}{(string.IsNullOrWhiteSpace(titulo.MensagemBoleto) ? string.Empty : $" - {titulo.MensagemBoleto}")}";
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(boletoID, boleto.BoletoID);
            Assert.AreEqual(mensagemBoleto, boleto.Mensagem);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Que_Seja_De_Parcelamento_Em_Que_O_Boleto_Tenha_Sido_Gerado_A_Mensagem_Deve_Corresponder_A_Descrição_Do_TipoCriterioCobranca_Do_CriterioCobranca_Principal_Concatenando_Com_O_Campo_MensagemBoleto_Com_Número_Da_Parcela_Do_Titulo()
        {
            var titulo = TituloValido();
            var boletoID = titulo.ObterGuiasAtivasPorParcela(_numeroParcela).Select(x => x.BoletoID).First();
            var parcela = titulo.EhParcelamento ? $" - Parcela {titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First(g => g.EhGuiaPrincipal).NumeroParcela}/{titulo.TotalParcelas}" : string.Empty;
            var mensagemBoleto = $"<br>{titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First(g => g.EhGuiaPrincipal).CriterioCobranca.TipoCriterioCobranca.Descricao}{(string.IsNullOrWhiteSpace(titulo.MensagemBoleto) ? string.Empty : $" - {titulo.MensagemBoleto}")}{parcela}";
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreNotEqual(boletoID, boleto.BoletoID);
            Assert.AreEqual(mensagemBoleto, boleto.Mensagem);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Exista_E_A_Parcela_Esteja_Vencida_O_Boleto_Deve_Ser_Gerado_Com_Inpc()
        {
            var titulo = TituloValido();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g => g.DataVencimento = g.DataVencimento.AddDays(-1));
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().CriterioCobranca.QuantidadeDiasAVencer));

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.True(boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Any(g => g.EhINPC));
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Exista_E_A_Parcela_Esteja_Vencida_O_Valor_Do_Título_Deve_Ser_A_Soma_Do_Saldo_Das_Guias_Ativas()
        {
            var titulo = TituloValido();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g => g.DataVencimento = g.DataVencimento.AddDays(-1));
            var saldoAnterior = titulo.Saldo;
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(Today.AddDays(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().CriterioCobranca.QuantidadeDiasAVencer));

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);
            var novoSaldo = saldoAnterior + boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).Where(g => g.EhINPC).Sum(g => g.Valor);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(novoSaldo, boleto.GuiasComSituacao(ESituacaoGuia.ATIVO).First().Titulo.Saldo);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Exista_E_A_Parcela_Esteja_Vencida_O_Campo_DataVencimento_Do_Boleto_Deve_Ser_Hoje_Mais_Dias_À_Vencer_Do_Critério()
        {
            var titulo = TituloValido();
            titulo.ObterGuiasAtivasPorParcela(_numeroParcela).ToList().ForEach(g => g.DataVencimento = g.DataVencimento.AddDays(-1));
            var dataVencimento = Today.AddDays(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().CriterioCobranca.QuantidadeDiasAVencer);
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(dataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(boleto.DataVencimento, dataVencimento);
        }

        [Test]
        public void Dada_Uma_Impressão_De_Boleto_Em_Que_O_Boleto_Das_Guias_Ativas_Do_Número_Informado_Não_Exista_E_A_Parcela_Não_Esteja_Vencida_O_Campo_DataVencimento_Do_Boleto_Deve_Ser_A_Data_De_Vencimento_Das_Guias()
        {
            var titulo = TituloValido();
            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(0, Compare(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento, boleto.DataVencimento));
        }
        
        [Test]
        public void Ao_Gerar_Um_Boleto_Em_Que_O_As_Guias_Ativas_Do_Número_Informado_Possua_Guias_Com_Grupo_Particionamento_Distintos_Deve_Retornar_Quebra_De_Regra()
        {
            var titulo = TituloValido();
            var guia1 =     TituloValido().GuiasAtivas.First(x => x.NumeroParcela == _numeroParcela); 
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(3)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(20)
                .ComCriterioCobranca(guia1.CriterioCobranca)
                .ComExercicio(guia1.Exercicio)
                .ComNumeroDeParcela(1)
                .ComNaturezaFinanceira(NaturezaFinanceiraBuilder
                    .CriarUmaNovaNaturezaFinanceira()
                    .ComNaturezaFinanceiraID(2)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComNaturezaFinanceira(ENaturezaFinanceiraValor.Receita)
                    .ComGrupoParticionamento(GrupoParticionamentoBuilder
                        .CriarUmNovoGrupoParticionamento()
                        .ComNome("Grupo Particionamento 2")
                        .ComGrupoParticionamentoID(2)
                        .Criar())
                    .Criar())
                .ComDataVencimento(guia1.DataVencimento)
                .ComTitulo(titulo)
                .Criar();
            titulo.Guias.Add(guia);

            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.False(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(0, Compare(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento, boleto.DataVencimento));
        }
        
        [Test]
        public void Ao_Gerar_Um_Boleto_Em_Que_O_As_Guias_Ativas_Do_Número_Informado_Possua_Guias_Com_Mesmo_Grupo_Particionamento_Deve_Retornar_Sucesso()
        {
            var titulo = TituloValido();
            var guia1 = TituloValido().GuiasAtivas.First(x => x.NumeroParcela == _numeroParcela);
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(3)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(20)
                .ComCriterioCobranca(guia1.CriterioCobranca)
                .ComExercicio(guia1.Exercicio)
                .ComNumeroDeParcela(1)
                .ComNaturezaFinanceira(guia1.NaturezaFinanceira)
                .ComDataVencimento(guia1.DataVencimento)
                .ComTitulo(titulo)
                .Criar();
            titulo.Guias.Add(guia);

            _tituloFinanceiroRepository.Setup(_ => _.ObterPorID(It.IsAny<object[]>())).Returns(titulo);
            _feriadoRepository.Setup(_ => _.ObterDiaUtilMaisProximo(It.IsAny<DateTime>())).Returns(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento);

            var boleto = _service.ObterOuGerarBoletoParaImpressao(1, _numeroParcela, _usuarioLogado);

            Assert.True(boleto.EhValido, boleto.ObterMensagensPorExtenso());
            Assert.AreEqual(0, Compare(titulo.ObterGuiasAtivasPorParcela(_numeroParcela).First().DataVencimento, boleto.DataVencimento));
        }
        
        private Titulo TituloValido()
        {
            var dataVencimento = Today.AddDays(30);
            var valor = 300;

            var unidadeFederativa = UnidadeFederativaBuilder
                .CriarUmaNovaUnidadeFederativa()
                .ComConselhoRegionalID(EConselhoRegional.CREA___MS)
                .ComUf(EUF.MS.Descricao())
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipio = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComNome("Municipio")
                .ComMunicipioID(1)
                .ComUnidadeFederativa(unidadeFederativa)
                .Criar();
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCaixaPostal("123")
                .ComCep("12345789")
                .ComEnderecoID(1)
                .ComLogradouro("Logradouro")
                .ComMunicipio(municipio)
                .ComNumero("123")
                .ComPaisID(1)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .AdicionarEndereco(endereco)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(1)
                .ComMensagemBoleto("Mensagem Boleto")
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoTitulo(ETipoTitulo.À_Receber)
                .ComDataVencimento(dataVencimento)
                .ComSaldo(valor)
                .ComValor(valor)
                .ComPessoa(pessoa)
                .ComTotalDeParcelas(2)
                .Criar();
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
            var tipoCriterioINPC = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.INPC_PJ)
                .ComDescricao(ETipoCriterioCobranca.INPC_PJ.Descricao())
                .Criar();
            var criterioINPC = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.INPC_PJ)
                .ComTipoCriterioCobranca(tipoCriterioINPC)
                .Criar();
            var acrescimoDecrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComCriterio(criterioINPC)
                .ComAcrescimoDecrescimoID(1)
                .ComDataFim(Today.AddDays(100))
                .ComDataInicio(Today.AddDays(-10))
                .ComPorcentagem(_porcentagemINPC)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            var tipoCriterio = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Registro_PJ)
                .ComDescricao(ETipoCriterioCobranca.Registro_PJ.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(1)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Registro_PJ)
                .ComSituacao(ESituacao.ATIVO)
                .AdicionarAcrescimoDecrescimo(acrescimoDecrescimoINPC)
                .ComQuantidadeDiasAVencer(15)
                .ComTipoCriterioCobranca(tipoCriterio)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valor / 2)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComNumeroDeParcela(1)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComDataVencimento(dataVencimento.AddDays(-30))
                .ComTitulo(titulo)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(1)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(valor / 2)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComNumeroDeParcela(2)
                .ComDataVencimento(dataVencimento.AddDays(30))
                .ComTitulo(titulo)
                .Criar();
            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);
            return titulo;
        }
        private void ConfigurarMock()
        {
            var convenio = ContaBancariaConvenioBuilder
                .CriarUmNovoConvenio()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .ComContacaGrupoParticionamento(GrupoParticionamentoBuilder.CriarUmNovoGrupoParticionamento()
                    .ComGrupoParticionamentoID(1)
                    .ComNome("Test")
                    .Criar()).Criar();

            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComContacaBancariaID(1)
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .ComCarteiraCobranca(ECarteiraCobranca.RG)
                .ComBanco(BancoBuilder.CriarUmNovoBanco().ComEBanco(EBanco.CAIXA_ECONOMICA_FEDERAL).Criar())
                .AdicionarConvenio(convenio)
                .Criar();

            convenio.ContaBancaria = contaBancaria;

            var caixa = CaixaBuilder
                .CriarUmNovoCaixa()
                .ComContaBancaria(contaBancaria)
                .Criar();

            _repository.Setup(_ => _.Atualizar(It.IsAny<global::Domain.Logic.Entities.Financeiro.Boleto.Boleto>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<global::Domain.Logic.Entities.Financeiro.Boleto.Boleto>())).Returns(true);
            _repository.Setup(_ => _.RetornaSequenciaNossoNumero()).Returns(999999);
            _caixaRepository.Setup(_ => _.ObterCaixaAtivoBoleto()).Returns(caixa);
            _inpcService.Setup(_ => _.CalcularINPC(It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<decimal>())).Returns(10);
        }
    }
}