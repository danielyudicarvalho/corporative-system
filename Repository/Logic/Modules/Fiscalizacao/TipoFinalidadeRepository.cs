namespace Repository.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using Architecture;
    using Context;
    using IFiscalizacao;

    public class TipoFinalidadeRepository : RepositorioGenerico<TipoFinalidade, FiscalizacaoContext>, ITipoFinalidadeRepository
    {
    }
}
