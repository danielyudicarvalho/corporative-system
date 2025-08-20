namespace Repository.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using Architecture;
    using Context;
    using IFiscalizacao;

    public class TipoServicoFinalidadeRepository : RepositorioGenerico<TipoServicoFinalidade, FiscalizacaoContext>, ITipoServicoFinalidadeRepository
    {
    }
}
