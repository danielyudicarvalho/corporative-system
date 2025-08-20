using System;
using System.Collections.Generic;
using System.Linq;
using Application.ViewModel.Cadastro.Pessoa;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;

namespace Application.ViewModel.Anuidade
{
    public class AnuidadeViewModel
    {
        public AnuidadeViewModel()
        {
            Movimentos = new List<TituloMovimento>();
            TitulosOrigem = new List<Titulo>();
            Guias = new List<Guia>();
        }

        public int TituloID { get; set; }
        public ETipoCriterioCobrancaAnuidade TipoCriterioCobrancaID { get; set; }
        public int Exercicio { get; set; }
        public PessoaViewModel Pessoa { get; set; }
        public decimal Saldo { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorDesconto { get; set; }
        public int TotalDeTitulosDeAnuidadesAtivosEComSaldo { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public IEnumerable<Guia> Guias { get; set; }
        public IEnumerable<TituloMovimento> Movimentos { get; set; }
        public IEnumerable<Titulo> TitulosOrigem { get; set; }
        public ESituacaoEmpresaSistema? SituacaoEmpresaSistema;
        public ESituacaoProfissionalSistema? SituacaoProfissionalSistema;
        public bool EhParcelamento { get; internal set; }
        public bool PodeImprimir => SituacaoValorID == ESituacaoTitulo.ATIVO
            && Saldo > 0
            && Guias.Any(g => g.Boleto != null)
            && (SituacaoEmpresaSistema == ESituacaoEmpresaSistema.ATIVA || SituacaoProfissionalSistema == ESituacaoProfissionalSistema.ATIVO);
        public bool PermiteCancelamento => new[]
        {
            ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Superior,
            ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Técnico,
            ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ
        }.Contains(TipoCriterioCobrancaID)
            && Valor <= Saldo
            && (!Movimentos.Any() || Movimentos.Sum(x => x.Valor) == 0) && SituacaoValorID == ESituacaoTitulo.ATIVO;

        /// <summary>
        /// Só é permitido o parcelamento da anuidade, em que o profissional possua apenas uma anuidade ativa 
        /// que não tenha sido gerada por solicitação e a data de vencimento seja menor que 1 de abril do exercício corrente
        /// </summary>
        public bool PermiteParcelamento => !EhParcelamento
            && TotalDeTitulosDeAnuidadesAtivosEComSaldo == 1
            && SituacaoValorID == ESituacaoTitulo.ATIVO
            && Valor <= Saldo
            && !Movimentos.Any()
            && DateTime.Today < new DateTime(DataVencimento.Year, (int)EMes.ABRIL, 1)
            && !new[]
            {
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Anuidade_PJ________Solicitação_Registro
            }.Contains(TipoCriterioCobrancaID)
            && (!TitulosOrigem.Any() || TitulosOrigem.Any(to => to.DataVencimento.Value.Year == DateTime.Now.Year))
            && (SituacaoEmpresaSistema == ESituacaoEmpresaSistema.ATIVA || SituacaoProfissionalSistema == ESituacaoProfissionalSistema.ATIVO);

        public string ExercicioString
        {
            get
            {
                string str = string.Empty;
                if (new[]
                {
                    ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobrancaAnuidade.Anuidade_PJ,
                    ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Superior,
                    ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico,
                    ETipoCriterioCobrancaAnuidade.Anuidade_PJ________Solicitação_Registro
                }.Contains(TipoCriterioCobrancaID))
                    str = Exercicio.ToString();
                else
                    str = TitulosOrigem.Where(x => x.DataVencimento.HasValue).OrderBy(x => x.DataVencimento.Value.Year).Aggregate(str, (current, anuidade) => current + $"{anuidade.DataVencimento.Value.Year}/");

                return str.EndsWith("/") ? str.Substring(0, str.Length - 1) : str;
            }
        }
    }
}
