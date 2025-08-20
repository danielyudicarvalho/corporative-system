namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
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

    [TestFixture]
    public class AndamentoProcessoAdministrativoTest
    {
        private readonly IAndamentoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _processoRepository;
        private readonly Mock<IEnviarEmail> _email;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado;

        public AndamentoProcessoAdministrativoTest()
        {
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            _processoRepository = new Mock<IProcessoAdministrativoRepository>();
            _email = new Mock<IEnviarEmail>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            _usuarioRepository = new Mock<IUsuarioRepository>();
            _usuarioLogado = new UsuarioLogado { CPF = "74243246599", UsuarioID = 99, Nome = "Teste", PessoaAreas = new List<PessoaArea> { new PessoaArea { AreaID = 10, PessoaID = 1 } } };
            ConfigurarMock();

            _service = new AndamentoProcessoAdministrativoService(_processoRepository.Object, _email.Object, _usuarioRepository.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Informado_Um_ProcessoAdministrativoID_Não_Cadastrado_No_Banco_De_Dados_Ao_Atualizar_Retornar_Quebra_De_Regra()
        {
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            var processoID = 0;
            var descricao = "AAAAAAA";

            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Nao_Informar_Um_Texto_Ao_Atualizar_O_Andamento_Retornar_Quebra_De_Regra()
        {
            var processoID = 1;
            var descricao = string.Empty;
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Um_Texto_E_Atualizar_O_Andamento_Retornar_Sucesso()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAreaAtual(areaAtual)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_Validar_Os_Campos_Foram_Preenchidos()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAreaAtual(areaAtual)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, processo.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Alterar()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComAreaAtual(areaAtual)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_A_Alteração()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(50)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAreaAtual(areaAtual)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processoAdministrativo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Esteja_Nas_Áreas_Do_Usuário_Logado_Deve_Permitir_A_Alteração()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComAreaAtual(areaAtual)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processoAdministrativo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_De_Andamento_Realizada_A_Última_Ação_Do_Processo_Deve_Ser_Atualizar_o_Andamento()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAreaAtual(areaAtual)
                .Criar();
            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);

            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(processo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Atualizar_o_Andamento);
        }

        [Test]
        public void Ao_Atualizar_O_Andamento_Validar_Os_Campos_Do_Histórico_Foram_Preenchidos()
        {
            var processoID = 1;
            var descricao = "TESTE TESTE TESTE";
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome("Usuário Teste")
                .ComEmail("novo@teste.com")
                .Criar();
            var retornoProcesso = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("6565656565656")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAreaAtual(areaAtual)
                .Criar();

            _processoRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(retornoProcesso);
            _processoRepository.Setup(x => x.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            var processo = _service.Atualizar(processoID, descricao, _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            var hist = processo.Historicos.Last();

            Assert.AreEqual(descricao, hist.Descricao);
            Assert.AreEqual(_usuarioLogado.UsuarioID, hist.UsuarioAcaoID);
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
        }
    }
}
