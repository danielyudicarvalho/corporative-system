namespace Mapping.Logic.Modules.Fiscalizacao.FichaVisita
{
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.ModelConfiguration;

    public class FichaVisitaMap : EntityTypeConfiguration<FichaVisita>
    {
        public FichaVisitaMap()
        {
            HasKey(t => t.FichaVisitaID);

            Property(t => t.CpfCnpjProprietario).HasMaxLength(14);
            Property(t => t.NomeProprietario).HasMaxLength(200);
            Property(t => t.Email).HasMaxLength(200);
            Property(t => t.NomePropriedadeRural).HasMaxLength(200);
            Property(t => t.CartorioNumeroCedulaRural).HasMaxLength(50);
            Property(t => t.CartorioNomeLocal).HasMaxLength(200);
            Property(t => t.CartorioNumeroRegistroCedula).HasMaxLength(30);
            Property(t => t.CartorioNomeCartorio).HasMaxLength(200);
            Property(t => t.Observacao).HasMaxLength(5000);
            Property(t => t.EnderecoPropriedadeRural).HasMaxLength(200);
            Property(t => t.InscricaoEstadualPropriedadeRural).HasMaxLength(20);
            Property(t => t.JustificativaArquivamento).HasMaxLength(80);
            Property(t => t.TipoLocalValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.SituacaoValorID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
            Property(t => t.NumeroDecisaoCamaraPlenario).HasMaxLength(50);

            ToTable("FichaVisita", "dbo");

            HasRequired(x => x.UsuarioCadastro).WithMany(x => x.FichasVisitaCadastradas).HasForeignKey(x => x.UsuarioCadastroID);
            HasOptional(x => x.PessoaContratante).WithMany().HasForeignKey(x => x.PessoaContratanteID);
            HasOptional(x => x.UsuarioAtualizacao).WithMany().HasForeignKey(x => x.UsuarioAtualizacaoID);
            HasOptional(x => x.UsuarioTransmissao).WithMany().HasForeignKey(x => x.UsuarioTransmissaoID);
            HasOptional(x => x.CartorioMunicipio).WithMany().HasForeignKey(x => x.CartorioMunicipioID);
            HasOptional(x => x.PessoaProprietario).WithMany().HasForeignKey(x => x.PessoaProprietarioID);
            HasOptional(x => x.Fiscal).WithMany(x => x.FichasDeVisitasFiscalizadas).HasForeignKey(x => x.FiscalPessoaID);
            HasOptional(x => x.LocalObraServicoMotivoFiscalizacao).WithMany().HasForeignKey(x => x.TipoLocalMotivoFiscalizacaoID);
            HasOptional(x => x.CartorioInstituicaoFinanceira).WithMany().HasForeignKey(x => x.CartorioInstituicaoFinanceiraID);
            HasOptional(x => x.FichaVisitaPai).WithMany(x => x.FichasFilhas).HasForeignKey(x => x.FichaVisitaPaiID);
            HasOptional(x => x.Art).WithMany().HasForeignKey(x => x.ArtID);
            HasOptional(x => x.MotivoFiscalizacaoArquivamento).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoArquivamentoID);
            HasOptional(x => x.CoordenadaGeograficaPropriedadeRural).WithMany().HasForeignKey(x => x.CoordenadaGeograficaPropriedadeRuralID);
            HasOptional(x => x.ProcessoAdministrativo).WithMany().HasForeignKey(x => x.ProcessoAdministrativoID);
            HasOptional(x => x.MunicipioPropriedadeRural).WithMany().HasForeignKey(x => x.PropriedadeRuralMunicipioID);
            HasOptional(x => x.MotivoSituacao).WithMany().HasForeignKey(x => x.MotivoFiscalizacaoSituacaoID);
            HasMany(t => t.EnderecosObraServico).WithMany(e => e.FichasEnderecoObra).Map(m =>
              {
                  m.ToTable("FichaVisitaEnderecoObraServico");
                  m.MapLeftKey("FichaVisitaID");
                  m.MapRightKey("EnderecoFichaVisitaID");
              });
            HasMany(t => t.EnderecosProprietario).WithMany().Map(m =>
            {
                m.ToTable("FichaVisitaEnderecoProprietario");
                m.MapLeftKey("FichaVisitaID");
                m.MapRightKey("EnderecoFichaVisitaID");
            });
            HasMany(t => t.TelefonesProprietario).WithMany().Map(m =>
            {
                m.ToTable("FichaVisitaTelefoneProprietario");
                m.MapLeftKey("FichaVisitaID");
                m.MapRightKey("TelefoneID");
            });
            HasMany(t => t.EnderecosContratante).WithMany().Map(m =>
            {
                m.ToTable("FichaVisitaEnderecoContratante");
                m.MapLeftKey("FichaVisitaID");
                m.MapRightKey("EnderecoFichaVisitaID");
            });
            HasMany(t => t.TelefonesContratante).WithMany().Map(m =>
            {
                m.ToTable("FichaVisitaTelefoneContratante");
                m.MapLeftKey("FichaVisitaID");
                m.MapRightKey("TelefoneID");
            });

            Ignore(x => x.Anexos);
        }
    }
}