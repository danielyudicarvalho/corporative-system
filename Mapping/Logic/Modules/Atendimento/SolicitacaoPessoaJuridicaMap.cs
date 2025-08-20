namespace Mapping.Logic.Modules.Atendimento
{
    using Domain.Logic.Entities.Atendimento;
    using System.Data.Entity.ModelConfiguration;

    public class SolicitacaoPessoaJuridicaMap : EntityTypeConfiguration<SolicitacaoPessoaJuridica>
    {
        public SolicitacaoPessoaJuridicaMap()
        {
            HasKey(t => t.SolicitacaoID);

            ToTable("SolicitacaoPessoaJuridica", "dbo");

            HasRequired(t => t.Solicitacao).WithOptional(t => t.SolicitacaoPessoaJuridica);
        }
    }
}