namespace Test.Logic.Modules.Service.Cadastro.Pessoa.Simplificada
{
    using Builders.Cadastro;
    using Builders.Cadastro.Endereco;
    using Builders.Cadastro.PessoaFisica;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Autenticacao.GovBr;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using global::Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::Domain.Logic.Services.Cadastro.Pessoa.Simplificada;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public class NovaPessoaFisicaSimplificadaServiceTest
    {
        private readonly IPessoaSimplificadaService _service;
        private readonly Mock<IPessoaRepository> _pessoaRepository;
        private readonly Mock<IPessoaFisicaRepository> _pessoaFisicaRepository;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 1, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };

        public NovaPessoaFisicaSimplificadaServiceTest()
        {
            _pessoaRepository = new Mock<IPessoaRepository>();
            var pessoaService = new Mock<IPessoaService>();
            var usuarioService = new Mock<IUsuarioService>();
            _pessoaFisicaRepository = new Mock<IPessoaFisicaRepository>();
            _service = new PessoaSimplificadaService(_pessoaRepository.Object, usuarioService.Object, _pessoaFisicaRepository.Object, pessoaService.Object);
            _pessoaRepository.Setup(x => x.Inserir(It.IsAny<PessoaFisica>())).Returns(true);
            usuarioService.Setup(x => x.NovoUsuarioLeigo(It.IsAny<int>(), EOrigemCadastro.ECrea, It.IsAny<UsuarioLogado>())).Returns(new Usuario());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Pessoa_Fisica_Simplificada_E_Não_Informar_A_Pessoa_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = _service.NovaPF(null, true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Pessoa_Fisica_Com_Cpf_Que_Ja_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(true);

            var pessoaFisica = _service.NovaPF(PessoaTeste(), true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Pessoa_Fisica_Com_Email_Que_Ja_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var pessoaFisicaPorEmail = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .Criar();
            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>())).Returns(pessoaFisicaPorEmail);

            var pessoaFisica = _service.NovaPF(PessoaTeste(), true, _usuarioLogado);

            Assert.False(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Pessoa_Fisica_Que_Atenda_Todas_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _pessoaFisicaRepository.Setup(x => x.ObterPorEmail(It.IsAny<string>(), It.IsAny<int>()));

            var pessoaFisica = _service.NovaPF(PessoaTeste(), true, _usuarioLogado);

            Assert.True(pessoaFisica.EhValido, pessoaFisica.ObterMensagensPorExtenso());
        }

        private PessoaFisica PessoaTeste()
        {
            var endereco = EnderecoBuilder
                .CriarUmNovoEndereco()
                .ComTipoEndereco(ETipoEndereco.CORRESPONDÊNCIA)
                .ComSituacao(ESituacaoEndereco.ATIVO)
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComNumero("15545")
                .ComMunicipioID(154848)
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("71377182134")
                .ComEmail("teste@teste.com")
                .ComNome("Marcelo teste")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .AdicionarEndereco(endereco)
                .ComUsuarioCadastroID(5)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
        }
    }
}