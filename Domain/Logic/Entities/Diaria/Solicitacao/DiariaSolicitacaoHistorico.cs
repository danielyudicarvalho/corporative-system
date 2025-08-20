namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using AlcadaAprovacao;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Reuniao.Agenda;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class DiariaSolicitacaoHistorico : BaseEntity
    {
        public DiariaSolicitacaoHistorico() { }

        public DiariaSolicitacaoHistorico(EAcaoDiariaSolicitacao acao, DiariaSolicitacao solicitacao, DiariaSolicitacao solicitacaoEdicao, int usuarioID)
        {
            Solicitacao = solicitacao;
            AcaoValorID = acao;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            CriarHistoricoAcao(solicitacaoEdicao);
        }

        public int DiariaSolicitacaoHistoricoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int? PessoaFisicaID { get; set; }
        public string Nome { get; set; }
        public EAcaoDiariaSolicitacao AcaoValorID { get; set; }
        public ETipoBeneficiario? TipoBeneficiarioValorID { get; set; }
        public ETipoParticipacao? TipoParticipacaoValorID { get; set; }
        public DateTime? DataInicioEvento { get; set; }
        public DateTime? DataFimEvento { get; set; }
        public bool? ValorEventoPagoCrea { get; set; }
        public decimal? ValorEvento { get; set; }
        public int? AgendaReuniaoID { get; set; }
        public string Objetivo { get; set; }
        public string Justificativa { get; set; }
        public ETipoDiariaMotivo? MotivoRejeicaoValorID { get; set; }
        public string JustificativaRejeicaoCorrecao { get; set; }
        public int? DiariaAlcadaAprovacaoID { get; set; }
        public ESituacaoDiariaSolicitacao? SituacaoValorID { get; set; }
        public int? DiariaMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual PessoaFisica PessoaFisica { get; set; }
        public virtual DiariaMotivo Motivo { get; set; }
        public virtual AgendaReuniao AgendaReuniao { get; set; }
        public virtual DiariaAlcadaAprovacao AlcadaAprovacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a ação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a data de cadastro!");

            switch (AcaoValorID)
            {
                case EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário:
                    EstadoValidoDadosBeneficiario();
                    break;
                case EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa:
                case EAcaoDiariaSolicitacao.Atualizar_Situação:
                    EstadoValidoSomenteSituacao();
                    break;
            }

            return EhValido;
        }

        public bool HistoricoPodeSerDetalhado()
        {
            return !new[] {
                EAcaoDiariaSolicitacao.Passo_3________Roteiro,
                EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação,
                EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa,
                EAcaoDiariaSolicitacao.Atualizar_Situação
            }.Contains(AcaoValorID) || AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && (DiariaMotivoID.HasValue || !string.IsNullOrWhiteSpace(JustificativaRejeicaoCorrecao) || !string.IsNullOrEmpty(Justificativa));
        }

        private void CriarHistoricoAcao(DiariaSolicitacao solicitacaoEdicao)
        {
            switch (AcaoValorID)
            {
                case EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário:
                    CriarHistoricoDadosBeneficiario(solicitacaoEdicao);
                    break;
                case EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação:
                    CriarHistoricoTipoParticipacaoTecnica(solicitacaoEdicao);
                    break;
                case EAcaoDiariaSolicitacao.Passo_3________Roteiro:
                    break;
                case EAcaoDiariaSolicitacao.Passo_4________Complemento:
                    CriarHistoricoComplemento(solicitacaoEdicao);
                    break;
                case EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa:
                    CriarHistoricoSomenteComSituacao();
                    break;
                case EAcaoDiariaSolicitacao.Atualizar_Situação:
                    CriarHistoricoAtualizarSituacao();
                    break;
                case EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação:
                    CriarHistoricoAlcadaDeAprovacao(solicitacaoEdicao);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }
        private void CriarHistoricoSomenteComSituacao()
        {
            SituacaoValorID = Solicitacao.SituacaoValorID;
        }
        private void CriarHistoricoAtualizarSituacao()
        {
            SituacaoValorID = Solicitacao.SituacaoValorID;
            Motivo = Solicitacao.Motivo;
            DiariaMotivoID = Solicitacao.DiariaMotivoID;
            JustificativaRejeicaoCorrecao = Solicitacao.JustificativaRejeicaoCorrecao;

            if (SituacaoValorID == ESituacaoDiariaSolicitacao.BLOQUEADA)
            {
                DiariaMotivoID = Solicitacao.DiariaMotivoBloqueioID;
                Motivo = Solicitacao.MotivoBloqueio;
            }

            if (SituacaoValorID == ESituacaoDiariaSolicitacao.GERAR_PROCESSO)
                Justificativa = Solicitacao.JustificativaAutorizacao;
        }
        private void CriarHistoricoAlcadaDeAprovacao(DiariaSolicitacao solicitacaoEdicao)
        {
            if (Solicitacao.Historicos.All(h => h.AcaoValorID != EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação) || Solicitacao.DiariaAlcadaAprovacaoID != solicitacaoEdicao.DiariaAlcadaAprovacaoID)
            {
                AlcadaAprovacao = solicitacaoEdicao.AlcadaAprovacao;
                DiariaAlcadaAprovacaoID = solicitacaoEdicao.DiariaAlcadaAprovacaoID;
            }
        }
        private void CriarHistoricoComplemento(DiariaSolicitacao solicitacaoEdicao)
        {
            if (Solicitacao.Historicos.All(h => h.AcaoValorID != EAcaoDiariaSolicitacao.Passo_4________Complemento))
            {
                Objetivo = solicitacaoEdicao.Objetivo;
                Justificativa = solicitacaoEdicao.Justificativa;
            }
            else
            {
                if (Solicitacao.Objetivo != solicitacaoEdicao.Objetivo)
                    Objetivo = solicitacaoEdicao.Objetivo;

                if (Solicitacao.Justificativa != solicitacaoEdicao.Justificativa)
                    Justificativa = solicitacaoEdicao.Justificativa;
            }
        }
        private void CriarHistoricoDadosBeneficiario(DiariaSolicitacao solicitacaoEdicao)
        {
            if (solicitacaoEdicao == null)
            {
                PessoaFisica = Solicitacao.PessoaFisica;
                PessoaFisicaID = Solicitacao.PessoaFisicaID;
                Nome = Solicitacao.Nome;
                TipoBeneficiarioValorID = Solicitacao.TipoBeneficiarioValorID;
                TipoParticipacaoValorID = Solicitacao.TipoParticipacaoValorID;
                SituacaoValorID = Solicitacao.SituacaoValorID;
                return;
            }

            if (Solicitacao.PessoaFisicaID != solicitacaoEdicao.PessoaFisicaID)
            {
                PessoaFisica = solicitacaoEdicao.PessoaFisica;
                PessoaFisicaID = solicitacaoEdicao.PessoaFisicaID;
                Nome = solicitacaoEdicao.Nome;
            }
            else if (Solicitacao.Nome != solicitacaoEdicao.Nome)
                Nome = solicitacaoEdicao.Nome;

            if (Solicitacao.TipoBeneficiarioValorID != solicitacaoEdicao.TipoBeneficiarioValorID)
                TipoBeneficiarioValorID = solicitacaoEdicao.TipoBeneficiarioValorID;

            if (Solicitacao.TipoParticipacaoValorID != solicitacaoEdicao.TipoParticipacaoValorID)
                TipoParticipacaoValorID = solicitacaoEdicao.TipoParticipacaoValorID;
        }
        private void CriarHistoricoTipoParticipacaoTecnica(DiariaSolicitacao solicitacaoEdicao)
        {
            if (Solicitacao.Historicos.All(h => h.AcaoValorID != EAcaoDiariaSolicitacao.Passo_2________Tipo_da_Participação))
            {
                if (solicitacaoEdicao.AgendaReuniaoID.HasValue)
                {
                    AgendaReuniao = solicitacaoEdicao.AgendaReuniao;
                    AgendaReuniaoID = solicitacaoEdicao.AgendaReuniaoID;
                }
                else
                {
                    DataInicioEvento = solicitacaoEdicao.DataInicioEvento;
                    DataFimEvento = solicitacaoEdicao.DataFimEvento;
                    ValorEventoPagoCrea = solicitacaoEdicao.ValorEventoPagoCrea;
                    ValorEvento = solicitacaoEdicao.ValorEvento;
                }
            }
            else
            {
                if (Solicitacao.DataInicioEvento != solicitacaoEdicao.DataInicioEvento)
                    DataInicioEvento = solicitacaoEdicao.DataInicioEvento;

                if (Solicitacao.DataFimEvento != solicitacaoEdicao.DataFimEvento)
                    DataFimEvento = solicitacaoEdicao.DataFimEvento;

                if (Solicitacao.ValorEventoPagoCrea != solicitacaoEdicao.ValorEventoPagoCrea)
                    ValorEventoPagoCrea = solicitacaoEdicao.ValorEventoPagoCrea;

                if (Solicitacao.ValorEvento != solicitacaoEdicao.ValorEvento)
                    ValorEvento = solicitacaoEdicao.ValorEvento;

                if (Solicitacao.AgendaReuniaoID != solicitacaoEdicao.AgendaReuniaoID)
                {
                    AgendaReuniao = solicitacaoEdicao.AgendaReuniao;
                    AgendaReuniaoID = solicitacaoEdicao.AgendaReuniaoID;
                }
            }
        }
        private void EstadoValidoSomenteSituacao()
        {
            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
        }
        private void EstadoValidoDadosBeneficiario()
        {
            if (!PessoaFisicaID.HasValue && Solicitacao.DiariaSolicitacaoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o beneficiário!");

            if (string.IsNullOrWhiteSpace(Nome) && Solicitacao.DiariaSolicitacaoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o nome do beneficiário!");

            if (!TipoBeneficiarioValorID.HasValue && Solicitacao.DiariaSolicitacaoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do beneficiário!");

            if (!TipoParticipacaoValorID.HasValue && Solicitacao.DiariaSolicitacaoID == 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo da participação!");
        }
    }
}