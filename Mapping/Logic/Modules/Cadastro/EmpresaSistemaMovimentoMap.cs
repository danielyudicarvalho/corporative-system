namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class EmpresaSistemaMovimentoMap : EntityTypeConfiguration<EmpresaSistemaMovimento>
    {
        public EmpresaSistemaMovimentoMap()
        {
            HasKey(t => t.EmpresaSistemaMovimentoID);

            Property(t => t.NumeroRegistro).HasMaxLength(50);
            Property(t => t.NumeroVisto).HasMaxLength(50);
            Property(t => t.MotivoSituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoEmpresaSistemaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("EmpresaSistemaMovimento", "dbo");

            HasRequired(t => t.EmpresaSistema).WithMany(t => t.EmpresaSistemaMovimentos).HasForeignKey(t => t.EmpresaSistemaID);
            HasOptional(t => t.Processo).WithMany().HasForeignKey(t => t.ProcessoID);

            HasMany(t => t.QuadrosTecnicos).WithMany().Map(m =>
            {
                m.ToTable("EmpresaSistemaMovimentoQuadroTecnico");
                m.MapLeftKey("EmpresaSistemaMovimentoID");
                m.MapRightKey("QuadroTecnicoID");
            });
            HasMany(t => t.FaixasPontuacao).WithMany().Map(m =>
            {
                m.ToTable("EmpresaSistemaMovimentoPontuacao");
                m.MapLeftKey("EmpresaSistemaMovimentoID");
                m.MapRightKey("FaixaPontuacaoEmpresaEspecialID");
            });
        }
    }
}