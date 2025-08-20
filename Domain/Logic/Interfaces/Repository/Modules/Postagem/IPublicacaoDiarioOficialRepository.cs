namespace Domain.Logic.Interfaces.Repository.Modules.Postagem
{
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Repository.Architecture;
    public interface IPublicacaoDiarioOficialRepository : IBaseRepositorio<PublicacaoDiarioOficial>
    {
        bool ExistePublicacao(ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID, int edicao, int secao, int pagina);
    }
}
