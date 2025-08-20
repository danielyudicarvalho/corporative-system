namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Financeiro;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Passo8()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));

            var dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_PréCadastro_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Passo2_Não_Tenha_Sido_Preenchido_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_FaseValorID_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_TipoCobrancaValorID_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_UsuarioCadastroID_Menor_Ou_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                //.ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Pagamento_Ativo_Com_TituloID_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(5)
                .ComUsuarioCadastroID(1)
                .ComDataCadastro(Today)
                .ComTitulo(ObterTitulo())
                .ComTituloID(0)
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(8)
                .ComDataEnvio(Today.AddDays(-8))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCADIN(cadin)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Pagamento_Ativo_Com_DataCadastro_Igual_A_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(5)
                .ComUsuarioCadastroID(1)
                .ComTitulo(ObterTitulo())
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(8)
                .ComDataEnvio(Today.AddDays(-8))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCADIN(cadin)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Pagamento_Ativo_Com_UsuarioCadastroID_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var pagamento = DividaAtivaCobrancaPagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaPagamento()
                .ComDividaAtivaCobrancaPagamentoID(5)
                .ComDataCadastro(Today)
                .ComTitulo(ObterTitulo())
                .ComSituacao(ESituacaoDividaAtivaCobrancaPagamento.ATIVO)
                .Criar();
            var controlePagamento = DividaAtivaCobrancaControlePagamentoBuilder
                .CriarUmaNovaDividaAtivaCobrancaControlePagamento()
                .ComDividaAtivaCobrancaControlePagamentoID(15789)
                .ComPagamento(pagamento)
                .ComSituacao(ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                .Criar();
            var cadin = DividaAtivaCADINBuilder
                .CriarUmaNovaDividaAtivaCadinBuilder()
                .ComDividaAtivaCADINID(8)
                .ComDataEnvio(Today.AddDays(-8))
                .Criar();
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComCADIN(cadin)
                .ComControlePagamento(controlePagamento)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Tipo_CDA_E_Certidao_Dívida_Ativa_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Tipo_CDA_Residual_E_Certidao_Dívida_Ativa_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA_Residual)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Tipo_CADIN_E_DividaAtivaCADIN_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CADIN)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Tipo_Carta_de_Cobrança_E_DividaAtivaCartaCobranca_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Carta_de_Cobrança)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_Que_Possua_Uma_Cobranca_Ativa_Com_Tipo_Protesto_E_CertidaoDividaAtiva_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            var cobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComUsuarioCadastroID(5)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(cobranca);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Último_Passo_Da_Lista()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva());
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _geraAnuidadeProfissionalService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());

            var dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(dividaAtiva.UltimoPasso, dividaAtiva.Passos.LastOrDefault());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Passo8()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva());
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _geraAnuidadeProfissionalService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());

            var dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(EPassoDividaAtiva.Passo_8________Conclusão, dividaAtiva.UltimoPasso.PassoValorID);
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_A_Dívida_Ativa_Deve_Possuir_Histórico()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva());
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _geraAnuidadeProfissionalService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());

            var dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.Historicos.Any());
        }

        [Test]
        public void Dado_Salvar_Passo8_Realizado_A_Dívida_Ativa_Deve_Possuir_Histórico_Com_Fase_Administrativa()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva());
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);
            _geraAnuidadeProfissionalService.Setup(_ => _.GerarDividaAnuidade(It.IsAny<ProfissionalSistema>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(new Titulo());

            var dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EFaseDividaAtiva.Administrativa, dividaAtiva.Historicos.First().FaseValorID);
        }

        private ProfissionalSistema ProfissionalSistema()
        {
            var pessoa = PessoaBuilder
               .CriarUmaNovaPessoa()
               .ComCpfCnpj("65035520846")
               .ComPessoaID(5)
               .ComNome("Interessado")
               .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
        }
        private DividaAtiva DividaAtiva()
        {
            var dataRecebimentoProcesso = Today.AddDays(-2);
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("65035520846")
                .ComPessoa(ProfissionalSistema())
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}126656789")
                .AdicionarInteressado(interessado)
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(Today.Year - 6)
                .ComValorOriginal(500)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 6))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComUsuarioCadastroID(9)
                .ComDataCadastro(Today)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(Today.Year - 5)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(600)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .ComUsuarioCadastroID(9)
                .ComDataCadastro(Today)
                .Criar();
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_2________Informações_sobre_o_Processo)
                .ComData(Today)
                .ComUsuarioID(5)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(567)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
                .Criar();
            var processoAIInstanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComProcessoAIInstanciaJulgadoraID(1458)
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComSituacao(ESituacao.ATIVO)
                .ComDescricao("Instância")
                .Criar();
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(1)
                .ComDataAutuacao(dataRecebimentoProcesso.AddYears(-1))
                .ComValorOriginal(400)
                .ComValorDevido(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComDataPublicacaoDiarioOficial(dataRecebimentoProcesso.AddMonths(-5))
                .ComTipoPublicacaoDiarioOficial(ETipoPublicacaoDiarioOficial.Federal)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(dataRecebimentoProcesso.AddDays(-5))
                .ComDataInicioJuros(dataRecebimentoProcesso.AddDays(1))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .ComTipoProcesso(ETipoProcessoAutoInfracao.Revel)
                .ComProcessoAIInstanciaJulgadora(processoAIInstanciaJulgadora)
                .Criar();
            var divida = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComDataCadastro(dataRecebimentoProcesso)
                .ComUsuarioCadastroID(5)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(dataRecebimentoProcesso)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDividaAtivaAI(dividaAtivaAI)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();

            anuidade1.DividaAtiva = divida;
            anuidade2.DividaAtiva = divida;
            return divida;
        }
        private Titulo ObterTitulo()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("32747587444")
                .ComNome("Teste")
                .ComPessoaID(25)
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
                .ComQuantidadeMaximaParcelamento(10)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComPessoaID(25)
                .ComTituloID(65)
                .ComTipoCriterioCobrancaID(ETipoCriterioCobranca.Dívida_Ativa_em_Fase_Administrativa_PF_Não_Tributária_____Multas_Disc_Leis_5194___________66_e_6496___________77_________)
                .ComTipoCriterioCobranca(tipoCriterioCobranca)
                .ComPessoa(pessoa)
                .Criar();

            var valorParcela = new decimal(500 / 2);
            for (var i = 1; i <= 2; i++)
            {
                var boleto = BoletoBuilder
                    .CriarUmNovoBoleto()
                    .ComBoletoID(i)
                    .ComDataVencimento(Today.AddMonths(i))
                    .ComValor(valorParcela)
                    .ComSituacao(ESituacaoBoleto.PENDENTE)
                    .ComNossoNumero("123456668779878978" + i)
                    .ComPagadorPessoa(pessoa)
                    .Criar();
                var guia = GuiaBuilder
                    .CriarUmaGuia()
                    .ComGuiaID(i)
                    .ComBoleto(boleto)
                    .ComNumeroDeParcela(i)
                    .ComSituacao(ESituacaoGuia.ATIVO)
                    .ComCriterioCobranca(criterioCobranca)
                    .ComValor(boleto.Valor)
                    .ComDataVencimento(boleto.DataVencimento)
                    .ComExercicio(criterioCobranca.AnoReferencia)
                    .Criar();
                guia.Titulo = titulo;
                boleto.Guias.Add(guia);
                titulo.Guias.Add(guia);
            }

            titulo.Valor = titulo.Guias.Sum(g => g.Valor);
            titulo.Saldo = titulo.Valor;
            titulo.DataVencimento = titulo.Guias.Max(g => g.DataVencimento);
            return titulo;
        }
    }
}