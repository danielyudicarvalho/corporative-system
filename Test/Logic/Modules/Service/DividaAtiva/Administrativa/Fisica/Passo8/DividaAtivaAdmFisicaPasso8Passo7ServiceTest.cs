namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.Cadastro;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest
    {
        [Test]
        public void Dado_Salvar_Passo8_Em_Que_O_Pagamento_Tenha_Sido_Informado_E_Não_Esteja_Vinculado_A_Última_Cobrança_Ativa_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var dividaAtivaCartaCobranca = DividaAtivaCartaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCartaCobranca()
                .ComDividaAtivaCartaCobrancaID(10)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(54132132)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCartaCobranca(dividaAtivaCartaCobranca)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComControlePagamento(controlePagamento)
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(74189)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Em_Que_O_Pagamento_Tenha_Sido_Informado_E_Não_Pertença_Ao_Interessado_Do_Processo_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj("69418244179")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(74189)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_De_Uma_Dívida_De_Auto_De_Infração_Em_Que_O_Pagamento_Tenha_Sido_Informado_E_O_Boleto_Seja_Tributário_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Tributária_____Anuidades_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(74189)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_De_Uma_Dívida_De_Anuidade_Em_Que_O_Pagamento_Tenha_Sido_Informado_E_O_Boleto_Nâo_Seja_Tributário_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(74189)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_7_E_O_Boleto_Não_Tenha_Sido_Quitado_A_Situação_Do_Pagamento_Do_Processo_Deve_Ser_Em_Pagamento()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(5)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                
                .Criar();
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(4)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComUsuarioCadastro(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            controlePagamento.Cobranca = dividaAtivaCobrancaCDA;
            controlePagamento.DividaAtivaCobrancaID = dividaAtivaCobrancaCDA.DividaAtivaCobrancaID;
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.EM_PAGAMENTO, dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_7_E_O_Boleto_Tenha_Sido_Quitado_A_Situação_Do_Pagamento_Do_Processo_Deve_Ser_Pago()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                    
                .Criar();
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var tituloMovimento = TituloMovimentoBuilder
                .CriarUmNovoTituloMovimento()
                .ComGuia(guia)
                .ComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)
                .ComValor(boleto.Valor)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComSaldo(0)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .AdicionarMovimento(tituloMovimento)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(4)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComUsuarioCadastro(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComValor(100)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            controlePagamento.Cobranca = dividaAtivaCobrancaProtesto;
            controlePagamento.DividaAtivaCobrancaID = dividaAtivaCobrancaProtesto.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPagamentoDividaAtivaCobranca.PAGO, dividaAtiva.DividaAtivaCobrancaValida.SituacaoPagamentoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_7_A_Cobrança_Do_Passo_7_Deve_Ter_O_Campo_Ordem_Maior_Que_Zero()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                
                .Criar();
            var pagador = PessoaBuilder
                 .CriarUmaNovaPessoa()
                 .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                 .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                 .ComSituacao(ESituacaoPessoa.ATIVO)
                 .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(4)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComUsuarioCadastro(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            controlePagamento.Cobranca = dividaAtivaCobrancaProtesto;
            controlePagamento.DividaAtivaCobrancaID = dividaAtivaCobrancaProtesto.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(0, dividaAtiva.DividaAtivaCobrancaValida.Ordem);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_Em_Que_O_Último_Passo_Seja_O_Passo_7_A_Dívida_Deve_Possuir_Histórico_Com_Pagamento_Preenchido()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComCartorioID(1)
                
                .Criar();
            var pagador = PessoaBuilder
                 .CriarUmaNovaPessoa()
                 .ComPessoaID(dividaAtiva.ObterInteressado().PessoaID ?? 0)
                 .ComNome(dividaAtiva.ObterInteressado().Nome)
                .ComCpfCnpj(dividaAtiva.ObterInteressado().CpfCnpj)
                 .ComSituacao(ESituacaoPessoa.ATIVO)
                 .Criar();
            var boleto = BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1572)
                .ComDataVencimento(Today.AddDays(10))
                .ComValor(100)
                .ComSituacao(ESituacaoBoleto.PENDENTE)
                .ComNossoNumero("123456668779878978")
                .ComPagadorPessoa(pagador)
                .Criar();
            var tipoCriterioCobranca = TipoCriterioCobrancaBuilder
                .CriarUmNovoTipoCriterioCobranca()
                .ComTipoCriterioCobrancaID((int)ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComDescricao(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________.Descricao())
                .Criar();
            var criterioCobranca = CriterioCobrancaBuilder
                .CriarUmNovoCriterio()
                .ComCriterioCobrancaID(159875)
                .ComSituacao(ESituacao.ATIVO)
                .ComAnoReferencia(Today.Year)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComGuiaID(147553)
                .ComBoleto(boleto)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComCriterioCobranca(criterioCobranca)
                .ComValor(boleto.Valor)
                .ComDataVencimento(boleto.DataVencimento)
                .ComExercicio(criterioCobranca.AnoReferencia)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComTituloID(147)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComDataVencimento(boleto.DataVencimento)
                .ComValor(boleto.Valor)
                .ComSaldo(boleto.Valor)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pagador)
                .AdicionarGuia(guia)
                .Criar();
            var dividaAtivaCobrancaPagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(159)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(4)
                .ComTitulo(titulo)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(dividaAtivaCobrancaPagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .ComUsuarioCadastro(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            var dividaAtivaCobrancaProtesto = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComUsuarioCadastroID(4)
                .ComValor(100)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComControlePagamento(controlePagamento)
                .Criar();
            controlePagamento.Cobranca = dividaAtivaCobrancaProtesto;
            controlePagamento.DividaAtivaCobrancaID = dividaAtivaCobrancaProtesto.DividaAtivaCobrancaID;
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaProtesto);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, dividaAtiva.Historicos.Last().ControlePagamento);
        }
    }
}