namespace Test.Logic.Modules.Service.DividaAtiva.Executiva
{
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaCobrancaExecucaoFiscalTest
    {
        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Os_Ids_Das_Dívidas_Não_For_Encontrado_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(Enumerable.Empty<DividaAtiva>().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_O_Numero_Do_Processo_Ja_Existir_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Os_Interessados_Forem_Diferentes_Das_CDAs_Informadas_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            var dividas = ObterDividas();
            dividas.First().ObterInteressado().CpfCnpj = "82238134590";
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Usuario_Logado_Não_Pertencer_A_Area_Da_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, new UsuarioLogado());

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Dívida_Não_Estiver_Com_A_Situação_CDA_GERADA_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            var dividas = ObterDividas();
            dividas.First().SituacaoValorID = ESituacaoDividaAtiva.CADIN;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Não_Tiver_CDA_Gerada_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            var dividas = ObterDividas();
            dividas.First().Cobrancas.Clear();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_A_Dívida_Possuir_Mais_De_Um_Interessado_Ativo_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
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
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Não_Informar_O_Numero_Do_Processo_Judicial_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Não_Informar_A_Data_Da_Distribuicao_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Informar_A_Data_Da_Distribuicao_MinValue_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(MinValue)
                .ComDataPeticao(Today)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Informar_A_Data_Da_Distribuicao_Maior_Que_A_Data_Atual_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today.AddDays(1))
                .ComDataPeticao(Today)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Não_Informar_O_Orgao_Julgador_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Não_Informar_O_Valor_Atualizado_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 0;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_E_Informar_O_Valor_Atualizado_Negativo_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = -1;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_A_Data_Da_Distribuicao_Seja_Anterior_A_Data_Emissao_Da_CDA_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var dataDistribuicao = dividas.Max(x => x.ObtemUltimaCDAAtiva().CertidaoDividaAtiva.DataEmissao).AddDays(-1);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(dataDistribuicao)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_A_Dívida_Esta_Em_Pagamento_O_Boleto_Não_Esta_Vencido_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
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
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_A_Dívida_Esta_Em_Pagamento_Possui_Parcelamento_Confissao_E_Não_Esta_Vencido_Retornar_Quebra_De_Regra()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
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
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .ComDataPagamento(Today)
                .ComValorPago(75)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .Criar();
            var confissao = DividaAtivaTermoConfissaoBuilder.CriarUmaNovaDividaAtivaTermoConfissao()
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
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.False(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_A_Dívida_Esta_Em_Pagamento_O_Boleto_Esta_Vencido_Retornar_Sucesso()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComValor(150)
                .ComDataVencimento(Today.AddDays(-1))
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
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            dividas.First().ObtemUltimaCDAAtiva().ControlePagamentoValido = controlePagamento;
            dividas.First().ObtemUltimaCDAAtiva().DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            dividas.First().DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_A_Dívida_Esta_Em_Pagamento_Possui_Parcelamento_Confissao_E_Esta_Vencido_Retornar_Sucesso()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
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
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var parcela1 = DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .ComDataPagamento(Today)
                .ComValorPago(75)
                .Criar();
            var parcela2 = DividaAtivaTermoConfissaoParcelaBuilder.CriarUmaNovaDividaAtivaTermoConfissaoParcela()
                .ComDataVencimento(Today.AddDays(-1))
                .ComSituacao(ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA)
                .ComValor(75)
                .Criar();
            var confissao = DividaAtivaTermoConfissaoBuilder.CriarUmaNovaDividaAtivaTermoConfissao()
                .ComSituacao(ESituacaoDividaAtivaTermoConfissao.ATIVO)
                .AdicionarCobrancaPagamento(dividaAtivaPagamento)
                .ComQuantidadeParcela(2)
                .ComTotalParcelasPagas(1)
                .AdicionarParcela(parcela1)
                .AdicionarParcela(parcela2)
                .Criar();
            dividaAtivaPagamento.DividaAtivaTermoConfissao = confissao;
            dividas.First().ObtemUltimaCDAAtiva().ControlePagamentoValido = controlePagamento;
            dividas.First().ObtemUltimaCDAAtiva().DividaAtivaCobrancaControlePagamentoValidoID = controlePagamento.DividaAtivaCobrancaControlePagamentoID;
            dividas.First().DividaAtivaCobrancaValida.SituacaoPagamentoValorID = ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO;
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_Que_Atenda_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(ObterDividas().AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(retornoCadastro.EhValido, retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_A_Situação_Das_Dívidas_Deve_Ser_EXECUÇÃO_FISCAL()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL), retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_A_Fase_Das_Dívidas_Deve_Ser_Executiva()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.FaseValorID == EFaseDividaAtiva.Executiva), retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_As_Dívidas_Devem_Ter_Histórico_Execução_Fiscal()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal)), retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_O_Tipo_Do_Processo_Deve_Ser_O_Mesmo_Da_Dividas()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal)), retornoCadastro.ObterMensagensPorExtenso());
            Assert.True(dividas.All(x=>x.TipoProcessoValorID == retornoCadastro.TipoProcessoValorID));
        }


        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_As_Dívidas_Devem_Ter_Histórico_Execução_Fiscal_Com_Fase_Executiva()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal && h.FaseValorID == EFaseDividaAtiva.Executiva)), retornoCadastro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Um_Processo_Judicial_As_Dívidas_Devem_Ter_Histórico_Execução_Fiscal_Com_Situação_Execucao_Fiscal()
        {
            var ids = new List<int> { 1, 2 };
            decimal valorInformado = 2000;
            var dividas = ObterDividas();
            _dividaAtivaRepository.Setup(x => x.ObterPorIds(It.IsAny<List<int>>())).Returns(dividas.AsQueryable);
            _dividaAtivaRepository.Setup(x => x.NumeroProcessoJudicialJaFoiCadastrado(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            var execucaoFiscal = DividaAtivaCobrancaExecucaoFiscalBuilder
                .CriarUmaNovaDividaAtivaCobrancaExecucaoFiscal()
                .ComNumeroProcessoJudicial("123456")
                .ComDataDistribuicao(Today)
                .ComDataPeticao(Today)
                .ComOrgaoJulgadorID(5)
                .Criar();

            var retornoCadastro = _service.CadastrarProcessoJudicial(execucaoFiscal, valorInformado, ids, _usuarioLogado);

            Assert.True(dividas.All(x => x.Historicos.Any(h => h.AcaoValorID == EAcaoDividaAtiva.Execução_Fiscal && h.SituacaoValorID == ESituacaoDividaAtiva.EXECUÇÃO_FISCAL)), retornoCadastro.ObterMensagensPorExtenso());
        }
    }
}