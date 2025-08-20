namespace Test.Logic.Modules.Service.Processo.AutoInfracao.BloqueioCertidao
{
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class BloquearDesbloquearCertidaoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Um_Bloqueio_Ou_Desbloqueio_De_Emissão_De_Certidão_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Bloquer_Ou_Desbloquear_Emissão_De_Certidão()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Bloqueio_Ou_Desbloqueio_De_Emissão_De_Certidão_Em_Que_O_Processo_Administrativo_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Bloquer_Ou_Desbloquear_Emissão_De_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Com_A_Situação_Válida_Não_Deve_Permitir_Desbloquear_Emissão_De_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_A_Situação_Em_Pagamento_E_Possua_Parcelas_Em_Atraso_Não_Deve_Permitir_Desbloquear_Emissão_De_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.EM_PAGAMENTO;
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today.AddDays(-1))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            processoAutoInfracao.ConfissoesDeDivida.Add(confissaoDivida);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_A_Situação_Em_Pagamento_E_Não_Possua_Parcelas_Em_Atraso_O_Campo_BloquearEmissaoDeCertidao_Do_Processo_De_Auto_De_Infração_Deve_Ser_Falso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.EM_PAGAMENTO;
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            processoAutoInfracao.ConfissoesDeDivida.Add(confissaoDivida);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.BloquearEmissaoDeCertidao);
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_A_Situação_Em_Pagamento_E_Não_Possua_Parcelas_Em_Atraso_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Desbloquear_Emissão_de_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.EM_PAGAMENTO;
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            processoAutoInfracao.ConfissoesDeDivida.Add(confissaoDivida);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Realizado_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Com_A_Situação_Em_Pagamento_E_Não_Possua_Parcelas_Em_Atraso_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Desbloquear_Emissão_de_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.EM_PAGAMENTO;
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            processoAutoInfracao.ConfissoesDeDivida.Add(confissaoDivida);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão, processoAutoInfracao.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Certidão_Realizado_O_Campo_BloquearEmissaoDeCertidao_Do_Processo_De_Auto_De_Infração_Deve_Ser_Falso()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.BloquearEmissaoDeCertidao);
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_UltimaAcaoValorID_Do_Processo_De_Auto_De_Infração_Deve_Ser_Desbloquear_Emissão_de_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão, processoAutoInfracao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Desbloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_AcaoValorID_Do_Último_Histórico_Do_Processo_De_Auto_De_Infração_Deve_Ser_Desbloquear_Emissão_de_Certidão()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido(true);
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão, processoAutoInfracao.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Dado_Um_Bloqueio_Ou_Desbloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_DataAtualizacao_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido(false));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, processoAutoInfracao.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Bloqueio_Ou_Desbloqueio_De_Emissão_De_Certidão_Realizado_O_Campo_UsuarioAtualizacaoID_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido(false));

            var processoAutoInfracao = _service.BloquearDesbloquearEmissaoDeCertidao(1, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAutoInfracao.UsuarioAtualizacaoID);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido(bool comBloqueioDeCertidao)
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj(CpfCnpjInteressado)
                .ComNome($"Interessado {CpfCnpjInteressado}")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.JULGADO)
                .ComBloqueioDeEmissaoDeCertidao()
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            processoAutoInfracao.BloquearEmissaoDeCertidao = comBloqueioDeCertidao;
            return processoAutoInfracao;
        }
    }
}