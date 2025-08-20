namespace Mapping.Logic.Modules.Processo.AutoInfracao
{
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ProcessoAIInstanciaJulgadoraMap : EntityTypeConfiguration<ProcessoAIInstanciaJulgadora>
    {
        public ProcessoAIInstanciaJulgadoraMap()
        {
            HasKey(t => t.ProcessoAIInstanciaJulgadoraID);

            Property(t => t.Descricao).IsOptional().HasMaxLength(200);
            Property(t => t.TipoInstanciaJulgadoraValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ProcessoAIInstanciaJulgadora", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
            HasOptional(t => t.Area).WithMany(t => t.InstanciasJulgadoras).HasForeignKey(t => t.AreaID);
            HasOptional(t => t.ProcessoAIProximaInstanciaJulgadora).WithMany().HasForeignKey(t => t.ProcessoAIProximaInstanciaJulgadoraID);

            HasMany(t => t.Niveis).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIInstanciaJulgadoraNivel");
                m.MapLeftKey("ProcessoAIInstanciaJulgadoraID");
                m.MapRightKey("NivelInstanciaValorID");
            });

            HasMany(t => t.Cargos).WithMany().Map(m =>
            {
                m.ToTable("ProcessoAIInstanciaJulgadoraCargo");
                m.MapLeftKey("ProcessoAIInstanciaJulgadoraID");
                m.MapRightKey("CargoID");
            });
        }
    }
}