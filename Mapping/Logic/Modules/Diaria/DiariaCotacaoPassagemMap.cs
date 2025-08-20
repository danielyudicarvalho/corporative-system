namespace Mapping.Logic.Modules.Diaria
{
    using Domain.Logic.Entities.Diaria.Cotacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class DiariaCotacaoPassagemMap : EntityTypeConfiguration<DiariaCotacaoPassagem>
    {
        public DiariaCotacaoPassagemMap()
        {
            HasKey(x => x.DiariaCotacaoPassagemID);

            Property(x => x.CodigoReserva).IsOptional().HasMaxLength(20);
            Property(x => x.Eticket).IsOptional().HasMaxLength(20);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("DiariaCotacaoPassagem", "dbo");


            Ignore(x => x.AnexoPassagem);

            HasRequired(x => x.Cotacao).WithMany(t => t.Passagens).HasForeignKey(x => x.DiariaCotacaoID);
            HasRequired(x => x.Roteiro).WithMany().HasForeignKey(x => x.DiariaSolicitacaoRoteiroID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.Passagem).WithMany().HasForeignKey(x => x.SumarioAnexoID);
        }
    }
}