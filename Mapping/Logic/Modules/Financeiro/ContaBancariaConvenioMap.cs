namespace Mapping.Logic.Modules.Financeiro
{
    using Domain.Logic.Entities.Financeiro;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class ContaBancariaConvenioMap : EntityTypeConfiguration<ContaBancariaConvenio>
    {
        public ContaBancariaConvenioMap()
        {
            HasKey(x => x.ContaBancariaConvenioID);

            ToTable("ContaBancariaConvenio", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.ContaBancaria).WithMany(x => x.Convenios).HasForeignKey(x => x.ContaBancariaID);
            HasRequired(x => x.GrupoParticionamento).WithMany(x => x.Convenios).HasForeignKey(x => x.GrupoParticionamentoID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}