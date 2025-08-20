namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo4
{
    using Builders.DividaAtiva;
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DividaAtivaAdmFisicaPasso4ServiceTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_PréCadastro_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Passo2_Não_Tenha_Sido_Preenchido_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_O_Número_Já_Tenha_Sido_Utilizado_Em_Outra_Cobrança_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_O_Número_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            certidaoDividaAtiva.Numero = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_A_Data_Da_Emissão_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            certidaoDividaAtiva.DataEmissao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_A_Data_Da_Emissão_Seja_Menor_Que_A_Data_Do_Recebimento_Do_Processo_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            certidaoDividaAtiva.DataEmissao = dividaAtiva.DataRecebimento.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_A_Data_Da_Emissão_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            certidaoDividaAtiva.DataEmissao = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Em_Que_Foi_Informado_CDA_E_O_Valor_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo4()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();

            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Que_Não_Foi_Informado_CDA_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_CDA()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            certidaoDividaAtiva.Numero = null;
            certidaoDividaAtiva.DataEmissao = MinValue;

            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Que_Foi_Informado_CDA_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_CDA()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaPasso4();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtiva, 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_CDA_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_CDA()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_CDA_E_A_Cobrança_Esteja_Cancelada_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_CDA()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.CANCELADA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.CANCELADA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
            Assert.AreEqual(ESituacaoCertidaoDividaAtiva.ATIVA, dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Uma_Edição_Em_Que_Não_Foi_Informado_CDA_E_A_Cobrança_Esteja_Ativa_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_CDA()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            var certidaoDividaAtivaPasso = CertidaoDividaAtivaPasso4();
            certidaoDividaAtivaPasso.Numero = null;
            certidaoDividaAtivaPasso.DataEmissao = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtivaPasso, 0, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
            Assert.AreEqual(ESituacaoCertidaoDividaAtiva.CANCELADA, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Que_Foi_Informado_CDA_Os_Campos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtivaPasso = CertidaoDividaAtivaPasso4();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var valorInformado = 100;

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtivaPasso, valorInformado, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
            Assert.AreEqual(certidaoDividaAtivaPasso.Numero, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.Numero);
            Assert.AreEqual(certidaoDividaAtivaPasso.DataEmissao, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.DataEmissao);
            Assert.AreEqual(valorInformado, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).Valor);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_CDA_Os_Campos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("147852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCDA = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCDA);
            var certidaoDividaAtivaPasso = CertidaoDividaAtivaPasso4();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var valorInformado = 100;

            dividaAtiva = _service.SalvarDadosPasso4(1, certidaoDividaAtivaPasso, valorInformado, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA));
            Assert.AreEqual(certidaoDividaAtivaPasso.Numero, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.Numero);
            Assert.AreEqual(certidaoDividaAtivaPasso.DataEmissao, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.DataEmissao);
            Assert.AreEqual(valorInformado, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.CDA).Valor);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Último_Passo_Da_Lista()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(dividaAtiva.UltimoPasso, dividaAtiva.Passos.LastOrDefault());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo4_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Passo4()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            var dividaAtiva = _service.SalvarDadosPasso4(1, CertidaoDividaAtivaPasso4(), 100, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(EPassoDividaAtiva.Passo_4________Informações_da_CDA_____Certidão_de_Dívida_Ativa_________, dividaAtiva.UltimoPasso.PassoValorID);
        }

        private DividaAtivaCertidao CertidaoDividaAtivaPasso4()
        {
            return CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComNumero("123456789")
                .ComDataEmissao(Today)
                .Criar();
        }
        private DividaAtiva DividaAtiva()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("68987725484")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}124456789")
                .AdicionarInteressado(interessado)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(Today.Year - 4)
                .ComValorOriginal(500)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 4))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(Today.Year - 4)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 4))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(600)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_3________Informações_da_Carta_de_Cobrança)
                .ComData(Today)
                .Criar();
            var enderecoAutuado = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComEnderecoID(547)
                .ComCep("99999999")
                .ComBairro("Bairro")
                .ComComplemento("Complemento")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(10)
                .ComNumero("159")
                .Criar();
            var dividaAtivaAI = DividaAtivaAIBuilder
                .CriarUmaNovaDividaAtivaAI()
                .ComDividaAtivaID(1)
                .ComDataAutuacao(Today.AddDays(-20))
                .ComValorDevido(500)
                .ComIrregularidadeFiscalizadaID(50)
                .ComSituacaoPenalidade(ESituacaoPenalidadeDividaAtiva.Grau_mínimo)
                .ComDataTermoInicial(Today.AddDays(60))
                .ComEnderecoAutuado(enderecoAutuado)
                .ComSituacao(ESituacaoDividaAtivaAI.ATIVA)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(1)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today.AddDays(-10))
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComDividaAtivaAI(dividaAtivaAI)
                .AdicionarAnuidade(anuidade1)
                .AdicionarAnuidade(anuidade2)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComUltimoPasso(ultimoPasso)
                .AdicionarPasso(ultimoPasso)
                .Criar();
        }
    }
}