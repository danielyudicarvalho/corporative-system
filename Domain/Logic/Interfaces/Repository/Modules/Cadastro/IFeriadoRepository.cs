namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Architecture;
    using Entities.Cadastro;
    using System;
    using System.Collections.Generic;

    public interface IFeriadoRepository : IBaseRepositorio<Feriado>
    {
        DateTime ObterDiaUtilMaisProximo(DateTime data);
        DateTime ObterDiaUtilAnterior(DateTime data);
        DateTime ObtemDiaUtilComExpedienteMaisProximo(DateTime date);
        bool EhFeriado(DateTime data);
        bool EhDiaUtil(DateTime data);
        bool PossuiExpediente(DateTime data);
        List<DateTime> ObterTodasDatasSemExpedienteRestantesDoAnoAtual();
        IEnumerable<Feriado> ObterFeriadosAtivosSemMesDia();
    }
}