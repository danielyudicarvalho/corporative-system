namespace Test.Logic.Modules.Service.Diaria.Autorizador
{
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Builders.Administracao;
    using Builders.Diaria;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using global::Domain.Logic.Interfaces.Service.Modules.Diaria;
    using global::Domain.Logic.Services.Diaria;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaAutorizadorServiceTest
    {
        private readonly UsuarioLogado _usuarioLogado;
        private readonly IDiariaAutorizadorService _service;
        private readonly Mock<ICargoRepository> _cargoRepository;
        private readonly Mock<IUsuarioRepository> usuarioRepository;
        private readonly Mock<IDiariaAutorizadorRepository> repository;

        public DiariaAutorizadorServiceTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            repository = new Mock<IDiariaAutorizadorRepository>();
            _cargoRepository = new Mock<ICargoRepository>();
            usuarioRepository = new Mock<IUsuarioRepository>();
            repository.Setup(_ => _.Inserir(It.IsAny<DiariaAutorizador>())).Returns(true);
            repository.Setup(_ => _.Atualizar(It.IsAny<DiariaAutorizador>())).Returns(true);

            _service = new DiariaAutorizadorService(repository.Object, _cargoRepository.Object,usuarioRepository.Object);
        }

        [Test]
        public void Dado_Inserir_Autorizador_Em_Que_O_Cargo_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var autorizador = _service.Inserir(AutorizadorInserirTela(), _usuarioLogado);

            Assert.False(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Autorizador_Realizada_A_Situação_Deve_Ser_Ativo()
        {
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());
            repository.Setup(x => x.ObterUltimoAtivo());

            var autorizador = _service.Inserir(AutorizadorInserirTela(), _usuarioLogado);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaAutorizador.ATIVO, autorizador.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Autorizador_Realizada_Os_Campos_De_Cadastro_Devem_Estar_Válidos()
        {
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());

            repository.Setup(x => x.ObterUltimoAtivo());

            var autorizador = _service.Inserir(AutorizadorInserirTela(), _usuarioLogado);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, autorizador.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, autorizador.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Inserir_Autorizador_Realizada_As_Informações_Devem_Corresponder_As_Informadas_Pelo_Usuário()
        {
            var autorizadorTela = AutorizadorInserirTela();
            _cargoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Cargo());

            repository.Setup(x => x.ObterUltimoAtivo());

            var autorizador = _service.Inserir(autorizadorTela, _usuarioLogado);

            Assert.True(autorizador.EhValido, autorizador.ObterMensagensPorExtenso());
            Assert.AreEqual(autorizadorTela.CargoID, autorizador.CargoID);
        }

        private DiariaAutorizador AutorizadorInserirTela()
        {
            return DiariaAutorizadorBuilder
                .CriarUmaNovaDiariaAutorizador()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .Criar();
        }
        private Cargo Cargo()
        {
            return CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
        }
    }
}