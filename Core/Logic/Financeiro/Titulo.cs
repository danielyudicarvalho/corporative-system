namespace Core.Logic.Financeiro
{
    using Administracao;
    using Atendimento;
    using Cadastro;
    using Art;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Architecture;
    using Autenticacao;
    using ConstantTypes.Financeiro;


    public class Titulo : Auditor
    {
        public Titulo()
        {
            Guias = new List<Guia>();
            Movimentos = new List<TituloMovimento>();
            Guias = new List<Guia>();
            TitulosOrigem = new List<Titulo>();
            TitulosDestino = new List<Titulo>();
            Solicitacoes = new List<Solicitacao>();
            Arts = new List<Art>();
            AnuidadesProfissional = new List<AnuidadeProfissional>();
        }

        public int TituloID { get; set; }
        public ETipoTitulo TipoTituloValorID { get; set; }

        public int PessoaID { get; set; }
        public int? ServicoID { get; set; }
        public ETipoCriterioCobranca TipoCriterioCobrancaID { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public int? RestricaoID { get; set; }

        #region Somente preenchido quando for título gerado manualmente, pq nao gera guia
        public int? NaturezaFinanceiraID { get; set; }
        public int? DebitoPlanoContasContabilID { get; set; }
        public int? CreditoPlanoContasContabilID { get; set; }
        #endregion

        public int TotalParcelas { get; set; }
        public string Observacao { get; set; }
        public long? FaixaReferenciaPrimaryKeyID { get; set; }
        public DateTime? DataVencimento { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public bool GeradoManual { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Servico Servico { get; set; }
        public virtual Restricao Restricao { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual PlanoContasContabil CreditoPlanoContasContabil { get; set; }
        public virtual PlanoContasContabil DebitoPlanoContasContabil { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<Guia> Guias { get; set; }
        public virtual ICollection<TituloMovimento> Movimentos { get; set; }
        public virtual ICollection<Titulo> TitulosOrigem { get; set; }
        public virtual ICollection<Titulo> TitulosDestino { get; set; }
        public virtual ICollection<Art> Arts { get; set; }
        public virtual ICollection<Solicitacao> Solicitacoes { get; set; }
        public virtual ICollection<SolicitacaoBaixaAnuidade> SolicitacoesBaixaAnuidade { get; set; }
        public virtual ICollection<AnuidadeProfissional> AnuidadesProfissional { get; set; }

        public IEnumerable<Guia> GuiasValidasParaBaixaManual => Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.ATIVO && (g.Movimentos.Sum(x => x.Valor) == 0 || (g.ValorPagoComArquivoDeRetornoComDesconto < Valor && Saldo > 0)));
        public bool EhRenegociacaoComMaisDeUmExercicio => TitulosOrigem.Any() && TitulosOrigem.Count > 1;
        public bool PermiteImpressaoBoleto => SituacaoValorID == ESituacaoTitulo.ATIVO && Guias.Any(g => g.SituacaoValorID == ESituacaoGuia.ATIVO) && DataVencimento <= DateTime.Now && Saldo > 0;
        public bool PermiteImpressao2ªViaBoleto => DataVencimento < DateTime.Now && Saldo > 0 && SituacaoValorID == ESituacaoTitulo.ATIVO;
        public bool PermiteCancelamento => SituacaoValorID == ESituacaoTitulo.ATIVO
            && (!Movimentos.Any() || (Movimentos.All(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO != m.SituacaoValorID) && ValorPagoComDesconto == 0))
            && !EhRenegociacao;
        public bool PermiteAtivar => SituacaoValorID == ESituacaoTitulo.CANCELADO && Saldo <= 0;
        public bool PermiteBaixaManual => SituacaoValorID == ESituacaoTitulo.ATIVO && Saldo > 0 && (!Guias.Any() || GuiasValidasParaBaixaManual.Any());
        public bool PermiteCancelamentoBaixaTitulo => SituacaoValorID == ESituacaoTitulo.ATIVO
            && ValorPagoComArquivoDeRetornoComDesconto > 0
            && Movimentos.AsEnumerable().Any(m => m.PodeSerCancelado);
        public decimal ValorPagoSemDesconto => Movimentos.Where(m => m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComDesconto => Movimentos.Sum(m => m.Valor);
        public decimal ValorPagoComArquivoDeRetornoSemDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID && m.TipoBaixaValorID != ETipoBaixaTitulo.Desconto).Sum(x => x.Valor);
        public decimal ValorPagoComArquivoDeRetornoComDesconto => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID).Sum(m => m.Valor);
        public decimal TotalParticionadoCrea => Movimentos.Where(m => ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO == m.SituacaoValorID).Sum(m => m.ValorParticionadoCrea ?? m.Valor);
        public bool TituloEstaQuitado => Saldo <= 0 && ValorPagoComDesconto >= Valor;
        public bool EhRenegociacao => new[] { ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior, ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico, ETipoCriterioCobranca.Renegociação_Anuidade_PJ }.Contains(TipoCriterioCobrancaID);


        public bool TituloEhAutoInfracao()
        {
            return Enum.IsDefined(typeof (ETipoCriterioCobrancaAutoInfracaoPF), (int) TipoCriterioCobrancaID)
                   || Enum.IsDefined(typeof (ETipoCriterioCobrancaAutoInfracaoPJ), (int) TipoCriterioCobrancaID);

        }

    }
}
