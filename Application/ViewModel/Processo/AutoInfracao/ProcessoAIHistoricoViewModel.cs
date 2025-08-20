namespace Application.ViewModel.Processo.AutoInfracao
{
    using Administrativo;
    using Autenticacao.Usuario;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;
    using System.Linq;

    public class ProcessoAIHistoricoViewModel
    {
        public int ProcessoAIHistoricoID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }
        public EAcaoProcessoAutoInfracao AcaoValorID { get; set; }
        public ESituacaoProcessoAutoInfracao? SituacaoValorID { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoAIInstanciaJulgadoraID { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string Relator { get; protected set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public ProcessoAdministrativoViewModel ProcessoAdministrativo { get; set; }
        public ProcessoAIJulgamentoViewModel ProcessoAIJulgamento { get; set; }
        public ProcessoMotivoViewModel ProcessoMotivo { get; set; }
        public ProcessoAIInstanciaJulgadoraViewModel ProcessoAIInstanciaJulgadora { get; set; }

        public bool AcaoPodeSerDetalhada => new[]
        {
            EAcaoProcessoAutoInfracao.Novo,
            EAcaoProcessoAutoInfracao.Julgado,
            EAcaoProcessoAutoInfracao.Arquivado_por_Julgamento,
            EAcaoProcessoAutoInfracao.Enviado_para_Julgamento,
            EAcaoProcessoAutoInfracao.Título_Financeiro_Gerado
        }.Contains(AcaoValorID) || AcaoValorID == EAcaoProcessoAutoInfracao.Atualizar_Situação && (!string.IsNullOrWhiteSpace(Justificativa) || ProcessoMotivo != null);
    }
}