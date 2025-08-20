namespace Data.Logic.Modules.Cadastro.Postagem
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem;

    public class ControlePostagemRepository : BaseRepositorio<ControlePostagem, ECreaContext>, IControlePostagemRepository
    {
        public ControlePostagem ObterUltimoPorNumero(string numero)
        {
            numero = numero.RemoveMascara();
            return ObterUltimo(x => x.NumeroAR == numero);
        }

        public bool NumeroARJaFoiUtilizado(string numero)
        {
            numero = numero.RemoveMascara();
            return Existe(x => x.NumeroAR == numero);
        }
    }
}