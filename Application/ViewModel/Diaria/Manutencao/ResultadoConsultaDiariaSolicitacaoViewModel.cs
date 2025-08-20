namespace Application.ViewModel.Diaria.Manutencao
{
    using Commons.Util;
    using Diaria.Solicitacao.Visualizar;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaDiariaSolicitacaoViewModel
    {
        public Guid Id { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public string NumeroProtocoloFormatadoSubstituta { get; set; }
        public string NumeroProtocoloFormatadoSubstituida { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string PessoaFisica { get; set; }
        public EAcaoDiariaSolicitacao UltimaAcaoValorID { get; set; }
        public ETipoBeneficiario TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao TipoParticipacaoValorID { get; set; }
        public ESituacaoDiariaSolicitacao SituacaoValorID { get; set; }
        public ESituacaoDiariaCotacao? SituacaoCotacaoValorID { get; set; }
        public ESituacaoDiariaDevolucaoValor? SituacaoDevolucaoValorValorID { get; set; }
        public DateTime? DataConclusao { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int AnoReferenciaPrimeiraDataInicioRoteiro { get; protected set; }
        public DateTime? DataFinalUltimoRoteiro { get; protected set; }
        public DateTime? DataSolicitacaoDevolucaoValor { get; protected set; }
        public bool PodeSerAlterada { get; protected set; }
        public bool SituacaoPermiteCopia { get; protected set; }
        public bool PodeSerSubstituidaParaCorrecao { get; protected set; }
        public bool PossuiBloqueioAtivoDeDevolucaoValor { get; protected set; }
        public bool PossuiBloqueioAtivoDePrestacaoConta { get; protected set; }

        public List<VisualizarDiariaReembolsoViewModel> Reembolsos { get; set; } = new List<VisualizarDiariaReembolsoViewModel>();

        public string ObterUltimoPassoAction()
        {
            if (SituacaoValorID == ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO) return "Corrigir";

            switch (UltimaAcaoValorID)
            {
                case EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário:
                    return TipoParticipacaoValorID != ETipoParticipacao.Serviços_de_interesse_do_Sistema_CONFEA__CREA ? "Passo2" : "Passo3";
                case EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação:
                    return "Passo3";
                case EAcaoDiariaSolicitacao.Passo_3________Roteiro:
                    return "Passo4";
                case EAcaoDiariaSolicitacao.Passo_4________Complemento:
                    return "Passo5";
                case EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação:
                case EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa:
                    return "Passo6";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public string DescricaoSituacao()
        {
            var situacao = SituacaoValorID.Descricao();

            if (!string.IsNullOrWhiteSpace(NumeroProtocoloFormatadoSubstituta))
                situacao += $"<br>substituída pela nº <b>{NumeroProtocoloFormatadoSubstituta}</b>";

            if (!string.IsNullOrWhiteSpace(NumeroProtocoloFormatadoSubstituida))
                situacao += $"<br>em substituição a nº <b>{NumeroProtocoloFormatadoSubstituida}</b>";

            if (SituacaoDevolucaoValorValorID.HasValue)
                situacao += $"<br>Devolução de valor <b>{SituacaoDevolucaoValorValorID.Descricao()}</b>";

            return situacao;
        }
    }
}