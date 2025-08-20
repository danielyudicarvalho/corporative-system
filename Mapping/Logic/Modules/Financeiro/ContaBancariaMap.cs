namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ContaBancariaMap : EntityTypeConfiguration<ContaBancaria>
    {
        public ContaBancariaMap()
        {
            HasKey(t => t.ContaBancariaID);

            Property(t => t.AgenciaNumero).IsRequired().HasMaxLength(10);
            Property(t => t.AgenciaDigito).IsOptional().HasMaxLength(1);
            Property(t => t.ContaNumero).IsRequired().HasMaxLength(30);
            Property(t => t.ContaDigito).IsOptional().HasMaxLength(1);

            ToTable("ContaBancaria", "dbo");

            Property(t => t.ContaBancariaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.CarteiraCobrancaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Banco).WithMany(x => x.ContasBancarias).HasForeignKey(x => x.BancoID);
            HasRequired(x => x.Pessoa).WithMany(x => x.ContasBancarias).HasForeignKey(x => x.PessoaID);
        }
    }
}