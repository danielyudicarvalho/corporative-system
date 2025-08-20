namespace Test.Logic.Modules.Service.Receituario.Credenciamento
{
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Receituario.Credenciamento;
    using global::Domain.Logic.Interfaces.Infra.Architecture;
    using global::Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using global::Domain.Logic.Interfaces.Service.Modules.Receiturario.Credenciamento;
    using global::Domain.Logic.Services.Receiturario.Credenciamento;
    using Moq;
    using System.Collections.Generic;

    public class BaseReceitaAgroCredenciamentoTest
    {
        protected readonly IReceitaAgroCredenciamentoService Service;
        protected readonly Mock<IReceitaAgroCredenciamentoRepository> Repository;
        protected readonly Mock<IPessoaRepository> PessoaRepository;
        protected readonly Mock<IUsuarioRepository> UsuarioRepository;
        protected readonly Mock<IProfissionalSistemaRepository> ProfissionalSistemaRepository;
        protected readonly Mock<IEnviarEmail> EnviarEmail;
        protected readonly UsuarioLogado UsuarioLogado;

        public BaseReceitaAgroCredenciamentoTest()
        {
            Repository = new Mock<IReceitaAgroCredenciamentoRepository>();
            PessoaRepository = new Mock<IPessoaRepository>();
            UsuarioRepository = new Mock<IUsuarioRepository>();
            ProfissionalSistemaRepository = new Mock<IProfissionalSistemaRepository>();
            EnviarEmail = new Mock<IEnviarEmail>();
            UsuarioLogado = new UsuarioLogado { CPF = "33256190537", Email = "teste@teste.com.br", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
            ConfigurarMock();

            Service = new ReceitaAgroCredenciamentoService(Repository.Object, PessoaRepository.Object, EnviarEmail.Object, UsuarioRepository.Object, ProfissionalSistemaRepository.Object);
        }

        private void ConfigurarMock()
        {
            Repository.Setup(_ => _.Atualizar(It.IsAny<ReceitaAgroCredenciamento>())).Returns(true);
            Repository.Setup(x => x.Inserir(It.IsAny<ReceitaAgroCredenciamento>())).Returns(true);
            EnviarEmail.Setup(_ => _.ObterMensagens()).Returns(new List<Mensagem>());
        }
    }
}