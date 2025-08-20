using System.Data.Entity.ModelConfiguration;
using Domain.Logic.Entities.Cadastro.Avaliacao;

namespace Mapping.Logic.Modules.Cadastro.Avaliacao
{
    public class AvaliacaoPessoaMap :  EntityTypeConfiguration<AvaliacaoPessoa>
    {
        public AvaliacaoPessoaMap()
        {
            HasKey(x => x.AvaliacaoPessoaID);
            Property(t => t.AvaliacaoID).IsRequired();
            Property(t => t.PessoaAvaliadorID).IsRequired();
            Property(t => t.PessoaAvaliadoID).IsRequired();

            // Table & Column Mappings
            ToTable("AvaliacaoPessoa", "dbo");
            this.Property(t => t.AvaliacaoPessoaID).HasColumnName("AvaliacaoPessoaID");
            this.Property(t => t.AvaliacaoID).HasColumnName("AvaliacaoID");
            this.Property(t => t.PessoaAvaliadorID).HasColumnName("PessoaAvaliadorID");
            this.Property(t => t.PessoaAvaliadoID).HasColumnName("PessoaAvaliadoID");

            HasRequired(x => x.Avaliacao).WithMany(x => x.ParesAvaliacao).HasForeignKey(x => x.AvaliacaoID);
            HasRequired(x => x.Avaliador).WithMany(x=>x.Avaliadores).HasForeignKey(x => x.PessoaAvaliadorID);
            HasRequired(x => x.Avaliado).WithMany(x=>x.Avaliados).HasForeignKey(x => x.PessoaAvaliadoID);
        }
    }
}
