namespace Test.Logic.Modules.Domain.Diaria.Cotacao
{
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using NUnit.Framework;
    using System.Collections.Generic;

    [TestFixture]
    public partial class DiariaCotacaoTest : BaseDomainTest
    {
        private readonly UsuarioLogado _usuarioLogadoValidoParaAutorizar = new UsuarioLogado
        {
            CPF = "31061756211",
            Email = "teste@teste.com.br",
            Nome = "Teste",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            UsuarioID = 100,
            PessoaID = 200,
            PessoaAreas = new List<PessoaArea> { new PessoaArea { Cargo = new Cargo { CargoID = (int)ECargo.PRESIDENTE }, CargoID = (int)ECargo.PRESIDENTE } }
        };
    }
}