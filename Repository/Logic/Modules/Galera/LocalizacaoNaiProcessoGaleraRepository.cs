namespace Repository.Logic.Modules.Galera
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Galera;
    using IGalera;

    public class LocalizacaoNaiProcessoGaleraRepository : RepositorioGenerico<LocalizacaoAIProcessoGaleraPoco, GaleraInformaticaaContext>, ILocalizacaoAIProcessoGaleraRepository
    {
    }
}