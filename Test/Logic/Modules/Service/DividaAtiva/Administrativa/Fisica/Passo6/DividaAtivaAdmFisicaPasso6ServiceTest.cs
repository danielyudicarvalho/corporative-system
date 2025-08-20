namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo6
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
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DividaAtivaAdmFisicaPasso6ServiceTest : BaseDividaAtivaAdmFisicaTest
    {
        private readonly DateTime _dataEnvioProtesto = Today;
        private readonly DateTime _dataProtesto = Today;
        private readonly int? _cartorioID = 1;

        [Test]
        public void Dada_Uma_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_A_Situação_Não_Seja_PréCadastro_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.GERADO;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Passo2_Não_Tenha_Sido_Preenchido_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DividaAtivaAI = null;
            dividaAtiva.Anuidades.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Passo4_Não_Tenha_Sido_Preenchido_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Cobrancas.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Envio_Do_Protesto_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dataEnvioProtesto = (DateTime?)null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Envio_Do_Protesto_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dataEnvioProtesto = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Envio_Do_Protesto_Seja_Menor_Que_A_Data_Da_Emissão_Da_CDA_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dividaAtiva = DividaAtiva();
            var dataEnvioProtesto = dividaAtiva.ObterCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA).CertidaoDividaAtiva.DataEmissao.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Protesto_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dataProtesto = (DateTime?)null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_O_Cartorio_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            int? cartorioID = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Protesto_Seja_Maior_Que_Hoje_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dataProtesto = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Foi_Informado_Protesto_E_A_Data_Do_Protesto_Seja_Menor_Que_A_Data_Do_Envio_Do_Protesto_Não_Deve_Permitir_Salvar_Dados_Do_Passo6()
        {
            var dataProtesto = _dataEnvioProtesto.AddDays(-1);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, dataProtesto, _cartorioID, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Em_Que_Não_Foi_Informado_Protesto_Não_Deve_Validar_Informações_CDA()
        {
            var dataEnvioProtesto = (DateTime?)null;
            var dataProtesto = (DateTime?)null;
            int? cartorioID = null;
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Cobrancas.ToList().ForEach(c => c.SituacaoValorID = ESituacaoDividaAtivaCobranca.CANCELADA);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, dataProtesto, cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Que_Não_Foi_Informado_Protesto_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Protesto()
        {
            var dataEnvioProtesto = (DateTime?)null;
            var dataProtesto = (DateTime?)null;
            int? cartorioID = null;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, dataProtesto, cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Que_Foi_Informado_Protesto_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Protesto()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_Protesto_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Protesto()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("167852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_Protesto_E_A_Cobrança_Esteja_Cancelada_A_Dívida_Ativa_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Protesto()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("167852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComDataEnvioProtesto(Today)
                .ComDataProtesto(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.CANCELADA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Uma_Edição_Em_Que_Não_Foi_Informado_Protesto_E_A_Cobrança_Esteja_Ativa_A_Dívida_Ativa_Não_Deve_Possuir_Cobrança_Ativa_Do_Tipo_Protesto()
        {
            var dataEnvioProtesto = (DateTime?)null;
            var dataProtesto = (DateTime?)null;
            var cartorioID = (int?)null;
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("167852369")
                .ComDataEmissao(Today.AddDays(-1))

                .ComDataProtesto(Today)
                .ComDataEnvioProtesto(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, dataEnvioProtesto, dataProtesto, cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.False(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
            Assert.AreEqual(null, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataEnvioProtesto);
            Assert.AreEqual(null, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataProtesto);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Que_Foi_Informado_Protesto_Os_Campos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
            Assert.AreEqual(_dataEnvioProtesto, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataProtesto);
            Assert.AreEqual(_dataEnvioProtesto, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataEnvioProtesto);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_Em_Uma_Edição_Em_Que_Foi_Informado_Protesto_Os_Campos_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var dividaAtiva = DividaAtiva();
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(15)
                .ComNumero("167852369")
                .ComDataEmissao(Today.AddDays(-1))
                .ComDataProtesto(Today.AddDays(-1))
                .ComDataEnvioProtesto(Today.AddDays(-1))
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobrancaCarta = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(20)
                .ComFase(dividaAtiva.FaseValorID)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.Protesto)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)
                .Criar();
            dividaAtiva.Cobrancas.Add(dividaAtivaCobrancaCarta);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);

            dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.Protesto));
            Assert.AreEqual(_dataEnvioProtesto, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataProtesto);
            Assert.AreEqual(_dataEnvioProtesto, dividaAtiva.ObterCobrancaPorTipo(ETipoCobrancaDividaAtiva.Protesto).CertidaoDividaAtiva.DataEnvioProtesto);
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Último_Passo_Da_Lista()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(dividaAtiva.UltimoPasso, dividaAtiva.Passos.LastOrDefault());
        }

        [Test]
        public void Dado_Salvar_Dados_Do_Passo6_Realizado_O_UltimoPasso_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Passo6()
        {
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(DividaAtiva);

            var dividaAtiva = _service.SalvarDadosPasso6(1, _dataEnvioProtesto, _dataProtesto, _cartorioID, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UltimoPasso != null);
            Assert.AreEqual(EPassoDividaAtiva.Passo_6________Informações_do_Protesto, dividaAtiva.UltimoPasso.PassoValorID);
        }

        private DividaAtiva DividaAtiva()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(20)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("68987725686")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(10)
                .ComNumeroProtocolo($"{Today.Year}126656789")
                .AdicionarInteressado(interessado)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var anuidade1 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(10)
                .ComExercicio(Today.Year - 6)
                .ComValorOriginal(500)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 6))
                .ComAnuidadeProfissionalID(50)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var anuidade2 = DividaAtivaAnuidadeBuilder
                .CriarUmaNovaDividaAtivaAnuidade()
                .ComDividaAtivaAnuidadeID(20)
                .ComExercicio(Today.Year - 6)
                .ComDataPrescricao(DataPrescricaoAnuidadePasso2(Today.Year - 6))
                .ComAnuidadeProfissionalID(60)
                .ComValorOriginal(600)
                .ComSituacao(ESituacaoDividaAtivaAnuidade.ATIVA)
                .Criar();
            var ultimoPasso = DividaAtivaAtualizacaoPassoBuilder
                .CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComDividaAtivaAtualizacaoPassoID(1)
                .ComPasso(EPassoDividaAtiva.Passo_4________Informações_da_CDA_____Certidão_de_Dívida_Ativa_________)
                .ComData(Today)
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
            var certidaoDividaAtiva = CertidaoDividaAtivaBuilder
                .CriarUmaNovaCertidaoDividaAtiva()
                .ComCertidaoDividaAtivaID(2)
                .ComNumero("123456")
                .ComDataEmissao(Today)
                .ComSituacao(ESituacaoCertidaoDividaAtiva.ATIVA)
                .Criar();
            var dividaAtivaCobranca = DividaAtivaCobrancaBuilder
                .CriarUmaNovaDividaAtivaCobranca()
                .ComDividaAtivaCobrancaID(1)
                .ComValor(100)
                .ComOrdem(DividaAtivaCobranca.NumeroOrdemInicial)
                .ComSituacao(ESituacaoDividaAtivaCobranca.ATIVA)
                .ComTipoCobranca(ETipoCobrancaDividaAtiva.CDA)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .ComCertidaoDividaAtiva(certidaoDividaAtiva)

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
                .AdicionarCobranca(dividaAtivaCobranca)
                .Criar();
        }
    }
}