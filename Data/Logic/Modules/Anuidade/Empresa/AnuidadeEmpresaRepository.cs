using Commons.Util;
using Domain.Logic.ConstantTypes.Financeiro;

namespace Data.Logic.Modules.Anuidade.Empresa
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class AnuidadeEmpresaRepository : BaseRepositorio<AnuidadeEmpresa, ECreaContext>, IAnuidadeEmpresaRepository
    {
        public AnuidadeEmpresa ObterAnuidadePorParcelaID(int anuidadeEmpresaParcelaId)
        {
            return Obter(x => x.Parcelas.Any(p => p.AnuidadeEmpresaParcelaID == anuidadeEmpresaParcelaId));
        }

        public IQueryable<AnuidadeEmpresa> ObterAnuidadesAtivaPorEmpresaID(int empresaSistemaId)
        {
            return ObterSomente(x => x.EmpresaSistemaID == empresaSistemaId && x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        }

        public IQueryable<AnuidadeEmpresa> ObterAnuidadesAtivaPorTituloID(int tituloID)
        {
            return ObterSomente(x => x.TituloID == tituloID && x.SituacaoValorID == ESituacaoAnuidade.ATIVA);
        }

        public List<AnuidadeEmpresa> ObterAnuidadesComTituloRenegociacaoParaCancelamento(DateTime dataLimite)
        {
            var anuidade = context.AnuidadeEmpresa.SqlQuery("SELECT DISTINCT a.* FROM AnuidadeEmpresa a "
                 + " JOIN Titulo t ON t.TituloID = a.TituloID"
                 + " JOIN TituloRenegociacao tr ON tr.TituloDestinoID = t.TituloID"
                 + " LEFT JOIN TituloMovimento tm ON tm.TituloID = t.TituloID"
                 + " LEFT JOIN dbo.DividaAtivaAnuidade da ON da.AnuidadeEmpresaID = a.AnuidadeEmpresaID AND da.SituacaoValorID = 21"
                 + " WHERE tm.TituloID IS NULL AND  da.DividaAtivaAnuidadeID IS NULL  AND t.DataCadastro < '" + dataLimite.ToString("yyyy-MM-dd") + "' AND t.SituacaoValorID = 21").ToList<AnuidadeEmpresa>();

            return anuidade;
        }

        public List<int> ObterExerciciosEmAbertoParaGerarCobrancaAnuidade()
        {
            return ObterSomente(x => x.Ano < Today.Year
                && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.TotalParcelasPagas != x.TotalParcelas
                && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.DataPagamento.HasValue)).Select(a => a.Ano).Distinct().OrderBy(e => e).ToList();
        }

        public IQueryable<AnuidadeEmpresa> ObterParaGerarBoletoAutomaticoPorExercicio(int exercicio)
        {

            var lista = new[] { ETipoCriterioCobrancaAnuidade.Anuidade_PJ.ToInt32(), ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ.ToInt32() };

            return ObterSomente(x => x.Ano == exercicio
                                     && x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                     && x.TotalParcelasPagas == 0 && x.TotalParcelas == 1
                                     && x.Parcelas.Any(p => p.SituacaoValorID == ESituacaoAnuidade.ATIVA && !p.BoletoID.HasValue
                                                            && p.Guias.Any(g=>g.SituacaoValorID == ESituacaoGuia.ATIVO 
                                                                              && !g.BoletoID.HasValue
                                                                              && lista.Contains(g.CriterioCobranca.TipoCriterioCobrancaID))));
        }
    }
}