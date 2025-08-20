namespace Mapping.Logic.Modules.Cadastro
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro;
    public class PessoaAtualizacaoCadastralMap :EntityTypeConfiguration<PessoaAtualizacaoCadastral>
    {
        public PessoaAtualizacaoCadastralMap()
        {
            HasKey(x => x.PessoaAtualizacaoCadastralID);

            ToTable("PessoaAtualizacaoCadastral", "dbo");
            
            HasRequired(x => x.Calendario).WithMany(x=>x.AtualizacoesCadastrais).HasForeignKey(x => x.CalendarioID);
            HasRequired(x => x.Pessoa).WithMany(x=>x.AtualizacoesCadastrais).HasForeignKey(x => x.PessoaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.Enderecos).WithMany().Map(m =>
            {
                m.ToTable("PessoaAtualizacaoCadastralEndereco");
                m.MapLeftKey("PessoaAtualizacaoCadastralID");
                m.MapRightKey("EnderecoID");
            });
            HasMany(t => t.Telefones).WithMany().Map(m =>
            {
                m.ToTable("PessoaAtualizacaoCadastralTelefone");
                m.MapLeftKey("PessoaAtualizacaoCadastralID");
                m.MapRightKey("TelefoneID");
            });
        }
    }
}
