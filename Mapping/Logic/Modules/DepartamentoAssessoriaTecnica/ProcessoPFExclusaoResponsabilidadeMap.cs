namespace Mapping.Logic.Modules.DepartamentoAssessoriaTecnica
{
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoPFExclusaoResponsabilidadeMap : EntityTypeConfiguration<ProcessoPFExclusaoResponsabilidade>
    {
        public ProcessoPFExclusaoResponsabilidadeMap()
        {
            HasKey(t => t.ProcessoPFExclusaoResponsabilidadeID);

            Property(t => t.NumeroArt).IsOptional().HasMaxLength(21);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoPFExclusaoResponsabilidade", "dbo");

            HasRequired(t => t.ProcessoPessoaFisica).WithMany(t => t.ResponsabilidadesTecnicasExclusao).HasForeignKey(t => t.ProcessoPessoaFisicaID);
            HasRequired(t => t.TituloProfissional).WithMany().HasForeignKey(t => t.TituloProfissionalID);
            HasRequired(t => t.EmpresaSistema).WithMany().HasForeignKey(t => t.EmpresaSistemaID);
            HasRequired(t => t.SolicitacaoPFExclusaoResponsabilidade).WithMany().HasForeignKey(t => t.SolicitacaoPFExclusaoResponsabilidadeID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Art).WithMany().HasForeignKey(t => t.ArtID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.ProcessoPFExclusaoResponsabilidadeAnterior).WithMany().HasForeignKey(t => t.ProcessoPFExclusaoResponsabilidadeAnteriorID);
        }
    }
}