namespace Domain.Logic.Entities.Diaria.PrestacaoConta
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class DiariaPrestacaoContaAnalise : BaseEntity
    {
        public int DiariaPrestacaoContaAnaliseID { get; set; }
        public int DiariaPrestacaoContaID { get; set; }
        public bool PossuiComprovanteDevolucaoValor { get; set; }
        public string Justificativa { get; set; }
        public string Observacao { get; set; }
        public ESituacaoDiariaPrestacaoContaAnalise SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual DiariaPrestacaoConta PrestacaoConta { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<DiariaMotivo> Motivos { get; set; } = new List<DiariaMotivo>();

        internal bool PossuiSomenteMotivoDeDevolucaoDeValores()
        {
            return Motivos.Any() && Motivos.All(m => m.DiariaMotivoID == EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.ToInt32());
        }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra($"A situação deve ser {ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA.Descricao().ToLower()} ou {ESituacaoDiariaPrestacaoContaAnalise.REJEITADA.Descricao().ToLower()}!");

            if (SituacaoValorID == ESituacaoDiariaPrestacaoContaAnalise.REJEITADA)
            {
                if (string.IsNullOrWhiteSpace(Justificativa))
                    AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

                if (!Motivos.Any())
                    AdicionarQuebraDeRegra("Obrigatório informar ao menos um motivo!");
                else if (PrestacaoConta.Solicitacao.DevolucaoDeValoresPendentes.Any() && Motivos.All(m => m.DiariaMotivoID != (int)EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES))
                    AdicionarQuebraDeRegra($"Obrigatório informar o motivo {EDiariaMotivo.SOLICITAR_DEVOLUÇÃO_DE_VALORES.Descricao()} quando a solicitação possuir devolução de valores em aberto!");
            }

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de análise");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de análise");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        internal void ConfigurarSituacaoCasoSejaDevolucaoDeValores()
        {
            if (!Motivos.Any() || !PossuiSomenteMotivoDeDevolucaoDeValores()) return;

            SituacaoValorID = ESituacaoDiariaPrestacaoContaAnalise.DEFERIDA;
        }
    }
}