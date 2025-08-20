namespace Mapping.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class MensagemPadraoMap : EntityTypeConfiguration<MensagemPadrao>
    {
        public MensagemPadraoMap()
        {
            HasKey(t => t.MensagemPadraoID);

            Property(t => t.Mensagem).IsRequired().HasMaxLength(5000);
            Property(t => t.Titulo).IsOptional().HasMaxLength(500);
            Property(t => t.TipoMensagemPadraoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("MensagemPadrao", "dbo");

            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(t => t.UsuarioAtualizacaoID);

            //Iggnore
            Ignore(t => t.MensagemFormatada);
        }
    }
}