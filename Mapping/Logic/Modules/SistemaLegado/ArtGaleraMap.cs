namespace Mapping.Logic.Modules.SistemaLegado
{
    using Domain.Logic.Entities.Galera;
    using System.Data.Entity.ModelConfiguration;

    public class ArtGaleraMap : EntityTypeConfiguration<ArtSistemaLegado>
    {
        public ArtGaleraMap()
        {
            HasKey(t => t.ArtID);

            Property(t => t.ArtID).HasColumnName("codpri");
            Property(t => t.NumeroArt).HasColumnName("codart").HasMaxLength(30);
            Property(t => t.Contratante).HasColumnName("cont").HasMaxLength(80);
            Property(t => t.CpfCnpjContratante).HasColumnName("ccco").HasMaxLength(18);
            Property(t => t.NomeProprietario).HasColumnName("nopr").HasMaxLength(80);
            Property(t => t.CpfCnpjProprietario).HasColumnName("ccpr").HasMaxLength(18);
            Property(t => t.ProfissionalID).HasColumnName("cdpr_t");
            Property(t => t.TipoArt).HasColumnName("care");
            Property(t => t.Sistema).HasColumnName("sisart").HasMaxLength(1);
            Property(t => t.SituacaoAtual).HasColumnName("sitatual");
            Property(t => t.DataSituacao).HasColumnName("datasit");
            Property(t => t.DataBaixa).HasColumnName("datbaixa");
            Property(t => t.DataCadastro).HasColumnName("datcad");
            Property(t => t.ModeloArt).HasColumnName("more");
            Property(t => t.ValorPago).HasColumnName("vltaxa");
            Property(t => t.Observacao).HasColumnName("obsc");
            Property(t => t.NumeroArtVinculada).HasColumnName("arvi").HasMaxLength(16);
            Property(t => t.LogradouroObra).HasColumnName("loob").HasMaxLength(60);
            Property(t => t.BairroObra).HasColumnName("loba").HasMaxLength(60);
            Property(t => t.CepObra).HasColumnName("cepobra").HasMaxLength(12);
            Property(t => t.EmpresaID).HasColumnName("emre_t");
            Property(t => t.TituloProfissionalSistema).HasColumnName("ttpr_t");
            Property(t => t.DataPagamento).HasColumnName("dare");
            Property(t => t.NumeroRegistroVistoProfissionalSistema).HasColumnName("ncar").HasMaxLength(20);
            Property(t => t.TelefoneProfissionalSistema).HasColumnName("prfone").HasMaxLength(30);
            Property(t => t.EmailProfissionalSistema).HasColumnName("prmail").HasMaxLength(80);
            Property(t => t.EnderecoContratante).HasColumnName("endp").HasMaxLength(60);
            Property(t => t.BairroContratante).HasColumnName("baip").HasMaxLength(60);
            Property(t => t.CidadeContratante).HasColumnName("cidacont_t");
            Property(t => t.CepContratante).HasColumnName("cepcont").HasMaxLength(12);
            Property(t => t.TelefoneContratante).HasColumnName("foco").HasMaxLength(30);
            Property(t => t.TelefoneProprietario).HasColumnName("fopr").HasMaxLength(30);
            Property(t => t.CidadeEnderecoObra).HasColumnName("cidaobra_t");
            Property(t => t.TelefoneObra).HasColumnName("foneobra").HasMaxLength(30);
            Property(t => t.ValorContrato).HasColumnName("vlobra");
            Property(t => t.TipoRegistro).HasColumnName("tpre");
            Property(t => t.TipoParticipacao).HasColumnName("pare");
            Property(t => t.TipoVinculo).HasColumnName("tipo");
            Property(t => t.NumeroRegistroEmpresaSistema).HasColumnName("ereg_t").HasMaxLength(20);
            Property(t => t.DataART).HasColumnName("dtpr");
            Property(t => t.Setor).HasColumnName("caract2");
            Property(t => t.Autarquia).HasColumnName("caract3");
            Property(t => t.Entidade).HasColumnName("enre_t");
            Property(t => t.Atribuicao).HasColumnName("atribuicao");
            Property(t => t.AreaTotal).HasColumnName("area");
            Property(t => t.MotivoSituacaoAtual).HasColumnName("motsitu");
            Property(t => t.ObjetoContrato).HasColumnName("dese");
            Property(t => t.Honorario).HasColumnName("vlhono").HasMaxLength(20);
            Property(t => t.CodigoVerificacao).HasColumnName("codigoverificacao").HasMaxLength(36);
            Property(t => t.UsuarioCadastroeCrea).HasColumnName("usuariocadastroecrea");
            Property(t => t.NomeUsuarioCadastroeCrea).HasColumnName("nomeusuariocadastroecrea").HasMaxLength(200);
            Property(t => t.UsuarioAtualizacaoeCrea).HasColumnName("usuarioatualizacaoecrea");
            Property(t => t.NomeUsuarioAtualizacaoeCrea).HasColumnName("nomeusuarioatualizacaoecrea").HasMaxLength(200);
            Property(t => t.DataAtualizacaoeCrea).HasColumnName("dataatualizacaoecrea");

            ToTable("art");

            HasRequired(t => t.Profissional).WithMany().HasForeignKey(x => x.ProfissionalID);
            HasRequired(t => t.EmpresaContratada).WithMany().HasForeignKey(x => x.EmpresaID);
            HasRequired(t => t.Titulo).WithMany().HasForeignKey(x => x.TituloProfissionalSistema);
            HasRequired(t => t.MunicipioContratante).WithMany().HasForeignKey(x => x.CidadeContratante);
            HasRequired(t => t.MunicipioEnderecoObra).WithMany().HasForeignKey(x => x.CidadeEnderecoObra);
            HasRequired(t => t.EntidadeClasse).WithMany().HasForeignKey(x => x.Entidade);

            Ignore(t => t.ArtWeb);
            Ignore(t => t.ArtWeb);
            Ignore(t => t.TipoArtValorID);
            Ignore(x => x.Logs);
        }
    }
}