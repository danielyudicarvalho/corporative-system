namespace Test.Logic.Modules.Service.Reuniao.Incumbencia
{
    using System;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using global::Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia;
    using global::Domain.Logic.Services.Reuniao.Incumbencia;
    using global::Domain.Logic.Entities.Reuniao.Votacao;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using Test.Logic.Builders.Cadastro.PessoaJuridica;
    using Test.Logic.Builders.Administracao;
    using Moq;
    using NUnit.Framework;

    [TestFixture]
    public partial class IncumbenciaReuniaoTest
    {
        private readonly IIncumbenciaReuniaoService service;
        private readonly Mock<IReuniaoRepository> repository;
        private readonly Mock<INovoProcessoAdministrativoService> processoAdmService;
        private readonly Mock<IServicoRepository> servicoRepository;
        private readonly Mock<IPessoaJuridicaRepository> pessoaJuridicaRepository;
        private readonly Mock<IDocumentoProcessoAdministrativoService> documentoProcessoAdmService;
        private readonly Mock<IDocumentoService> documentoService;

        private UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 66 };

        private readonly Guid codigoReuniao = Guid.NewGuid();

        private readonly string NomeBanco = "ecreaArq";

        public IncumbenciaReuniaoTest()
        {
            repository = new Mock<IReuniaoRepository>();

            repository.Setup(x=>x.Atualizar(It.IsAny<Reuniao>())).Returns(true);

            processoAdmService = new Mock<INovoProcessoAdministrativoService>();
            servicoRepository = new Mock<IServicoRepository>();
            documentoProcessoAdmService = new Mock<IDocumentoProcessoAdministrativoService>();
            documentoService = new Mock<IDocumentoService>();
            

            servicoRepository
                .Setup(x => x.ObterPorDescricaoEAreaDeProcessoAdministrativo(It.IsAny<string>(), It.IsAny<int>()))
                .Returns(ServicoBuilder.CriarUmNovoServico().Criar());

            
            pessoaJuridicaRepository = new Mock<IPessoaJuridicaRepository>();
            
            pessoaJuridicaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()))
                .Returns(PessoaJuridicaBuilder.CriarUmaNovaPessoaJuridica().ComNome("Crea").ComRazaoSocial("Crea").ComCnpj("15417520000171").ComPessoaID(2).Criar());

            service = new IncumbenciaReuniaoService(repository.Object,processoAdmService.Object,servicoRepository.Object,pessoaJuridicaRepository.Object,documentoProcessoAdmService.Object,documentoService.Object);
        }
    }
}
