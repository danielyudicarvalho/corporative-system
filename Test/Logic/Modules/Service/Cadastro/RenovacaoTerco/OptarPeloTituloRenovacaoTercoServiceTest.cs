namespace Test.Logic.Modules.Service.Cadastro.RenovacaoTerco
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.RenovacaoTerco;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class OpcaoRenovacaoTercoServiceTest
    {
        [Test]
        public void Dado_Salvar_Opção_De_Título_Em_Que_O_Calendário_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Em_Que_O_Calendário_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioTituloValido();
            calendario.SituacaoValorID = ESituacaoCalendarioRenovacaoTerco.CANCELADO;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Em_Que_O_Calendário_Informado_Já_Esteja_Encerrado_Deve_Retornar_Quebra_De_Regra()
        {
            var calendario = CalendarioTituloValido();
            calendario.DataFim = Today.AddDays(-1);
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(calendario);
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Em_Que_A_Título_Não_Seja_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var opcaoTela = OpcaoTituloTela();
            opcaoTela.ProfissionalTituloRenovacaoTercoID = null;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Em_Que_A_Título_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.False(opcao.EhValido, opcao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_O_Campo_ProfissionalTituloRenovacaoTercoID_Deve_Ser_O_Informado_Pelo_Usuário()
        {
            var opcaoTela = OpcaoTituloTela();
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(opcaoTela.ProfissionalTituloRenovacaoTercoID, opcao.ProfissionalTituloRenovacaoTercoID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_O_Campo_ProfissionalSistemaID_Deve_Ser_O_PessoaID_Do_Usuário_Logado()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.PessoaID, opcao.ProfissionalSistemaID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_O_Campo_SituacaoValorID_Deve_Ser_Ativo()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.ATIVO, opcao.SituacaoValorID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_O_Campo_DataCadastro_Deve_Ser_O_Dia_De_Hoje()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, opcao.DataCadastro.Date);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_O_Protocolo_Deve_Ser_Gerado_E_Ser_Do_Tipo_Pessoa_Física()
        {
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(OpcaoTituloTela(), _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreNotEqual(null, opcao.Protocolo);
            Assert.AreEqual(ETipoProtocolo.Pessoa_Física, opcao.Protocolo.TipoProtocoloValorID);
        }

        [Test]
        public void Dado_Salvar_Opção_De_Título_Realizada_Em_Que_Exista_Opção_Anterior_A_Mesma_Deve_Ser_Cancelada()
        {
            var opcaoAnterior = OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendario(CalendarioTituloValido())
                .ComProfissionalSistemaID(_usuarioLogado.PessoaID)
                .ComSituacao(ESituacaoOpcaoRenovacaoTerco.ATIVO)
                .ComOpcaoProfissionalRenovacaoTercoID(1159)
                .Criar();
            var opcaoTela = OpcaoTituloTela();
            opcaoTela.OpcaoProfissionalRenovacaoTercoID = opcaoAnterior.OpcaoProfissionalRenovacaoTercoID;
            _calendarioRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(CalendarioTituloValido());
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(opcaoAnterior);
            _profissionalTituloRenovacaoTercoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Titulo());

            var opcao = _service.SalvarOpcao(opcaoTela, _usuarioLogado);

            Assert.True(opcao.EhValido, opcao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoOpcaoRenovacaoTerco.CANCELADO, opcaoAnterior.SituacaoValorID);
            Assert.True(opcaoAnterior.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, opcaoAnterior.DataAtualizacao.Value.Date);
        }

        private OpcaoProfissionalRenovacaoTerco OpcaoTituloTela()
        {
            return OpcaoProfissionalRenovacaoTercoBuilder
                .CriarUmaNovaOpcao()
                .ComCalendarioRenovacaoTercoID(10)
                .ComProfissionalTituloRenovacaoTercoID(10)
                .Criar();
        }
        private ProfissionalTituloRenovacaoTerco Titulo()
        {
            var tituloProfissional = TituloProfissionalBuilder
                .CriarUmNovoTitulo()
                .ComTituloProfissionalID((int)ETituloProfissional.Engenheiro_de_Segurança_do_Trabalho)
                .ComTituloMasculino(ETituloProfissional.Engenheiro_de_Segurança_do_Trabalho.Descricao())
                .ComNivelFormacao(ENivelFormacao.GRADUAÇÃO)
                .ComGrupoCurso(EGrupoCurso.ENGENHARIA)
                .ComModalidadeCursoValorID((int)EModalidadeCurso.SEGURANÇA_DO_TRABALHO)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            return ProfissionalTituloRenovacaoTercoBuilder
                .CriarUmNovoTitulo()
                .ComProfissionalTituloRenovacaoTercoID(10)
                .ComTituloProfissional(tituloProfissional)
                .Criar();
        }
        private CalendarioRenovacaoTerco CalendarioTituloValido()
        {
            var calendario = CalendarioValido();
            calendario.TipoOpcaoValorID = ETipoRenovacaoTerco.OPÇÃO_DO_TÍTULO;
            return calendario;
        }
    }
}