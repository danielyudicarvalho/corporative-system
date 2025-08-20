namespace Mapping.Logic.Modules.Cadastro.PF.Profissional
{
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using System.Data.Entity.ModelConfiguration;

    public class ProfissionalSistemaMovimentoRAMap : EntityTypeConfiguration<ProfissionalSistemaMovimentoRA>
    {
        public ProfissionalSistemaMovimentoRAMap()
        {
            HasKey(t => t.ProfissionalSistemaMovimentoRAID);

            Property(t => t.Descricao).IsRequired().HasMaxLength(200);

            ToTable("ProfissionalSistemaMovimentoRA", "dbo");

            HasRequired(t => t.ProfissionalSistema).WithMany(t => t.MovimentosReceitasAgronomicas).HasForeignKey(t => t.ProfissionalSistemaID);
            HasRequired(t => t.Art).WithMany(t => t.MovimentosReceitasAgronomicas).HasForeignKey(t => t.ArtID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.ReceitaAgronomica).WithMany(t => t.Movimentos).HasForeignKey(t => t.ReceitaAgronomicaID);
        }
    }
}