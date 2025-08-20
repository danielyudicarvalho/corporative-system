namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Cobranca.Protesto
{
    using Test.Logic.Builders.Processo.Administrativo;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InformarCartorioEDataProtestoDividaAtivaAdmServiceTest
    {
        private readonly IProtestoDividaAtivaAdmService _service;
        private readonly Mock<IDividaAtivaRepository> _repository;
        private readonly Mock<IArquivarDesarquivarProcessoAdministrativoService> arquivarDesarquivarProcessoAdmService;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_DÍVIDA_ATIVA, PessoaID = 36 } } };
        private readonly DateTime _dataProtesto = Today;
        private readonly int _cartorioID = 1;

        public InformarCartorioEDataProtestoDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();
            var dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            arquivarDesarquivarProcessoAdmService = new Mock<IArquivarDesarquivarProcessoAdministrativoService>();
            arquivarDesarquivarProcessoAdmService
                .Setup(x => x.Arquivar(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()))
                .Returns(ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo().Criar());

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new ProtestoDividaAtivaAdmService(_repository.Object, dividaAtivaMemoriaCalculoService.Object,arquivarDesarquivarProcessoAdmService.Object);
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Situação_Não_For_AGUARDANDO_DATA_DO_PROTESTO_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_Possua_DATA_DO_Pagamento_Em_Cartorio_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataPagamentoCartorio = Today;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Esteja_Em_Pagamento_Com_Boleto_Não_Vencido_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(10))
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .ComDividaAtivaCobrancaPagamentoID(15742)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComCobranca(dividaAtiva.DividaAtivaCobrancaValida)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            dividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido = controlePagamento;
            dividaAtiva.DividaAtivaCobrancaValida.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Protesto_MinValue_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, MinValue, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Protesto_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, Today.AddDays(1), _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_A_Data_Do_Protesto_Seja_Menor_Que_A_Data_Do_Envio_Do_Protesto_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();
            var dataEnvio = dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataEnvioProtesto.Value;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, dataEnvio.AddDays(-1), _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Cartorio_Não_Foi_Informado_Não_Deve_Permitir_Informar_Data_Protesto()
        {
            var dividaAtiva = DividaAtivaValida();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Informado_Data_Protesto_Realizado_O_Campo_SituaçãoValorID_Do_Processo_De_Dívida_Ativa_Deve_Ser_EM_PROTESTO()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.EM_PROTESTO, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Informado_Data_Protesto_Realizado_A_Última_Cobrança_Válida_Do_Processo_De_Dívida_Ativa_Deve_Ser_De_Protesto_E_As_Informações_De_Protesto_Devem_Ser_Validas()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto.HasValue);
            Assert.AreEqual(_dataProtesto, dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.DataProtesto);
        }

        [Test]
        public void Dado_Informado_Data_Protesto_Realizado_A_Ação_Do_Último_Histórico_Do_Processo_De_Dívida_Ativa_Deve_Ser_Protestado_E_A_Situação_Deve_Corresponder_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtiva = DividaAtivaValida();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.InformarCartorioEDataProtesto(1, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtiva.Protestado, dividaAtiva.Historicos.Last().AcaoValorID);
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        private DividaAtiva DividaAtivaValida()
        {
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComDataEmissao(Today.AddDays(-2))
                .ComDataEnvioProtesto(Today.AddDays(-1))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_DATA_DO_PROTESTO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
        }
    }
}