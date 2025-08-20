namespace Domain.Logic.Interfaces.Service.Modules.GestaoDocumento
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.GestaoDocumento;

    public interface IGeDocPalavraChaveService : IBaseService<GeDocPalavraChave>
    {
        GeDocPalavraChave Inserir(string descricao, UsuarioLogado usuarioLogado);
    }
}