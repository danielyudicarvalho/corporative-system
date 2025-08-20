namespace Mapping.Logic.Modules.Financeiro.Boleto
{
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoMap : EntityTypeConfiguration<Boleto>
    {
        public BoletoMap()
        {
            HasKey(t => t.BoletoID);

            Property(t => t.NossoNumero).HasMaxLength(20).IsRequired();
            Property(t => t.Mensagem).HasMaxLength(1000);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("Boleto");

            HasRequired(x => x.BeneficiarioContaBancaria).WithMany().HasForeignKey(x => x.BeneficiarioContaBancariaID);
            HasRequired(x => x.Convenio).WithMany().HasForeignKey(x => x.ContaBancariaConvenioID);
            HasRequired(x => x.PagadorPessoa).WithMany().HasForeignKey(x => x.PagadorPessoaID);
            HasOptional(x => x.Corresponsavel).WithMany().HasForeignKey(x => x.PessoaCorresponsavelID);
            HasOptional(u => u.Remessa).WithMany(u => u.Boletos).HasForeignKey(u => u.RemessaID);
            HasOptional(u => u.UsuarioAtualizacao).WithMany().HasForeignKey(u => u.UsuarioAtualizacaoID);
            HasOptional(u => u.UsuarioTransmissaoCaixa).WithMany().HasForeignKey(u => u.UsuarioTransmissaoCaixaID);
            HasOptional(u => u.UsuarioAlteracaoCaixa).WithMany().HasForeignKey(u => u.UsuarioAlteracaoCaixaID);
            HasOptional(u => u.UsuarioCancelamentoCaixa).WithMany().HasForeignKey(u => u.UsuarioCancelamentoCaixaID);
            HasOptional(u => u.BoletoOrigemResidual).WithMany(u => u.BoletosResiduais).HasForeignKey(u => u.BoletoOrigemResidualID);
        }
    }
}