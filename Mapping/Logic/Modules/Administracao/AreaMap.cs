namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AreaMap : EntityTypeConfiguration<Area>
    {
        public AreaMap()
        {
            HasKey(t => t.AreaID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.Sigla).IsRequired().HasMaxLength(10);
            Property(t => t.Descricao).IsRequired().HasMaxLength(255);
            Property(t => t.Email).IsOptional().HasMaxLength(255);

            ToTable("Area", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasRequired(t => t.Municipio).WithMany(t => t.Areas).HasForeignKey(d => d.MunicipioID);
            HasOptional(t => t.AreaPai).WithMany(t => t.AreasFilhas).HasForeignKey(d => d.AreaPaiID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            
            HasMany(t => t.AreasDestinoTarefa).WithMany(t => t.AreasOrigemTarefa).Map(m =>
            {
                m.ToTable("AreaTarefa");
                m.MapLeftKey("AreaOrigemID");
                m.MapRightKey("AreaDestinoID");
            });

            HasMany(t => t.ModalidadesCursoValor).WithMany(t => t.AreasModalidadesCurso).Map(m =>
            {
                m.ToTable("AreaModalidadeCursoValor");
                m.MapLeftKey("AreaID");
                m.MapRightKey("ModalidadeCursoValorID");
            });
        }
    }
}