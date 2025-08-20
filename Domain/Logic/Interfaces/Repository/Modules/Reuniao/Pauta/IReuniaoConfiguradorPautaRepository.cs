namespace Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta
{
    using Architecture;
    using ConstantTypes;
    using Entities.Reuniao.Pauta;
    using System.Linq;

    public interface IReuniaoConfiguradorPautaRepository : IBaseRepositorio<ReuniaoConfiguradorPauta>
    {
        int? ObterMaiorSequenciaPorFinalidade(EFinalidadeReuniao finalidadeValorID, int? reuniaoConfiguradorPautaPaiID);
        bool ExisteSequenciaParaConfiguradorDePautaAtivo(int reuniaoConfiguradorPautaID, EFinalidadeReuniao finalidadeValorID, int sequencia);
        bool ExisteSequenciaParaConfiguradorDePautaFilhoAtivo(int reuniaoConfiguradorPautaID, int reuniaoConfiguradorPautaPaiID, EFinalidadeReuniao finalidadeValorID, int sequencia);
        IQueryable<ReuniaoConfiguradorPauta> ObterPaisAtivosPorFinalidade(EFinalidadeReuniao finalidadeValorID);
    }
}