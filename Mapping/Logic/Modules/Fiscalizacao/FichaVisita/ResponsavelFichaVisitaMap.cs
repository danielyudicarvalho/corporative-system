using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    public class ResponsavelFichaVisitaMap : EntityTypeConfiguration<ResponsavelFichaVisita>
    {
        public ResponsavelFichaVisitaMap()
        {
            // Primary Key
            HasKey(t => t.ResponsavelFichaVisitaID);
            Property(t => t.FichaVisitaID).IsRequired();
            Property(t => t.CpfCnpj).HasMaxLength(14);
            Property(t => t.Nome).HasMaxLength(200);
            Property(t => t.Email).HasMaxLength(200);
            Property(t => t.NumeroRegistro).HasMaxLength(20);
            Property(t => t.NumeroVisto).HasMaxLength(20);
            Property(t => t.UsuarioCadastroID).IsRequired();
            Property(t => t.DataCadastro).IsRequired();
            Property(t => t.EhDoSistema).IsRequired();
            Property(t => t.FoiAdicionadoComoNovo).IsRequired();
            Property(t => t.PessoaID);
            Property(t => t.ObservacaoEndereco).HasMaxLength(200);

            // Table & Column Mappings
            ToTable("ResponsavelFichaVisita");
            Property(t => t.ResponsavelFichaVisitaID).HasColumnName("ResponsavelFichaVisitaID");
            Property(t => t.FichaVisitaID).HasColumnName("FichaVisitaID");
            Property(t => t.TipoResponsavelValorID).HasColumnName("TipoResponsavelValorID");
            Property(t => t.CpfCnpj).HasColumnName("CpfCnpj");
            Property(t => t.Nome).HasColumnName("Nome");
            Property(t => t.Email).HasColumnName("Email");
            Property(t => t.NumeroRegistro).HasColumnName("NumeroRegistro");
            Property(t => t.UFRegistroID).HasColumnName("UFRegistroID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NumeroVisto).HasColumnName("NumeroVisto");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.EhDoSistema).HasColumnName("EhDoSistema");
            Property(t => t.FoiAdicionadoComoNovo).HasColumnName("FoiAdicionadoComoNovo");
            Property(t => t.PessoaID).HasColumnName("PessoaID");
            Property(t => t.ObservacaoEndereco).HasColumnName("ObservacaoEndereco");

            HasRequired(x => x.FichaVisita).WithMany(x => x.Responsaveis).HasForeignKey(x => x.FichaVisitaID);
            HasOptional(x => x.Pessoa).WithMany(x => x.ResponsavelFichaVisita).HasForeignKey(x => x.PessoaID);
            HasOptional(x => x.Endereco).WithMany().HasForeignKey(x => x.EnderecoFiscalizacaoID);
            HasOptional(x => x.SumarioAnexoPdfAssinado).WithMany().HasForeignKey(x=>x.SumarioAnexoPdfAssinadoID);
            HasOptional(x => x.UsuarioAssinatura).WithMany().HasForeignKey(x => x.UsuarioAssinaturaID);

            Ignore(x => x.ResponsavelDescricao);
            Ignore(x => x.ValidoParaFinalizar);
            Ignore(x => x.MensagemValidacao);            
        }
    }
}