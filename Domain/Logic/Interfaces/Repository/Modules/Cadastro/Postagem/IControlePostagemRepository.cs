namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem
{
    using Domain.Logic.Entities.Postagem;
    using Architecture;
    public interface IControlePostagemRepository : IBaseRepositorio<ControlePostagem>
    {
        ControlePostagem ObterUltimoPorNumero(string numero);
        bool NumeroARJaFoiUtilizado(string numero);
    }
}
