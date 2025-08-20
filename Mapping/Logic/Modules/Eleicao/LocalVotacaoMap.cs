namespace Mapping.Logic.Modules.Eleicao
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Eleicao;
    public class LocalVotacaoMap : EntityTypeConfiguration<LocalVotacao>
    {
        public LocalVotacaoMap()
        {
            HasKey(x => x.LocalVotacaoID);

            ToTable("LocalVotacao", "dbo");

            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(x => x.Calendario).WithMany(x=>x.LocaisVotacao).HasForeignKey(x => x.CalendarioEleitoralID);
            HasRequired(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioID);
            HasRequired(x => x.UsuarioCadastro).WithMany().HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);

            HasMany(t => t.Municipios).WithMany().Map(m =>
            {
                m.ToTable("LocalVotacaoMunicipio");
                m.MapLeftKey("LocalVotacaoID");
                m.MapRightKey("MunicipioID");
            });
        }
    }
}
