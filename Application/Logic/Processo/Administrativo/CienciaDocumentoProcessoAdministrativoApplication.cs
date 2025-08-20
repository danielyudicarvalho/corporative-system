namespace Application.Logic.Processo.Administrativo
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Documento.Ciencia;

    public class CienciaDocumentoProcessoAdministrativoApplication : BaseApplication<ProcessoAdmDocumentoCiencia>, ICienciaDocumentoProcessoAdministrativoApplication
    {
        private readonly ICienciaDocumentoProcessoAdministrativoService _service;

        public CienciaDocumentoProcessoAdministrativoApplication(ICienciaDocumentoProcessoAdministrativoService service)
        {
            _service = service;
        }

        public ProcessoAdmDocumentoViewModel ValidarParaSolicitarCiencia(int processoAdmDocumentoID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.ValidarParaSolicitarCiencia(processoAdmDocumentoID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoAdmDocumentoViewModel>(processoAdmDocumento);
            viewModel.EhValido = processoAdmDocumento.EhValido;
            viewModel.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return viewModel;
        }

        public SolicitarCienciaDocumentoProcessoAdmViewModel SolicitarCiencia(SolicitarCienciaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumento = _service.SolicitarCiencia(Mapper.Map<SolicitarCienciaDocumentoProcessoAdmPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = processoAdmDocumento.EhValido;
            viewModel.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
            return viewModel;
        }

        public CienciaDocumentoProcessoAdmViewModel DarCiencia(CienciaDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.CienciasPorAreas.ForEach(processoAdmDocumentoCienciaID =>
            {
                var processoAdmDocumentoCiencia = _service.DarCiencia(new ProcessoAdmDocumentoCiencia { ProcessoAdmDocumentoCienciaID = processoAdmDocumentoCienciaID }, viewModel.Senha, usuarioLogado);
                viewModel.AdicionarMensagens(processoAdmDocumentoCiencia.ObterMensagens());
            });
            viewModel.CienciasPorUsuario.ForEach(processoAdmDocumentoCienciaID =>
            {
                var processoAdmDocumentoCiencia = _service.DarCiencia(new ProcessoAdmDocumentoCiencia { ProcessoAdmDocumentoCienciaID = processoAdmDocumentoCienciaID }, viewModel.Senha, usuarioLogado);
                viewModel.AdicionarMensagens(processoAdmDocumentoCiencia.ObterMensagens());
            });

            return viewModel;
        }

        public ProcessoAdmDocumentoCienciaViewModel ExcluirCiencia(int processoAdmDocumentoCienciaID, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumentoCiencia = _service.ExcluirCiencia(processoAdmDocumentoCienciaID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoAdmDocumentoCienciaViewModel>(processoAdmDocumentoCiencia);
            viewModel.EhValido = processoAdmDocumentoCiencia.EhValido;
            viewModel.AdicionarMensagens(processoAdmDocumentoCiencia.ObterMensagens());
            return viewModel;
        }
    }
}