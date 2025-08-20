namespace Mapping.Logic.Modules.Fiscalizacao
{
    using Domain.Logic.Entities.Fiscalizacao;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class IrregularidadeFiscalizadaMap : EntityTypeConfiguration<IrregularidadeFiscalizada>
    {
        public IrregularidadeFiscalizadaMap()
        {
            HasKey(t => t.IrregularidadeFiscalizadaID);

            Property(t => t.Nome).HasMaxLength(400).IsRequired();
            Property(t => t.Descricao).HasMaxLength(400).IsRequired();
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            ToTable("IrregularidadeFiscalizada", "dbo");

            HasRequired(t => t.Infracao).WithMany().HasForeignKey(x => x.InfracaoID);
            HasRequired(t => t.Penalidade).WithMany().HasForeignKey(x => x.PenalidadeID);
            HasOptional(t => t.AtividadeFiscalizada).WithMany().HasForeignKey(x => x.AtividadeFiscalizadaID);
            HasOptional(t => t.FaseExecucaoFiscalizacao).WithMany().HasForeignKey(x => x.FaseExecucaoFiscalizacaoID);
            HasOptional(t => t.MensagemPadrao).WithMany().HasForeignKey(x => x.MensagemPadraoID);
        }
    }
}