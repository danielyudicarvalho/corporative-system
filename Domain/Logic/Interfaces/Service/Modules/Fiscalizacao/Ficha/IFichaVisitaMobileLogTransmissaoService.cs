namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha
{
    using Architecture;
    using Entities.Fiscalizacao.FichaVisita;

    public interface IFichaVisitaMobileLogTransmissaoService : IBaseService<FichaVisitaMobileLogTransmissao>
    {
        FichaVisitaMobileLogTransmissao GravarLog(FichaVisitaMobileLogTransmissao logTransmissaoFichaVisita);
    }
}