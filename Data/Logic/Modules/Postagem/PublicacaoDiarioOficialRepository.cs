namespace Data.Logic.Modules.Postagem
{
    using Data.Architecture;
    using Data.Logic.Context;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Postagem;
    public class PublicacaoDiarioOficialRepository : BaseRepositorio<PublicacaoDiarioOficial, ECreaContext>, IPublicacaoDiarioOficialRepository
    {
        public bool ExistePublicacao(ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID, int edicao, int secao, int pagina)
        {
            return Existe(x => x.TipoPublicacaoDiarioOficialValorID == tipoPublicacaoDiarioOficialValorID && x.Edicao == edicao && x.Secao == secao && x.Pagina == pagina); 
        }
    }
}
