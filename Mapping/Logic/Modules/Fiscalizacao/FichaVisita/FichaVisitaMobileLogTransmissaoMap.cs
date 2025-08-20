namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;

    public class FichaVisitaMobileLogTransmissaoMap : EntityTypeConfiguration<FichaVisitaMobileLogTransmissao>
    {
        public FichaVisitaMobileLogTransmissaoMap()
        {
            HasKey(x => x.FichaVisitaMobileLogTransmissaoID);

            Property(x => x.IdentificacaoFichaVisita).IsRequired().HasMaxLength(30);
            Property(x => x.Versao).IsRequired().HasMaxLength(30);
            Property(x => x.Dados).IsRequired();

            ToTable("FichaVisitaMobileLogTransmissao");

            HasRequired(x => x.UsuarioTransmissao).WithMany().HasForeignKey(x => x.UsuarioTransmissaoID);
        }
    }
}