namespace Mapping.Logic.Modules.Administracao
{
    using Domain.Logic.Entities.Administracao;
    using System.Data.Entity.ModelConfiguration;

    public class PessoaAreaMap : EntityTypeConfiguration<PessoaArea>
    {
        public PessoaAreaMap()
        {
            HasKey(t => t.PessoaAreaID);

            ToTable("PessoaArea");

            HasRequired(t => t.Pessoa).WithMany(t => t.PessoasAreas).HasForeignKey(d => d.PessoaID);
            HasRequired(t => t.Area).WithMany(t => t.PessoasAreas).HasForeignKey(d => d.AreaID);
            HasRequired(t => t.UsuarioCadastro).WithMany().HasForeignKey(d => d.UsuarioCadastroID);
            HasOptional(t => t.Cargo).WithMany(t => t.PessoasAreas).HasForeignKey(d => d.CargoID);
            HasOptional(t => t.UsuarioAtualizacao).WithMany().HasForeignKey(d => d.UsuarioAtualizacaoID);
        }
    }
}