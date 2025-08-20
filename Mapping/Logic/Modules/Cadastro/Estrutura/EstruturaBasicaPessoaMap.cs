namespace Mapping.Logic.Modules.Cadastro.Estrutura
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    public class EstruturaBasicaPessoaMap : EntityTypeConfiguration<EstruturaBasicaPessoa>
    {
        public EstruturaBasicaPessoaMap()
        {
            ToTable("EstruturaBasicaPessoa", "dbo");

            HasKey(x => x.EstruturaBasicaPessoaID);

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);


            HasRequired(x => x.EstruturaBasica).WithMany(x=>x.Integrantes).HasForeignKey(x => x.EstruturaBasicaID);
            HasRequired(x => x.PessoaArea).WithMany().HasForeignKey(x => x.PessoaAreaID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.Efetivo).WithMany(x=>x.Suplentes).HasForeignKey(x=>x.EstruturaBasicaPessoaEfetivaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}
