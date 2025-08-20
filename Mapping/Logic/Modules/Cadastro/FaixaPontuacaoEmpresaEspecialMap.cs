namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class FaixaPontuacaoEmpresaEspecialMap : EntityTypeConfiguration<FaixaPontuacaoEmpresaEspecial>
    {
        public FaixaPontuacaoEmpresaEspecialMap()
        {
            HasKey(t => t.FaixaPontuacaoEmpresaEspecialID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoPontuacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NivelPontuacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("FaixaPontuacaoEmpresaEspecial", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}