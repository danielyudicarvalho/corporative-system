namespace Mapping.Logic.Modules.Art
{
    using Domain.Logic.Entities.Art;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ObraServicoArtMap : EntityTypeConfiguration<ObraServicoArt>
    {
        public ObraServicoArtMap()
        {
            HasKey(t => t.ContratanteArtID);

            Property(t => t.NumeroContrato).IsOptional().HasMaxLength(15);
            Property(t => t.NumeroConvenio).IsOptional().HasMaxLength(15);
            Property(t => t.Finalidade).IsOptional().HasMaxLength(500);
            Property(t => t.NomeProprietario).IsOptional().HasMaxLength(300);
            Property(t => t.CpfCnpjProprietario).IsOptional().HasMaxLength(14);
            Property(t => t.TipoProprietarioID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoAcaoInstitucionalValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("ObraServicoArt", "dbo");

            HasMany(t => t.Enderecos).WithMany(t => t.ObrasServicos).Map(m =>
            {
                m.ToTable("EnderecoArtObraServico");
                m.MapLeftKey("ObraServicoArtID");
                m.MapRightKey("EnderecoArtID");
            });
            HasOptional(x => x.Convenio).WithMany(x=>x.ArtsObraServico).HasForeignKey(u => u.ConvenioID);
            HasOptional(x => x.FinalidadeArt).WithMany().HasForeignKey(u => u.FinalidadeArtID);

            Ignore(x => x.EhAposteriori);
        }
    }
}