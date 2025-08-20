namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios;
    using global::Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem;
    using global::Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using global::Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;
    using global::Domain.Logic.Services.Processo.Administrativo.ControlePostagem;
    using Moq;
    using System.Collections.Generic;

    public class BaseProcessoAdmPostagemServiceTest
    {
        protected readonly IProcessoAdmPostagemService _service;
        protected readonly Mock<IProcessoAdmPostagemRepository> _repository;
        protected readonly Mock<IProcessoAdmInteressadoRepository> _processoAdmInteressadoRepository;
        protected readonly Mock<IPessoaRepository> _pessoaRepository;
        protected readonly Mock<IDocumentoProcessoAdministrativoService> _documentoProcessoAdministrativoService;
        protected readonly Mock<IDocumentoService> _documentoService;
        protected readonly UsuarioLogado _usuarioLogado;
        protected readonly Mock<IControlePostagemRepository> _controlePostagemRepository;
        protected readonly Mock<IConvenioCorreiosRepository> _convenioCorreiosRepository;
        protected readonly Mock<IMotivoDevolucaoArRepository> _motivoDevolucaoArRepository;
        protected readonly Mock<IAnexoService> _anexoService;

        public BaseProcessoAdmPostagemServiceTest()
        {
            _repository = new Mock<IProcessoAdmPostagemRepository>();
            _processoAdmInteressadoRepository = new Mock<IProcessoAdmInteressadoRepository>();
            _pessoaRepository = new Mock<IPessoaRepository>();
            _documentoProcessoAdministrativoService = new Mock<IDocumentoProcessoAdministrativoService>();
            _documentoService = new Mock<IDocumentoService>();
            _controlePostagemRepository = new Mock<IControlePostagemRepository>();
            _convenioCorreiosRepository = new Mock<IConvenioCorreiosRepository>();
            _motivoDevolucaoArRepository = new Mock<IMotivoDevolucaoArRepository>();
            _anexoService = new Mock<IAnexoService>();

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
            ConfigurarMock();

            _service = new ProcessoAdmPostagemService(_repository.Object, _processoAdmInteressadoRepository.Object, _pessoaRepository.Object, _documentoProcessoAdministrativoService.Object, _documentoService.Object,_controlePostagemRepository.Object,_convenioCorreiosRepository.Object,_motivoDevolucaoArRepository.Object, _anexoService.Object);
        }

        private void ConfigurarMock()
        {
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAdmPostagem>())).Returns(true);
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAdmPostagem>())).Returns(true);
        }
    }
}