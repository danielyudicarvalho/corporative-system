namespace Test.Logic.Modules.Service.Financeiro.DividaAtiva.TermoConfissao
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.DividaAtiva.MemoriaCalculo;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class Gerar2ViaBoletoDividaAtivaTermoConfissaoTest : BaseServiceTest
    {
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> _repository;
        private readonly Mock<IDividaAtivaMemoriaCalculoService> _memoriaCalculoService;
        private readonly Mock<IBoletoService> _boletoService;
        private readonly IGerar2ViaBoletoDividaAtivaTermoConfissaoService _service;

        public Gerar2ViaBoletoDividaAtivaTermoConfissaoTest()
        {
            var criterioCobrancaRepository = new Mock<ICriterioCobrancaRepository>();
            _memoriaCalculoService = new Mock<IDividaAtivaMemoriaCalculoService>();
            _boletoService = new Mock<IBoletoService>();
            _repository = new Mock<IDividaAtivaTermoConfissaoRepository>();

            _repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);
            
            _service = new Gerar2ViaBoletoDividaAtivaTermoConfissaoService(_repository.Object, _memoriaCalculoService.Object,_boletoService.Object,criterioCobrancaRepository.Object);
        }

        [Test]
        public void Ao_Gerar_2_Via_E_Não_Encontrar_O_Termo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var termo = _service.Gerar(1, 1, Today, _usuarioLogado);

            Assert.False(termo.EhValido,termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_E_O_Termo_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 1, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_E_Não_Existir_Parcela_Ativa_Com_Numero_Informado_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 100, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_E_A_Parcela_Não_Estiver_Vencida_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.First().DataVencimento = Today;


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 1, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_E_A_Parcela_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.First().DataPagamento = Today;
            termoBD.Parcelas.First().ValorPago = 250;


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 1, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2_Via_E_A_Parcela_E_O_Boleto_Não_Estiver_Vencido_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.First().Boleto.DataVencimento = Today;


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 1, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2_Via_E_A_Parcela_Anterior_Nao_Estiver_Quite_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.Add(DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(2)
                .ComValor(250)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComDataVencimento(DateTime.Today.AddDays(-30))
                .Criar());

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = _service.Gerar(1, 2, Today, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_Não_For_Possível_Gerar_Memoria_De_Calculo_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(TermoValido());
            var memoria = MemoriaTeste();
            memoria.AdicionarQuebraDeRegra("Teste");
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(memoria);

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Critério_Cobranca_Não_Possuir_Acrescimo_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = TermoValido();
            dividaBd.Parcelas.First().Guias.First().CriterioCobranca.AcrescimosDecrescimos.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Acrescimo_Não_Possuir_Natureza_Financeira_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = TermoValido();
            dividaBd.Parcelas.First().Guias.First().CriterioCobranca.AcrescimosDecrescimos.First().NaturezaFinanceira = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_E_O_Acrescimo_Não_Possuir_Critério_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            var dividaBd = TermoValido();
            dividaBd.Parcelas.First().Guias.First().CriterioCobranca.AcrescimosDecrescimos.First().Criterio = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaBd);
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Segunda_Via_Do_Boleto_E_Não_For_Possível_Gerar_O_Novo_Boleto_Retornar_Quebra_De_Regra()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new global::Domain.Logic.Entities.Financeiro.Boleto.Boleto { EhValido = false });

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoImpressaoManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_As_Guias_Do_Boleto_Anterior_Devem_Estar_Substituidas()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao( It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Parcelas.First(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA).Boleto.GuiasComSituacao(ESituacaoGuia.SUBSTITUIDO).Any());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_A_Parcela_Anterior_Deve_Estar_Substituida()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido);
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA, dividaAtiva.Parcelas.First().SituacaoValorID);
        }



        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Boleto_Anterior_Deve_Estar_Substituido()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido);
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.SUBSTITUÍDO, dividaAtiva.Parcelas.First(x=>x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA).Boleto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_Segunda_Via_Do_Boleto_O_Novo_Boleto_Deve_Estar_Com_A_Situação_Pendente()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());


            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoBoleto.PENDENTE, dividaAtiva.Parcelas.First(x=>x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA).ParcelasSubstitutas.First().Boleto.SituacaoValorID);
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Pagamento_Deve_Possuir_Uma_Memoria_De_Calculo()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Pagamentos.First().MemoriasDeCalculos.Any());
        }

        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Pagamento_Deve_Possuir_Uma_Memoria_De_Calculo_Com_Novo_Boleto()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Pagamentos.First().MemoriasDeCalculos.Any(b => b.Boleto != null));
        }


        [Test]
        public void Ao_Gerar_2ª_Via_Do_Boleto_O_Campo_Valor_Deve_Corresponder_Ao_Da_Parcela_Substituida()
        {
            var dataVencimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            _memoriaCalculoService.Setup(x => x.GerarMemoriaCalculoPara2Via(It.IsAny<decimal>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(MemoriaTeste());
            _boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<List<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = _service.Gerar(1, 1, dataVencimento, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.Parcelas.First(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA).Valor, dividaAtiva.Parcelas.First(x => x.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.SUBSTITUÍDA).ParcelasSubstitutas.First().Valor);
        }

        private global::Domain.Logic.Entities.Financeiro.Boleto.Boleto BoletoTeste()
        {

            return BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(500)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComDataVencimento(Today.AddDays(30))
                    .ComValor(500)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComNumeroDeParcela(1)
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .Criar())
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(15))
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


        private DividaAtivaTermoConfissao TermoValido()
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
                .ComDataVencimento(Today.AddDays(-30))
                .ComValor(150)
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
                .ComDataVencimento(Today.AddDays(-30))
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

            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
               

            var termo = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComDividaAtivaTermoConfissaoID(1)
                .ComPessoaInteressado(pessoa)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                    .ComNumero(1)
                    .ComValor(250)
                    .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                    .ComDataVencimento(DateTime.Today.AddDays(-30))
                    .ComBoleto(boleto)
                    .Criar())
                .Criar();

            termo.Pagamentos.Add(pagamento);


            return termo;
        }
    }
}
