namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoAcervoTecnicoContratanteMap : EntityTypeConfiguration<CertidaoAcervoTecnicoContratante>
    {
        public CertidaoAcervoTecnicoContratanteMap()
        {
            HasKey(t => t.CertidaoAcervoTecnicoContratanteID);

            Property(t => t.NomeContratante).IsRequired().HasMaxLength(200);
            Property(t => t.CpfCnpjContratante).IsOptional().HasMaxLength(18);
            Property(t => t.TipoContratante).HasMaxLength(200);
            Property(t => t.NumeroContrato).IsOptional().HasMaxLength(50);
            Property(t => t.AcaoInstitucional).IsOptional().HasMaxLength(200);

            ToTable("CertidaoAcervoTecnicoContratante", "dbo");

            HasRequired(t => t.CertidaoAcervoTecnico).WithMany(t => t.Contratantes).HasForeignKey(x => x.CertidaoAcervoTecnicoID);
            HasRequired(t => t.ContratanteArt).WithMany().HasForeignKey(x => x.ContratanteArtID);
        }
    }
}