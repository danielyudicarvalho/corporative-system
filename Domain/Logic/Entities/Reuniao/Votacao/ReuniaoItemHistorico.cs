namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using System;
    using static System.DateTime;
    public class ReuniaoItemHistorico : BaseEntity
    {
        public ReuniaoItemHistorico() { }

        public ReuniaoItemHistorico(string resumo, int usuarioID)
        {
            Resumo = resumo;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public ReuniaoItemHistorico(int ordem, string resumo, EAcaoReuniaoPautaItem? acaoValorID, int usuarioID)
        {
            Ordem = ordem;
            Resumo = resumo;
            AcaoValorID = acaoValorID;
            SituacaoValorID = ESituacaoReuniaoItem.ATIVO;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public ReuniaoItemHistorico(ReuniaoParticipante participanteVistas, int usuarioID)
        {
            ParticipantePedidoVistas = participanteVistas;
            ReuniaoParticipantePedidoVistasID = participanteVistas?.ReuniaoParticipanteID;
            SituacaoValorID = ESituacaoReuniaoItem.PEDIDO_VISTAS;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public ReuniaoItemHistorico(ESituacaoReuniaoItem situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public int ReuniaoItemHistoricoID { get; set; }
        public int ReuniaoItemID { get; set; }
        public int? Ordem { get; set; }
        public string Resumo { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public EAcaoReuniaoPautaItem? AcaoValorID { get; set; }
        public string Observacao { get; set; }
        public int? ReuniaoParticipantePedidoVistasID { get; set; }
        public ESituacaoReuniaoItem? SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual ReuniaoItem Item { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual ReuniaoParticipante ParticipantePedidoVistas { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        private void InformarUsuarioDataCadastro(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}