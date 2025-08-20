namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaAnotacaoCursoMap : EntityTypeConfiguration<ProfissionalSistemaAnotacaoCurso>
    {
        public ProfissionalSistemaAnotacaoCursoMap()
        {
            HasKey(t => t.ProfissionalSistemaAnotacaoCursoID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(500);
            Property(t => t.NomeCurso).IsRequired().HasMaxLength(200);
            //Property(t => t.InstituicaoEnsino).IsRequired().HasMaxLength(200);
            Property(t => t.TipoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProfissionalSistemaAnotacaoCurso", "dbo");

            HasRequired(t => t.ProfissionalSistema).WithMany(t => t.Cursos).HasForeignKey(t => t.ProfissionalSistemaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}