namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoItemRegistroMap : EntityTypeConfiguration<SolicitacaoItemRegistro>
    {
        public SolicitacaoItemRegistroMap()
        {
            // Primary Key
            HasKey(t => t.SolicitacaoItemRegistroID);

            // Properties
            Property(t => t.DescricaoInstituicao).IsOptional().HasMaxLength(256);
            Property(t => t.DescricaoCurso).IsOptional().HasMaxLength(256);

            // Table & Column Mappings
            ToTable("SolicitacaoItemRegistro");
            Property(t => t.SolicitacaoID).HasColumnName("SolicitacaoID");
            Property(t => t.TituloProfissionalID).HasColumnName("TituloProfissionalID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.DescricaoCurso).HasColumnName("Curso");
            Property(t => t.DescricaoInstituicao).HasColumnName("Instituicao");
            Property(t => t.CursoID).HasColumnName("CursoID");
            Property(t => t.InstituicaoCampusID).HasColumnName("InstituicaoCampusID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Atribuicao).HasColumnName("Atribuicao");
            Property(t => t.Restricao).HasColumnName("Restricao");
            Property(t => t.DataFim).HasColumnName("DataFim");
            Property(t => t.ComPermissaoGeorreferenciamento).HasColumnName("ComPermissaoGeorreferenciamento");

            // Relationships
            HasRequired(t => t.Solicitacao).WithMany(t => t.Registros).HasForeignKey(d => d.SolicitacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasOptional(t => t.Curso).WithMany().HasForeignKey(d => d.CursoID);
            HasOptional(t => t.InstituicaoCampus).WithMany().HasForeignKey(d => d.InstituicaoCampusID);
        }
    }
}
