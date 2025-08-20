namespace Domain.Logic.Entities.Processo.AutoInfracao.Julgamento
{
    using Administrativo.Documento;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Linq;
    using static System.DateTime;
    public class ProcessoAIJulgamentoRelator : BaseEntity
    {
        public ProcessoAIJulgamentoRelator() { }

        public ProcessoAIJulgamentoRelator(int relatorID, int usuarioID)
        {
            RelatorPessoaID = relatorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public ProcessoAIJulgamentoRelator(string fundamentacao, string sugestaoVoto, int usuarioID)
        {
            Fundamentacao = fundamentacao;
            Voto = sugestaoVoto;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        public int ProcessoAIJulgamentoRelatorID { get; set; }
        public int ProcessoAIJulgamentoID { get; set; }
        public int RelatorPessoaID { get; set; }
        public string Texto { get; set; }
        public ETipoTextoRelatoProcessoAutoInfracao? TipoTextoValorID { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoPenalidade? SituacaoPenalidadeValorID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public ESituacaoProcessoAIJulgamentoRelator? SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string JustificativaAlterarSituacao { get; set; }
        public int? ProcessoMotivoAlterarSituacaoID { get; set; }
        public int? UsuarioAlterarSituacaoID { get; set; }
        public DateTime? DataAlterarSituacao { get; set; }
        public string Fundamentacao { get; set; }
        public string Voto { get; set; }
        public DateTime? DataConclusao { get; set; }

        public virtual ProfissionalSistema Relator { get; set; }
        public virtual ProcessoAIJulgamento Julgamento { get; set; }
        public virtual ProcessoAdmDocumento Documento { get; set; }
        public virtual ProcessoMotivo MotivoPenalidade { get; set; }
        public virtual ProcessoMotivo MotivoAlterarSituacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAlterarSituacao { get; set; }

        internal string ObterTextoRelatoPautaReuniao()
        {
            if (!string.IsNullOrEmpty(Voto)) return $"{Fundamentacao} </br> {Voto}";

            var resumo = !string.IsNullOrEmpty(Texto) && Texto.Contains("Ante o exposto")
                ? Texto.Substring(Texto.IndexOf("Ante o exposto", StringComparison.Ordinal))
                : Texto;

            return !string.IsNullOrEmpty(resumo) && resumo.Contains("Campo Grande")
                ? resumo.Remove(resumo.IndexOf("Campo Grande", StringComparison.Ordinal))
                : resumo;
        }

        public override bool EstadoValido()
        {
            if (RelatorPessoaID <= 0)
                AdicionarQuebraDeRegra("Informe o Relator!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de cadastro!");

            return EhValido;
        }

        internal void Relatar(ProcessoAIJulgamentoRelator relatoTela, bool enviandoParaJulgamento, int usuarioID)
        {
            //Campos não devem ser mais utilizados ao relatar
            Texto = null;
            TipoTextoValorID = null;

            SituacaoValorID = relatoTela.SituacaoValorID;
            SituacaoPenalidadeValorID = relatoTela.SituacaoPenalidadeValorID;

            if (SituacaoPenalidadeValorID.HasValue)
            {
                Fundamentacao = relatoTela.Fundamentacao;
                Voto = relatoTela.Voto?.Trim();
                Justificativa = null;

                if (new[] { ESituacaoPenalidade.Nulidade, ESituacaoPenalidade.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0))
                {
                    MotivoPenalidade = relatoTela.MotivoPenalidade;
                    ProcessoMotivoID = relatoTela.ProcessoMotivoID;
                }
                else
                    ProcessoMotivoID = null;
            }
            else if (SituacaoValorID.HasValue)
            {
                Fundamentacao = null;
                Voto = null;
                ProcessoMotivoID = null;
                Justificativa = relatoTela.Justificativa;
            }

            if (!enviandoParaJulgamento) return;

            DataConclusao = Now;
            EstadoValidoRelatar();
        }

        internal void AlterarSituacaoRelato(ProcessoAIJulgamentoRelator relatoTela, int usuarioID)
        {
            var situacaoOriginal = SituacaoValorID;

            SituacaoValorID = relatoTela.SituacaoValorID;
            JustificativaAlterarSituacao = relatoTela.JustificativaAlterarSituacao;
            MotivoAlterarSituacao = relatoTela.MotivoAlterarSituacao;
            ProcessoMotivoAlterarSituacaoID = relatoTela.ProcessoMotivoAlterarSituacaoID;
            UsuarioAlterarSituacaoID = usuarioID;
            DataAlterarSituacao = Now;

            EstadoValidoAlterarSituacaoRelato(situacaoOriginal);
        }

        internal ESituacaoProcessoAutoInfracao ObterSituacaoProcessoAIDeAcordoComSituacaoRelato()
        {
            return !SituacaoValorID.HasValue ? ESituacaoProcessoAutoInfracao.AGUARDANDO_DECISÃO : SituacaoValorID == ESituacaoProcessoAIJulgamentoRelator.DILIGÊNCIA ? ESituacaoProcessoAutoInfracao.AGUARDANDO_RESPOSTA_DILIGÊNCIA : ESituacaoProcessoAutoInfracao.IMPEDIMENTO_OU_SUSPEIÇÃO;
        }

        private void EstadoValidoAlterarSituacaoRelato(ESituacaoProcessoAIJulgamentoRelator? situacaoOriginal)
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
            else if (SituacaoValorID == situacaoOriginal)
                AdicionarQuebraDeRegra("Obrigatório informar uma situação diferente da atual!");

            if (string.IsNullOrWhiteSpace(JustificativaAlterarSituacao))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (!ProcessoMotivoAlterarSituacaoID.HasValue || MotivoAlterarSituacao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else if (SituacaoValorID.HasValue)
            {
                MotivoAlterarSituacao.VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida((ESituacaoPenalidadeComSituacaoRelato)SituacaoValorID);
                if (MotivoAlterarSituacao.EhValido) return;

                AdicionarQuebrasDeRegra(MotivoAlterarSituacao.ObterMensagens());
            }
        }
        private void EstadoValidoRelatar()
        {
            if (!DataConclusao.HasValue || DataConclusao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de conclusão!");

            if ((!SituacaoPenalidadeValorID.HasValue || SituacaoPenalidadeValorID <= 0) && (!SituacaoValorID.HasValue || SituacaoValorID <= 0))
                AdicionarQuebraDeRegra("Obrigatório informar a situação do relato!");
            else
            {
                if (SituacaoPenalidadeValorID.HasValue)
                {
                    if (string.IsNullOrWhiteSpace(Fundamentacao))
                        AdicionarQuebraDeRegra("Obrigatório informar o relatório fundamentado!");

                    if (string.IsNullOrWhiteSpace(Voto))
                        AdicionarQuebraDeRegra("Obrigatório informar o voto!");

                    if (new[] { ESituacaoPenalidade.Nulidade, ESituacaoPenalidade.Arquivamento }.Contains(SituacaoPenalidadeValorID ?? 0))
                    {
                        if (MotivoPenalidade == null)
                            AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
                        else
                        {
                            MotivoPenalidade.VerificaSeEstaAtivoESituacaoRelatoJulgamentoEhValida((ESituacaoPenalidadeComSituacaoRelato)SituacaoPenalidadeValorID);
                            if (!MotivoPenalidade.EhValido) AdicionarQuebrasDeRegra(MotivoPenalidade.ObterMensagens());
                        }
                    }
                }

                if (SituacaoValorID.HasValue && string.IsNullOrWhiteSpace(Justificativa))
                    AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");
            }
        }

        internal bool ProcessoEstaAguardandoRelato()
        {
            return Julgamento?.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO
                    && Julgamento?.ProcessoAIJulgamentoRelatorID == ProcessoAIJulgamentoRelatorID
                    && Julgamento?.ProcessoAutoInfracao?.ProcessoAdministrativo?.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO                
                    && Julgamento?.ProcessoAutoInfracao?.SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO;
        }
    }
}