namespace Mapping.Logic.Modules.DividaAtiva
{
    using Domain.Logic.Entities.DividaAtiva;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DividaAtivaAIMap : EntityTypeConfiguration<DividaAtivaAI>
    {
        public DividaAtivaAIMap()
        {
            HasKey(t => t.DividaAtivaID);

            Property(t => t.SituacaoPenalidadeValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoProcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.TipoPublicacaoDiarioOficialValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NumeroAR).IsOptional().HasMaxLength(13);
            Property(t => t.Resumo).IsOptional();

            ToTable("DividaAtivaAI", "dbo");

            Ignore(x => x.DataAnteriorTermoInicial);
            Ignore(x => x.ValorAnteriorDevido);
            Ignore(x => x.ValorAnteriorOriginal);
            Ignore(x => x.SituacaoAnteriorPenalidadeValorID);

            HasRequired(t => t.DividaAtiva).WithOptional(t => t.DividaAtivaAI);
            HasRequired(t => t.EnderecoAutuado).WithMany().HasForeignKey(t => t.EnderecoAutuadoID);
            HasRequired(t => t.IrregularidadeFiscalizada).WithMany().HasForeignKey(t => t.IrregularidadeFiscalizadaID);
            HasRequired(t => t.ProcessoAIInstanciaJulgadora).WithMany().HasForeignKey(t => t.ProcessoAIInstanciaJulgadoraID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);
        }
    }
}