namespace Application.Logic.SistemaLegado.Portal
{
    using Architecture;
    using Application.ViewModel.SistemaLegado.Portal;
    using global::AutoMapper;
    using Domain.Logic.Entities.Legado.Portal;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Portal;
    using Application.Interfaces.Modules.SistemaLegado.Portal;

    public class UsuarioPortalLegadoApplication : BaseApplication<UsuarioPortalLegado>, IUsuarioPortalLegadoApplication
    {
        private readonly IUsuarioPortalLegadoRepository repository;

        public UsuarioPortalLegadoApplication(IUsuarioPortalLegadoRepository repository)
        {
            this.repository = repository;
        }

        public bool Existe(string cpfCnpj)
        {
            return repository.Existe(cpfCnpj);
        }

        public UsuarioPortalLegadoViewModel ResetSenhaPadrao(string cpfCnpj)
        {
            var viewModel = ObterPorCpfCnpj(cpfCnpj);
            if (viewModel == null) return null;

            viewModel.ResetSenhaPadrao(repository.ResetSenhaPadrao(cpfCnpj));

            return viewModel;
        }

        public UsuarioPortalLegadoViewModel ObterPorCpfCnpj(string cpfCnpj)
        {
            var usuario = repository.ObterPorCpfCnpj(cpfCnpj);

            return Mapper.Map<UsuarioPortalLegadoViewModel>(usuario);
        }
    }
}
