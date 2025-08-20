namespace Mapping.Logic.Modules.RecuperacaoCredito
{
    using Domain.Logic.Entities.RecuperacaoCredito;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class RecuperacaoCreditoAnuidadeMap : EntityTypeConfiguration<RecuperacaoCreditoAnuidade>
    {
        public RecuperacaoCreditoAnuidadeMap()
        {
            HasKey(x => x.RecuperacaoCreditoAnuidadeID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("RecuperacaoCreditoAnuidade", "dbo");


            HasOptional(x => x.AnuidadeProfissional).WithMany(x => x.RecuperacoesCredito).HasForeignKey(x => x.AnuidadeProfissionalID);
            HasOptional(x => x.AnuidadeEmpresa).WithMany(x=>x.RecuperacoesCredito).HasForeignKey(x => x.AnuidadeEmpresaID);

            HasRequired(x => x.RecuperacaoCredito).WithMany(x => x.Anuidades).HasForeignKey(x => x.RecuperacaoCreditoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}