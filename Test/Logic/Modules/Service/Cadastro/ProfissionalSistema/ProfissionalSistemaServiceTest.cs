namespace Test.Logic.Modules.Service.Cadastro.ProfissionalSistema
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class ProfissionalSistemaServiceTest
    {
        private readonly Mock<IProfissionalSistemaRepository> _repository;
        private readonly UsuarioLogado _usuarioLogado;
        private readonly IProfissionalSistemaService _service;

        public ProfissionalSistemaServiceTest()
        {
            _repository = new Mock<IProfissionalSistemaRepository>();
            _repository.Setup(x => x.Atualizar(It.IsAny<ProfissionalSistema>())).Returns(true);
            _usuarioLogado = new UsuarioLogado { UsuarioID = 5, CPF = "12890151719", Nome = "Usuário Logado", GrupoAcessoID = (int)EGrupoAcesso.CREA };

            _service = new ProfissionalSistemaService(_repository.Object);
        }

        private ProfissionalSistema ProfissionalSistemaAtivo()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComCpfCnpj(_usuarioLogado.CPF)
                .ComNome(_usuarioLogado.Nome)
                .ComEnderecoDeCorrespondecia()
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            return ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
        }
    }
}