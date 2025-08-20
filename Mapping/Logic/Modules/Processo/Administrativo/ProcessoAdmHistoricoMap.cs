namespace Mapping.Logic.Modules.Processo.Administrativo
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;
    using Domain.Logic.Entities.Processo.Administrativo;
    public class ProcessoAdmHistoricoMap : EntityTypeConfiguration<ProcessoAdmHistorico>
    {
        public ProcessoAdmHistoricoMap()
        {
            HasKey(x => x.ProcessoAdmHistoricoID);

            ToTable("ProcessoAdmHistorico", "dbo");

            Property(t => t.Assunto).IsOptional().HasMaxLength(200);
            Property(t => t.NumeroProtocolo).IsOptional().HasMaxLength(20);
            Property(t => t.AreaInteressadaDescricao).IsOptional().HasMaxLength(255);
            Property(x => x.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.NivelAcessoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(x => x.AcaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);

            HasRequired(t => t.ProcessoAdministrativo).WithMany(t => t.Historicos).HasForeignKey(t => t.ProcessoAdministrativoID);
            HasRequired(x => x.UsuarioAcao).WithMany().HasForeignKey(x => x.UsuarioAcaoID);
            HasOptional(x => x.UsuarioRecebimentoAtual).WithMany().HasForeignKey(x=>x.UsuarioRecebimentoAtualID);
            HasOptional(x => x.AreaInteressada).WithMany().HasForeignKey(x => x.AreaInteressadaID);
            HasOptional(x => x.UsuarioAtribuicao).WithMany().HasForeignKey(x => x.UsuarioAtribuicaoID);
            HasOptional(x => x.AreaAtual).WithMany().HasForeignKey(x => x.AreaAtualID);
            HasOptional(x => x.AreaOrigem).WithMany().HasForeignKey(x => x.AreaOrigemID);
            HasOptional(x => x.Servico).WithMany().HasForeignKey(x => x.ServicoID);
            HasOptional(x => x.ProcessoMotivo).WithMany().HasForeignKey(x => x.ProcessoMotivoID);
            HasOptional(x => x.ProcessoAdministrativoAnexado).WithMany(x=>x.HistoricosAnexos).HasForeignKey(x => x.ProcessoAdministrativoAnexadoID);
        }
    }
}