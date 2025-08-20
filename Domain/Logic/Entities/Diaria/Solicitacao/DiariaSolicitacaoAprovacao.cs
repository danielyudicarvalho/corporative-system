namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using AlcadaAprovacao;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class DiariaSolicitacaoAprovacao : BaseEntity
    {
        public DiariaSolicitacaoAprovacao() { }

        public DiariaSolicitacaoAprovacao(DiariaAlcadaAprovacaoAprovador aprovador, ESituacaoDiariaSolicitacaoAprovacao situacao, int usuarioID)
        {
            ConfigurarCamposConstrutor(aprovador, situacao, null, null, usuarioID);
        }

        public DiariaSolicitacaoAprovacao(DiariaAlcadaAprovacaoAprovador aprovador, ESituacaoDiariaSolicitacaoAprovacao situacao, DiariaMotivo motivoRejeicao, string justificativaRejeicao, int usuarioID)
        {
            ConfigurarCamposConstrutor(aprovador, situacao, motivoRejeicao, justificativaRejeicao, usuarioID);
        }

        public DiariaSolicitacaoAprovacao(DiariaAlcadaAprovacaoAprovador aprovador, ESituacaoDiariaSolicitacaoAprovacao situacao, string justificativaCorrecao, int usuarioID)
        {
            ConfigurarCamposConstrutor(aprovador, situacao, null, justificativaCorrecao, usuarioID);
        }

        public int DiariaSolicitacaoAprovacaoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public int DiariaAlcadaAprovacaoAprovadorID { get; set; }
        public ESituacaoDiariaSolicitacaoAprovacao SituacaoDecisaoValorID { get; set; }
        public int UsuarioDecisaoID { get; set; }
        public DateTime DataDecisao { get; set; }
        public int? DiariaMotivoRejeicaoID { get; set; }
        public string JustificativaRejeicaoCorrecao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual DiariaAlcadaAprovacaoAprovador Aprovador { get; set; }
        public virtual Usuario UsuarioDecisao { get; set; }
        public virtual DiariaMotivo MotivoRejeicao { get; set; }

        public override bool EstadoValido()
        {
            if (DiariaAlcadaAprovacaoAprovadorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o aprovador!");

            if (SituacaoDecisaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação da decisão!");
            else if (new[] { ESituacaoDiariaSolicitacaoAprovacao.REJEITADA, ESituacaoDiariaSolicitacaoAprovacao.AGUARDANDO_CORREÇÃO }.Contains(SituacaoDecisaoValorID) && string.IsNullOrWhiteSpace(JustificativaRejeicaoCorrecao))
                AdicionarQuebraDeRegra($"Obrigatório informar a justificativa da decisão quando a situação for {SituacaoDecisaoValorID.Descricao().ToLower()}!");
            else if (ESituacaoDiariaSolicitacaoAprovacao.REJEITADA == SituacaoDecisaoValorID)
            {
                if (!DiariaMotivoRejeicaoID.HasValue || MotivoRejeicao == null)
                    AdicionarQuebraDeRegra($"Obrigatório informar a justificativa da decisão quando a situação for {SituacaoDecisaoValorID.Descricao().ToLower()}!");
                else
                {
                    MotivoRejeicao.VerificaSePodeSerUtilizado(ETipoDiariaMotivo.Rejeitar_solicitação_diária);
                    if (!MotivoRejeicao.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(MotivoRejeicao.ObterMensagens());
                    }
                }
            }

            if (UsuarioDecisaoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário da decisão!");

            if (DataDecisao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data da decisão!");

            return EhValido;
        }

        private void ConfigurarCamposConstrutor(DiariaAlcadaAprovacaoAprovador aprovador, ESituacaoDiariaSolicitacaoAprovacao situacao, DiariaMotivo motivoRejeicao, string justificativaRejeicaoCorrecao, int usuarioID)
        {
            Aprovador = aprovador;
            DiariaAlcadaAprovacaoAprovadorID = aprovador.DiariaAlcadaAprovacaoAprovadorID;
            SituacaoDecisaoValorID = situacao;
            MotivoRejeicao = motivoRejeicao;
            DiariaMotivoRejeicaoID = motivoRejeicao?.DiariaMotivoID;
            JustificativaRejeicaoCorrecao = justificativaRejeicaoCorrecao;
            UsuarioDecisaoID = usuarioID;
            DataDecisao = Now;
        }
    }
}