namespace Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class SolicitacaoBaixaAnuidadeParcela : BaseEntity
    {
        public int SolicitacaoBaixaAnuidadeParcelaID { get; set; }
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public int NumeroParcela { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcela SituacaoValorID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao? SituacaoAprovacaoValorID { get; set; }

        public virtual SolicitacaoBaixaAnuidade SolicitacaoBaixaAnuidade { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<SolicitacaoBaixaAnuidadeParcelaHistorico> Historico { get; set; } = new List<SolicitacaoBaixaAnuidadeParcelaHistorico>();

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public void Deferir()
        {
            if (SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA)
            {
                AdicionarQuebraDeRegra($"Parcela ja se encontra {ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA.Descricao()}!");
                return;
            }

            SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA;
            UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            DataPagamento = Today;
            DataAtualizacao = Now;
            SolicitacaoBaixaAnuidade.UsuarioLogado = UsuarioLogado;
            SolicitacaoBaixaAnuidade.AtualizarAposAprovacao();

            foreach (var anuidadeProfissional in SolicitacaoBaixaAnuidade.Anuidades.Where(a => a.SituacaoValorID == ESituacaoAnuidade.ATIVA && SolicitacaoBaixaAnuidade.Anos.Any(ano => ano.Ano == a.Ano)))
            {
                foreach (var parcela in anuidadeProfissional.ParcelasValidas.Where(p => p.NumeroParcela == NumeroParcela))
                {
                    parcela.UsuarioLogado = UsuarioLogado;
                    parcela.BaixarPorSolicitacao(DataAtualizacao.Value, SolicitacaoBaixaAnuidade.ValorDeReferenciaParaPagamentoDeParcela);
                    if (parcela.EhValido) continue;

                    EhValido = false;
                    AdicionarMensagens(parcela.ObterMensagens());
                }
            }

            GerarHistorico(string.Empty);
        }

        public void Indeferir(string justificativa)
        {
            if (SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.INDEFERIDA)
            {
                AdicionarQuebraDeRegra($"Parcela ja se encontra {ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.INDEFERIDA.Descricao()}!");
                return;
            }

            SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.INDEFERIDA;
            UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            DataAtualizacao = Now;
            SolicitacaoBaixaAnuidade.UsuarioLogado = UsuarioLogado;
            SolicitacaoBaixaAnuidade.AtualizarAposAprovacao();

            GerarHistorico(justificativa);
        }

        public void AguardarAprovacao()
        {
            if (SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO)
            {
                AdicionarQuebraDeRegra($"Parcela ja se encontra {ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO.Descricao()}!");
                return;
            }

            SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO;
            UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            DataAtualizacao = Now;

            GerarHistorico(string.Empty);
        }

        public void GerarHistorico(string justificativa = null)
        {
            Historico.Add(new SolicitacaoBaixaAnuidadeParcelaHistorico
            {
                Justificativa = justificativa,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                SituacaoValorID = SituacaoValorID,
                SituacaoAprovacaoValorID = SituacaoAprovacaoValorID
            });
        }
    }
}