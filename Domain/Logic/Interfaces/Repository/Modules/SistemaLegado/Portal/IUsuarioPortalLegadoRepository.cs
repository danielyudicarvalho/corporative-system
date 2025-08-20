namespace Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Portal
{
    using Domain.Logic.Entities.Legado.Portal;
    using Architecture;
    public interface  IUsuarioPortalLegadoRepository:IBaseRepositorio<UsuarioPortalLegado>
    {
        bool Existe(string cpfCnpj);
        bool ResetSenhaPadrao(string cpfCnpj);
        UsuarioPortalLegado ObterPorCpfCnpj(string cpfCnpj);
    }
}
