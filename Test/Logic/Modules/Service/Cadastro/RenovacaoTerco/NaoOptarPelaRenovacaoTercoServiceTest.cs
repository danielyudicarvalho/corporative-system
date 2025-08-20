namespace Test.Logic.Modules.Service.Cadastro.RenovacaoTerco
{
    using Builders.Cadastro.RenovacaoTerco;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class OpcaoRenovacaoTercoServiceTest
    {
        [Test]
        public void Dado_Não_Optar_Em_Que_O_Calendário_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Não_Optar_Em_Que_O_Calendário_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioValido();
            calendario.SituacaoValorID = ESituacaoCalendarioRenovacaoTerco.CANCELADO;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Não_Optar_Em_Que_O_Calendário_Informado_Já_Esteja_Encerrado_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioValido();
            calendario.DataFim = Today.AddDays(-1);
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Não_Optar_Realizado_Em_Que_O_Calendário_Seja_De_Opção_De_Título_O_Campo_NaoOptouValorID_Deve_Ser_Do_Tipo_Título()
        {
            var calendario = CalendarioValido();
            calendario.TipoOpcaoValorID = ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoNaoOptouRenovacaoTerco.Título, opcao.NaoOptouValorID);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_Em_Que_O_Calendário_Seja_De_Opção_De_Entidade_De_Classe_O_Campo_NaoOptouValorID_Deve_Ser_Do_Tipo_Entidade_De_Classe()
        {
            var calendario = CalendarioValido();
            calendario.TipoOpcaoValorID = ETipoRenovacaoTerco.OPÇÃO_DA_ENTIDADE_DE_CLASSE;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoNaoOptouRenovacaoTerco.Entidade_de_Classe, opcao.NaoOptouValorID);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_O_Campo_ProfissionalSistemaID_Deve_Ser_O_PessoaID_Do_Usuário_Logado()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioValido());

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.PessoaID, opcao.ProfissionalSistemaID);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_O_Campo_SituacaoValorID_Deve_Ser_Ativo()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioValido());

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.ATIVO, opcao.SituacaoValorID);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_O_Campo_DataCadastro_Deve_Ser_O_Dia_De_Hoje()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioValido());

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, opcao.DataCadastro.Date);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_O_Protocolo_Deve_Ser_Gerado_E_Ser_Do_Tipo_Pessoa_Física()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioValido());

            var opcao = _service.NaoOptar(OpcaoNaoOptarTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, opcao.Protocolo);
            Assert.AreEqual(ETipoProtocolo.Pessoa_Física, opcao.Protocolo.TipoProtocoloValorID);
        }

        [Test]
        public void Dado_Não_Optar_Realizado_Em_Que_Exista_Opção_Anterior_A_Mesma_Deve_Ser_Cancelada()
        {
            var opcaoAnterior = OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendario(CalendarioValido())
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoOpcaoRenovacaoTerco.ATIVO)
                .ComOpcaoProfissionalRenovacaoTercoID(1159)
                .Criar();
            var opcaoTela = OpcaoNaoOptarTela();
            opcaoTela.OpcaoProfissionalRenovacaoTercoID = opcaoAnterior.OpcaoProfissionalRenovacaoTercoID;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioValido());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(opcaoAnterior);

            var opcao = _service.NaoOptar(opcaoTela, _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.CANCELADO, opcaoAnterior.SituacaoValorID);
            Assert.True(opcaoAnterior.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, opcaoAnterior.DataAtualizacao.Value.Date);
        }

        private OpcaoProfissionalRenovacaoTerco OpcaoNaoOptarTela()
        {
            return OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendarioRenovacaoTercoID(10)
                .Criar();
        }
    }
}