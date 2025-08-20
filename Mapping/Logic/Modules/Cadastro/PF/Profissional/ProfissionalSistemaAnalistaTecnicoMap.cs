namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public class ProfissionalSistemaAnalistaTecnicoMap : EntityTypeConfiguration<ProfissionalSistemaAnalistaTecnico>
    {
        public ProfissionalSistemaAnalistaTecnicoMap()
        {
            HasKey(x => x.ProfissionalSistemaAnalistaTecnicoID);

            ToTable("ProfissionalSistemaAnalistaTecnico", "dbo");

            Property(x => x.TipoAutorizacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(u => u.AnalistaTecnico).WithMany(u => u.AutorizacoesAnalistaTecnicos)
                .HasForeignKey(x => x.ProfissionalSistemaID);

            HasRequired(u => u.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            HasOptional(u => u.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
