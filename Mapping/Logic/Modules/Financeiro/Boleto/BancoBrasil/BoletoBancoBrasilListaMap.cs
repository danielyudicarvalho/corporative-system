namespace Mapping.Logic.Modules.Financeiro.Boleto.BancoBrasil
{
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using System.Data.Entity.ModelConfiguration;

    public class BoletoBancoBrasilListaMap : EntityTypeConfiguration<BoletoBancoBrasilLista>
    {
        public BoletoBancoBrasilListaMap()
        {
            HasKey(x => x.BoletoBancoBrasilListaID);

            Property(t => t.NumeroBoletoBB).IsRequired().HasMaxLength(20);
            Property(t => t.EstadoTituloCobranca).IsRequired().HasMaxLength(100);
            Property(t => t.DataRegistro).IsRequired().HasMaxLength(10);
            Property(t => t.DataVencimento).IsRequired().HasMaxLength(10);
            Property(t => t.DataMovimento).IsOptional().HasMaxLength(10);

            ToTable("BoletoBancoBrasilLista", "dbo");

            HasRequired(x => x.Consulta).WithMany(x => x.Boletos).HasForeignKey(x => x.BoletoBancoBrasilConsultaListaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioProcessamento).WithMany().HasForeignKey(x => x.UsuarioProcessamentoID);
        }
    }
}