namespace Domain.Logic.Entities.Anuidade.Cobranca
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using Processo;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class AnuidadeCobrancaHistorico : BaseEntity
    {
        public AnuidadeCobrancaHistorico() { }

        internal AnuidadeCobrancaHistorico(AnuidadeCobranca anuidadeCobranca, int usuarioID)
        {
            SituacaoValorID = anuidadeCobranca.SituacaoValorID;
            UsuarioID = usuarioID;
            Data = Now;

            if (new[] { ESituacaoAnuidadeCobranca.ASSINADO, ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA }.Contains(SituacaoValorID))
                UltimaAnuidadeCobrancaDocumento = anuidadeCobranca.Documentos.Last();

            if (SituacaoValorID != ESituacaoAnuidadeCobranca.ARQUIVADA) return;

            Justificativa = anuidadeCobranca.Justificativa;
            ProcessoMotivoID = anuidadeCobranca.ProcessoMotivoID;
        }

        public int AnuidadeCobrancaHistoricoID { get; set; }
        public int AnuidadeCobrancaID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int? UltimaAnuidadeCobrancaDocumentoID { get; set; }
        public ESituacaoAnuidadeCobranca SituacaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime Data { get; set; }

        public virtual AnuidadeCobranca AnuidadeCobranca { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual AnuidadeCobrancaDocumento UltimaAnuidadeCobrancaDocumento { get; set; }
        public virtual Usuario Usuario { get; set; }

        public bool HistoricoPodeSerDetalhado => !string.IsNullOrWhiteSpace(Justificativa) || ProcessoMotivoID.HasValue;

        public override bool EstadoValido()
        {
            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Informe o usuário!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a situação!");
            else
            {
                if (SituacaoValorID == ESituacaoAnuidadeCobranca.ARQUIVADA)
                {
                    if (string.IsNullOrEmpty(Justificativa))
                        AdicionarQuebraDeRegra("Informe a justificativa!");

                    if (!ProcessoMotivoID.HasValue || ProcessoMotivoID <= 0)
                        AdicionarQuebraDeRegra("Informe o motivo!");
                }
                else if (new[] { ESituacaoAnuidadeCobranca.ASSINADO, ESituacaoAnuidadeCobranca.AGUARDANDO_ASSINATURA }.Contains(SituacaoValorID) && UltimaAnuidadeCobrancaDocumento == null)
                    AdicionarQuebraDeRegra("Informe o documento!");
            }

            if (Data == MinValue)
                AdicionarQuebraDeRegra("Informe a data!");

            return EhValido;
        }
    }
}