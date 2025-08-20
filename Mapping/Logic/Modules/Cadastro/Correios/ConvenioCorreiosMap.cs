using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Correios;

namespace Mapping.Logic.Modules.Cadastro.Correios
{
    public class ConvenioCorreiosMap : EntityTypeConfiguration<ConvenioCorreios>
    {
        public ConvenioCorreiosMap()
        {
            // Primary Key
            HasKey(t => t.ConvenioCorreiosID);

            // Table & Column Mappings
            ToTable("ConvenioCorreios");
            
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioCadastroID).HasColumnName("UsuarioCadastroID");

            HasRequired(x => x.PessoaJuridica).WithMany().HasForeignKey(x => x.PessoaJuridicaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

        }
    }
}
