namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.DividaAtiva.Executiva;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_As_Dívidas_Informadas_Não_Existam_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1 };
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(Enumerable.Empty<DividaAtiva>().AsQueryable);

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_Os_Interessados_Forem_Diferentes_Das_CDAs_Informadas_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            dividas.First().ObterInteressado().CpfCnpj = "82238134590";
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_O_Usuário_Logado_Não_Pertencer_A_Área_Da_Dívida_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            var usuarioLogado = new UsuarioLogado { CPF = "31061756211", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_A_Dívida_Ativa_Não_Estiver_Com_A_Situação_CDA_GERADA_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            dividas.First().SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_Não_Tiver_CDA_Gerada_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            dividas.First().Cobrancas.Clear();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_A_Dívida_Ativa_Possuir_Mais_De_Um_Interessado_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("82404223143")
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Teste 4")
                .ComPessoaID(25)
                .Criar();
            dividas.First().ProcessoAdministrativo.Interessados.Add(interessado);
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_A_Dívida_Ativa_Esteja_Em_Pagamento_Parcelado_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            dividas.First().DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_A_Dívida_Ativa_Esteja_Em_Pagamento_E_O_Boleto_Não_Esta_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(150)
                .ComDataVencimento(Today.AddDays(1))
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComValor(150)
                .ComSaldo(150)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDataCadastro(Today)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividas.First().ObtemUltimaCDAAtiva().ControlePagamentoValido = controlePagamento;
            dividas.First().ObtemUltimaCDAAtiva().DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            dividas.First().DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Em_Que_A_Dívida_Ativa_Esteja_Em_Pagamento_E_Possua_Parcelamento_De_Confissão_E_Não_Esteja_Vencido_Deve_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(150)
                .ComDataVencimento(Today.AddDays(1))
                .ComExercicio(Today.Year)
                .Criar();
            var titulo = TituloBuilder.CriarUmTitulo()
                .ComValor(150)
                .ComSaldo(150)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDataCadastro(Today)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .ComDataPagamento(Today)
                .ComValorPago(75)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder
                .CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .Criar();
            var confissao = DividaAtivaTermoConfissaoBuilder
                .CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .AdicionarCobrancaPagamento(dividaAtivaPagamento)
                .ComQuantidadeParcela(2)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();
            dividaAtivaPagamento.DividaAtivaTermoConfissao = confissao;
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividas.First().ObtemUltimaCDAAtiva().ControlePagamentoValido = controlePagamento;
            dividas.First().ObtemUltimaCDAAtiva().DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            dividas.First().DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.False(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Situação_Da_Execução_Fiscal_Deve_Ser_Aguardando_Informaçoes_Da_Execução_Fiscal()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtivaExecutiva.AGUARDANDO_INFORMAÇÕES_DA_EXECUÇÃO_FISCAL, execucaoFiscal.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Execução_Fiscal_Deve_Possuir_Memórias_De_Cálculo()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.MemoriasDeCalculo.Any());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Lista_De_Memórias_De_Cálculo_Da_Execução_Fiscal_Deve_Corresponder_As_CDAs_Informadas()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(execucaoFiscal.MemoriasDeCalculo.Any());
            Assert.AreEqual(ids.Count, execucaoFiscal.MemoriasDeCalculo.Count);
            Assert.True(execucaoFiscal.MemoriasDeCalculo.All(m => execucaoFiscal.CertidoesDividaAtiva.Any(cda => cda.DividaAtivaCertidaoID == m.DividaAtivaCertidaoID)));
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Memória_De_Cálculo_Da_Execução_Fiscal_Deve_Estar_Preenchida_E_Deve_Corresponder_A_Lista_De_Memórias_De_Cálculo()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, execucaoFiscal.MemoriaCalculo);
            Assert.AreEqual(decimal.Round(execucaoFiscal.MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorOriginal), 2), execucaoFiscal.MemoriaCalculo.ValorOriginal);
            Assert.AreEqual(decimal.Round(execucaoFiscal.MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorAtualizado), 2), execucaoFiscal.MemoriaCalculo.ValorAtualizado);
            Assert.AreEqual(string.Join("<br>", execucaoFiscal.MemoriasDeCalculo.Select(m => m.MemoriaCalculo.Calculo)), execucaoFiscal.MemoriaCalculo.Calculo);
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Situação_Das_Dívidas_Ativas_Devem_Ser_EXECUÇÃO_FISCAL()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_A_Fase_Das_Dívidas_Ativas_Devem_Ser_Executiva()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.FaseValorID == EFaseDividaAtiva.Executiva), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_As_Dívidas_Ativas_Devem_Ter_Histórico_Execução_Fiscal()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal)), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_As_Dívidas_Ativas_Devem_Ter_Histórico_Execução_Fiscal_Com_Fase_Executiva()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal && h.FaseValorID == EFaseDividaAtiva.Executiva)), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Processo_Para_Execução_Fiscal_Realizado_As_Dívidas_Ativas_Devem_Ter_Histórico_Execução_Fiscal_Com_Situação_EXECUÇÃO_FISCAL()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal && h.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)), execucaoFiscal.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Processo_Para_Execução_Fiscal_O_Tipo_Do_Processo_Deve_Ser_Igual_Ao_Da_Divida()
        {
            var ids = new List<int> { 1, 2 };
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaMemoriaCalculoService.Setup(_ => _.GerarMemoriaCalculoParaEnviarProcessoParaExecucaoFiscal(It.IsAny<DividaAtivaCobrancaExecucaoFiscal>(), It.IsAny<List<DividaAtiva>>(), It.IsAny<UsuarioLogado>())).Returns(ExecucaoFiscalComMemoriaCalculo(dividas));

            var execucaoFiscal = _service.EnviarProcessoParaExecucaoFiscal(ids, _usuarioLogado);

            Assert.True(execucaoFiscal.EhValido, execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal && h.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)), execucaoFiscal.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x=>x.TipoProcessoValorID == execucaoFiscal.TipoProcessoValorID));
        }


        private DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscalComMemoriaCalculo(List<DividaAtiva> dividasAtivas)
        {
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .Criar();

            foreach (var dividaAtiva in dividasAtivas)
            {
                var memoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                    .CriarUmaNovaDividaAtivaMemoriaCalculo()
                    .ComValorOriginal(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ObterValor())
                    .ComValorAtualizado(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva.ObterValor())
                    .ComCalculo(dividaAtiva.DividaAtivaCobrancaValida.ObterDescricaoParaGerarBoleto())
                    .ComDataCadastro(Today)
                    .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                    .Criar();
                var execucaoFiscalMemoriaCalculo = DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoBuilder
                    .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscalMemoriaCalculo()
                    .ComCertidao(dividaAtiva.DividaAtivaCobrancaValida.CertidaoDividaAtiva)
                    .ComMemoriaCalculo(memoriaCalculo)
                    .ComDataCadastro(Today)
                    .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                    .Criar();

                execucaoFiscal.MemoriasDeCalculo.Add(execucaoFiscalMemoriaCalculo);
            }

            var valorOriginal = execucaoFiscal.MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorOriginal);
            var valorAtualizado = execucaoFiscal.MemoriasDeCalculo.Sum(m => m.MemoriaCalculo.ValorAtualizado);
            var calculo = string.Join("<br>", execucaoFiscal.MemoriasDeCalculo.Select(m => m.MemoriaCalculo.Calculo));

            execucaoFiscal.MemoriaCalculo = DividaAtivaMemoriaCalculoBuilder
                .CriarUmaNovaDividaAtivaMemoriaCalculo()
                .ComValorOriginal(valorOriginal)
                .ComValorAtualizado(valorAtualizado)
                .ComCalculo(calculo)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            return execucaoFiscal;
        }
    }
}