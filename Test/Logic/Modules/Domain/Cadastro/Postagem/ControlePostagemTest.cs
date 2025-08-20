namespace Test.Logic.Modules.Domain.Cadastro.Postagem
{
    using Builders.Cadastro.Postagem;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Postagem;
    using NUnit.Framework;
    using System.Collections.Generic;
    using static System.DateTime;

    [TestFixture]
    public partial class ControlePostagemTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public ControlePostagemTest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "60259497274",
                Email = "teste@teste.com.br",
                Nome = "Usuário",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 10,
                PessoaID = 100,
                PessoaAreas = new List<PessoaArea>
                {
                    new PessoaArea{PessoaID = 100, AreaID = 200}
                }
            };
        }

        private ControlePostagem ControleTeste()
        {
            return ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Now)
                .ComUsuarioCadastroID(5)
                .ComCep("79037100")
                .ComBairro("Bairro")
                .ComNome("Nome")
                .ComNumero("150")
                .ComMunicipioID(150)
                .ComLogradouro("Logradouro")
                .ComNumeroAR("JT158504897BR")
                .ComBairro("Bairro")
                .ComUsuarioCadastroID(15)
                .ComComplemento("Complemento")
                .Criar();
        }
    }
}