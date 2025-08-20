namespace Test.Logic.Modules.Service.Financeiro.DividaAtiva.Executiva
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Judicial;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalTest
    {
        private readonly IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService _service;
        private readonly Mock<IDividaAtivaCobrancaExecucaoFiscalRepository> _repository;
        private readonly Mock<IDividaAtivaMemoriaCalculoService> _dividaAtivaMemoriaCalculoService;
        private readonly Mock<IBoletoService> _boletoService;
        private readonly Mock<ICriterioCobrancaRepository> criterioCobrancaRepository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 3 };

        public Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalTest()
        {
            _repository = new Mock<IDividaAtivaCobrancaExecucaoFiscalRepository>();
            _repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>())).Returns(true);
            _dividaAtivaMemoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _boletoService = new Mock<IBoletoService>();
            _service = new Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService(_repository.Object, _boletoService.Object, _dividaAtivaMemoriaCalculoService.Object,criterioCobrancaRepository.Object);
        }

        [Test]
        public void Ao_Gerar_Boleto_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var id = 0;
            var boletoID = 1;
            var dataVencimento = Today;


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var dividaExecutiva = _service.Gerar2Via(id, boletoID, dataVencimento, _usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_Não_Esta_Execucao_Fiscal_Retornar_Quebra_De_Regra()
        {
            var id = 5;
            var boletoID = 1;
            var dataVencimento = Today;

            var dividaBD = ObterDivida();

            dividaBD.SituacaoValorID = ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = _service.Gerar2Via(id, boletoID, dataVencimento, _usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_A_Dívida_Não_Esta_Com_A_Situação_Do_Pagamento_Em_Pagamento_Retornar_Quebra_De_Regra()
        {
            var id = 5;
            var boletoID = 1;
            var dataVencimento = Today;

            var dividaBD = ObterDivida();

            dividaBD.DividaAtivaCobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PAGO_EM_JUÍZO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = _service.Gerar2Via(id, boletoID, dataVencimento, _usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Boleto_E_O_Boleto_Não_Pertencer_A_Dívida_Retornar_Quebra_De_Regra()
        {
            var id = 5;
            var boletoID = 5;
            var dataVencimento = Today;

            var dividaBD = ObterDivida();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(dividaBD);

            var dividaExecutiva = _service.Gerar2Via(id, boletoID, dataVencimento, _usuarioLogado);

            Assert.False(dividaExecutiva.EhValido, dividaExecutiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_Não_For_Possível_Gerar_Memoria_De_Calculo_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDivida());
            var memoria = MemoriaTeste();
            memoria.AdicionarQuebraDeRegra("Teste");
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(memoria);

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Critério_Cobranca_Não_Possuir_Acrescimo_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = ObterDivida();
            dividaBd.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Guias.First().CriterioCobranca.AcrescimosDecrescimos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Acrescimo_Não_Possuir_Natureza_Financeira_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = ObterDivida();
            dividaBd.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Guias.First().CriterioCobranca.AcrescimosDecrescimos.First().NaturezaFinanceira = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Acrescimo_Não_Possuir_Critério_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = ObterDivida();
            dividaBd.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.Guias.First().CriterioCobranca.AcrescimosDecrescimos.First().Criterio = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_Não_For_Possível_Gerar_O_Novo_Boleto_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new global::Domain.Logic.Entities.Financeiro.Boleto.Boleto { EhValido = false });

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_As_Guias_Do_Boleto_Anterior_Devem_Estar_Substituidas()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Boleto_Anterior_Deve_Estar_Substituido()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.SUBSTITUÍDO, dividaAtiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().Boleto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Novo_Boleto_Deve_Estar_Com_A_Situação_Pendente()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());


            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE, dividaAtiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.Titulo.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).First().BoletoSubstituto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Pagamento_Deve_Possuir_Uma_Memoria_De_Calculo()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.MemoriasDeCalculos.Any());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Pagamento_Deve_Possuir_Uma_Memoria_De_Calculo_Com_Novo_Boleto()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ObterDivida());
            _dividaAtivaMemoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar2Via(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DividaAtivaCobranca.ControlePagamentoValido.Pagamento.MemoriasDeCalculos.Any(b => b.Boleto != null));
        }

        private Boleto BoletoTeste()
        {
            return BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(500)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(15))
                .AdicionarGuia(GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)               
                .ComSituacao(ESituacaoGuia.ATIVO)               
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
               
                .Criar())
                .AdicionarGuia(
            GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)               
                .ComSituacao(ESituacaoGuia.ATIVO)               
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)            
                .Criar())
                .Criar();
        }
        private DividaAtivaMemoriaCalculo MemoriaTeste()
        {
            var acrescimoJurosMora2Via = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(145)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                .Criar();
            var juros = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComValor(15)
                .ComAcrescimoDecrescimo(acrescimoJurosMora2Via)
                .Criar();
            var acrescimoINPC = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimoID(145)
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .Criar();
            var inpc = DividaAtivaMemoriaCalculoAcrescimoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculoAcrescimo()
                .ComValor(35)
                .ComAcrescimoDecrescimo(acrescimoINPC)
                .Criar();
            return DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComCalculo("Teste")
                .ComUsuarioCadastroID(5)
                .ComValorOriginal(150)
                .ComValorAtualizado(200)
                .AdicionarAcrescimo(juros)
                .AdicionarAcrescimo(inpc)
                .ComDataCadastro(Now)
                .Criar();
        }
        private DividaAtivaCobrancaExecucaoFiscal ObterDivida()
        {
            var enderecoCorrespondencia = EnderecoBuilder
               .CriarUmNovoEndereco()
               .ComEnderecoID(1)
               .ComPessoaID(1)
               .ComBairro("Bairro")
               .ComCaixaPostal("123456")
               .ComCep("79072246")
               .ComLogradouro("Logradouro")
               .ComNumero("123456")
               .ComSituacao(ESituacaoEndereco.ATIVO)
               .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
               .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(1456)
                .ComNome("Nome")
                .ComCpfCnpj("02530351120")
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao("Tipo Critério Cobrança")
                .ComTipoPessoa(ETipoPessoa.FÍSICA)
                .PodendoGerarSegundaViaBoleto()
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(200)
                .ComSaldo(200)
                .ComDataVencimento(Today.AddDays(-10))
                .ComPessoa(pessoa)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var natureza = NaturezaFinanceiraBuilder
                .CriarUmaNovaNaturezaFinanceira()
                .ComNaturezaFinanceiraID(15)
                .ComCreditoPlanoContasContabilID(45)
                .ComDebitoPlanoContasContabilID(45)
                .Criar();
            var criterioAcrescimo = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComAnoReferencia(Today.Year)
                .ComNaturezaFinanceira(natureza)
                .ComCriterioCobrancaID(89)
                .Criar();
            var acrescimoJuros = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Juros_Mora_2ª_Via)
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var acrescimoInpc = AcrescimoDecrescimoBuilder
                .CriarUmNovoAcrescimoDecrescimo()
                .ComAcrescimoDecrescimo(EAcrescimoDecrescimo.Recalculo_INPC)
                .ComCriterio(criterioAcrescimo)
                .ComNaturezaFinanceira(natureza)
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComTipoCriterioCobranca(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Executiva_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComCriterioCobrancaID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComQuantidadeDiasAVencer(10)
                .ComQuantidadeMaximaParcelamento(10)
                .AdicionarAcrescimoDecrescimo(acrescimoInpc)
                .AdicionarAcrescimoDecrescimo(acrescimoJuros)
                .ComValor(100)
                .Criar();
            acrescimoJuros.CriterioCobranca = criterioCobranca;
            acrescimoJuros.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            acrescimoInpc.CriterioCobranca = criterioCobranca;
            acrescimoInpc.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
            var pagadorPessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComNome("Pessoa")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .ComCpfCnpj("99999999999")
                .ComPessoaID(1)
                .AdicionarEndereco(enderecoCorrespondencia)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1)
                .ComPagadorPessoa(pagadorPessoa)
                .ComValor(200)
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
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComDataVencimento(Today.AddDays(-10))
                .ComValor(100)
                .ComTitulo(titulo)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComNaturezaFinanceira(naturezaFinanceira)
                .ComNumeroDeParcela(1)
                .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                .ComCreditoPlanoContasContabilID(contaCredito)
                .ComDebitoPlanoContasContabilID(contaDebito)
                .Criar();
            boleto.Guias.Add(guia);
            boleto.Guias.Add(guia2);
            titulo.Guias.Add(guia);
            titulo.Guias.Add(guia2);

            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(5)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoa(pessoa)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComNome(pessoa.Nome)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            interessado.ProcessoAdministrativo = processoAdministrativo;
            interessado.ProcessoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComCertidaoDividaAtiva(cda)
                .ComValor(100)
                .Criar();
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComUsuarioCadastroID(1)
                .ComTitulo(titulo)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            cobranca.ControlePagamentoValido = controlePagamento;
            cobranca.DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;


            return DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("2020.656565.9888")
                .ComOrgaoJulgador(new OrgaoJulgador("1ª Vara Federal", 5))
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDividaAtivaCobrancaExecucaoFiscalID(5)
                .ComDividaAtivaCobranca(cobranca)
                .ComSituacaoValorID(ESituacaoDividaAtivaExecutiva.EXECUÇÃO_FISCAL)
                .Criar();

        }
    }
}