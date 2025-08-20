namespace Test.Logic.Modules.Service.Processo.AutoInfracao.RelatarJulgamento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public class ObterParaRelatarProcessoAITest : BaseProcessoAIServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(1, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Esteja_Bloqueado_Para_Distribuição_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.UsuarioBloqueioDistribuicaoID = _usuarioLogado.UsuarioID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Esteja_Com_A_Situação_Aguardando_Relato_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Atribuído_Ao_Usuário_Logado_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicaoID = null;
            processoAutoInfracao.ProcessoAdministrativo.UsuarioAtribuicao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Possua_Julgamento_Ativo_Não_Deve_Permitir_Carregar_Modal_Para_Relatar()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoValorID = ESituacaoProcessoAIJulgamento.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);

            var processoAIJulgamentoRelator = _service.ObterParaRelatar(processoAutoInfracao.ProcessoAutoInfracaoID, _usuarioLogado);

            Assert.False(processoAIJulgamentoRelator.EhValido, processoAIJulgamentoRelator.ObterMensagensPorExtenso());
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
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
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Relato")
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComNome("Interessado")
                .ComCpfCnpj("93799289631")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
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
            var infracao = InfracaoBuilder
                .CriarUmaNovaInfracao()
                .ComNome("Infração")
                .ComSituacao(ESituacao.ATIVO)
                .ComInfracaoID(1)
                .Criar();
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComPenalidadeID(1)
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
                .ComInfracao(infracao)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .ComUltimaAcao(EAcaoProcessoAutoInfracao.Distribuído)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Com_Defesa)
                .AdicionarJulgamento(julgamento)
                .ComProcessoAIJulgamentoValido(julgamento)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
        }
    }
}