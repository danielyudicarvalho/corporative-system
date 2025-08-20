namespace Domain.Logic.Interfaces.Service.Modules.Administracao
{
    using Architecture;
    using Entities.Administracao;
    using Entities.Autenticacao;
    public interface IAreaService : IBaseService<Area>
    {
        Area Cancelar(int areaID, UsuarioLogado usuarioLogado);
        Area Inserir(Area area, UsuarioLogado usuarioLogado);
        Area Editar(Area areaTela, UsuarioLogado usuarioLogado);
        Area InserirCargo(AreaCargo cargo, UsuarioLogado usuarioLogado);
        Area CancelarCargo(int areaID,int cargoID, UsuarioLogado usuarioLogado);
        Area ObterParaEditar(int areaID);
    }
}