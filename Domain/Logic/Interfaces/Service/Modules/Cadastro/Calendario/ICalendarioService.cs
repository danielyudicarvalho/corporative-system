namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Calendario
{
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.Cadastro.Calendario;
    public interface ICalendarioService :IBaseService<Calendario>
    {
        Calendario Inserir(Calendario calendario, UsuarioLogado usuarioLogado);
        Calendario Editar(Calendario calendario, UsuarioLogado usuarioLogado);
        Calendario Cancelar(int calendarioID, UsuarioLogado usuarioLogado);
        Calendario ObterParaEditar(int id);
    }
}
