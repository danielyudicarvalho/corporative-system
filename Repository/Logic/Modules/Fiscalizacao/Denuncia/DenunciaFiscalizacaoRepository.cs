namespace Repository.Logic.Modules.Fiscalizacao.Denuncia
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using IFiscalizacao.Denuncia;

    public class DenunciaFiscalizacaoRepository : RepositorioGenerico<DenunciaFiscalizacao, FiscalizacaoContext>, IDenunciaFiscalizacaoRepository
    {
    }
}
