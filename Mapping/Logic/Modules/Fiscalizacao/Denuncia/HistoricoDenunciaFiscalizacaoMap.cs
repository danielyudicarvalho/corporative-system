namespace Mapping.Logic.Modules.Fiscalizacao.Denuncia
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using System.ComponentModel.DataAnnotations.Schema;

    public class HistoricoDenunciaFiscalizacaoMap : EntityTypeConfiguration<HistoricoDenunciaFiscalizacao>
    {
        public HistoricoDenunciaFiscalizacaoMap()
        {
            HasKey(t => t.HistoricoDenunciaFiscalizacaoID);
            Property(t => t.FiscalPessoaID).IsOptional();

            ToTable("HistoricoDenunciaFiscalizacao", "dbo");
            Property(t => t.HistoricoDenunciaFiscalizacaoID).HasColumnName("HistoricoDenunciaFiscalizacaoID");
            Property(t => t.DenunciaFiscalizacaoID).HasColumnName("DenunciaFiscalizacaoID");
            Property(t => t.FiscalPessoaID).HasColumnName("FiscalPessoaID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            HasRequired(x => x.DenunciaFiscalizacao).WithMany(x => x.Historico).HasForeignKey(x => x.DenunciaFiscalizacaoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Fiscal).WithMany().HasForeignKey(x => x.FiscalPessoaID);
        }
    }
}
