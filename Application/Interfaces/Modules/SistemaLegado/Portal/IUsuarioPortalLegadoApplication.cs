namespace Application.Interfaces.Modules.SistemaLegado.Portal
{
    using Architecture;
    using Application.ViewModel.SistemaLegado.Portal;
    using Domain.Logic.Entities.Legado.Portal;
    public interface IUsuarioPortalLegadoApplication : IBaseApplication<UsuarioPortalLegado>
    {
        bool Existe(string cpfCnpj);
        UsuarioPortalLegadoViewModel ResetSenhaPadrao(string cpfCnpj);
        UsuarioPortalLegadoViewModel ObterPorCpfCnpj(string cpfCnpj);
    }
}
