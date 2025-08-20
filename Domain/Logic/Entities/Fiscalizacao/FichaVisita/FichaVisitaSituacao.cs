namespace Domain.Logic.Entities.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using System;
    using Cadastro;
    using static System.DateTime;
    using System.Collections.Generic;

    public class FichaVisitaSituacao : BaseEntity
    {
        public FichaVisitaSituacao() { }

        public FichaVisitaSituacao(ESituacaoFichaVisita situacaoValorID, int usuarioID)
        {
            InformarSituacaoUsuarioDataCadastro(situacaoValorID, usuarioID);
        }

        public FichaVisitaSituacao(ESituacaoFichaVisita situacaoValorID,int motivoFiscalizacaoID,string justificativa, int usuarioID)
        {
            MotivoFiscalizacaoID = motivoFiscalizacaoID;
            Justificativa = justificativa;
            InformarSituacaoUsuarioDataCadastro(situacaoValorID, usuarioID);
        }

        internal FichaVisitaSituacao(ESituacaoFichaVisita situacaoValorID,List<MotivoFiscalizacao> motivos, string justificativa, int usuarioID)
        {
            Motivos = motivos;
            Justificativa = justificativa;
            InformarSituacaoUsuarioDataCadastro(situacaoValorID, usuarioID);
        }

        public int FichaVisitaSituacaoID { get; set; }
        public int FichaVisitaID { get; set; }
        public ESituacaoFichaVisita SituacaoValorID { get; set; }
        public int? MotivoFiscalizacaoID { get; set; }
        public string Justificativa { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual FichaVisita FichaVisita { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual MotivoFiscalizacao Motivo { get; set; }

        public virtual ICollection<MotivoFiscalizacao> Motivos { get; set; } = new List<MotivoFiscalizacao>();

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (SituacaoValorID == ESituacaoFichaVisita.EM_ANÁLISE)
                ValidarMotivoJustificativa();

            return EhValido;
        }

        private void ValidarMotivoJustificativa()
        {
            if (!MotivoFiscalizacaoID.HasValue || MotivoFiscalizacaoID <= 0)
                AdicionarQuebraDeRegra("Informe o motivo!");

            if (string.IsNullOrEmpty(Justificativa))
                AdicionarQuebraDeRegra("Informe a justificativa!");
        }

        private void InformarSituacaoUsuarioDataCadastro(ESituacaoFichaVisita situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}