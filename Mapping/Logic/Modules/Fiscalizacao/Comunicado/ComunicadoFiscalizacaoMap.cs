namespace Mapping.Logic.Modules.Fiscalizacao.Comunicado
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;

    public class ComunicadoFiscalizacaoMap : EntityTypeConfiguration<ComunicadoFiscalizacao>
    {
        public ComunicadoFiscalizacaoMap()
        {
            // Primary Key
            HasKey(t => t.ComunicadoFiscalizacaoID);
            //Property(t => t.FichaVisitaID).IsRequired();
            Property(t => t.IrregularidadeAtividadeID).IsRequired();

            Property(t => t.ProtocoloID).IsRequired();
            Property(t => t.Email).HasMaxLength(156).IsOptional();
            Property(t => t.SituacaoValorID).IsRequired();
            Property(t => t.SituacaoEnvioValorID).IsOptional();
            Property(t => t.DataEnvioEmail).IsOptional();
            Property(t => t.DataLeituraEmail).IsOptional();
            Property(t => t.DataEnvioCorreio).IsOptional();
            Property(t => t.DataControleDefesa).IsOptional();
            Property(t => t.DiasPrazoDefesa).IsOptional();
            Property(t => t.EnderecoFiscalizacaoID).IsOptional();
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.DataAtualizacao).IsOptional();
            Property(t => t.DataLeituraECrea).IsOptional();
            Property(t => t.Numero).IsRequired();
            Property(t => t.JustificativaArquivamento).IsOptional();
            Property(t => t.MotivoFiscalizacaoArquivamentoID).IsOptional();

            // Table & Column Mappings
            ToTable("ComunicadoFiscalizacao");
            Property(t => t.ComunicadoFiscalizacaoID).HasColumnName("ComunicadoFiscalizacaoID");
            Property(t => t.IrregularidadeAtividadeID).HasColumnName("IrregularidadeAtividadeID");
            Property(t => t.ProtocoloID).HasColumnName("ProtocoloID");
            Property(t => t.Email).HasColumnName("Email");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoEnvioValorID).HasColumnName("SituacaoEnvioValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataEnvioEmail).HasColumnName("DataEnvioEmail");
            Property(t => t.DataLeituraEmail).HasColumnName("DataLeituraEmail");
            Property(t => t.DataEnvioCorreio).HasColumnName("DataEnvioCorreio");
            Property(t => t.DataControleDefesa).HasColumnName("DataControleDefesa");
            Property(t => t.DiasPrazoDefesa).HasColumnName("DiasPrazoDefesa");
            Property(t => t.EnderecoFiscalizacaoID).HasColumnName("EnderecoFiscalizacaoID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.DataLeituraECrea).HasColumnName("DataLeituraECrea");
            Property(t => t.JustificativaArquivamento).HasColumnName("JustificativaArquivamento");
            Property(t => t.MotivoFiscalizacaoArquivamentoID).HasColumnName("MotivoFiscalizacaoArquivamentoID");

            HasMany(t => t.AreasModalidade).WithMany().Map(m =>
            {
                m.ToTable("AreaComunicadoFiscalizacao");
                m.MapLeftKey("ComunicadoFiscalizacaoID");
                m.MapRightKey("AreaID");
            });

            HasOptional(x => x.Pessoa).WithMany().HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.IrregularidadeAtividade).WithMany(x => x.Comunicados).HasForeignKey(x => x.IrregularidadeAtividadeID);
            HasRequired(x => x.Protocolo).WithMany(t => t.Comunicados).HasForeignKey(x => x.ProtocoloID);
            HasRequired(x => x.FichaVisita).WithMany(x => x.Comunicados).HasForeignKey(x => x.FichaVisitaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.MotivoFiscalizacaoArquivamento).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoArquivamentoID);
            HasOptional(x => x.EnderecoComunicado).WithMany().HasForeignKey(x => x.EnderecoFiscalizacaoID);
        }
    }
}