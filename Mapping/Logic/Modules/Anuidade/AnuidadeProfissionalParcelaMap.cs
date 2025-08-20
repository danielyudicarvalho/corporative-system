namespace Mapping.Logic.Modules.Anuidade
{
    using Domain.Logic.Entities.Anuidade;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeProfissionalParcelaMap : EntityTypeConfiguration<AnuidadeProfissionalParcela>
    {
        public AnuidadeProfissionalParcelaMap()
        {
            HasKey(t => t.AnuidadeProfissionalParcelaID);

            Property(t => t.NossoNumero).IsOptional().HasMaxLength(50);
            Property(t => t.SituacaoEnvioRecebimentoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoBaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeProfissionalParcela", "dbo");


            HasMany(t => t.Guias).WithMany(t => t.ParcelasAnuidadeProfissional).Map(m =>
            {
                m.ToTable("AnuidadeProfissionalParcelaGuia");
                m.MapLeftKey("AnuidadeProfissionalParcelaID");
                m.MapRightKey("GuiaID");
            });

            HasRequired(x => x.AnuidadeProfissional).WithMany(t => t.Parcelas).HasForeignKey(x => x.AnuidadeProfissionalID);
            HasOptional(x => x.Boleto).WithMany(x => x.ParcelasAnuidadeProfissional).HasForeignKey(x => x.BoletoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioDataPagamentoBaixaManual).WithMany().HasForeignKey(x => x.UsuarioIDDataPagamentoBaixaManual);
        }
    }
}