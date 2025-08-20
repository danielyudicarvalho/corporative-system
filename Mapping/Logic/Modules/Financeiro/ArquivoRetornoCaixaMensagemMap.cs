namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.Data.Entity.ModelConfiguration;

    public class ArquivoRetornoCaixaMensagemMap : EntityTypeConfiguration<ArquivoRetornoCaixaMensagem>
    {
        public ArquivoRetornoCaixaMensagemMap()
        {
            HasKey(t => t.ArquivoRetornoMensagemID);

            Property(t => t.Mensagem).IsRequired().HasMaxLength(500);

            // Table & Column Mappings
            ToTable("ArquivoRetornoMensagem", "dbo");

            HasRequired(t => t.ArquivoRetornoCaixa).WithMany(t => t.Mensagens).HasForeignKey(t => t.ArquivoRetornoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(t => t.UsuarioCadastroID);
        }
    }
}