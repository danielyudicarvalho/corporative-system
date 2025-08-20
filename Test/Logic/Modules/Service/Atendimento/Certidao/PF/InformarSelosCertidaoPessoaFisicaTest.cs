namespace Test.Logic.Modules.Service.Atendimento.Certidao.PF
{
    using Builders.Atendimento.Certidao.PF;
    using Builders.Atendimento.Processo;
    using Builders.Atendimento.Solicitacao;
    using Builders.Financeiro;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Atendimento;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Atendimento.Certidao.PF;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Atendimento.Certidao.PF;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro;

    [TestFixture]
    public class InformarSelosCertidaoPessoaFisicaTest
    {
        private readonly ICertidaoPessoaFisicaService _service;
        private readonly Mock<ICertidaoPessoaFisicaRepository> _repository;
        private readonly Mock<IProcessoAutoInfracaoRepository> _processoAIRepository;
        private readonly Mock<IProfissionalSistemaService> _profissionalSistemaService;
        private readonly Mock<IArtRepository> _artRepository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IArtSistemaLegadoRepository> artLegadoRepository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Mock<IEnviarEmail> enviarEmail;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly Mock<IMensagemPadraoService> mensagemPadraoService;

        public InformarSelosCertidaoPessoaFisicaTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 33, PessoaID = 36 };
            _repository = new Mock<ICertidaoPessoaFisicaRepository>();
            _processoAIRepository = new Mock<IProcessoAutoInfracaoRepository>();
            _profissionalSistemaService = new Mock<IProfissionalSistemaService>();
            _artRepository = new Mock<IArtRepository>();
            artLegadoRepository = new Mock<IArtSistemaLegadoRepository>();
            enviarEmail = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            anexoService = new Mock<IAnexoService>();
            var processoAtendimentoRepository = new Mock<IProcessoAtendimentoRepository>();
            mensagemPadraoService = new Mock<IMensagemPadraoService>();

            _repository.Setup(_ => _.Atualizar(It.IsAny<CertidaoPessoaFisica>())).Returns(true);

            _service = new CertidaoPessoaFisicaService(_repository.Object, _profissionalSistemaService.Object, _processoAIRepository.Object, _artRepository.Object, artLegadoRepository.Object, processoAtendimentoRepository.Object,anexoService.Object,enviarEmail.Object,configuracaoSistemaService.Object, mensagemPadraoService.Object);
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_De_Uma_Certidão_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            var certidaoPessoaFisica = _service.InformarIntervaloSelos(IntervaloDeSelos(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_A_Situação_Da_Certidão_Não_Seja_Pendente_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.SituacaoValorID = ESituacaoCertidaoPessoaFisica.CANCELADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(IntervaloDeSelos(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_Tipo_Da_Certidão_Não_Seja_Acervo_Técnico_com_registro_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_sem_registro;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(IntervaloDeSelos(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_Crea_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, UsuarioID = 33, PessoaID = 36 };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(IntervaloDeSelos(), usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_A_Certidão_Possua_Titulo_Financeiro_Sem_Pagamento_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            certidaoPessoaFisica.Processo.Solicitacao.Titulos.ToList().ForEach(t => t.Saldo = t.Valor);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(IntervaloDeSelos(), _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_SeloInicial_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloInicial = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_SeloInicial_Seja_Menor_Ou_Igual_A_Zero_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloInicial = -1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_SeloFinal_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloFinal = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_SeloFinal_Seja_Menor_Ou_Igual_A_Zero_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloFinal = -1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_SeloFinal_Seja_Menor_Que_O_SeloInicial_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloFinal = 10;
            intervaloDeSelos.SeloInicial = 11;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Em_Que_O_Intervalo_De_Selo_Já_Tenha_Sido_Utilizado_Não_Deve_Permitir_Informar_Intervalo_De_Selos()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            intervaloDeSelos.SeloInicial = 10;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>())).Returns(intervaloDeSelos.SeloInicial.Value + 1);

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.False(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Realizada_O_Campo_SituaçãoValorID_Deve_Ser_Ativa()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoCertidaoPessoaFisica.ATIVA, certidaoPessoaFisica.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Realizada_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, certidaoPessoaFisica.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Realizada_O_Campo_DataAtualizacao_Deve_Estar_Preenchida_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, certidaoPessoaFisica.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Realizada_O_Campo_SeloInicial_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.SeloInicial.HasValue);
            Assert.AreEqual(intervaloDeSelos.SeloInicial, certidaoPessoaFisica.SeloInicial);
        }

        [Test]
        public void Dada_Uma_Informação_De_Intervalo_De_Selos_Realizada_O_Campo_SeloFinal_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            certidaoPessoaFisica = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(certidaoPessoaFisica.EhValido, certidaoPessoaFisica.ObterMensagensPorExtenso());
            Assert.True(certidaoPessoaFisica.SeloFinal.HasValue);
            Assert.AreEqual(intervaloDeSelos.SeloFinal, certidaoPessoaFisica.SeloFinal);
        }


        [Test]
        public void Ao_Informar_O_Intervalo_De_Selos_O_Campo_TipoSeloValorID_Deve_Estar_Preenchido_Com_Fisico()
        {
            var certidaoPessoaFisica = CertidaoPessoaFisicaValida();
            var intervaloDeSelos = IntervaloDeSelos();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(certidaoPessoaFisica);
            _repository.Setup(_ => _.ObterMaiorIntervaloDeSeloPorTipo(It.IsAny<ETipoSelo>()));

            var retorno = _service.InformarIntervaloSelos(intervaloDeSelos, _usuarioLogado);

            Assert.True(retorno.EhValido, retorno.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoSelo.Físico, retorno.TipoSeloValorID);
        }

        private CertidaoPessoaFisica IntervaloDeSelos()
        {
            return CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComCertidaoPessoaFisicaID(1)
                .ComSeloInicial(1)
                .ComSeloFinal(10)
                .Criar();
        }
        private CertidaoPessoaFisica CertidaoPessoaFisicaValida()
        {
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComValor(200)
                .ComSaldo(0)
                .Criar();
            var solicitacao = SolicitacaoBuilder
                .CriarUmaNovaSolicitacao()
                .ComSolicitacaoID(1)
                .AdicionarTitulo(titulo)
                .ComSituacao(ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO)
                .Criar();
            var processo = ProcessoBuilder
                .CriarUmNovoProcesso()
                .ComProcessoID(1)
                .ComSolicitacao(solicitacao)
                .Criar();
            return CertidaoPessoaFisicaBuilder
                .CriarUmaNovaCertidaoPessoaFisica()
                .ComCertidaoPessoaFisicaID(1)
                .ComSituacao(ESituacaoCertidaoPessoaFisica.PENDENTE)
                .ComTipoCertidao(ETipoCertidaoPF.Acervo_Técnico_com_registro)
                .ComProcesso(processo)
                .Criar();
        }
    }
}