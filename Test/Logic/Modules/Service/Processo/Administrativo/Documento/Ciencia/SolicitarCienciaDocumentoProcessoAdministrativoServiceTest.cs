namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento.Ciencia
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Poco.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Services.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class SolicitarCienciaDocumentoProcessoAdministrativoServiceTest : BaseDocumentoProcessoAdministrativoTest
    {
        private readonly ICienciaDocumentoProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdmDocumentoRepository> _processoAdmDocumentoRepository;
        private readonly Mock<IAreaRepository> _areaRepository;
        private readonly List<Area> _areasValidas;
        private readonly List<Usuario> _usuariosValidos;

        public SolicitarCienciaDocumentoProcessoAdministrativoServiceTest()
        {
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Área")
                .AdicionarPessoaArea(pessoaArea)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            _areasValidas = new List<Area> { area };
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            _usuariosValidos = new List<Usuario> { usuario };
            var processoAdmDocumentoCienciaRepository = new Mock<IProcessoAdmDocumentoCienciaRepository>();
            _processoAdmDocumentoRepository = new Mock<IProcessoAdmDocumentoRepository>();
            _areaRepository = new Mock<IAreaRepository>();
            _processoAdmDocumentoRepository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdmDocumento>())).Returns(true);

            _service = new CienciaDocumentoProcessoAdministrativoService(processoAdmDocumentoCienciaRepository.Object, ProcessoRepository.Object, UsuarioRepository.Object, Email.Object, _processoAdmDocumentoRepository.Object, _areaRepository.Object, NotificacaoService.Object, MensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Que_Não_Exista_Na_Base_De_Dados_Do_Crea_Não_Deve_Permitir_Solicitar_Ciência()
        {
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            var processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Que_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.SituacaoValorID = ESituacaoProcessoAdmDocumento.EXCLUÍDO;
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_O_ProcessoAdministrativo_Esteja_Com_A_Situação_Diferente_De_Ativo_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.SituacaoValorID = ESituacaoProcessoAdministrativo.INTERROMPIDO;
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_O_ProcessoAdministrativo_Não_Tenha_Recebido_Não_Deve_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.UsuarioRecebimentoAtualID = null;
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_A_Área_Atual_Do_ProcessoAdministrativo_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumento.Processo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_E_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.CANCELADO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumento.Processo.NivelAcessos.Add(nivelAcesso);
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { TodosOsUsuarios = true, ProcessoAdmDocumentoID = 1 }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Não_Foi_Informado_Ao_Menos_Um_Usuário_Ou_Área_Ou_Não_Foi_Marcado_A_Opção_Todos_Os_Usuário_Ou_Todas_As_Áreas_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(_areasValidas.AsQueryable());
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(_usuariosValidos.AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco(), UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_A_Opção_Todas_As_Áreas_E_Não_Possua_Áreas_Válidas_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterAreasAtivasQueContenhamPessoaAreaValidaComUsuarioAtivo()).Returns(new List<Area>().AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, TodasAsAreas = true }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_Uma_Área_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_Uma_Área_Que_Não_Esteja_Ativa_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Área")
                .AdicionarPessoaArea(pessoaArea)
                .ComSituacao(ESituacaoArea.CANCELADA)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_Uma_Área_Que_Esteja_Ativa_E_Não_Possua_PessoaArea_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Área")
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_Uma_Área_Que_Ja_Tenha_Sido_Solicitada_A_Ciência_E_Que_A_Solicitação_Esteja_Ativa_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var solicitacaoCienciaAtiva = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComAreaNotificada(_areasValidas.First())
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Ciencias.Add(solicitacaoCienciaAtiva);
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoCienciaAtiva.AreaNotificada);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { _areasValidas.First().AreaID } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informada_A_Opção_Todos_Os_Usuários_E_Não_Possua_Usuários_Válidos_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterUsuariosLotadosEmAreasAtivas()).Returns(new List<Usuario>().AsQueryable());

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, TodosOsUsuarios = true }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informado_Um_Usuário_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informado_Um_Usuário_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.CANCELADO)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informado_Um_Usuário_Que_Esteja_Ativo_E_Não_Possua_PessoaArea_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { 1 } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_Foi_Informado_Um_Usuário_Que_Ja_Tenha_Sido_Solicitada_A_Ciência_E_Que_A_Solicitação_Esteja_Ativa_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var solicitacaoCienciaAtiva = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComUsuarioNotificado(_usuariosValidos.First())
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Ciencias.Add(solicitacaoCienciaAtiva);
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(solicitacaoCienciaAtiva.UsuarioNotificado);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { _usuariosValidos.First().UsuarioID } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_ProcessoAdmDocumento_Em_Que_O_ProcessoAdministrativo_Seja_Restrito_Em_Que_Foi_Informado_Um_Usuário_Que_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Solicitar_Ciência()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Processo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdmDocumento.Processo.NivelAcessos.Add(nivelAcesso);
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } }, UsuarioLogado);

            Assert.False(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_De_Um_ProcessoAdmDocumento_Em_Que_Os_Usuários_Ou_Áreas_Já_Tenham_Dado_Visto_O_Campo_DataVisto_Do_ProcessoAdmDocumento_Não_Deve_Possuir_Valor()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var solicitacaoCienciaAtiva = ProcessoAdmDocumentoCienciaBuilder
                .CriarUmaNovoProcessoAdmDocumentoCiencia()
                .ComUsuarioNotificado(_usuariosValidos.First())
                .ComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                .ComDataVisto(Today)
                .ComUsuarioVistoID(1)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            processoAdmDocumento.Ciencias.Add(solicitacaoCienciaAtiva);
            processoAdmDocumento.DataVisto = solicitacaoCienciaAtiva.DataVisto;
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);

            processoAdmDocumento = _service.SolicitarCiencia(new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } }, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(!processoAdmDocumento.DataVisto.HasValue);
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_A_Situação_Das_Ciências_Adicionadas_Devem_Estar_Ativas()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.Any(c => c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO));
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_A_Data_De_Cadastro_Das_Ciências_Adicionadas_Devem_Corresponder_Ao_Dia_De_Hoje()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.Any(c => c.DataCadastro.Date == Today));
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_O_Usuário_De_Cadastro_Das_Ciências_Adicionadas_Devem_Corresponder_Ao_Usuário_Logado()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.All(c => c.UsuarioCadastroID == UsuarioLogado.UsuarioID));
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_Em_Que_Um_Usuário_Foi_Informado_O_UsuarioNotificadoID_Das_Ciências_Adicionadas_Devem_Estar_Preenchidos()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID + 10)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .SendoFuncionarioDoCrea()
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            UsuarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(usuario);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, UsuariosSolicitarCiencia = new List<int> { usuario.UsuarioID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.All(c => c.UsuarioNotificadoID.HasValue));
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_Em_Que_Uma_Área_Foi_Informada_A_AreaNotificadaID_Das_Ciências_Adicionadas_Devem_Estar_Preenchidas()
        {
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Área")
                .AdicionarPessoaArea(pessoaArea)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { area.AreaID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.All(c => c.AreaNotificadaID.HasValue));
        }

        [Test]
        public void Dada_Uma_Solicitação_Realizada_A_AreaCadastroID_Deve_Corresponder_A_AreaAtualID_Do_Processo_Administrativo()
        {
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(1)
                .ComDescricao("Área")
                .AdicionarPessoaArea(pessoaArea)
                .ComSituacao(ESituacaoArea.ATIVA)
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoValido();
            _processoAdmDocumentoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmDocumento);
            _areaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(area);
            var solicitarCienciaDocumentoProcessoAdmPoco = new SolicitarCienciaDocumentoProcessoAdmPoco { ProcessoAdmDocumentoID = 1, AreasSolicitarCiencia = new List<int> { area.AreaID } };

            processoAdmDocumento = _service.SolicitarCiencia(solicitarCienciaDocumentoProcessoAdmPoco, UsuarioLogado);

            Assert.True(processoAdmDocumento.EhValido, processoAdmDocumento.ObterMensagensPorExtenso());
            Assert.True(processoAdmDocumento.Ciencias.All(c => c.AreaCadastroID == processoAdmDocumento.Processo.AreaAtualID));
        }

        private ProcessoAdmDocumento ProcessoAdmDocumentoValido()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComAreaCadastro(areaAtual)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarDocumento(documento)
                .Criar();

            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
        }
    }
}