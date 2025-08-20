namespace Mapping.Logic.Modules.Fiscalizacao.Auto
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    public class AutoInfracaoInstrucaoMap : EntityTypeConfiguration<AutoInfracaoInstrucao>
    {
        public AutoInfracaoInstrucaoMap()
        {
            HasKey(x => x.AutoInfracaoInstrucaoID);

            ToTable("AutoInfracaoInstrucao", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(x => x.AutoInfracao).WithMany(x => x.Instrucoes).HasForeignKey(x => x.AutoInfracaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Complementacao).WithMany(x => x.Instrucoes)
                .HasForeignKey(x => x.AutoInfracaoComplementacaoID);

            HasMany(t => t.Anexos).WithMany().Map(m =>
            {
                m.ToTable("AutoInfracaoInstrucaoSumarioAnexo");
                m.MapLeftKey("AutoInfracaoInstrucaoID");
                m.MapRightKey("SumarioAnexoID");
            });
        }
    }
}
