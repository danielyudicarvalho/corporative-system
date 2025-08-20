namespace Mapping.Logic.Modules.Fiscalizacao.Comunicado
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public class HistoricoComunicadoFiscalizacaoMap : EntityTypeConfiguration<HistoricoComunicadoFiscalizacao>
    {
        public HistoricoComunicadoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.HistoricoComunicadoFiscalizacaoID);
            Property(t => t.ComunicadoFiscalizacaoID).IsRequired();
            Property(t => t.SituacaoValorID).IsOptional();
            Property(t => t.SituacaoEnvioValorID).IsOptional();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataHistorico).IsRequired();
            Property(t => t.DiasPrazoDefesa).IsOptional();
            Property(t => t.EnderecoFiscalizacaoID).IsOptional();
            Property(t => t.Email).IsOptional().HasMaxLength(156);
            Property(t => t.DefesaComunicadoFiscalizacaoID).IsOptional();
            Property(t => t.AcaoHistoricoValorID).IsRequired();
            Property(t => t.ObservacaoJustificativaArquivamento).IsOptional();
            Property(t => t.MotivoFiscalizacaoArquivamentoID).IsOptional();

            // Table & Column Mappings
            ToTable("HistoricoComunicadoFiscalizacao");
            Property(t => t.HistoricoComunicadoFiscalizacaoID).HasColumnName("HistoricoComunicadoFiscalizacaoID");
            Property(t => t.ComunicadoFiscalizacaoID).HasColumnName("ComunicadoFiscalizacaoID");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoEnvioValorID).HasColumnName("SituacaoEnvioValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataHistorico).HasColumnName("DataHistorico");
            Property(t => t.DiasPrazoDefesa).HasColumnName("DiasPrazoDefesa");
            Property(t => t.EnderecoFiscalizacaoID).HasColumnName("EnderecoFiscalizacaoID");
            Property(t => t.Email).HasColumnName("Email");
            Property(t => t.DefesaComunicadoFiscalizacaoID).HasColumnName("DefesaComunicadoFiscalizacaoID");
            Property(t => t.AcaoHistoricoValorID).HasColumnName("AcaoHistoricoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ObservacaoJustificativaArquivamento).HasColumnName("ObservacaoJustificativaArquivamento");
            Property(t => t.MotivoFiscalizacaoArquivamentoID).HasColumnName("MotivoFiscalizacaoArquivamentoID");

            HasRequired(x => x.ComunicadoFiscalizacao).WithMany(x => x.HistoricoComunicados).HasForeignKey(x => x.ComunicadoFiscalizacaoID);
            HasOptional(x => x.EnderecoComunicado).WithMany().HasForeignKey(x => x.EnderecoFiscalizacaoID);
            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.DefesaComunicadoFiscalizacao).WithMany(x => x.HistoricoDefesas).HasForeignKey(x => x.DefesaComunicadoFiscalizacaoID);
            HasOptional(x => x.MotivoFiscalizacaoArquivamento).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoArquivamentoID);
        }
    }
}