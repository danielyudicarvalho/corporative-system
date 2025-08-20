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
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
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
    public class AlterarProcessoAdministrativoTest
    {
        private readonly IAlterarProcessoAdministrativoService _service;
        private readonly Mock<IProcessoAdministrativoRepository> _repositorioProcessoAdministrativo;
        private readonly Mock<INotificacaoService> _notificacaoService;
        private readonly Mock<IMensagemPadraoService> _mensagemPadraoService;
        private readonly Mock<IConfiguracaoSistemaService> configuracaoSistemaService;
        private readonly UsuarioLogado _usuarioLogado;

        public AlterarProcessoAdministrativoTest()
        {
            _repositorioProcessoAdministrativo = new Mock<IProcessoAdministrativoRepository>();
            _notificacaoService = new Mock<INotificacaoService>();
            _mensagemPadraoService = new Mock<IMensagemPadraoService>();
            configuracaoSistemaService = new Mock<IConfiguracaoSistemaService>();
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "31061756211",
                Email = "teste@teste.com.br",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 33,
                PessoaID = 36,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea
                    {
                        AreaID = 10,
                        PessoaID = 1
                    }
                }
            };
            var usuarioRepository = new Mock<IUsuarioRepository>();
            var enviarEmail = new Mock<IEnviarEmail>();
            var repositorioArea = new Mock<IAreaRepository>();

            ConfigurarMock(repositorioArea);

            _service = new AlterarProcessoAdministrativoService(_repositorioProcessoAdministrativo.Object, repositorioArea.Object, usuarioRepository.Object, enviarEmail.Object, _notificacaoService.Object, _mensagemPadraoService.Object,configuracaoSistemaService.Object);
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_A_Alteração()
        {
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            var processoAdministrativoTela = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();

            var processoAdministrativo = _service.Alterar(processoAdministrativoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_A_Alteração()
        {
            var area = AreaBuilder
               .CriarUmaNovaArea()
               .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
               .ComDescricao("Área")
               .Criar();
            var processoAdministrativoNaoAtivo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtual(area)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativoNaoAtivo);
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();

            processoAdministrativo = _service.Alterar(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Alterar()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            processoAdministrativo.AreaAtualID = 1;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Esteja_Nas_Áreas_Do_Usuário_Logado_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            processoAdministrativo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            processoAdministrativo.NivelAcessos.ToList().ForEach(x => { x.SituacaoValorID = ESituacao.CANCELADO; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Esteja_No_Nível_De_Acesso_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Não_Tenha_Informado_O_Número_Do_Protocolo_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.NumeroProtocolo = string.Empty;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Não_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.DataGeracaoProtocolo = null;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Inválida_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.DataGeracaoProtocolo = MinValue;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_A_Data_Da_Geração_Do_Protocolo_Futura_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.DataGeracaoProtocolo = Today.AddDays(1);

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Que_Tenha_Informado_Um_Número_De_Protocolo_Que_Já_Tenha_Sido_Utilizado_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Serviço_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Servico = null;
            processoTela.ServicoID = 0;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Nível_De_Acesso_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.NivelAcessoValorID = 0;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_A_Área_Interessada_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.AreaInteressada = null;
            processoTela.AreaInteressadaID = 0;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_O_Assunto_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Assunto = null;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Tenha_Informado_Ao_Menos_Um_Interessado_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.Clear();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Sem_CpfCnpj_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.ToList().ForEach(i => { i.CpfCnpj = string.Empty; });

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Sem_Nome_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.ToList().ForEach(i => { i.Nome = string.Empty; });

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cpf_Inválido_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "99999999999"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Alterar(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cnpj_Inválido_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "99999999999999"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Alterar(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cpf_Inválido_Com_Quantidade_De_Caracteres_Menor_Que_11_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "123456789"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Alterar(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Cnpj_Inválido_Com_Quantidade_De_Caracteres_Menor_Que_14_Não_Deve_Gerar_Novo_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoAdministrativo.Interessados.ToList().ForEach(i => { i.CpfCnpj = "1234567898412"; });
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            processoAdministrativo = _service.Alterar(processoAdministrativo, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Com_Email_Inválido_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.ToList().ForEach(i => { i.Email = "email@email"; });

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Tenha_Informado_Interessado_Duplicado_Não_Deve_Permitir_A_Alteração()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.Add(processoTela.Interessados.Last());

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Físico_Alterado_O_Número_Do_Protocolo_Deve_Corresponder_Ao_Número_Do_Protocolo_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.NumeroProtocolo, processoTela.NumeroProtocolo);
        }

        [Test]
        public void Dado_Um_Processo_Físico_Alterado_A_Data_Da_Geração_Do_Protocolo_Deve_Corresponder_A_Data_Da_Geração_Do_Protocolo_Informada_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.DataGeracaoProtocolo, processoTela.DataGeracaoProtocolo);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Assunto_Deve_Corresponder_Ao_Assunto_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Assunto, processoTela.Assunto);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Área_Interessada_Deve_Corresponder_A_Área_Interessada_Informada_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.AreaInteressadaID, processoTela.AreaInteressadaID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Área_De_Origem_Deve_Corresponder_A_Área_De_Origem_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            var areaOrigemID = processoAdministrativo.AreaOrigemID;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.AreaOrigemID, areaOrigemID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Área_Atual_Deve_Corresponder_A_Área_Atual_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            var areaAtualID = processoAdministrativo.AreaAtualID;
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.AreaAtualID, areaAtualID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Nível_De_Acesso_Deve_Corresponder_Ao_Nível_De_Acesso_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.NivelAcessoValorID, processoTela.NivelAcessoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Serviço_Deve_Corresponder_Serviço_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.ServicoID, processoTela.ServicoID);
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Alterado_Para_Externo_Ou_Interno_Todos_Os_Usuários_Do_Nível_De_Acesso_Devem_Estar_Cancelados()
        {
            var processoAdministrativo = ObterProcessoFisicoRestritoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessos.Any());
            Assert.True(!processoAdministrativo.NivelAcessosAtivos.Any());
        }

        [Test]
        public void Dado_Um_Processo_Interno_Ou_Externo_Alterado_Para_Restrito_Deve_Possuir_Nível_De_Acesso_Ativo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessosAtivos.Any());
        }

        [Test]
        public void Dado_Um_Processo_Interno_Ou_Externo_Que_Já_Tenha_Sido_Restrito_Alterado_Para_Restrito_Deve_Possuir_Nível_De_Acesso_Ativo()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.EXCLUÍDO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            processoAdministrativo.NivelAcessos.Add(nivelAcesso);
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessosAtivos.Any());
        }

        [Test]
        public void Dado_Um_Processo_Interno_Ou_Externo_Alterado_Para_Restrito_O_Usuário_Logado_Deve_Estar_No_Nível_De_Acesso()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.NivelAcessosAtivos.Any(n => n.UsuarioID == _usuarioLogado.UsuarioID));
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Campo_DataAtualizacao_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Campo_DataAtualizacao_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Campo_UsuarioAtualizacaoID_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Campo_UsuarioAtualizacaoID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Última_Ação_Do_Processo_Deve_Ser_Alterar()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UltimaAcaoValorID, EAcaoProcessoAdministrativo.Alterar);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Ação_Do_Último_Histórico_Deve_Ser_A_Última_Ação_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AcaoValorID, processoAdministrativo.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Área_Interessada_Do_Último_Histórico_Deve_Ser_A_Área_Interessada_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaInteressadaID, processoAdministrativo.AreaInteressadaID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Descrição_Da_Área_Interessada_Do_Último_Histórico_Deve_Ser_A_Descrição_Da_Área_Interessada_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().AreaInteressadaDescricao, processoAdministrativo.AreaInteressadaDescricao);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Serviço_Do_Último_Histórico_Deve_Ser_O_Serviço_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().ServicoID, processoAdministrativo.ServicoID);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_O_Nível_De_Acesso_Do_Último_Histórico_Deve_Ser_O_Nível_De_Acesso_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().NivelAcessoValorID, processoAdministrativo.NivelAcessoValorID);
        }

        [Test]
        public void Dado_Um_Processo_Físico_Alterado_O_Número_Do_Protocolo_Do_Último_Histórico_Deve_Ser_O_Número_Do_Protocolo_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().NumeroProtocolo, processoAdministrativo.NumeroProtocolo);
        }

        [Test]
        public void Dado_Um_Processo_Físico_Alterado_A_Data_Da_Geração_Do_Protocolo_Do_Último_Histórico_Deve_Ser_A_Data_Da_Geração_Do_Protocolo_Do_Processo()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Historicos.Last().DataGeracaoProtocolo, processoAdministrativo.DataGeracaoProtocolo);
        }

        [Test]
        public void Dado_Um_Processo_Alterado_Os_Interessados_Que_Foram_Removidos_Pelo_Usuário_Devem_Estar_Excluídos()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Interessados.Where(x => processoTela.Interessados.All(p => p.CpfCnpj != x.CpfCnpj)).All(p => p.SituacaoValorID == ESituacao.EXCLUÍDO));
        }

        [Test]
        public void Dado_Um_Processo_Alterado_Em_Que_O_Interessado_Tenha_Sido_Informado_Com_Um_Nome_Diferente_O_Interessado_Deve_Ser_Atualizado()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.InteressadosAtivos.All(x => processoTela.Interessados.Any(p => p.CpfCnpj == x.CpfCnpj && p.Nome == x.Nome)));
        }

        [Test]
        public void Dado_Um_Processo_Alterado_Em_Que_O_Interessado_Tenha_Sido_Informado_Com_Um_Email_Diferente_O_Interessado_Deve_Ser_Atualizado()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();
            processoTela.Interessados.ToList().ForEach(interessado =>
            {
                var interessadoDB = processoAdministrativo.Interessados.LastOrDefault(i => i.CpfCnpj == interessado.CpfCnpj);
                if (interessadoDB == null) return;

                interessado.Nome = interessadoDB.Nome;
                interessadoDB.Email = $"email{interessadoDB.Email}";
            });

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.InteressadosAtivos.All(x => processoTela.Interessados.Any(p => p.CpfCnpj == x.CpfCnpj && p.Email == x.Email)));
        }

        [Test]
        public void Dado_Um_Processo_Alterado_A_Quantidade_De_Interessados_Ativos_Deve_Ser_A_Quantidade_De_Interessados_Informado_Pelo_Usuário()
        {
            var processoAdministrativo = ObterProcessoFisicoValidoParaAlteracao();
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var processoTela = ObterProcessoFisicoValidoParaAlteracaoTela();

            processoAdministrativo = _service.Alterar(processoTela, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.Interessados.Count(x => x.SituacaoValorID == ESituacao.ATIVO), processoTela.Interessados.Count);
        }

        private ProcessoAdministrativo ObterProcessoFisicoValidoParaAlteracao()
        {
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComEmail(_usuarioLogado.Email)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComEmail("email@gmail.com")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComEmail("email2@gmail.com")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var servico = new Servico { ServicoID = 1, Descricao = "Serviço" };
            var historicoNovo = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAreaAtual(area)
                .ComAreaInteressada(area)
                .ComServico(servico)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaInteressadaDescricao(area.Descricao)
                .ComAreaOrigem(area)
                .ComDataAcao(Today)
                .ComUsuarioAcaoID(_usuarioLogado.UsuarioID)
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComAreaInteressada(area)
                .ComAreaOrigem(area)
                .ComServico(servico)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .ComNumeroProtocolo("123456")
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Externo)
                .AdicionarHistorico(historicoNovo)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Receber)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAssunto("Novo Assunto")
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoFisicoRestritoValidoParaAlteracao()
        {
            var usuarioAtualizacao = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComEmail(_usuarioLogado.Email)
                .Criar();
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.ATIVO)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComPessoaID(1)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(2)
                .ComPessoaID(1)
                .ComCpfCnpj("45773816059")
                .ComNome("Interessado 2")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var servico = new Servico { ServicoID = 1, Descricao = "Serviço" };
            var historicoNovo = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAreaAtual(area)
                .ComAreaInteressada(area)
                .ComServico(servico)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaInteressadaDescricao(area.Descricao)
                .ComAreaOrigem(area)
                .ComDataAcao(Today)
                .ComUsuarioAcaoID(_usuarioLogado.UsuarioID)
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComAreaInteressada(area)
                .ComAreaOrigem(area)
                .ComServico(servico)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .ComNumeroProtocolo("123456")
                .ComDataGeracaoProtocolo(Today.AddDays(-1))
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .AdicionarNivelAcesso(nivelAcesso)
                .AdicionarHistorico(historicoNovo)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComUsuarioAtualizacao(usuarioAtualizacao)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Receber)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComAssunto("Assunto")
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoFisicoValidoParaAlteracaoTela()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoaID(2)
                .ComCpfCnpj("89456158900")
                .ComNome("Interessado Tela")
                .ComEmail("emailtela@gmail.com")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var interessado2 = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComPessoaID(1)
                .ComCpfCnpj("26926608970")
                .ComNome("Interessado 2")
                .ComEmail("email2@gmail.com")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID + 1)
                .ComDescricao("Área")
                .Criar();
            var servico = new Servico { ServicoID = 2, Descricao = "Serviço" };
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAreaInteressada(area)
                .ComServico(servico)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .ComNumeroProtocolo("1234567")
                .ComDataGeracaoProtocolo(Today.AddDays(-5))
                .AdicionarInteressado(interessado)
                .AdicionarInteressado(interessado2)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Receber)
                .ComAssunto("Assunto")
                .Criar();
        }
        private void ConfigurarMock(Mock<IAreaRepository> repositorioArea)
        {
            var mensagemPadrao = MensagemPadraoBuilder
                .CriarUmaNovaMensagemPadrao()
                .ComTitulo("Titulo")
                .ComMensagem("Mensagem")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();

            _mensagemPadraoService.Setup(_ => _.ObterMensagemPadraoAtiva(It.IsAny<ETipoMensagemPadrao>(), It.IsAny<object[]>())).Returns(mensagemPadrao);
            _repositorioProcessoAdministrativo.Setup(_ => _.ExisteProcessoPorNumeroDeProtocolo(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _repositorioProcessoAdministrativo.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdministrativo>())).Returns(true);
            repositorioArea.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new Area { AreaID = 1, Descricao = "Area Interessada" });
        }
    }
}