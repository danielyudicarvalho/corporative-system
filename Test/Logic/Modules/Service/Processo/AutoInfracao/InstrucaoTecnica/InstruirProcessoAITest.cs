namespace Test.Logic.Modules.Service.Processo.AutoInfracao.InstrucaoTecnica
{
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class InstruirProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Instruir_Para_Relato_Em_Que_O_Processo_De_Auto_De_Infração_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.InstruirRelato(1, InstrucaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Para_Relato_Em_Que_O_Processo_De_Auto_De_Infração_Não_Esteja_Aguardando_Instrução_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.InstruirRelato(processoAutoInfracao.ProcessoAutoInfracaoID, InstrucaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Para_Relato_Em_Que_Analista_Técnico_Da_Instrução_Técnica_Do_Processo_De_Auto_De_Infração_Não_Seja_O_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.AnalistaTecnicoPessoaID += 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.InstruirRelato(processoAutoInfracao.ProcessoAutoInfracaoID, InstrucaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Para_Relato_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.InstruirRelato(processoAutoInfracao.ProcessoAutoInfracaoID, InstrucaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Para_Relato_Em_Que_O_Processo_Administrativo_Não_Esteja_Atribuído_Ao_Usuário_Logado_Deve_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicaoID += 1;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            processoAutoInfracao = _service.InstruirRelato(processoAutoInfracao.ProcessoAutoInfracaoID, InstrucaoTela(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Instruir_Para_Relato_Realizado_Os_Campos_Da_Instrução_Técnica_Devem_Ser_Os_Informados_Pelo_Usuário()
        {
            var instrucaoTela = InstrucaoTela();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoAutoInfracaoValido());

            var processoAutoInfracao = _service.InstruirRelato(1, instrucaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(instrucaoTela.Fundamentacao, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.Fundamentacao);
            Assert.AreEqual(instrucaoTela.SugestaoVoto, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SugestaoVoto);
            Assert.AreEqual(instrucaoTela.MotivoPenalidadeID, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.MotivoPenalidadeID);
            Assert.AreEqual(instrucaoTela.JustificativaPenalidade, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.JustificativaPenalidade);
            Assert.AreEqual(instrucaoTela.SituacaoPenalidadeValorID, processoAutoInfracao.ProcessoAIJulgamentoValido.InstrucaoTecnica.SituacaoPenalidadeValorID);
        }

        private ProcessoAIJulgamentoInstrucaoTecnica InstrucaoTela()
        {
            return ProcessoAIJulgamentoInstrucaoTecnicaBuilder
                .CriarUmaNovaInstrucaoTecnica()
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
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .Criar();
            var analistaTecnico = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var instrucaoTecnica = ProcessoAIJulgamentoInstrucaoTecnicaBuilder
                .CriarUmaNovaInstrucaoTecnica()
                .ComProcessoAIJulgamentoInstrucaoTecnicaID(10)
                .ComAnalistaTecnico(analistaTecnico)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(10)
                .Criar();
            var julgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(159)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComInstrucaoTecnica(instrucaoTecnica)
                .AdicionarInstrucaoTecnica(instrucaoTecnica)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO)
                .ComProcessoAIJulgamentoValido(julgamento)
                .Criar();
        }
    }
}