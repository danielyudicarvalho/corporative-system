namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using global::Domain.Logic.Entities.Reuniao.Convocacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao;
    using global::Domain.Logic.Services.Reuniao.Convocacao;
    using global::Commons.Util;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System;

    [TestFixture]
    public partial class ParticipanteReuniaoConvocacaoTest : BaseServiceTest
    {
        private readonly IParticipanteReuniaoConvocacaoService service;
        private readonly Mock<IReuniaoConvocacaoRepository> repository;
        private readonly Mock<IAnexoService> anexoService;
        private readonly Guid id = Guid.NewGuid();
        private readonly string nomeBanco = "testeBD";
        private readonly UsuarioLogado usuarioExterno = new UsuarioLogado {UsuarioID = 171, GrupoAcessoID = EGrupoAcesso.EXTERNO.ToInt32(), PessoaID =  171};

        public ParticipanteReuniaoConvocacaoTest()
        {
            repository = new Mock<IReuniaoConvocacaoRepository>();
            anexoService = new Mock<IAnexoService>();
            repository.Setup(s => s.Atualizar(It.IsAny<ReuniaoConvocacao>())).Returns(true);

            service = new ParticipanteReuniaoConvocacaoService(repository.Object, anexoService.Object);
        }
    }
}