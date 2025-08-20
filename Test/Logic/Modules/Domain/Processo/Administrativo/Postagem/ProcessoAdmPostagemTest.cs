namespace Test.Logic.Modules.Domain.Processo.Administrativo.Postagem
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public partial class ProcessoAdmPostagemTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public ProcessoAdmPostagemTest()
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
    }
}