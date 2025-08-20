using System;
using System.Collections.Generic;
using System.Linq;
using Commons.Util;
using Domain.Architecture;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Entities.Cadastro.Arquivo;
using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea
{
    public class SolicitacaoBaixaAnuidade : BaseEntity
    {
        public int SolicitacaoBaixaAnuidadeID { get; set; }
        public int ProfissionalSistemaID { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidade SituacaoValorID { get; set; }
        public EConselhoRegional? ConselhoRegionalID { get; set; }
        public long? ProtocoloID { get; set; }
        public int? TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public string Justificativa { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<SolicitacaoBaixaAnuidadeAno> Anos { get; set; } = new List<SolicitacaoBaixaAnuidadeAno>();
        public virtual ICollection<AnuidadeProfissional> Anuidades { get; set; } = new List<AnuidadeProfissional>();
        public virtual ICollection<SolicitacaoBaixaAnuidadeParcela> Parcelas { get; set; } = new List<SolicitacaoBaixaAnuidadeParcela>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();

        //Campos utilizados somente na view
        public bool EstaParcelada { get; set; }
        public DateTime? DataDoPrimeiroVencimento { get; set; }
        public DateTime? DataDoPagamento { get; set; }
        public List<int> ParcelasJaPagas { get; set; }
        public ESituacaoSolicitacaoBaixaAnuidadeAprovar? SituacaoAprovacaoValorID { get; set; }
        //Campos utilizados somente na view

        public IEnumerable<SolicitacaoBaixaAnuidadeParcela> ParcelasValidas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcela.ATIVA);
        public bool PodeInformarPagamentoDeParcela => SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidade.ATIVA && ParcelasValidas.Any(p => !p.SituacaoAprovacaoValorID.HasValue || p.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.INDEFERIDA);
        public bool PodeDeferirIndeferirPagamentoDeParcela => SituacaoValorID == ESituacaoSolicitacaoBaixaAnuidade.ATIVA && ParcelasValidas.Any(p => p.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO);
        public decimal ValorDeReferenciaParaPagamentoDeParcela => new decimal(0.01);

        public override bool EstadoValido()
        {
            if (ProfissionalSistemaID == 0)
                AdicionarQuebraDeRegra("Informe o Profissional!");

            if (!ConselhoRegionalID.HasValue || ConselhoRegionalID == 0)
                AdicionarQuebraDeRegra("Informe o CREA de pagamento!");

            if (EstaParcelada && (!TotalParcelas.HasValue || TotalParcelas == 0))
                AdicionarQuebraDeRegra("Informe o Total de Parcelas!");

            if (EstaParcelada && (!DataDoPrimeiroVencimento.HasValue || DataDoPrimeiroVencimento == DateTime.MinValue))
                AdicionarQuebraDeRegra("Informe a Data do Primeiro Vencimento!");

            if (EstaParcelada && !ParcelasJaPagas.Any())
                AdicionarQuebraDeRegra("Informe as parcelas ja pagas!");

            if (!EstaParcelada && (!DataDoPagamento.HasValue || DataDoPagamento == DateTime.MinValue))
                AdicionarQuebraDeRegra("Informe a Data do Pagamento!");

            if (!Anos.Any())
                AdicionarQuebraDeRegra("Informe o(s) Exercício(s)!");
            else
            {
                Anos.ToList().ForEach(a =>
                {
                    if (a.EstadoValido()) return;

                    EhValido = false;
                    AdicionarMensagens(a.ObterMensagens());
                });

                VerificaSePossuiAnosComIntervalosInvalidos();
            }

            if (Anexos.Any()) return EhValido;

            AdicionarQuebraDeRegra("Informe o(s) anexo(s)!");
            return EhValido;
        }

        internal void VerificaSePodeInformarPagamentoDeParcelas()
        {
            if (PodeInformarPagamentoDeParcela) return;

            AdicionarQuebraDeRegra($"Não existe parcela(s) a serem baixadas para a solicitacação {Protocolo.ProtocoloFormatado}!");
        }

        public void VerificaSeParcelasEstaoComSituacaoDeAprovacao(List<int> parcelasJaPagas, ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao)
        {
            var parcelas = ParcelasValidas.Where(p => parcelasJaPagas.Any(x => x == p.NumeroParcela));
            if (parcelas.Any() && parcelas.All(p => p.SituacaoAprovacaoValorID == situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao)) return;

            AdicionarQuebraDeRegra($"A(s) parcela(s) {string.Join(",", parcelasJaPagas)} não está(ão) com a situação {situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.Descricao()}!");
        }

        internal void VerificaSePossuiParcelasAtivasComSituacao(ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao)
        {
            if (ParcelasValidas.Any(p => p.SituacaoAprovacaoValorID == situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao)) return;

            AdicionarQuebraDeRegra($"A solicitação {Protocolo.ProtocoloFormatado} não possui parcelas com a situação {situacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.Descricao()}!");
        }

        internal void AtualizarAposAprovacao()
        {
            TotalParcelasPagas = ParcelasValidas.Count(p => p.SituacaoAprovacaoValorID == ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA);
            UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            DataAtualizacao = DateTime.Now;
        }

        internal bool EstaComSituacao(ESituacaoSolicitacaoBaixaAnuidade situacaoSolicitacaoBaixaAnuidade)
        {
            return SituacaoValorID == situacaoSolicitacaoBaixaAnuidade;
        }

        internal void VerificaSeEstaComSituacao(ESituacaoSolicitacaoBaixaAnuidade situacaoSolicitacaoBaixaAnuidade)
        {
            if (EstaComSituacao(situacaoSolicitacaoBaixaAnuidade)) return;

            AdicionarQuebraDeRegra($"Não é possível realizar aprovação pois a solicitação está {SituacaoValorID.Descricao()}!");
        }

        private void VerificaSePossuiAnosComIntervalosInvalidos()
        {
            var anosOrdenados = Anos.OrderByDescending(a => a.Ano).ToList();
            foreach (var ano in anosOrdenados)
            {
                var proximoAno = anosOrdenados.FirstOrDefault(a => a.Ano < ano.Ano)?.Ano;
                var diferenca = ano.Ano - (proximoAno ?? ano.Ano);
                if (diferenca > 1) AdicionarQuebraDeRegra($"Não é permitido informar anuidades com intervalos de mais de um exercício: {ano.Ano} e {proximoAno}!");
            }
        }
    }
}