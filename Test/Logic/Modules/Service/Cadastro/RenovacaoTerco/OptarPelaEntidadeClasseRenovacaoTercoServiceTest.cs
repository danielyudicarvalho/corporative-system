namespace Test.Logic.Modules.Service.Cadastro.RenovacaoTerco
{
    using Builders.Cadastro.RenovacaoTerco;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class OpcaoRenovacaoTercoServiceTest
    {
        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_O_Calendário_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_O_Calendário_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioEntidadeClasseValido();
            calendario.SituacaoValorID = ESituacaoCalendarioRenovacaoTerco.CANCELADO;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_O_Calendário_Informado_Já_Esteja_Encerrado_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioEntidadeClasseValido();
            calendario.DataFim = Today.AddDays(-1);
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_A_Entidade_De_Classe_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var opcaoTela = OpcaoEntidadeClasseTela();
            opcaoTela.EntidadeClasseCalendarioRenovacaoTercoID = null;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_A_Entidade_De_Classe_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Em_Que_A_Entidade_De_Classe_Não_Esteja_Ativa_Deve_Retornar_Quebra_De_Regra()
        {
            var entidadeClasse = EntidadeClasse();
            entidadeClasse.SituacaoValorID = ESituacaoEntidadeClasseCalendarioRenovacaoTerco.CANCELADA;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(entidadeClasse);

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_O_Campo_EntidadeClasseCalendarioRenovacaoTercoID_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var opcaoTela = OpcaoEntidadeClasseTela();
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(opcaoTela.EntidadeClasseCalendarioRenovacaoTercoID, opcao.EntidadeClasseCalendarioRenovacaoTercoID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_O_Campo_ProfissionalSistemaID_Deve_Ser_O_PessoaID_Do_Usuário_Logado()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.PessoaID, opcao.ProfissionalSistemaID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_O_Campo_SituacaoValorID_Deve_Ser_Ativo()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.ATIVO, opcao.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_O_Campo_DataCadastro_Deve_Ser_O_Dia_De_Hoje()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, opcao.DataCadastro.Date);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_O_Protocolo_Deve_Ser_Gerado_E_Ser_Do_Tipo_Pessoa_Física()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(OpcaoEntidadeClasseTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, opcao.Protocolo);
            Assert.AreEqual(ETipoProtocolo.Pessoa_Física, opcao.Protocolo.TipoProtocoloValorID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Entidade_De_Classe_Realizada_Em_Que_Exista_Opção_Anterior_A_Mesma_Deve_Ser_Cancelada()
        {
            var opcaoAnterior = OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendario(CalendarioEntidadeClasseValido())
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoOpcaoRenovacaoTerco.ATIVO)
                .ComOpcaoProfissionalRenovacaoTercoID(1159)
                .Criar();
            var opcaoTela = OpcaoEntidadeClasseTela();
            opcaoTela.OpcaoProfissionalRenovacaoTercoID = opcaoAnterior.OpcaoProfissionalRenovacaoTercoID;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioEntidadeClasseValido());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(opcaoAnterior);
            _entidadeClasseCalendarioRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(EntidadeClasse());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.CANCELADO, opcaoAnterior.SituacaoValorID);
            Assert.True(opcaoAnterior.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, opcaoAnterior.DataAtualizacao.Value.Date);
        }

        private OpcaoProfissionalRenovacaoTerco OpcaoEntidadeClasseTela()
        {
            return OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendarioRenovacaoTercoID(10)
                .ComEntidadeClasseCalendarioRenovacaoTercoID(10)
                .Criar();
        }
        private EntidadeClasseCalendarioRenovacaoTerco EntidadeClasse()
        {
            return EntidadeClasseCalendarioRenovacaoTercoBuilder
                .CriarUmaNovaEntidadeClasse()
                .ComEntidadeClasseCalendarioRenovacaoTercoID(10)
                .ComSituacao(ESituacaoEntidadeClasseCalendarioRenovacaoTerco.ATIVA)
                .Criar();
        }
        private CalendarioRenovacaoTerco CalendarioEntidadeClasseValido()
        {
            var calendario = CalendarioValido();
            calendario.TipoOpcaoValorID = ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE;
            return calendario;
        }
    }
}