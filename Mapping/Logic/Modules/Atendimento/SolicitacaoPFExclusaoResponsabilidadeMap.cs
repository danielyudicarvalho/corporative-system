namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoPFExclusaoResponsabilidadeMap : EntityTypeConfiguration<SolicitacaoPFExclusaoResponsabilidade>
    {
        public SolicitacaoPFExclusaoResponsabilidadeMap()
        {
            HasKey(t => t.SolicitacaoPFExclusaoResponsabilidadeID);

            Property(t => t.NumeroArt).IsOptional().HasMaxLength(21);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("SolicitacaoPFExclusaoResponsabilidade", "dbo");

            HasRequired(t => t.Solicitacao).WithMany(t => t.ResponsabilidadesTecnicasExclusao).HasForeignKey(t => t.SolicitacaoID);
            HasRequired(t => t.EmpresaSistema).WithMany().HasForeignKey(t => t.EmpresaSistemaID);
            HasRequired(t => t.TituloProfissional).WithMany().HasForeignKey(t => t.TituloProfissionalID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.Art).WithMany().HasForeignKey(t => t.ArtID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}