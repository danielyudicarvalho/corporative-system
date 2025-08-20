namespace Test.Logic.Modules.Service.DividaAtiva.TermoConfissao
{
    using Builders.Administracao;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using global::Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class CancelarDividaAtivaTermoConfissaoServiceTest
    {
        private readonly ICancelarDividaAtivaTermoConfissaoService _service;
        private readonly Mock<IDividaAtivaTermoConfissaoRepository> _repository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdmService;
        private readonly UsuarioLogado _usuarioLogado;

        public CancelarDividaAtivaTermoConfissaoServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 99, Nome = "Teste", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, Area = new Area { Descricao = "Área" } } } };
            _repository = new Mock<IDividaAtivaTermoConfissaoRepository>();
            _documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<DividaAtivaTermoConfissao>())).Returns(true);

            _service = new CancelarDividaAtivaTermoConfissaoService(_repository.Object, _documentoProcessoAdmService.Object);
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Cancelar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var termoConfissao = _service.Cancelar(1, _usuarioLogado);

            Assert.False(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Não_Esteja_Com_As_Situações_Ativo_Ou_Aguardando_Solicitar_Assinatura_Ou_Aguardando_Assinatura_Não_Deve_Permitir_Cancelar()
        {
            var termoConfissao = TermoConfissaoValido();
            termoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Cancelar()
        {
            var termoConfissao = TermoConfissaoValido();
            termoConfissao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Termo_De_Confissão_Que_Possua_Pagamento_De_Alguma_Parcela_Não_Deve_Permitir_Cancelar()
        {
            var termoConfissao = TermoConfissaoValido();
            termoConfissao.Pagamentos.ToList().ForEach(pagamento => pagamento.Titulo.Guias.Take(1).ToList().ForEach(guia =>
            {
                var tituloMovimento = TituloMovimentoBuilder
                    .CriarUmNovoTituloMovimento()
                    .ComTitulo(guia.Titulo)
                    .ComGuia(guia)
                    .ComValor(guia.Valor)
                    .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                    .ComDataPagamento(Today)
                    .Criar();
                guia.Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;
                guia.Movimentos.Add(tituloMovimento);
                guia.Titulo.Movimentos.Add(tituloMovimento);
                guia.Titulo.Saldo -= guia.Valor;
            }));
            termoConfissao.TotalParcelasPagas = 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.False(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Cancelamento_Realizado_De_Um_Termo_De_Confissão_Que_Possua_Documento_O_Cancelamento_Do_Documento_Deve_Ser_Realizado()
        {
            var termoConfissao = TermoConfissaoValido();
            termoConfissao.SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_ASSINATURA;
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1574)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComTitulo("Termo de Confissão")
                .ComAreaCadastro(areaAtual)
                .Criar();
            termoConfissao.DocumentoTermoConfissao = processoAdmDocumento;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);
            _documentoProcessoAdmService.Setup(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>())).Returns(new ProcessoAdministrativo());

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            _documentoProcessoAdmService.Verify(_ => _.ExcluirDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<UsuarioLogado>()), Times.AtLeastOnce());
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Situação_Do_Termo_De_Confissão_Deve_Ser_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.CANCELADO, termoConfissao.SituacaoValorID);
        }

        //[Test]
        //public void Dado_Cancelamento_Realizado_A_Situação_Das_Parcelas_Do_Termo_De_Confissão_Deve_Ser_Cancelada()
        //{
        //    var termoConfissao = TermoConfissaoValido();
        //    _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

        //    termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

        //    Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
        //    Assert.True(termoConfissao.Parcelas.All(parcela => parcela.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.CANCELADA));
        //}

        [Test]
        public void Dado_Cancelamento_Realizado_O_Controle_De_Pagamento_Valido_Das_Cobrança_Do_Termo_De_Confissão_Deve_Ser_Nulo()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlePagamentoValido == null)));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_As_Cobranças_Do_Termo_De_Confissão_Devem_Possuir_Controle_De_Pagamento_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any())));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_As_Cobranças_Do_Termo_De_Confissão_Devem_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any(x => x.Pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO))));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_As_Cobranças_Do_Termo_De_Confissão_Devem_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Ação_Judicial_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any(x => x.Pagamento.Titulo.SituacaoValorID == ESituacaoTitulo.CANCELADO))));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_As_Cobranças_Do_Termo_De_Confissão_Devem_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any(x => x.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.CANCELADO))));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Automático_As_Cobranças_Do_Termo_De_Confissão_Devem_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var termoConfissao = TermoConfissaoValido();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComTitulo(termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia)
                .ComValor(termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any(x => x.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO))));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_Em_Que_O_Título_De_Honorário_De_Sucumbência_Possua_Pagamento_Por_Baixa_Retorno_Online_As_Cobranças_Do_Termo_De_Confissão_Devem_Possuir_Controle_De_Pagamento_Cancelado_Com_Pagamento_Cancelado_Com_Título_De_Honorário_De_Sucumbência_Ativo()
        {
            var termoConfissao = TermoConfissaoValido();
            var movimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                .ComTitulo(termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia)
                .ComValor(termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia.Valor)
                .ComDataPagamento(Now)
                .ComDataCredito(Now)
                .Criar();
            termoConfissao.Pagamentos.First().ControlesDePagamentos.First().Pagamento.TituloHonorariosSucumbencia.Movimentos.Add(movimento);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.Any(p => p.ControlesDePagamentos.Any(c => c.Cobranca.ControlesDePagamentosCancelados.Any(x => x.Pagamento.TituloHonorariosSucumbencia.SituacaoValorID == ESituacaoTitulo.ATIVO))));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_A_Situação_Dos_Pagamentos_Do_Termo_De_Confissão_Deve_Ser_Cancelado()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.Pagamentos.All(pagamento => pagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.CANCELADO));
            Assert.True(termoConfissao.Pagamentos.All(pagamento => pagamento.ControlesDePagamentos.All(controlePagamento => controlePagamento.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.CANCELADO)));
        }

        [Test]
        public void Dado_Cancelamento_Realizado_O_Último_Histórico_Do_Termo_De_Confissão_Deve_Ser__De_Cancelamento()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDividaAtivaTermoConfissao.Cancelado, termoConfissao.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDividaAtivaTermoConfissao.CANCELADO, termoConfissao.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Cancelamento_Realizado_O_Termo_De_Confissão_Deve_Possuir_Informações_De_Atualização()
        {
            var termoConfissao = TermoConfissaoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(termoConfissao);

            termoConfissao = _service.Cancelar(termoConfissao.DividaAtivaTermoConfissaoID, _usuarioLogado);

            Assert.True(termoConfissao.EhValido, termoConfissao.ObterMensagensPorExtenso());
            Assert.True(termoConfissao.DataAtualizacao.HasValue);
            Assert.True(termoConfissao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, termoConfissao.UsuarioAtualizacaoID);
            Assert.AreEqual(Today, termoConfissao.DataAtualizacao.Value.Date);
        }

        private DividaAtivaTermoConfissao TermoConfissaoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var boleto1 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(147852)
                .Criar();
            var boleto2 = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComDataVencimento(Today.AddDays(20))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComBoletoID(1596)
                .Criar();
            var guia1 = GuiaBuilder
                .CriarUmaGuia()
                .ComExercicio(Today.Year)
                .ComBoleto(boleto1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            var guia2 = GuiaBuilder
                .CriarUmaGuia()
                .ComExercicio(Today.Year)
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .Criar();
            boleto1.Guias.Add(guia1);
            boleto2.Guias.Add(guia2);
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(boleto2.DataVencimento)
                .ComTituloID(1478525)
                .ComValor(boleto1.Valor + boleto2.Valor)
                .ComSaldo(boleto1.Valor + boleto2.Valor)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia1)
                .AdicionarGuia(guia2)
                .Criar();
            guia1.Titulo = titulo;
            guia1.TituloID = titulo.TituloID;
            guia2.Titulo = titulo;
            guia2.TituloID = titulo.TituloID;
            var tituloHonorarioSucumbencia = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(10)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var dividaAtiva = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .AdicionarDividaAtiva(dividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComCobranca(cobranca)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComTitulo(titulo)
                .ComTituloHonorariosSucumbencia(tituloHonorarioSucumbencia)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDividaAtivaCobrancaPagamentoID(1574)
                .AdicionarControlePagamento(controlePagamento)
                .Criar();
            cobranca.ControlesDePagamentos.Add(controlePagamento);
            cobranca.ControlePagamentoValido = controlePagamento;
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(1)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto1)
                .ComValor(boleto1.Valor)
                .ComDataVencimento(boleto1.DataVencimento)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComNumero(2)
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComBoleto(boleto2)
                .ComValor(boleto2.Valor)
                .ComDataVencimento(boleto2.DataVencimento)
                .Criar();
            var termoConfissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA)
                .ComTotalParcelasPagas(2)
                .ComValor(parcela1.Valor + parcela2.Valor)
                .AdicionarCobrancaPagamento(cobrancaPagamento)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .ComProcessoAdministrativo(processoAdministrativo = ProcessoAdministrativoBuilder
                    .CriarUmNovoProcessoAdministrativo()
                    .ComAreaAtual(areaAtual)
                    .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                    .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                    .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                    .Criar())
                .Criar();

            cobrancaPagamento.DividaAtivaTermoConfissao = termoConfissao;
            cobrancaPagamento.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            controlePagamento.Pagamento = cobrancaPagamento;
            controlePagamento.DividaAtivaCobrancaPagamentoID = cobrancaPagamento.DividaAtivaCobrancaPagamentoID;
            parcela1.TermoConfissao = termoConfissao;
            parcela1.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            parcela2.TermoConfissao = termoConfissao;
            parcela2.DividaAtivaTermoConfissaoID = termoConfissao.DividaAtivaTermoConfissaoID;
            return termoConfissao;
        }
    }
}