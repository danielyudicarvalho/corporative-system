namespace Mapping.Logic.Modules.Atendimento.Certidao.PF
{
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using System.Data.Entity.ModelConfiguration;

    public class CertidaoAcervoTecnicoMap : EntityTypeConfiguration<CertidaoAcervoTecnico>
    {
        public CertidaoAcervoTecnicoMap()
        {
            HasKey(t => t.CertidaoAcervoTecnicoID);

            Property(t => t.DataBaixa).IsRequired();
            Property(t => t.InformacoesComplementares).IsOptional();
            Property(t => t.Numero).IsRequired().HasMaxLength(21);
            Property(t => t.Tipo).IsRequired().HasMaxLength(200);
            Property(t => t.FormaRegistro).IsRequired().HasMaxLength(20);
            Property(t => t.ParticipacaoTecnica).IsOptional().HasMaxLength(200);
            Property(t => t.CnpjEmpresaContratada).IsOptional().HasMaxLength(18);
            Property(t => t.NomeEmpresaContratada).IsOptional().HasMaxLength(200);
            Property(t => t.NumeroArtVinculada).IsOptional().HasMaxLength(20);
            Property(t => t.NumeroArtSubstituida).IsOptional().HasMaxLength(30);
            Property(t => t.FinalidadeObraServico).IsOptional();
            Property(t => t.NomeProprietarioObraServico).IsOptional().HasMaxLength(300);
            Property(t => t.CpfCnpjProprietarioObraServico).IsOptional().HasMaxLength(18);
            Property(t => t.Observacao).IsOptional();

            ToTable("CertidaoAcervoTecnico", "dbo");

            HasOptional(t => t.Art).WithMany(t => t.Certidoes).HasForeignKey(x => x.ArtID);
            HasRequired(x => x.CertidaoPessoaFisica).WithMany(u => u.Cats).HasForeignKey(x => x.CertidaoPessoaFisicaID);
            HasOptional(x => x.EmpresaContratada).WithMany().HasForeignKey(x => x.EmpresaContratadaID);
        }
    }
}