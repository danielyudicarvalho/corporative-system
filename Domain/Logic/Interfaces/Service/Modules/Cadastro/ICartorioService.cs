namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    public interface ICartorioService  : IBaseService<Cartorio>
    {
        Cartorio Inserir(Cartorio cartorio, UsuarioLogado usuarioLogado);
        Cartorio Cancelar(int cartorioID, UsuarioLogado usuarioLogado);
    }
}
