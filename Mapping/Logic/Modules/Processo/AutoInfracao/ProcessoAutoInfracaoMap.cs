namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAutoInfracaoMap : EntityTypeConfiguration<ProcessoAutoInfracao>
    {
        public ProcessoAutoInfracaoMap()
        {
            HasKey(x => x.ProcessoAutoInfracaoID);

            ToTable("ProcessoAutoInfracao", "dbo");

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoProcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UltimaAcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ModalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoDiligenciaImpedimentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ProcessoAdministrativo).WithMany(x => x.ProcessosAutoInfracao).HasForeignKey(x => x.ProcessoAdministrativoID);
            HasRequired(x => x.Fiscal).WithMany().HasForeignKey(x => x.FiscalAutuacaoID);
            HasRequired(x => x.IrregularidadeFiscalizada).WithMany().HasForeignKey(x => x.IrregularidadeFiscalizadaID);
            HasRequired(x => x.Endereco).WithMany().HasForeignKey(x => x.EnderecoAutuadoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.ProcessoMotivo).WithMany().HasForeignKey(x => x.ProcessoMotivoID);
            HasOptional(x => x.ProcessoMotivoAnterior).WithMany().HasForeignKey(x => x.ProcessoMotivoAnteriorID);
            HasOptional(x => x.AutoInfracao).WithMany(x => x.ProcessosAI).HasForeignKey(x => x.AutoInfracaoID);
            HasOptional(x => x.ProcessoAIInstanciaJulgadora).WithMany().HasForeignKey(x => x.ProcessoAIInstanciaJulgadoraID);
            HasOptional(x => x.ProcessoAIJulgamentoValido).WithMany().HasForeignKey(x => x.ProcessoAIJulgamentoValidoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.ProcessoMotivoModalidade).WithMany().HasForeignKey(x => x.ProcessoMotivoModalidadeID);
            HasOptional(x => x.AnalistaRelatorDiligenciaImpedimento).WithMany().HasForeignKey(x => x.AnalistaRelatorDiligenciaImpedimentoPessoaID);

            Ignore(t => t.EmailAutuadoGeracaoProcessoAI);
        }
    }
}