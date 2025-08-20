namespace Domain.Logic.Entities.Fiscalizacao.Comunicado
{
    using System;
    using Autenticacao;
    using ConstantTypes;
    using Cadastro;
    using System.Linq;
    using ConstantTypes.Fiscalizacao;
    using System.Collections.Generic;
    using static System.DateTime;

    public class HistoricoComunicadoFiscalizacao
    {
        public int HistoricoComunicadoFiscalizacaoID { get; set; }
        public int ComunicadoFiscalizacaoID { get; set; }
        public int? DefesaComunicadoFiscalizacaoID { get; set; }
        public ESituacaoComunicado? SituacaoValorID { get; set; }
        public ESituacaoEnvioComunicado? SituacaoEnvioValorID { get; set; }
        public int? DiasPrazoDefesa { get; set; }
        public int? EnderecoFiscalizacaoID { get; set; }
        public string Email { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataHistorico { get; set; }
        public EAcaoHistoricoComunicado AcaoHistoricoValorID { get; set; }
        public string ObservacaoJustificativaArquivamento { get; set; }
        public int? MotivoFiscalizacaoArquivamentoID { get; set; }

        public virtual MotivoFiscalizacao MotivoFiscalizacaoArquivamento { get; set; }
        public virtual ComunicadoFiscalizacao ComunicadoFiscalizacao { get; set; }
        public virtual DefesaComunicadoFiscalizacao DefesaComunicadoFiscalizacao { get; set; }
        public virtual EnderecoFiscalizacao EnderecoComunicado { get; set; }
        public virtual Usuario Usuario { get; set; }

        public bool AcaoPodeSerDetalhada => !new[] { EAcaoHistoricoComunicado.DEFESA_APRESENTADA, EAcaoHistoricoComunicado.DEFESA_JULGADA }.Contains(AcaoHistoricoValorID);
        internal static List<HistoricoComunicadoFiscalizacao> MontarHistoricosApresentarDefesa(ComunicadoFiscalizacao comunicado, DefesaComunicadoFiscalizacao defesa, int usuarioID)
        {
            List<HistoricoComunicadoFiscalizacao> historicos = new List<HistoricoComunicadoFiscalizacao>();

            if (!string.IsNullOrWhiteSpace(defesa.DefesaRecurso.Email) && comunicado.Email != defesa.DefesaRecurso.Email)
            {

                var historicoEmail = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.E___MAIL_ALTERADO);
                historicoEmail.Email = defesa.DefesaRecurso.Email;
                historicos.Add(historicoEmail);
            }

            var historicoDefese = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.DEFESA_APRESENTADA, comunicado.SituacaoValorID);
            historicoDefese.DefesaComunicadoFiscalizacao = defesa;
            historicoDefese.DiasPrazoDefesa = comunicado.DiasPrazoDefesa;
            historicos.Add(historicoDefese);

            return historicos;
        }
        internal static HistoricoComunicadoFiscalizacao CriarHistorico(int usuarioCadastroID, DateTime dataHistorico, EAcaoHistoricoComunicado acaoHistoricoValorID, ESituacaoComunicado? situacaoComunicado = null)
        {
            return new HistoricoComunicadoFiscalizacao
            {
                UsuarioCadastroID = usuarioCadastroID,
                DataHistorico = dataHistorico,
                AcaoHistoricoValorID = acaoHistoricoValorID,
                SituacaoValorID = situacaoComunicado
            };
        }
        internal static HistoricoComunicadoFiscalizacao MontarAnaliseDefesaProrrogar(DateTime dataAnalise, int usuarioAnaliseID, ESituacaoComunicado situacaoValorID, int? diasPrazoDefesa, int defesaComunicadoFiscalizacaoID)
        {
            var historico = CriarHistorico(usuarioAnaliseID, dataAnalise, EAcaoHistoricoComunicado.DEFESA_JULGADA, situacaoValorID);
            historico.DiasPrazoDefesa = diasPrazoDefesa;
            historico.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            return historico;
        }
        internal static HistoricoComunicadoFiscalizacao MontarAnaliseDefesaIndeferir(DateTime dataAnalise, int usuarioAnaliseID, ESituacaoComunicado situacaoValorID, int defesaComunicadoFiscalizacaoID)
        {
            var historico = CriarHistorico(usuarioAnaliseID, dataAnalise, EAcaoHistoricoComunicado.DEFESA_JULGADA, situacaoValorID);
            historico.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            return historico;
        }
        internal static IEnumerable<HistoricoComunicadoFiscalizacao> MontarAnaliseDefesaDeferir(DateTime dataAnalise, int usuarioAnaliseID, ESituacaoComunicado situacaoValorID, int defesaComunicadoFiscalizacaoID)
        {
            var historicos = new List<HistoricoComunicadoFiscalizacao>();

            // HISTORICO ANALISE
            var hAnalise = CriarHistorico(usuarioAnaliseID, dataAnalise, EAcaoHistoricoComunicado.DEFESA_JULGADA);
            hAnalise.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            historicos.Add(hAnalise);

            // HISTORICO ARQUIVADO

            var hArquivado = CriarHistorico(usuarioAnaliseID, dataAnalise, EAcaoHistoricoComunicado.ARQUIVADO, situacaoValorID);
            hArquivado.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            historicos.Add(hArquivado);

            return historicos;
        }
    }
}
