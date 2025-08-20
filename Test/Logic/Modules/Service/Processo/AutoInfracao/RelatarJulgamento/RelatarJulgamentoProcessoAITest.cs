namespace Test.Logic.Modules.Service.Processo.AutoInfracao.RelatarJulgamento
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class RelatarJulgamentoProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Relatar_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.Relatar(1, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Aguardando_Relato_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Em_Que_O_Processo_De_Auto_De_Infração_Esteja_Bloqueado_Para_Distribuição_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Atribuído_Ao_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicaoID = null;
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, RelatoValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Relatar_Realizado_O_Campo_SituacaoPenalidadeValorID_Do_ProcessoAIJulgamentoRelator_Do_Julgamento_Valido_Deve_Corresponder_A_Penalidade_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.SituacaoPenalidadeValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoPenalidadeValorID);
        }

        [Test]
        public void Dado_Relatar_Realizado_O_Campo_SituacaoValorID_Do_ProcessoAIJulgamentoRelator_Do_Julgamento_Valido_Deve_Corresponder_A_Penalidade_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.SituacaoValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.SituacaoValorID);
        }

        [Test]
        public void Dado_Relatar_Realizado_O_Campo_Fundamentacao_Do_ProcessoAIJulgamentoRelator_Do_Julgamento_Valido_Deve_Corresponder_A_Fundamentação_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Fundamentacao, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Fundamentacao);
        }

        [Test]
        public void Dado_Relatar_Realizado_O_Campo_Voto_Do_ProcessoAIJulgamentoRelator_Do_Julgamento_Valido_Deve_Corresponder_Ao_Voto_Informado_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Voto, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Voto);
        }

        [Test]
        public void Dado_Relatar_Realizado_O_Campo_Justificativa_Do_ProcessoAIJulgamentoRelator_Do_Julgamento_Valido_Deve_Corresponder_A_Justificativa_Informada_Pelo_Relator()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var relato = RelatoValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.Relatar(processoAutoInfracao.ProcessoAutoInfracaoID, relato, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relato.Justificativa, processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoRelator.Justificativa);
        }

        private ProcessoAIJulgamentoRelator RelatoValido()
        {
            return ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComSituacaoPenalidade(ESituacaoPenalidade.Manter_em_grau_mínimo)
                .ComFundamentacao("Fundamentação")
                .ComVoto("Sugestão")
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Relator")
                .Criar();
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelator(relator)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Câmara")
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoRelator(processoAIJulgamentoRelator)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComUltimaAcao(EAcaoProcessoAutoInfracao.Distribuído)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
        }
    }
}