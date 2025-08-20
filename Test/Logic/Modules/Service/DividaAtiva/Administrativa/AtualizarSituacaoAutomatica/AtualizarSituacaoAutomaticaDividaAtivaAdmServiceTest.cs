namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.AtualizarSituacaoAutomatica
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.Administrativa;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class AtualizarSituacaoAutomaticaDividaAtivaAdmServiceTest
    {
        private readonly IAtualizarSituacaoDividaAtivaAdmService _service;
        private readonly Mock<IDividaAtivaRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36, PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO, PessoaID = 36 } } };

        public AtualizarSituacaoAutomaticaDividaAtivaAdmServiceTest()
        {
            _repository = new Mock<IDividaAtivaRepository>();

            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtiva>())).Returns(true);

            _service = new AtualizarSituacaoDividaAtivaAdmService(_repository.Object);
        }


        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Aguardando_Assinatura_Termo_Inscricao_Com_Documento_Sem_Assinatura_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                .ComTemoInscricao(DividaAtivaTermoInscricaoBuilder
                    .CriarNovoTermo()
                    .ComDataEmissao(Now.AddDays(-5))
                    .ComDividaAtivaTermoInscricaoID(15742)
                    .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(15963)
                        .ComTitulo("Titulo")
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .Criar())
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Ao_Atualizar_A_Divida_Ativa_Que_Esteja_Com_Situação_Aguardando_Assinatura_Termo_Inscricao_Com_Documento_Assinado_A_Nova_Situação_Da_Dívida_Ativa_Não_Deve_Termo_De_Inscricao_Gerado()
        {

            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Termo_de_Inscrição)
                .ComTemoInscricao(DividaAtivaTermoInscricaoBuilder
                    .CriarNovoTermo()
                    .ComDataEmissao(Now.AddDays(-5))
                    .ComDividaAtivaTermoInscricaoID(15742)
                    .ComProcessoAdmDocumento(ProcessoAdmDocumentoBuilder
                        .CriarUmNovoProcessoAdmDocumento()
                        .ComProcessoAdmDocumentoID(15963)
                        .ComTitulo("Titulo")
                        .ComDataAssinatura(Now)
                        .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                        .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                            .CriarUmNovoProcessoAdmControleAssinatura()
                            .ComSituacaoValorID(ESituacao.ATIVO)
                            .ComDataAssinatura(Now)
                            .ComUsuarioCadastroID(1)
                            .ComUsuarioDeveAssinarID(66)
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DO_TERMO_DE_INSCRIÇÃO)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtiva.TERMO_DE_INSCRIÇÃO_GERADO, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }
        
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Assinatura_CDA_Com_Documento_Sem_Assinatura_Situação_Da_Dívida_Ativa_Não_Deve_Sofrer_Alteração()
        {
            var documentoCDA = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15963)
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComProcessoAdmDocumento(documentoCDA)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtivaAtualizada.SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_Aguardando_Assinatura_CDA_Com_Documento_Assinado_A_Nova_Situação_Da_Dívida_Ativa_Deve_Ser_CDA_Gerada()
        {
            var documentoCDA = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(15963)
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComDataAssinatura(Today)
                .AdicionarControleAssinatura(ProcessoAdmControleAssinaturaBuilder
                    .CriarUmNovoProcessoAdmControleAssinatura()
                    .ComSituacaoValorID(ESituacao.ATIVO)
                    .ComDataAssinatura(Now)
                    .ComUsuarioCadastroID(1)
                    .ComUsuarioDeveAssinarID(66)
                    .Criar())
                .Criar();
            var cda = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15874)
                .ComProcessoAdmDocumento(documentoCDA)
                .ComDataEmissao(Today)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComCertidaoDividaAtiva(cda)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.AGUARDANDO_ASSINATURA_DA_CDA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _repository.Setup(_ => _.ObterDividasQueEstaoAguardandoAssinaturaTermoJaAssinadas()).Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoDividaAtiva.CDA_GERADA, dividaAtivaAtualizada.SituacaoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.SituacaoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_De_Pagamento_Em_Pagamento_E_Não_Tenha_Quitado_O_Boleto_Por_Baixa_Automática_A_Situação_Do_Pagamento_Da_Dívida_Não_Deve_Sofrer_Alteração()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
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
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidao = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(1574)
                .ComNumero("159753358")
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComCertidaoDividaAtiva(certidao)
                .ComControlePagamento(controlePagamento)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID;


            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(situacaoOriginal, dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_De_Pagamento_Em_Pagamento_E_Tenha_Quitado_O_Boleto_Por_Baixa_Automática_A_Situação_Do_Pagamento_Da_Dívida_Deve_Ser_Pago()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO, dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação_Pagamento, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoPagamentoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_De_Pagamento_Em_Pagamento_E_O_Boleto_Esta_Vencido_A_Situação_Do_Pagamento_Da_Dívida_Deve_Ser_Inadimplente()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComDataVencimento(Today.AddDays(-1))
                .ComValor(100)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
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
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidao = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(1574)
                .ComNumero("159753358")
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComCertidaoDividaAtiva(certidao)
                .ComControlePagamento(controlePagamento)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
            var situacaoOriginal = dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID;


            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());
            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBoletoVencido()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID == ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE);
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Esteja_Com_Situação_De_Pagamento_Inadimplente_E_Tenha_Quitado_O_Boleto_Por_Baixa_Automática_A_Situação_Do_Pagamento_Da_Dívida_Deve_Ser_Pago()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();

            foreach (var cobranca in dividaAtiva.CobrancasAtivas)
                cobranca.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.INADIMPLENTE;

            _repository.Setup(_ => _.ObterDividasComNotificacaoGeradaParaAtualizarDataPrevisaoInscricaoDivida())
                .Returns(Enumerable.Empty<DividaAtiva>().AsQueryable());

            _repository.Setup(_ => _.ObterDividasEmPagamentoComBaixaAutomatica()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO, dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
                Assert.AreEqual(EAcaoDividaAtiva.Atualizar_Situação_Pagamento, dividaAtivaAtualizada.Historicos.Last().AcaoValorID);
                Assert.AreEqual(dividaAtivaAtualizada.DividaAtivaCobrancaValida.SituacaoPagamentoValorID, dividaAtivaAtualizada.Historicos.Last().SituacaoPagamentoValorID);
            }, fimAtualizacao => { }, _usuarioLogado);
        }


        /*
        [Test]
        public void Dada_Atualizar_Situação_Em_Que_Dívida_Ativa_De_Anuidade_De_Profissional_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_As_Anuidades_Devem_Ser_Canceladas()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var anuidadeProfissional1 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 2)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .Criar();
            var anuidadeProfissional2 = AnuidadeProfissionalBuilder
                .CriarUmaNovaAnuidadeProfissional()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComTipoCriterioCobranca(ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComProfissionalSistema(profissionalSistema)
                .Criar();
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional1);
            profissionalSistema.AnuidadesProfissional.Add(anuidadeProfissional2);
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeProfissional1.Ano)
                .ComValorOriginal(500)
                .ComValorDevido(501)
                .ComValorCorrigido(501)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeProfissional(anuidadeProfissional1)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeProfissional2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(601)
                .ComValorDevido(601)
                .ComValorCorrigido(601)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeProfissional(anuidadeProfissional2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            _repository.Setup(_ => _.ObterDividasParaAtualizarSituacaoOuSituacaoPagamentoOuDataVencimentoCarta()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeProfissional.SituacaoValorID == ESituacaoAnuidade.CANCELADA));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_As_Anuidades_Devem_Ser_Canceladas()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("99999999999999")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var anuidadeEmpresa1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComFaixaCriterioCobrancaID(3)
                .ComEmpresaSistema(empresaSistema)
                .Criar();
            var anuidadeEmpresa2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComFaixaCriterioCobrancaID(3)
                .ComEmpresaSistema(empresaSistema)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa1);
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa2);
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeEmpresa1.Ano)
                .ComValorOriginal(500)
                .ComValorDevido(501)
                .ComValorCorrigido(501)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeEmpresaID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa1)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeEmpresa2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeEmpresaID(60)
                .ComValorOriginal(601)
                .ComValorDevido(601)
                .ComValorCorrigido(601)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            _repository.Setup(_ => _.ObterDividasParaAtualizarSituacaoOuSituacaoPagamentoOuDataVencimentoCarta()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.All(a => a.AnuidadeEmpresa.SituacaoValorID == ESituacaoAnuidade.CANCELADA));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

        [Test]
        public void Dada_Atualizar_Situação_Em_Que_Dívida_Ativa_De_Anuidade_De_Empresa_Tenha_Sua_Situação_De_Pagamento_Atualizada_Para_Pago_As_Anuidades_Devem_Estar_Ativas_E_Pagas()
        {
            var dividaAtiva = DividaAtivaComBoletoQuitadoAutomatico();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Empresa")
                .ComCnpj("99999999999999")
                .ComSituacao(ESituacaoEmpresaSistema.ATIVA)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var anuidadeEmpresa1 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 2)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComFaixaCriterioCobrancaID(3)
                .ComEmpresaSistema(empresaSistema)
                .Criar();
            var anuidadeEmpresa2 = AnuidadeEmpresaBuilder
                .CriarUmaNovaAnuidadeEmpresa()
                .ComTipoAnuidade(ETipoAnuidade.Integral)
                .ComAno(dividaAtiva.DataRecebimento.Year - 1)
                .ComSituacao(ESituacaoAnuidade.ATIVA)
                .ComFaixaCriterioCobrancaID(3)
                .ComEmpresaSistema(empresaSistema)
                .Criar();
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa1);
            empresaSistema.AnuidadesEmpresa.Add(anuidadeEmpresa2);
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(anuidadeEmpresa1.Ano)
                .ComValorOriginal(500)
                .ComValorDevido(501)
                .ComValorCorrigido(501)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(5))
                .ComAnuidadeEmpresaID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa1)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(anuidadeEmpresa2.Ano)
                .ComDataPrescricao(dividaAtiva.DataRecebimento.AddYears(6))
                .ComAnuidadeEmpresaID(60)
                .ComValorOriginal(601)
                .ComValorDevido(601)
                .ComValorCorrigido(601)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComAnuidadeEmpresa(anuidadeEmpresa2)
                .Criar();
            anuidade1.DividaAtiva = dividaAtiva;
            anuidade2.DividaAtiva = dividaAtiva;
            dividaAtiva.Anuidades = new List<DividaAtivaAnuidade> { anuidade1, anuidade2 };
            _repository.Setup(_ => _.ObterDividasParaAtualizarSituacaoOuSituacaoPagamentoOuDataVencimentoCarta()).Returns(new List<DividaAtiva> { dividaAtiva }.AsQueryable());

            _service.AtualizarSituacao((dividaAtivaAtualizada, total, processados) =>
            {
                Assert.True(dividaAtivaAtualizada.EhValido, dividaAtivaAtualizada.ObterMensagensPorExtenso());
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.First().AnuidadeEmpresa.EmpresaSistema.AnuidadesEmpresaValidas.Any(t => dividaAtiva.AnuidadesAtivas.Any(a => a.Exercicio == t.Ano)));
                Assert.AreEqual(dividaAtivaAtualizada.AnuidadesAtivas.Count(), dividaAtivaAtualizada.AnuidadesAtivas.First().AnuidadeEmpresa.EmpresaSistema.AnuidadesEmpresaValidas.Count(t => dividaAtiva.AnuidadesAtivas.Any(a => a.Exercicio == t.Ano)));
                Assert.True(dividaAtivaAtualizada.AnuidadesAtivas.First().AnuidadeEmpresa.EmpresaSistema.AnuidadesEmpresaValidas.Where(t => dividaAtiva.AnuidadesAtivas.Any(a => a.Exercicio == t.Ano)).All(a => a.QuitouTodasAsParcelas));
            }, fimAtualizacao => { }, _usuarioLogado);
        }

    */

        private DividaAtiva DividaAtivaComBoletoQuitadoAutomatico()
        {
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .Criar();
            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComValor(boleto.Valor)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComDataPagamento(Today)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComBoleto(boleto)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComExercicio(Today.Year)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            tituloMovimento.Guia = guia;
            tituloMovimento.GuiaID = guia.GuiaID;
            boleto.Guias.Add(guia);
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .AdicionarGuia(guia)
                .ComValor(boleto.Valor)
                .ComSaldo(0)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            tituloMovimento.Titulo = titulo;
            tituloMovimento.TituloID = titulo.TituloID;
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
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidao = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(1574)
                .ComNumero("159753358")
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(15742)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacaoPagamento(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO)
                .ComCertidaoDividaAtiva(certidao)
                .ComControlePagamento(controlePagamento)
                .Criar();
            var dataRecebimento = Today.AddYears(-2);
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo("2018000016465")
                .ComProtocoloID(10)
                .ComTipoProtocolo(ETipoProtocolo.Processo_Administrativo)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("32747587444")
                .ComProcessoAdmInteressadoID(5)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Teste")
                .ComPessoaID(25)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProtocolo(protocolo)
                .AdicionarInteressado(interessado)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDataRecebimento(dataRecebimento)
                .ComSituacao(ESituacaoDividaAtiva.CDA_GERADA)
                .ComDividaAtivaCobrancaValida(cobranca)
                .AdicionarCobranca(cobranca)
                .Criar();
        }
    }
}