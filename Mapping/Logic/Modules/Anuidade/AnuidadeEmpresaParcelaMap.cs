namespace Mapping.Logic.Modules.Anuidade
{
    using Domain.Logic.Entities.Anuidade;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class AnuidadeEmpresaParcelaMap : EntityTypeConfiguration<AnuidadeEmpresaParcela>
    {
        public AnuidadeEmpresaParcelaMap()
        {
            HasKey(t => t.AnuidadeEmpresaParcelaID);

            Property(t => t.NossoNumero).IsOptional().HasMaxLength(50);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.SituacaoBaixaValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("AnuidadeEmpresaParcela", "dbo");

            HasMany(t => t.Guias).WithMany(t => t.ParcelasAnuidadeEmpresa).Map(m =>
            {
                m.ToTable("AnuidadeEmpresaParcelaGuia");
                m.MapLeftKey("AnuidadeEmpresaParcelaID");
                m.MapRightKey("GuiaID");
            });


            HasRequired(x => x.AnuidadeEmpresa).WithMany(t => t.Parcelas).HasForeignKey(x => x.AnuidadeEmpresaID);
            HasOptional(x => x.Boleto).WithMany(x => x.ParcelasAnuidadeEmpresa).HasForeignKey(x => x.BoletoID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioDataPagamentoBaixaManual).WithMany().HasForeignKey(x => x.UsuarioIDDataPagamentoBaixaManual);
        }
    }
}