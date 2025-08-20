namespace Mapping.Logic.Modules.Cadastro.RenovacaoTerco
{
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class OpcaoProfissionalRenovacaoTercoMap : EntityTypeConfiguration<OpcaoProfissionalRenovacaoTerco>
    {
        public OpcaoProfissionalRenovacaoTercoMap()
        {
            HasKey(p => p.OpcaoProfissionalRenovacaoTercoID);

            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NaoOptouValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("OpcaoProfissionalRenovacaoTerco", "dbo");

            HasRequired(t => t.Calendario).WithMany(t => t.OpcoesProfissionalRenovacaoTerco).HasForeignKey(t => t.CalendarioRenovacaoTercoID);
            HasRequired(t => t.Protocolo).WithMany().HasForeignKey(t => t.ProtocoloID);
            HasRequired(t => t.ProfissionalSistema).WithMany(x => x.OpcoesRenovacaoTerco).HasForeignKey(t => t.ProfissionalSistemaID);
            HasOptional(t => t.Titulo).WithMany(t => t.Opcoes).HasForeignKey(t => t.ProfissionalTituloRenovacaoTercoID);
            HasOptional(t => t.EntidadeClasse).WithMany(t => t.Opcoes).HasForeignKey(t => t.EntidadeClasseCalendarioRenovacaoTercoID);
        }
    }
}