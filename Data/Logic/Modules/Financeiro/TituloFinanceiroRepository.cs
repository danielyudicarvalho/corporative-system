namespace Data.Logic.Modules.Financeiro
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;

    public class TituloFinanceiroRepository : BaseRepositorio<Titulo, ECreaContext>, ITituloFinanceiroRepository
    {
        private Expression<Func<Titulo, bool>> _predicado = c => true;

        public Titulo ObterUltimoTituloAtivoPorCriterioCobranca(int criterioCobrancaID, int pessoaID)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO && x.PessoaID == pessoaID && x.Guias.Any(t => t.CriterioCobrancaID == criterioCobrancaID));
        }

        public Titulo ObterPorNossoNumeroDeBoleto(string nossoNumero)
        {
            return Obter(x => x.Guias.Any(g => g.Boleto.NossoNumero == nossoNumero));
        }

        public Titulo ObterUltimoTituloAtivoPorAnoReferenciaETipoCriterioCobranca(int pessoaID, int ano, IList<ETipoCriterioCobranca> tiposCriterioCobranca)
        {
            return ObterUltimo(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO
                && x.PessoaID == pessoaID
                && x.Guias.Any(g => g.CriterioCobranca.AnoReferencia == ano && tiposCriterioCobranca.Cast<int>().AsEnumerable().Contains(g.CriterioCobranca.TipoCriterioCobrancaID)));
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(false, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(int[] exercicios, int? pessoaID = null)
        {
            return ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(true, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(false, pessoaID);
        }

        public IQueryable<Titulo> ObterAnuidadesDeRenegociacaoQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(int[] exercicios, int? pessoaID = null)
        {
            return ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(true, pessoaID);
        }

        public bool InserirEmLote(IList<Titulo> titulos)
        {
            try
            {
                //foreach (var titulo in titulos)
                //{
                //    if (!titulo.EhValido)
                //        context.Entry(titulo).State = EntityState.Detached;
                //    else
                //        context.Titulo.Add(titulo);
                //}

                context.Titulo.AddRange(titulos);
                return SalvarAlteracoes();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        private IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeProfissional(bool deRenegociacao, int? pessoaID = null)
        {
            _predicado = _predicado.And(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO
                && !x.RecuperacoesCreditos.Any()
                && x.Guias.Any()
                && x.Guias.Any(g => g.BoletoID.HasValue)
                && x.Pessoa is ProfissionalSistema);

            if (pessoaID.HasValue) _predicado = _predicado.And(x => x.PessoaID == pessoaID);

            var situacoes = new[] { ESituacaoAnuidade.ATIVA, ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO };
            if (deRenegociacao) return ObterRenegociacao(situacoes);

            _predicado = _predicado.And(x => new[]
            {
                ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Superior
            }.Contains((ETipoCriterioCobrancaAnuidade)x.TipoCriterioCobrancaID)
            && !x.AnuidadesProfissional.Any(ap => ap.TituloID == x.TituloID && situacoes.Contains(ap.SituacaoValorID)));

            return ObterSomente(_predicado);
        }
        private IQueryable<Titulo> ObterAnuidadesQueNaoEstaoinclusasNaTabelaAnuidadeEmpresa(bool deRenegociacao, int? pessoaID = null)
        {
            _predicado = PredicateBuilder.New<Titulo>();
            _predicado = c => true;

            _predicado = _predicado.And(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO
                && !x.RecuperacoesCreditos.Any()
                && x.Guias.Any()
                && x.Guias.All(g => g.BoletoID.HasValue)
                && x.Pessoa is EmpresaSistema);

            if (pessoaID.HasValue) _predicado = _predicado.And(x => x.PessoaID == pessoaID);

            var situacoes = new[] { ESituacaoAnuidade.ATIVA, ESituacaoAnuidade.CANCELADO_POR_COBRANÇA_DA_DÍVIDA_ATIVA, ESituacaoAnuidade.EM_RECUPERAÇÃO_DE_CRÉDITO };
            if (deRenegociacao)
            {
                _predicado = _predicado.And(x => ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ == (ETipoCriterioCobrancaAnuidade)x.TipoCriterioCobrancaID
                    && x.TitulosOrigem.All(to => !x.AnuidadesEmpresa.Any(ap => ap.Ano == to.DataVencimento.Value.Year && ap.TituloID == x.TituloID && ap.EmpresaSistemaID == x.PessoaID && situacoes.Contains(ap.SituacaoValorID))));
            }
            else
            {
                _predicado = _predicado.And(x => new[] { ETipoCriterioCobrancaAnuidade.Anuidade_PJ, ETipoCriterioCobrancaAnuidade.Anuidade_PJ________Solicitação_Registro }.Contains((ETipoCriterioCobrancaAnuidade)x.TipoCriterioCobrancaID)
                    && !x.AnuidadesEmpresa.Any(ap => ap.TituloID == x.TituloID && ap.EmpresaSistemaID == x.PessoaID && situacoes.Contains(ap.SituacaoValorID)));
            }

            return ObterSomenteComPredicado(_predicado);
        }
        private IQueryable<Titulo> ObterRenegociacao(ESituacaoAnuidade[] situacoes)
        {
            return dbSet.Where(x => x.SituacaoValorID == ESituacaoTitulo.ATIVO
                && !x.RecuperacoesCreditos.Any()
                && x.Guias.Any()
                && x.Guias.Any(g => g.BoletoID.HasValue)
                && x.Pessoa is ProfissionalSistema
                && new[]
                {
                    ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Superior
                }.Contains((ETipoCriterioCobrancaAnuidade)x.TipoCriterioCobrancaID)
                && x.TitulosOrigem.All(to => !x.AnuidadesProfissional.Any(ap => ap.Ano == to.DataVencimento.Value.Year && ap.TituloID == x.TituloID && situacoes.Contains(ap.SituacaoValorID)))).AsQueryable();
        }
    }
}