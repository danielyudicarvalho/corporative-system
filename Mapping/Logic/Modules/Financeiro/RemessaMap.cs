namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.Data.Entity.ModelConfiguration;

    public class RemessaMap : EntityTypeConfiguration<Remessa>
    {
        public RemessaMap()
        {
            //// Primary Key
            HasKey(t => t.RemessaID);

            Property(t => t.NumeroRemessa).IsRequired().HasMaxLength(8);

            ToTable("Remessa");

            HasRequired(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioCadastroID);

            Ignore(x => x.Numero);
            Ignore(x => x.Anexo);
            Ignore(x => x.DataFim);
            Ignore(x => x.BoletosParaImpressaoCaixa);
        }
    }
}