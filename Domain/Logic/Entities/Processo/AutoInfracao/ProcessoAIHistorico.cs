namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo;
    using Architecture;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Julgamento;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class ProcessoAIHistorico : BaseEntity
    {
        public ProcessoAIHistorico() { }

        public ProcessoAIHistorico(EAcaoProcessoAutoInfracao acaoProcesso, int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            AcaoValorID = acaoProcesso;
        }

        public int ProcessoAIHistoricoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public EAcaoProcessoAutoInfracao AcaoValorID { get; set; }
        public ESituacaoProcessoAutoInfracao? SituacaoValorID { get; set; }
        public ETipoProcessoAutoInfracao? TipoProcessoValorID { get; set; }
        public EModalidadeCurso? ModalidadeValorID { get; set; }
        public int? ProcessoMotivoModalidadeID { get; set; }
        public string JustificativaModalidade { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? RelatorPessoaID { get; set; }

        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual ProcessoAutoInfracao ProcessoAutoInfracao { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAIJulgamento ProcessoAIJulgamento { get; set; }
        public virtual ProcessoMotivo ProcessoMotivo { get; set; }
        public virtual ProcessoMotivo ProcessoMotivoModalidade { get; set; }
        public virtual ProcessoAIInstanciaJulgadora ProcessoAIInstanciaJulgadora { get; set; }
        public virtual ProfissionalSistema Relator { get; set; }

        public bool AcaoPodeSerDetalhada()
        {
            return new[]
            {
                EAcaoProcessoAutoInfracao.Novo,
                EAcaoProcessoAutoInfracao.Julgado,
                EAcaoProcessoAutoInfracao.Arquivado_por_Julgamento,
                EAcaoProcessoAutoInfracao.Enviado_para_Julgamento,
                EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado,
                EAcaoProcessoAutoInfracao.Julgamento_transferido,
                EAcaoProcessoAutoInfracao.Distribuído
            }.Contains(AcaoValorID)
            || AcaoValorID == EAcaoProcessoAutoInfracao.Atualizar_Situação && (!string.IsNullOrWhiteSpace(Justificativa) || ProcessoMotivoID.HasValue)
            || AcaoValorID == EAcaoProcessoAutoInfracao.Alterar_Modalidade && (!string.IsNullOrWhiteSpace(JustificativaModalidade) || ProcessoMotivoModalidadeID.HasValue);
        }

        public void CriarHistorico(ProcessoAutoInfracao processo)
        {
            ProcessoAutoInfracao = processo;
            switch (AcaoValorID)
            {
                case EAcaoProcessoAutoInfracao.Novo:
                    CriarHistoricoNovoProcesso();
                    break;
                case EAcaoProcessoAutoInfracao.Alterado_Tipo_do_Processo:
                    CriarHistoricoAlteradoTipoProcesso();
                    break;
                case EAcaoProcessoAutoInfracao.Julgado:
                case EAcaoProcessoAutoInfracao.Arquivado_por_Julgamento:
                    CriarHistoricoJulgadoArquivadoPorJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Atualizar_Situação:
                    CriarHistoricoAtualizarSituacao();
                    break;
                case EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida:
                case EAcaoProcessoAutoInfracao.Recurso_Apresentado:
                case EAcaoProcessoAutoInfracao.Relatado:
                case EAcaoProcessoAutoInfracao.Instrução_Técnica:
                    CriarHistoricoNovaConfissaoDividaOuRecursoApresentadoOuRelatadoOuInstrucaoTecnica();
                    break;
                case EAcaoProcessoAutoInfracao.Enviado_para_Julgamento:
                    CriarHistoricoEnviarParaJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Julgamento_transferido:
                    CriarHistoricoTransferirJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Distribuído:
                    CriarHistoricoDistribuido();
                    break;
                case EAcaoProcessoAutoInfracao.Decisão_da_Instância_Informada:
                    CriarHistoricoDecisaoInstancia();
                    break;
                case EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado:
                    CriarHistoricoTituloFinanceiroGerado();
                    break;
                case EAcaoProcessoAutoInfracao.Bloquear_Emissão_de_Certidão:
                case EAcaoProcessoAutoInfracao.Desbloquear_Emissão_de_Certidão:
                    break;
                case EAcaoProcessoAutoInfracao.Alterar_Modalidade:
                    CriarHistoricoAlterarModalidade();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override bool EstadoValido()
        {
            if (UsuarioCadastroID == 0)
                AdicionarQuebraDeRegra("Usuário da cadastro do histórico não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro do histórico não informada!");

            switch (AcaoValorID)
            {
                case EAcaoProcessoAutoInfracao.Novo:
                    ValidarNovoProcesso();
                    break;
                case EAcaoProcessoAutoInfracao.Alterado_Tipo_do_Processo:
                    ValidarHistoricoAlteradoTipoDoProcesso();
                    break;
                case EAcaoProcessoAutoInfracao.Julgado:
                case EAcaoProcessoAutoInfracao.Arquivado_por_Julgamento:
                    ValidarHistoricoJulgadoArquivadoPorJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Atualizar_Situação:
                    ValidarHistoricoAtualizarSituacao();
                    break;
                case EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida:
                case EAcaoProcessoAutoInfracao.Recurso_Apresentado:
                case EAcaoProcessoAutoInfracao.Relatado:
                case EAcaoProcessoAutoInfracao.Instrução_Técnica:
                    ValidarHistoricoNovaConfissaoDividaOuRecursoApresentadoOuRelatadoOuInstrucaoTecnica();
                    break;
                case EAcaoProcessoAutoInfracao.Enviado_para_Julgamento:
                    ValidarHistoricoEnviarParaJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Julgamento_transferido:
                    ValidarHistoricoTransferirJulgamento();
                    break;
                case EAcaoProcessoAutoInfracao.Distribuído:
                    ValidarHistoricoDistribuido();
                    break;
                case EAcaoProcessoAutoInfracao.Decisão_da_Instância_Informada:
                    ValidarHistoricoDecisaoInstancia();
                    break;
                case EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado:
                    ValidarHistoricoTituloFinanceiroGerado();
                    break;
                case EAcaoProcessoAutoInfracao.Alterar_Modalidade:
                    ValidarHistoricoAlterarModalidade();
                    break;
            }

            return EhValido;
        }

        private void CriarHistoricoAlterarModalidade()
        {
            ModalidadeValorID = ProcessoAutoInfracao.ModalidadeValorID;
            JustificativaModalidade = ProcessoAutoInfracao.JustificativaModalidade;
            ProcessoMotivoModalidade = ProcessoAutoInfracao.ProcessoMotivoModalidade;
            ProcessoMotivoModalidadeID = ProcessoAutoInfracao.ProcessoMotivoModalidadeID;
        }
        private void CriarHistoricoNovoProcesso()
        {
            ProcessoAdministrativoID = ProcessoAutoInfracao.ProcessoAdministrativoID;
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            TipoProcessoValorID = ProcessoAutoInfracao.TipoProcessoValorID;
            ProcessoAIInstanciaJulgadoraID = ProcessoAutoInfracao.ProcessoAIInstanciaJulgadoraID;
            ModalidadeValorID = ProcessoAutoInfracao.ModalidadeValorID;
        }
        private void CriarHistoricoJulgadoArquivadoPorJulgamento()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            ProcessoAIJulgamentoID = ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID;
        }
        private void CriarHistoricoAtualizarSituacao()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            Justificativa = ProcessoAutoInfracao.Justificativa;
            ProcessoMotivoID = ProcessoAutoInfracao.ProcessoMotivoID;
            ProcessoMotivo = ProcessoAutoInfracao.ProcessoMotivo;
        }
        private void CriarHistoricoNovaConfissaoDividaOuRecursoApresentadoOuRelatadoOuInstrucaoTecnica()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
        }
        private void CriarHistoricoEnviarParaJulgamento()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            ProcessoAIInstanciaJulgadoraID = ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID;
        }
        private void CriarHistoricoTransferirJulgamento()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            Justificativa = ProcessoAutoInfracao.Justificativa;
            ProcessoMotivoID = ProcessoAutoInfracao.ProcessoMotivoID;
            ProcessoMotivo = ProcessoAutoInfracao.ProcessoMotivo;
            ProcessoAIInstanciaJulgadoraID = ProcessoAutoInfracao.ProcessoAIInstanciaJulgadoraID;
            ProcessoAIInstanciaJulgadora = ProcessoAutoInfracao.ProcessoAIInstanciaJulgadora;
        }
        private void CriarHistoricoDistribuido()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            ProcessoAIInstanciaJulgadoraID = ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID;
            RelatorPessoaID = SituacaoValorID == ESituacaoProcessoAutoInfracao.AGUARDANDO_INSTRUÇÃO
                ? ProcessoAutoInfracao.ProcessoAIJulgamentoValido?.InstrucaoTecnica?.AnalistaTecnicoPessoaID
                : ProcessoAutoInfracao.ProcessoAIJulgamentoValido?.ProcessoAIJulgamentoRelator?.RelatorPessoaID;
        }
        private void CriarHistoricoAlteradoTipoProcesso()
        {
            TipoProcessoValorID = ProcessoAutoInfracao.TipoProcessoValorID;
        }
        private void CriarHistoricoDecisaoInstancia()
        {
            SituacaoValorID = ProcessoAutoInfracao.SituacaoValorID;
            ProcessoAIInstanciaJulgadoraID = ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadoraID;
        }
        private void CriarHistoricoTituloFinanceiroGerado()
        {
            ProcessoAIJulgamentoID = ProcessoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID;
        }
        private void ValidarNovoProcesso()
        {
            if (ProcessoAdministrativoID == 0)
                AdicionarQuebraDeRegra("Processo Administrativo não informado!");

            if (SituacaoValorID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            ValidarHistoricoAlteradoTipoDoProcesso();
        }
        private void ValidarHistoricoJulgadoArquivadoPorJulgamento()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (!ProcessoAIJulgamentoID.HasValue || ProcessoAIJulgamentoID <= 0)
                AdicionarQuebraDeRegra("Julgamento não informado!");
        }
        private void ValidarHistoricoAtualizarSituacao()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Situação não informada!");
                return;
            }

            if (new[] { ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.ARQUIVADO }.Contains(SituacaoValorID.Value) && string.IsNullOrWhiteSpace(Justificativa))
            {
                AdicionarQuebraDeRegra("Justificativa não informada!");
                return;
            }

            if (new[] { ESituacaoProcessoAutoInfracao.REANÁLISE, ESituacaoProcessoAutoInfracao.ARQUIVADO }.Contains(SituacaoValorID.Value) && ProcessoMotivo == null)
                AdicionarQuebraDeRegra("Motivo não informado!");
        }
        private void ValidarHistoricoAlteradoTipoDoProcesso()
        {
            if (!TipoProcessoValorID.HasValue || TipoProcessoValorID <= 0)
                AdicionarQuebraDeRegra("Tipo do Processo não informado!");
        }
        private void ValidarHistoricoNovaConfissaoDividaOuRecursoApresentadoOuRelatadoOuInstrucaoTecnica()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");
        }
        private void ValidarHistoricoDistribuido()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (!ProcessoAIInstanciaJulgadoraID.HasValue || ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Instância julgadora não informada!");

            if (!RelatorPessoaID.HasValue || RelatorPessoaID <= 0)
                AdicionarQuebraDeRegra("Relator não informado!");
        }
        private void ValidarHistoricoDecisaoInstancia()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (!ProcessoAIInstanciaJulgadoraID.HasValue || ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Instância julgadora não informada!");
        }
        private void ValidarHistoricoEnviarParaJulgamento()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (!ProcessoAIInstanciaJulgadoraID.HasValue || ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Instância Julgadora não informada!");
        }
        private void ValidarHistoricoTransferirJulgamento()
        {
            if (!SituacaoValorID.HasValue || SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a Justificativa!");

            if (ProcessoAIInstanciaJulgadora == null || !ProcessoAIInstanciaJulgadoraID.HasValue || ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Instância Julgadora!");

            if (ProcessoMotivo == null || !ProcessoAIInstanciaJulgadoraID.HasValue || ProcessoAIInstanciaJulgadoraID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Motivo!");
        }
        private void ValidarHistoricoTituloFinanceiroGerado()
        {
            if (!ProcessoAIJulgamentoID.HasValue || ProcessoAIJulgamentoID <= 0)
                AdicionarQuebraDeRegra("Julgamento não informado!");
        }
        private void ValidarHistoricoAlterarModalidade()
        {
            if (!ModalidadeValorID.HasValue || ModalidadeValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a modalidade!");
        }
    }
}