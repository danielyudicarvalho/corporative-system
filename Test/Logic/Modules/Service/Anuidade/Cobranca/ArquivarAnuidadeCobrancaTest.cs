namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ArquivarAnuidadeCobrancaTest : BaseAnuidadeCobrancaTest
    {
        [Test]
        public void Dado_Um_Arquivamento_Em_Que_A_Cobrança_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Arquivar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Arquivar()
        {
            var anuidadeCobrancaArquivar = AnuidadeCobrancaArquivarTela();
            anuidadeCobrancaArquivar.Justificativa = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(anuidadeCobrancaArquivar, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Arquivar()
        {
            var anuidadeCobrancaArquivar = AnuidadeCobrancaArquivarTela();
            anuidadeCobrancaArquivar.ProcessoMotivoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(anuidadeCobrancaArquivar, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_O_Usuário_Logado_Não_Seja_Funcionário_Do_CREA_E_Não_Seja_O_Proprietário_Da_Cobrança_Não_Deve_Permitir_Arquivar()
        {
            var usuario = new UsuarioLogado { CPF = "99999999999", GrupoAcessoID = (int)EGrupoAcesso.EXTERNO, GrupoAcessoPerfilID = (int)EGrupoPerfil.EXTERNO, PerfilID = (int)EPerfil.PROFISSIONAL_DO_SISTEMA, UsuarioID = 33, PessoaID = 36 };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), usuario);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_A_Cobrança_Esteja_Com_As_Situações_Arquivada_Cancelada_Encaminhar_Para_Dívida_Ativa_Não_Deve_Permitir_Arquivar()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.SituacaoValorID = ESituacaoAnuidadeCobranca.ARQUIVADA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_A_Cobrança_Não_Possua_Anuidade_Quitada_Não_Deve_Permitir_Arquivar()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            anuidadeCobranca.ProfissionalSistema = profissionalSistema;
            anuidadeCobranca.ProfissionalSistemaID = profissionalSistema.PessoaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Em_Que_O_Processo_Administrativo_Da_Cobrança_Não_Esteja_Ativo_Não_Deve_Permitir_Arquivar()
        {
            var anuidadeCobranca = AnuidadeCobrancaValida();
            anuidadeCobranca.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobranca);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_Em_Que_A_Pessoa_NAo_Possua_Anuidade_Ativa_o_Processo_Administrativo_Da_Cobrança_Deve_Ser_Arquivado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdministrativo.ARQUIVADO, anuidadeCobranca.ProcessoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_SituaçãoValorID_Do_Processo_Administrativo_Da_Cobrança_Deve_Ser_Arquivado()
        {

            var anuidadeCobrancaBanco = AnuidadeCobrancaValida();
            foreach (var anuidade in anuidadeCobrancaBanco.ProfissionalSistema.AnuidadesProfissionalValidas)
                anuidade.SituacaoValorID =ESituacaoAnuidade.CANCELADA;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(anuidadeCobrancaBanco);
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdministrativo.ARQUIVADO, anuidadeCobranca.ProcessoAdministrativo.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_ProcessoMotivoID_Do_Processo_Administrativo_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var anuidadeCobrancaArquivarTela = AnuidadeCobrancaArquivarTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.ProcessoAdministrativo.ProcessoMotivoID.HasValue);
            Assert.AreEqual(anuidadeCobrancaArquivarTela.ProcessoMotivoID, anuidadeCobranca.ProcessoAdministrativo.ProcessoMotivoID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_Descricao_Do_Processo_Administrativo_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var anuidadeCobrancaArquivarTela = AnuidadeCobrancaArquivarTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(anuidadeCobranca.ProcessoAdministrativo.Descricao));
            Assert.AreEqual(anuidadeCobrancaArquivarTela.Justificativa, anuidadeCobranca.ProcessoAdministrativo.Descricao);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_SituaçãoValorID_Da_Cobrança_Deve_Ser_Aguardando_Assinatura()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.ARQUIVADA, anuidadeCobranca.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_ProcessoMotivoID_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var anuidadeCobrancaArquivarTela = AnuidadeCobrancaArquivarTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(anuidadeCobrancaArquivarTela, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.ProcessoMotivoID.HasValue);
            Assert.AreEqual(anuidadeCobrancaArquivarTela.ProcessoMotivoID, anuidadeCobranca.ProcessoMotivoID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_Justificativa_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Informado_Pelo_Usuário()
        {
            var anuidadeCobrancaArquivarTela = AnuidadeCobrancaArquivarTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(anuidadeCobrancaArquivarTela, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(anuidadeCobranca.Justificativa));
            Assert.AreEqual(anuidadeCobrancaArquivarTela.Justificativa, anuidadeCobranca.Justificativa);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_DataAtualizacao_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, anuidadeCobranca.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_UsuarioAtualizacaoID_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, anuidadeCobranca.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_SituaçãoValorID_Do_Último_Histórico_Da_Cobrança_Deve_Ser_Arquivada()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.ARQUIVADA, anuidadeCobranca.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_Justificativa_Do_Último_Histórico_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Ser_A_Justificativa_Da_Cobrança()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.False(string.IsNullOrWhiteSpace(anuidadeCobranca.Historicos.Last().Justificativa));
            Assert.AreEqual(anuidadeCobranca.Justificativa, anuidadeCobranca.Historicos.Last().Justificativa);
        }

        [Test]
        public void Dado_Um_Arquivamento_Realizado_O_Campo_ProcessoMotivoID_Do_Último_Histórico_Da_Cobrança_Deve_Estar_Preenchido_E_Deve_Ser_O_ProcessoMotivoID_Da_Cobrança()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(AnuidadeCobrancaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado());

            var anuidadeCobranca = _service.Arquivar(AnuidadeCobrancaArquivarTela(), _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.True(anuidadeCobranca.Historicos.Last().ProcessoMotivoID.HasValue);
            Assert.AreEqual(anuidadeCobranca.ProcessoMotivoID, anuidadeCobranca.Historicos.Last().ProcessoMotivoID);
        }

        private AnuidadeCobranca AnuidadeCobrancaArquivarTela()
        {
            return AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComJustificativa("Justificativa")
                .ComProcessoMotivoID(159)
                .Criar();
        }
        private AnuidadeCobranca AnuidadeCobrancaValida()
        {
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .Criar();
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComAnuidadeDoExercicioQuitada(Today.Year - 2, 500, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.AGUARDANDO_NOTIFICAÇÂO_DE_LANÇAMENTO)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
        private ProcessoAdministrativo ProcessoAdministrativoArquivado()
        {
            var processoAdministrativo = AnuidadeCobrancaValida().ProcessoAdministrativo;
            processoAdministrativo.ProcessoMotivoID = AnuidadeCobrancaArquivarTela().ProcessoMotivoID;
            processoAdministrativo.Descricao = AnuidadeCobrancaArquivarTela().Justificativa;
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            return processoAdministrativo;
        }
    }
}