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
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Financeiro;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class GerarBoletoIndependenteDaParcelaAnteriorDividaAtivaTermoConfissaoTest : BaseServiceTest
    {
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> repository;
        private readonly Mock<IBoletoService> boletoService;
        private readonly IGerarBoletoDividaAtivaTermoConfissaoService service;

        public GerarBoletoIndependenteDaParcelaAnteriorDividaAtivaTermoConfissaoTest()
        {
            boletoService = new Mock<IBoletoService>();
            repository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            repository.Setup(x => x.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);
            service = new GerarBoletoDividaAtivaTermoConfissaoService(repository.Object,boletoService.Object);
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_Não_Encontrar_O_Termo_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.False(termo.EhValido,termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_O_Termo_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_Não_Existir_Parcela_Ativa_Com_Numero_Informado_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 5,  _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_A_Parcela_Estiver_Vencida_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.First(x=>x.Numero == 2).DataVencimento = Today.AddDays(-1);


            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_A_Parcela_Estiver_Paga_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 1, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_A_Parcela_Ja_Possuir_Um_Boleto_Retornar_Quebra_De_Regra()
        {
            var termoBD = TermoValido();
            termoBD.Parcelas.First(x => x.Numero == 2).BoletoID = BoletoTeste().BoletoID;
            termoBD.Parcelas.First(x => x.Numero == 2).Boleto = BoletoTeste();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.False(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_Não_For_Possível_Gerar_O_Novo_Boleto_Retornar_Quebra_De_Regra()
        {
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            
            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(new Boleto { EhValido = false });

            var dividaAtiva = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Bolet_Independente_Da_Parcela_Anterior_Que_Satisfaca_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            
            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());
            
            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(),  It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = service.GerarIndependenteDaParcelaAnterior(1, 2,  _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_E_A_Parcela_Anterior_Nao_Estiver_Paga_Retornar_Sucesso()
        {
            var termoBD = TermoValido();

            repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(termoBD);

            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var termo = service.GerarIndependenteDaParcelaAnterior(1, 3, _usuarioLogado);

            Assert.True(termo.EhValido, termo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Um_Boleto_Independente_Da_Parcela_Anterior_A_Parcela_Informada_Deve_Possuir_Um_Novo_Boleto()
        {

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());

            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Parcelas.First(x=>x.Numero == 2).Boleto != null);
        }

        [Test]
        public void Ao_Gerar_Um_Do_Boleto_Independente_Da_Parcela_Anterior_A_Parcela_Informada_Deve_Ter_A_Data_De_Atulizacao_Igual_A_Atual()
        {

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());

            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, dividaAtiva.Parcelas.First(x => x.Numero == 2).DataAtualizacao.Value.Date);
        }


        [Test]
        public void Ao_Gerar_Um_Do_Boleto_Independente_Da_Parcela_Anterior_A_Parcela_Informada_Deve_Ter_O_Usuario_De_Atulizacao_Igual_Ao_Logado()
        {

            repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(TermoValido());

            boletoService.Setup(x => x.GerarBoletoBloqueandoSegundaViaManutencao(It.IsAny<IEnumerable<Guia>>(), It.IsAny<Pessoa>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(BoletoTeste());

            var dividaAtiva = service.GerarIndependenteDaParcelaAnterior(1, 2, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.Parcelas.First(x => x.Numero == 2).UsuarioAtualizacaoID);
        }



        private Boleto BoletoTeste()
        {

            return BoletoBuilder.CriarUmNovoBoleto()
                .ComValor(500)
                .AdicionarGuia(GuiaBuilder
                    .CriarUmaGuia()
                    .ComDataVencimento(Today.AddDays(30))
                    .ComValor(500)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComNumeroDeParcela(2)
                    .ComFormaPagamento(EFormaPagamento.Boleto_Bancário)
                    .Criar())
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(15))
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
                    .ComDataPagamento(Now)
                    .ComSituacaoBaixa(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                    .ComValorPago(200)
                    .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                    .ComDataVencimento(Today.AddDays(-30))
                    .Criar())

                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                    .ComNumero(2)
                    .ComValor(250)
                    .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                    .ComDataVencimento(Today.AddDays(30))
                    .AdicionarGuia(GuiaBuilder
                        .CriarUmaGuia()
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComValor(250)
                        .ComNumeroDeParcela(2)
                        .ComDataVencimento(Today.AddDays(30))
                        .Criar())
                    .Criar())

                .AdicionarParcela(DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                    .ComNumero(3)
                    .ComValor(250)
                    .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                    .ComDataVencimento(Today.AddDays(60))
                    .AdicionarGuia(GuiaBuilder
                        .CriarUmaGuia()
                        .ComSituacao(ESituacaoGuia.ATIVO)
                        .ComValor(250)
                        .ComNumeroDeParcela(3)
                        .ComDataVencimento(Today.AddDays(60))
                        .Criar())
                    .Criar())

                .Criar();

            termo.Pagamentos.Add(pagamento);


            return termo;
        }
    }
}
