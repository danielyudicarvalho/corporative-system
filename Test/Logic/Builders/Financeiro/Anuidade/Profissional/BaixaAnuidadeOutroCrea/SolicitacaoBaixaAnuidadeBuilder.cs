using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
using Domain.Logic.Entities.Cadastro.Arquivo;

namespace Test.Logic.Builders.Financeiro.Anuidade.Profissional.BaixaAnuidadeOutroCrea
{
    using System;
    using System.Linq;
    using FluentDateTime;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using static System.DateTime;

    internal class SolicitacaoBaixaAnuidadeBuilder
    {
        internal static SolicitacaoBaixaAnuidadeBuilder CriarUmaNovaSolicitacaoBaixaAnuidade()
        {
            return new SolicitacaoBaixaAnuidadeBuilder();
        }

        private int SolicitacaoBaixaAnuidadeID { get; set; }
        private int ProfissionalSistemaID { get; set; }
        private ESituacaoSolicitacaoBaixaAnuidade SituacaoValorID { get; set; }
        private long? ProtocoloID { get; set; }
        private int TotalParcelas { get; set; }
        private int TotalParcelasPagas { get; set; }
        private EConselhoRegional? ConselhoRegionalID { get; set; }
        internal string Justificativa { get; set; }
        private bool EstaParcelada { get; set; }
        private DateTime? DataDoPrimeiroVencimento { get; set; }
        private DateTime? DataDoPagamento { get; set; }
        internal ESituacaoSolicitacaoBaixaAnuidadeAprovar? SituacaoAprovacaoValorID { get; set; }
        private readonly List<SolicitacaoBaixaAnuidadeAno> _anos = new List<SolicitacaoBaixaAnuidadeAno>();
        private readonly List<SolicitacaoBaixaAnuidadeParcela> _parcelas = new List<SolicitacaoBaixaAnuidadeParcela>();
        private readonly List<int> _parcelasJaBaixadas = new List<int>();
        private readonly List<int> _parcelasDeferidas = new List<int>();
        private readonly List<int> _parcelasIndeferidas = new List<int>();
        private readonly List<int> _parcelasAguardandoAprovacao = new List<int>();
        private readonly List<Anexo> _anexos = new List<Anexo>();
        private readonly List<int> _parcelasJaPagas = new List<int>();

        internal SolicitacaoBaixaAnuidadeBuilder ComSolicitacaoBaixaAnuidadeID(int solicitacaoBaixaAnuidadeID)
        {
            SolicitacaoBaixaAnuidadeID = solicitacaoBaixaAnuidadeID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComProfissionalSistemaID(int profissionalSistemaID)
        {
            ProfissionalSistemaID = profissionalSistemaID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComSituacao(ESituacaoSolicitacaoBaixaAnuidade situacaoValorID)
        {
            SituacaoValorID = situacaoValorID;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComTotalParcelas(int totalParcelas)
        {
            TotalParcelas = totalParcelas;
            for (int i = 1; i <= totalParcelas; i++)
            {
                var parcela = SolicitacaoBaixaAnuidadeParcelaBuilder.CriarUmaNovaSolicitacaoBaixaAnuidadeParcela()
                    .ComNumeroParcela(i)
                    .ComDataVencimento(new DateTime(Today.Year, i, 1).LastDayOfMonth())
                    .ComSituacao(ESituacaoSolicitacaoBaixaAnuidadeParcela.ATIVA)
                    .Criar();

                _parcelas.Add(parcela);
            }
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComTotalParcelasPagas(int totalParcelasPagas)
        {
            TotalParcelasPagas = totalParcelasPagas;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComAno(List<int> exerciciosAnuidade)
        {
            exerciciosAnuidade.ForEach(ano =>
            {
                var solicitacaoBaixaAnuidadeAno = SolicitacaoBaixaAnuidadeAnoBuilder.CriarUmaNovaSolicitacaoBaixaAnuidadeAno()
                    .ComAno(ano)
                    .Criar();

                _anos.Add(solicitacaoBaixaAnuidadeAno);

            });
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComParcelasJaBaixadas(List<int> parcelas)
        {
            _parcelasJaBaixadas.AddRange(parcelas);
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComParcelasDeferidas(List<int> parcelas)
        {
            _parcelasDeferidas.AddRange(parcelas);
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComParcelasIndeferidas(List<int> parcelas)
        {
            _parcelasIndeferidas.AddRange(parcelas);
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComParcelasAguardandoAprovacao(List<int> parcelas)
        {
            _parcelasAguardandoAprovacao.AddRange(parcelas);
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComConselhoRegional(EConselhoRegional conselhoRegional)
        {
            ConselhoRegionalID = conselhoRegional;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComSituacaoAprovacao(ESituacaoSolicitacaoBaixaAnuidadeAprovar situacaoAprovacaoValorID)
        {
            SituacaoAprovacaoValorID = situacaoAprovacaoValorID;
            return this;
        }
        internal SolicitacaoBaixaAnuidadeBuilder ComJustificativa(string justificativa)
        {
            Justificativa = justificativa;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder Parcelada()
        {
            EstaParcelada = true;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComDataDoPrimeiroVencimento(DateTime dataDoPrimeiroVencimento)
        {
            DataDoPrimeiroVencimento = dataDoPrimeiroVencimento;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComDataDoPagamento(DateTime dataDoPagamento)
        {
            DataDoPagamento = dataDoPagamento;
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComAnos(List<int> anos)
        {
            _anos.AddRange(anos.Select(a => SolicitacaoBaixaAnuidadeAnoBuilder.CriarUmaNovaSolicitacaoBaixaAnuidadeAno().ComAno(a).Criar()));
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComParcelasJaPagas(List<int> parcelasJaPagas)
        {
            _parcelasJaPagas.AddRange(parcelasJaPagas);
            return this;
        }

        internal SolicitacaoBaixaAnuidadeBuilder ComAnexos(List<Anexo> anexos)
        {
            _anexos.AddRange(anexos);
            return this;
        }

        internal SolicitacaoBaixaAnuidade Criar()
        {
            if (_parcelasJaBaixadas.Any()) _parcelas.Where(p => _parcelasJaBaixadas.Any(x => x == p.NumeroParcela)).ToList().ForEach(p => { p.DataPagamento = Today; });

            if (_parcelasDeferidas.Any()) _parcelas.Where(p => _parcelasDeferidas.Any(x => x == p.NumeroParcela)).ToList().ForEach(p => { p.SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.DEFERIDA; });

            if (_parcelasIndeferidas.Any()) _parcelas.Where(p => _parcelasIndeferidas.Any(x => x == p.NumeroParcela)).ToList().ForEach(p => { p.SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.INDEFERIDA; });

            if (_parcelasAguardandoAprovacao.Any()) _parcelas.Where(p => _parcelasAguardandoAprovacao.Any(x => x == p.NumeroParcela)).ToList().ForEach(p => { p.SituacaoAprovacaoValorID = ESituacaoSolicitacaoBaixaAnuidadeParcelaAprovacao.AGUARDANDO_APROVAÇÃO; });

            var solicitacaoBaixaAnuidade = new SolicitacaoBaixaAnuidade
            {
                SolicitacaoBaixaAnuidadeID = SolicitacaoBaixaAnuidadeID,
                ProfissionalSistemaID = ProfissionalSistemaID,
                SituacaoValorID = SituacaoValorID,
                TotalParcelas = TotalParcelas,
                TotalParcelasPagas = TotalParcelasPagas,
                ConselhoRegionalID = ConselhoRegionalID,
                Justificativa = Justificativa,
                SituacaoAprovacaoValorID = SituacaoAprovacaoValorID,
                DataDoPagamento = DataDoPagamento,
                DataDoPrimeiroVencimento = DataDoPrimeiroVencimento,
                EstaParcelada = EstaParcelada,
                ParcelasJaPagas = _parcelasJaPagas,
                Anos = _anos,
                Parcelas = _parcelas,
                Anexos = _anexos
            };

            _parcelas.ForEach(p =>
            {
                p.SolicitacaoBaixaAnuidade = solicitacaoBaixaAnuidade;
            });

            return solicitacaoBaixaAnuidade;
        }
    }
}