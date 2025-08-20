namespace Test.Logic.Modules.Domain.RecuperacaoCredito
{
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public partial class RecuperacaoCreditoTest
    {
        private readonly UsuarioLogado _usuarioLogado;
        private readonly DateTime _dataLimiteDebito = new DateTime(DateTime.Today.AddYears(-1).Year, (int)EMes.DEZEMBRO, 31);

        public RecuperacaoCreditoTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "94235276808", Email = "email@gmail.com", Nome = "Usuário", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }
    }
}