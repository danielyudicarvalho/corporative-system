namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Data.Entity.ModelConfiguration;

    public class IrregularidadeAtividadeResponsavelFichaVisitaMap : EntityTypeConfiguration<IrregularidadeAtividadeResponsavelFichaVisita>
    {
        public IrregularidadeAtividadeResponsavelFichaVisitaMap()
        {
            HasKey(t => t.IrregularidadeAtividadeID);
            Property(t => t.IrregularidadeFiscalizadaID).IsRequired();
            Property(t => t.AtividadeResponsavelFichaVisitaID).IsRequired();
            Property(t => t.DeveGerarComunicado).IsRequired();
            Property(t => t.UsuarioAtualizacaoID).IsOptional();
            Property(t => t.ObservacaoAutoInfracao).HasMaxLength(5000);

            ToTable("IrregularidadeAtividadeResponsavelFichaVisita", "dbo");

            Ignore(x => x.Selecionado);

            HasRequired(x => x.IrregularidadeFiscalizada).WithMany(t => t.IrregularidadesFiscalizadas).HasForeignKey(x => x.IrregularidadeFiscalizadaID);
            HasRequired(x => x.AtividadeResponsavelFichaVisita).WithMany(t => t.IrregularidadesFiscalizadas).HasForeignKey(x => x.AtividadeResponsavelFichaVisitaID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
        }
    }
}