namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ReceberProcessoAdministrativoTest
    {
        private readonly IReceberProcessoAdministrativoService _service;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly Mock<IProcessoAdministrativoRepository> _repositorioProcessoAdministrativo;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;

        public ReceberProcessoAdministrativoTest()
        {
            _repositorioProcessoAdministrativo = new Mock<IProcessoAdministrativoRepository>();
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService  = new Mock<IConfiguracaoSistemaService>();
            var email = new Mock<IEnviarEmail>();
            var usuarioRepository = new Mock<IUsuarioRepository>();
            _usuarioLogado = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = (int)EGrupoAcesso.CREA, CPF = "04837694012", Nome = "Usuario Logado", Email = "email@gmail.com", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 1 } } };
            ConfigurarMock();

            _service = new ReceberProcessoAdministrativoService(_repositorioProcessoAdministrativo.Object, usuarioRepository.Object, email.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativoID_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_O_Recebimento()
        {
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = _service.Receber(1, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_O_Recebimento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativo_Que_Não_Tenha_Sido_Tramitado_Não_Deve_Permitir_O_Recebimento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            processoAdministrativo.UltimaAcaoValorID = EAcaoProcessoAdministrativo.Novo;
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativo_Que_O_Usuário_Logado_Não_Pertença_A_Área_Atual_Do_Processo_Não_Deve_Permitir_O_Recebimento()
        {
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, GrupoAcessoID = (int)EGrupoAcesso.CREA, CPF = "04837694012", Nome = "Usuario Logado", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 2 } } };
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativo_Já_Recebido_Não_Deve_Permitir_O_Recebimento()
        {
            var usuarioRecebimento = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            processoAdministrativo.UsuarioRecebimentoAtual = usuarioRecebimento;
            processoAdministrativo.UsuarioRecebimentoAtualID = usuarioRecebimento.UsuarioID;
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdministrativo_Válido_Para_Recebimento_Com_Usuário_Logado_Pertencendo_A_Área_Atual_Do_Processo_Deve_Permitir_O_Recebimento()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_ProcessoAdministrativo_Deve_Possuir_O_Campo_UsuarioRecebimentoAtualID_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioRecebimentoAtualID.HasValue);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_ProcessoAdministrativo_Deve_Possuir_O_Campo_UsuarioRecebimentoAtualID_Igual_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioRecebimentoAtualID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_ProcessoAdministrativo_Deve_Possuir_O_Campo_DataAtualizacao_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_Campo_DataAtualizacao_Do_ProcessoAdministrativo_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_ProcessoAdministrativo_Deve_Possuir_O_Campo_UsuarioAtualizacaoID_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_Campo_UsuarioAtualizacaoID_Do_ProcessoAdministrativo_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_A_Última_Ação_Do_Processo_Deve_Ser_Receber()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Receber);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_A_Ação_Do_Último_Histórico_Deve_Ser_A_Última_Ação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AcaoValorID, processoAdministrativo.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Recebimento_Realizado_O_UsuarioRecebimentoAtualID_Do_Último_Histórico_Deve_Ser_O_UsuarioRecebimentoAtualID_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValidoParaRecebimento();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);

            processoAdministrativo = _service.Receber(processoAdministrativo.ProcessoAdministrativoID, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().UsuarioRecebimentoAtualID, processoAdministrativo.UsuarioRecebimentoAtualID);
        }

        private void ConfigurarMock()
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            _repositorioProcessoAdministrativo.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoValidoParaRecebimento()
        {
            var areaAtual = AreaBuilder
               .CriarUmaNovaArea()
               .ComDescricao("Área Atual")
               .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
               .Criar();
            var historicoTramitado = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Tramitar)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComEmail(_usuarioLogado.Email)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Tramitar)
                .AdicionarHistorico(historicoTramitado)
                .Criar();
        }
    }
}