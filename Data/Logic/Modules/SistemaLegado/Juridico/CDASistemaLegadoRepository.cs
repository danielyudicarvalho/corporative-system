namespace Data.Logic.Modules.SistemaLegado.Juridico
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Juridico;
    using System.Collections.Generic;
    using System.Linq;

    public class CDASistemaLegadoRepository : BaseRepositorio<CDAGaleraPoco, SistemaLegadoContext>, ICDASistemaLegadoRepository
    {
        public List<CDAGaleraPoco> ObterTodasPorNumeroProcessoCpfCnpjNumeroCertidao(CDAGaleraPoco cdaGaleraPoco)
        {
            cdaGaleraPoco.CpfCnpj = cdaGaleraPoco.CpfCnpj.RemoveMascara();
            cdaGaleraPoco.NumeroProcesso = cdaGaleraPoco.NumeroProcesso.RemoveMascara();
            cdaGaleraPoco.NumeroCertidao = string.IsNullOrWhiteSpace(cdaGaleraPoco.NumeroCertidao) ? null : cdaGaleraPoco.NumeroCertidao;

            var cdas = ObterSomente(x => x.CpfCnpj == cdaGaleraPoco.CpfCnpj && (cdaGaleraPoco.NumeroCertidao == null || x.NumeroCertidao == cdaGaleraPoco.NumeroCertidao))
                .ToList()
                .Where(x => x.NumeroProcesso.RemoveMascara().ToLower() == cdaGaleraPoco.NumeroProcesso.ToLower()).ToList();
            return cdas;
        }
    }
}