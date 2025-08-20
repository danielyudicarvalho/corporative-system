namespace Mapping.Logic.Modules.Fiscalizacao.Denuncia
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;

    public class ApontamentoDenunciaFiscalizacaoMap : EntityTypeConfiguration<ApontamentoDenunciaFiscalizacao>
    {
        public ApontamentoDenunciaFiscalizacaoMap()
        {
            HasKey(t => t.ApontamentoDenunciaFiscalizacaoID);
            Property(t => t.Descricao).IsRequired();
            Property(t => t.RealizouFiscalizacao).IsOptional();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.FichaVisitaID).IsOptional();
            Property(t => t.DataOcorrencia).IsRequired();

            ToTable("ApontamentoDenunciaFiscalizacao", "dbo");
            Property(t => t.ApontamentoDenunciaFiscalizacaoID).HasColumnName("ApontamentoDenunciaFiscalizacaoID");
            Property(t => t.DenunciaFiscalizacaoID).HasColumnName("DenunciaFiscalizacaoID");
            Property(t => t.RealizouFiscalizacao).HasColumnName("RealizouFiscalizacao");
            Property(t => t.FichaVisitaID).HasColumnName("FichaVisitaID");
            Property(t => t.Descricao).HasColumnName("Descricao");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataOcorrencia).HasColumnName("DataOcorrencia");

            HasRequired(x => x.DenunciaFiscalizacao).WithMany(x => x.Apontamentos).HasForeignKey(x => x.DenunciaFiscalizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.FichaVisita).WithMany().HasForeignKey(x => x.FichaVisitaID);
        }
    }
}
