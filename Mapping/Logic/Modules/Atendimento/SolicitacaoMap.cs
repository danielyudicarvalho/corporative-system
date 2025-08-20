namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoMap : EntityTypeConfiguration<Solicitacao>
    {
        public SolicitacaoMap()
        {
            HasKey(t => t.SolicitacaoID);

            Property(t => t.JustificativaExcepcionalidade).IsOptional().HasMaxLength(500);

            ToTable("Solicitacao", "dbo");

            Property(t => t.ServicoID).HasColumnName("ServicoID");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtulizacao");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoEntregaDocumentoValorID).HasColumnName("TipoEntregaDocumentoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.ProtocoloID).HasColumnName("ProtocoloID");
            Property(t => t.MunicipioID).HasColumnName("MunicipioID");
            Property(t => t.ComRegistroAtestado).HasColumnName("ComRegistroAtestado");
            Property(t => t.ComBaixaArt).HasColumnName("ComBaixaArt");
            Property(t => t.JustificativaExcepcionalidade).HasColumnName("JustificativaExcepcionalidade");
            Property(t => t.PessoaJuridicaExcepcionalidadeID).HasColumnName("PessoaJuridicaExcepcionalidadeID");

            HasRequired(t => t.Servico).WithMany(t => t.Solicitacoes).HasForeignKey(d => d.ServicoID);
            HasRequired(t => t.Municipio).WithMany().HasForeignKey(d => d.MunicipioID);
            HasRequired(t => t.Pessoa).WithMany(t => t.Solicitacoes).HasForeignKey(d => d.PessoaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasOptional(t => t.Protocolo).WithMany().HasForeignKey(x => x.ProtocoloID);
            HasOptional(t => t.PessoaJuridicaExcepcionalidade).WithMany().HasForeignKey(x => x.PessoaJuridicaExcepcionalidadeID);

            HasMany(t => t.Titulos).WithMany(t => t.Solicitacoes).Map(m =>
            {
                m.ToTable("SolicitacaoTitulo");
                m.MapLeftKey("SolicitacaoID");
                m.MapRightKey("TituloID");
            });

            Ignore(t => t.ConversaoVistoParaRegistro);
            Ignore(t => t.VincularResponsaveisSolicitacao);
        }
    }
}