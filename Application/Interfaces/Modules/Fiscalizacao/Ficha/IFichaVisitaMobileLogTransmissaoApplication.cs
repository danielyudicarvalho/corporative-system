namespace Application.Interfaces.Modules.Fiscalizacao.Ficha
{
    using Architecture;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using ViewModel.Fiscalizacao.FichaVisita;

    public interface IFichaVisitaMobileLogTransmissaoApplication : IBaseApplication<FichaVisitaMobileLogTransmissao>
    {
        FichaVisitaMobileLogTransmissaoViewModel GravarLog();
    }
}