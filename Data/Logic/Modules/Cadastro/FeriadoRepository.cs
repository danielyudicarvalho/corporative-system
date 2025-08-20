namespace Data.Logic.Modules.Cadastro
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class FeriadoRepository : BaseRepositorio<Feriado, ECreaContext>, IFeriadoRepository
    {
        public DateTime ObterDiaUtilMaisProximo(DateTime data)
        {
            while (!EhDiaUtil(data))
                data = data.AddDays(1);

            return data;
        }

        public DateTime ObterDiaUtilAnterior(DateTime data)
        {
            while (!EhDiaUtil(data))
                data = data.AddDays(-1);

            return data;
        }

        public DateTime ObtemDiaUtilComExpedienteMaisProximo(DateTime data)
        {
            while (!PossuiExpediente(data))
                data = data.AddDays(1);

            return data;
        }

        public bool EhFeriado(DateTime data)
        {
            var dia = data.Day;
            var mes = data.Month;
            var ano = data.Year;

            var tipos = ObtemTiposDeferiado();

            return Existe(f => f.SituacaoValorID == ESituacao.ATIVO && tipos.Contains(f.TipoFeriadoValorID)
                && (f.Dia == dia && f.Mes == (EMes)mes || f.FeriadosAno.Any(fa => fa.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && fa.Dia == dia && fa.Mes == (EMes)mes && fa.Ano == ano)));
        }

        public bool PossuiExpediente(DateTime data)
        {
            var dia = data.Day;
            var mes = data.Month;
            var ano = data.Year;

            return !new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(data.DayOfWeek)
                && !Existe(f => f.SituacaoValorID == ESituacao.ATIVO && (f.Dia == dia && f.Mes == (EMes)mes || f.FeriadosAno.Any(fa => fa.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && fa.Dia == dia && fa.Mes == (EMes)mes && fa.Ano == ano)));
        }

        public bool EhDiaUtil(DateTime data)
        {
            return !new[] { DayOfWeek.Saturday, DayOfWeek.Sunday }.Contains(data.DayOfWeek) && !EhFeriado(data);
        }

        public List<DateTime> ObterTodasDatasSemExpedienteRestantesDoAnoAtual()
        {
            var mes = (EMes)Today.Month;
            var ano = Today.Year;
            var feirados = ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && (x.Mes == null && x.FeriadosAno.Any(y => y.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && y.Ano == ano && y.Mes >= mes) || x.Mes >= mes));

            return ConverteFeriadoEmData(feirados.ToList());
        }

        private List<DateTime> ConverteFeriadoEmData(List<Feriado> feriados)
        {
            var datas = new List<DateTime>();

            foreach (var feriado in feriados)
            {
                var ano = feriado.Dia == null ? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Ano : Today.Year;
                var mes = feriado.Mes ?? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Mes;
                var dia = feriado.Dia ?? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Dia;
                var data = new DateTime(ano, (int)mes, dia);

                datas.Add(data);
            }

            return datas;
        }

        private EFeriado[] ObtemTiposDeferiado()
        {
            return new[] { EFeriado.FEDERAL, EFeriado.ESTADUAL, EFeriado.MUNICIPAL };
        }

        public IEnumerable<Feriado> ObterFeriadosAtivosSemMesDia()
        {
            return ObterSomente(f => f.SituacaoValorID == ESituacao.ATIVO && !f.Mes.HasValue && !f.Dia.HasValue);
        }
    }
}