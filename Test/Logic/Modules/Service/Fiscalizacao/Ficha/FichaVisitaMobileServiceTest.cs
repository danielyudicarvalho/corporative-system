namespace Test.Logic.Modules.Service.Fiscalizacao.Ficha
{
    using Builders.Fiscalizacao.Ficha;
    using global::Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using global::Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using global::Domain.Logic.Services.Fiscalizacao.Ficha;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class FichaVisitaMobileServiceTest
    {
        private readonly IFichaVisitaMobileService _service;
        private readonly Mock<IFichaVisitaRepository> _repository;
        private readonly Mock<IAreaRepository> _areaRepository;

        public FichaVisitaMobileServiceTest()
        {
            _repository = new Mock<IFichaVisitaRepository>();
            _repository.Setup(_ => _.Inserir(It.IsAny<FichaVisita>())).Returns(true);
            _areaRepository = new Mock<IAreaRepository>();

            _service = new FichaVisitaMobileService(_repository.Object, _areaRepository.Object);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Sem_Fiscal_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Sem_Numero_Mobile_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Com_Numero_Mobile_Ja_Existente_Não_Salvar()
        {
            _repository.Setup(_ => _.ExisteFichaMobile(It.IsAny<string>())).Returns(true);

            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.True(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Sem_Usuario_Tranmissao_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Sem_Usuario_De_Cadastro_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Sem_Endereco_Da_Obra_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Com_Endereco_Da_Obra_Sem_Coordenada_Geografica_Não_Salvar()
        {
            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoSemCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.False(inseriu);
        }

        [Test]
        public void Ficha_Mobile_Informada_uma_Nova_Ficha_Salvar()
        {
            _repository.Setup(_ => _.ExisteFichaMobile(It.IsAny<string>())).Returns(false);

            var ficha = FichaVisitaBuilder.CriarNovaFichaVisita()
                .ComFiscalPessoaID(151)
                .ComNumeroFichaVisitaMobile("2015455454545")
                .ComUsuarioTransmissaoID(25)
                .ComUsuarioCadastroID(25)
                .ComEnderecosObraServicoComCoordenada()
                .ComDataVisita(Today)
                .Criar();

            var inseriu = _service.InserirFicha(ficha);

            Assert.True(inseriu);
        }
    }
}