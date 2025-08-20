namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoItemMap : EntityTypeConfiguration<SolicitacaoItem>
    {
        public SolicitacaoItemMap()
        {
            HasKey(t => t.SolicitacaoItemID);            

            ToTable("SolicitacaoItem");

            Property(t => t.SolicitacaoID).HasColumnName("SolicitacaoID");
            Property(t => t.TipoAnexoValorID).HasColumnName("TipoAnexoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SolicitacaoItemRegistroID).HasColumnName("SolicitacaoItemRegistroID");
            Property(t => t.SolicitacaoPessoaJuridicaItemID).HasColumnName("SolicitacaoPessoaJuridicaItemID");
            Property(t => t.Observacao).IsOptional().HasColumnName("Observacao");
            Property(t => t.Reapresentar).HasColumnName("Reapresentar");
            Property(t => t.DataCadastro).HasColumnName("DataCadastro");
            Property(t => t.UsuarioAtualizacaoID).HasColumnName("UsuarioAtualizacaoID");
            Property(t => t.DataAtualizacao).HasColumnName("DataAtualizacao");
            Property(t => t.SituacaoValorID).HasColumnName("SituacaoValorID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.Solicitacao).WithMany(t => t.Itens).HasForeignKey(d => d.SolicitacaoID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
            HasOptional(t => t.SolicitacaoItemRegistro).WithMany(t => t.ItensAnexo).HasForeignKey(d => d.SolicitacaoItemRegistroID);
            HasOptional(t => t.SolicitacaoPessoaJuridicaItem).WithMany(t => t.Anexos).HasForeignKey(d => d.SolicitacaoPessoaJuridicaItemID);
            HasOptional(t => t.SolicitacaoPFExclusaoResponsabilidade).WithMany(t => t.Anexos).HasForeignKey(d => d.SolicitacaoPFExclusaoResponsabilidadeID);

            Ignore(x => x.Anexo);
            Ignore(x => x.AnexoValido);
            Ignore(x => x.SumarioAnexo);
        }
    }
}