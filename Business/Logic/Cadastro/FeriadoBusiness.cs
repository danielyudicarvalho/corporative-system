namespace Business.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class FeriadoBusiness : BaseBusiness<Feriado>
    {
        private readonly IFeriadoRepository repository;

        public FeriadoBusiness()
        {
            repository = new FeriadoRepository();
        }

        public IQueryable<Feriado> ObterTodosAtivos()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO);
        }

        public Feriado Obter(int id)
        {
            return repository.Obter(x => x.FeriadoID == id);
        }

        public List<DateTime> ObterTodasDatasRestantesDoAnoAtual()
        {
            var mes = (EMes)DateTime.Today.Month;
            var ano = DateTime.Today.Year;

            var feirados = repository.ObterSomente(x => x.SituacaoValorID == ESituacao.ATIVO && ((x.Mes == null && x.FeriadosAno.Any(y => y.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && y.Ano == ano && y.Mes >= mes)) || x.Mes >= mes));

            return ConverteFeriadoEmData(feirados.ToList());
        }

        public List<DateTime> ConverteFeriadoEmData(List<Feriado> feriados)
        {
            var datas = new List<DateTime>();

            foreach (var feriado in feriados)
            {
                var ano = feriado.Dia == null ? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Ano : DateTime.Today.Year;
                var mes = feriado.Mes ?? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Mes;
                var dia = feriado.Dia ?? feriado.FeriadosAno.First(f => f.SituacaoValorID == ESituacaoFeriadoAno.ATIVO).Dia;
                var data = new DateTime(ano, (int)mes, (int)dia);

                datas.Add(data);
            }

            return datas;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        private EFeriado[] ObtemTiposDeferiado()
        {
            return new[] { EFeriado.FEDERAL, EFeriado.ESTADUAL, EFeriado.MUNICIPAL };
        }


        public bool EhFeriado(DateTime data)
        {
            var dia = data.Day;
            var mes = data.Month;
            var ano = data.Year;
            var tipos = ObtemTiposDeferiado();

            return repository.Existe(f => f.SituacaoValorID == ESituacao.ATIVO && tipos.Contains(f.TipoFeriadoValorID)
                                                                                        && (f.Dia == dia && f.Mes == (EMes)mes || f.FeriadosAno.Any(fa => fa.SituacaoValorID == ESituacaoFeriadoAno.ATIVO && fa.Dia == dia && fa.Mes == (EMes)mes && fa.Ano == ano)));
        }

        // se o próprio campo data for dia útil, retorna ele mesmo
        public DateTime ObterDiaUtilMaisProximo(DateTime data)
        {
            while (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday || EhFeriado(data))
                data = data.AddDays(1);

            return data;
        }
        /// <summary>
        /// Obtem dia util da data desejada, ex 5º dia util do mês atual
        /// </summary>
        /// <param name="data">Data inicial</param>
        /// <param name="dia">dia util desejado</param>
        /// <returns>data com dia util</returns>
        public DateTime ObterDiaUtilDesejado(DateTime data, int dia)
        {
            for (int i = dia - 1; i >= 0; i--)
            {
                if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday || EhFeriado(data))
                    i++;

                if (i > 0)
                    data = data.AddDays(1);
            }

            data = ObterDiaUtilMaisProximo(data);

            return data;
        }

    }
}
