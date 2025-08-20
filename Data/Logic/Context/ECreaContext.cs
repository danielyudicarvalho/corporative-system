namespace Data.Logic.Context
{
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Mapping.Logic.Modules.Reuniao.Ata;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Art.Tos;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto.BancoBrasil;
    using Domain.Logic.Entities.Processo.AutoInfracao;
    using Domain.Logic.Entities.Receituario;
    using Mapping.Logic.Modules.Administracao;
    using Mapping.Logic.Modules.Administracao.Notificacao;
    using Mapping.Logic.Modules.Anuidade;
    using Mapping.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Mapping.Logic.Modules.Anuidade.Cobranca;
    using Mapping.Logic.Modules.Art;
    using Mapping.Logic.Modules.Art.Cub;
    using Mapping.Logic.Modules.Art.Tos;
    using Mapping.Logic.Modules.Atendimento;
    using Mapping.Logic.Modules.Atendimento.Certidao.PF;
    using Mapping.Logic.Modules.Atendimento.Certidao.PJ;
    using Mapping.Logic.Modules.Autenticacao;
    using Mapping.Logic.Modules.Cadastro;
    using Mapping.Logic.Modules.Cadastro.Arquivo;
    using Mapping.Logic.Modules.Cadastro.Arquivo.Anexo;
    using Mapping.Logic.Modules.Cadastro.Avaliacao;
    using Mapping.Logic.Modules.Cadastro.Correios;
    using Mapping.Logic.Modules.Cadastro.Curriculo;
    using Mapping.Logic.Modules.Cadastro.Estrutura;
    using Mapping.Logic.Modules.Cadastro.Judicial;
    using Mapping.Logic.Modules.Cadastro.Noticia;
    using Mapping.Logic.Modules.Cadastro.PF;
    using Mapping.Logic.Modules.Cadastro.PF.Profissional;
    using Mapping.Logic.Modules.Cadastro.Postagem;
    using Mapping.Logic.Modules.Cadastro.RenovacaoTerco;
    using Mapping.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Mapping.Logic.Modules.Diaria;
    using Mapping.Logic.Modules.DividaAtiva;
    using Mapping.Logic.Modules.DividaAtiva.Executiva;
    using Mapping.Logic.Modules.DividaAtiva.Executiva.Acompanhamento;
    using Mapping.Logic.Modules.Eleicao;
    using Mapping.Logic.Modules.Financeiro;
    using Mapping.Logic.Modules.Financeiro.Boleto;
    using Mapping.Logic.Modules.Financeiro.Boleto.BancoBrasil;
    using Mapping.Logic.Modules.Fiscalizacao;
    using Mapping.Logic.Modules.Fiscalizacao.Auto;
    using Mapping.Logic.Modules.Fiscalizacao.Cadastro;
    using Mapping.Logic.Modules.Fiscalizacao.Comunicado;
    using Mapping.Logic.Modules.Fiscalizacao.DefesaRecurso;
    using Mapping.Logic.Modules.Fiscalizacao.Denuncia;
    using Mapping.Logic.Modules.Fiscalizacao.FichaVisita;
    using Mapping.Logic.Modules.GestaoDocumento;
    using Mapping.Logic.Modules.GestaoPessoal;
    using Mapping.Logic.Modules.GestaoPessoal.Colaborador;
    using Mapping.Logic.Modules.Ouvidoria;
    using Mapping.Logic.Modules.Processo;
    using Mapping.Logic.Modules.Processo.Administrativo;
    using Mapping.Logic.Modules.Processo.Administrativo.Classificacao;
    using Mapping.Logic.Modules.Processo.Administrativo.Documento;
    using Mapping.Logic.Modules.Processo.AutoInfracao;
    using Mapping.Logic.Modules.Processo.AutoInfracao.Confissao;
    using Mapping.Logic.Modules.Processo.AutoInfracao.Distribuicao;
    using Mapping.Logic.Modules.Receituario;
    using Mapping.Logic.Modules.Receituario.Credenciamento;
    using Mapping.Logic.Modules.Receituario.Externa;
    using Mapping.Logic.Modules.RecuperacaoCredito;
    using Mapping.Logic.Modules.Reuniao.Agenda;
    using Mapping.Logic.Modules.Reuniao.Convocacao;
    using Mapping.Logic.Modules.Reuniao.Pauta;
    using Mapping.Logic.Modules.Reuniao.Votacao;
    using Mapping.Logic.Modules.Tarefa;
    using System.Data.Entity;
    using System.Data.Entity.ModelConfiguration.Conventions;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Mapping.Logic.Modules.Postagem;
    using Domain.Logic.Entities.Processo;

    public class ECreaContext : DbContext
    {
        public ECreaContext() : base("name=eCreaEntities") { }

        public DbSet<Art> Art { get; set; }
        public DbSet<AtividadeTecnicaArt> AtividadeTecnicaArt { get; set; }
        public DbSet<TituloProfissionalArt> TituloProfissionalArt { get; set; }
        public DbSet<AnuidadeEmpresa> AnuidadeEmpresa { get; set; }
        public DbSet<AnuidadeProfissional> AnuidadeProfissional { get; set; }
        public DbSet<ProfissionalTituloRenovacaoTerco> ProfissionalTituloRenovacaoTerco { get; set; }
        public DbSet<Titulo> Titulo { get; set; }
        public DbSet<TipoObraServicoArt> TipoObraServicoArt { get; set; }
        public DbSet<AnuidadeAutomaticaAuditoria> AnuidadeAutomaticaAuditorias { get; set; }
        public DbSet<Processo> ProcessoAtendimento { get; set; }
        public DbSet<ProcessoAutoInfracao> ProcessoAutoInfracao { get; set; }
        public DbSet<ProcessoMotivo> ProcessoMotivo { get; set; }
        public DbSet<DiariaSolicitacao> DiariaSolicitacao { get; set; }
        public DbSet<PessoaFisica> PessoaFisica { get; set; }
        public DbSet<EnderecoArt> EnderecoArt { get; set; }
        public DbSet<CoordenadaGeografica> CoordenadaGeografica { get; set; }
        public DbSet<ContratanteArt> ContratanteArt { get; set; }
        public DbSet<ArtQuantidadeAtividadeContratante> ArtQuantidadeAtividadeContratante { get; set; }
        public DbSet<ReceitaAgronomicaRecomendacaoTecnica> ReceitaAgronomicaRecomendacaoTecnica { get; set; }
        public DbSet<BoletoBancoBrasilLista> BoletoBancoBrasilLista { get; set; }
        public DbSet<ProfissionalSistema> ProfissionalSistema { get; set; }
        public DbSet<EmpresaSistema> EmpresaSistema { get; set; }
        public DbSet<Boleto> Boleto { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingEntitySetNameConvention>();

            OnModelCreatingAdministracao(modelBuilder);
            OnModelCreatingAnuidade(modelBuilder);
            OnModelCreatingArt(modelBuilder);
            OnModelCreatingAtendimento(modelBuilder);
            OnModelCreatingAutenticacao(modelBuilder);
            OnModelCreatingCadastro(modelBuilder);
            OnModelCreatingDepartamentoAssessoriaTecnica(modelBuilder);
            OnModelCreatingEleicao(modelBuilder);
            OnModelCreatingGestaoPessoal(modelBuilder);
            OnModelCreatingFinanceiro(modelBuilder);
            OnModelCreatingFiscalizacao(modelBuilder);
            OnModelCreatingOuvidoria(modelBuilder);
            OnModelCreatingReceituario(modelBuilder);
            OnModelCreatingProcesso(modelBuilder);
            OnModelCreatingPostagem(modelBuilder);
            OnModelCreatingDividaAtiva(modelBuilder);
            OnModelCreatingRecuperacaoCredito(modelBuilder);
            OnModelCreatingDiaria(modelBuilder);
            OnModelCreatingReuniao(modelBuilder);
            OnModelCreatingGestaoDocumento(modelBuilder);

            base.OnModelCreating(modelBuilder);
        }

        private void OnModelCreatingGestaoDocumento(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new GeDocMap());
            modelBuilder.Configurations.Add(new GeDocHistoricoMap());
            modelBuilder.Configurations.Add(new GeDocNivelAcessoMap());
            modelBuilder.Configurations.Add(new GeDocPalavraChaveMap());
            modelBuilder.Configurations.Add(new GeDocPalavraMap());
            modelBuilder.Configurations.Add(new GeDocAcessoRapidoMap());
        }
        private void OnModelCreatingAdministracao(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new ConfiguracaoSistemaMap());
            modelBuilder.Configurations.Add(new VersaoMap());
            modelBuilder.Configurations.Add(new ServicoMap());
            modelBuilder.Configurations.Add(new ServicoAprovadorMap());
            modelBuilder.Configurations.Add(new ServicoAnexoMap());
            modelBuilder.Configurations.Add(new PessoaAreaMap());
            modelBuilder.Configurations.Add(new LogSistemaMap());
            modelBuilder.Configurations.Add(new CargoMap());
            modelBuilder.Configurations.Add(new AuditoriaMap());
            modelBuilder.Configurations.Add(new AreaMap());
            modelBuilder.Configurations.Add(new AreaCargoMap());
            modelBuilder.Configurations.Add(new AreaRamalMap());
            modelBuilder.Configurations.Add(new NotificacaoMap());
            modelBuilder.Configurations.Add(new NotificacaoLidaMap());
            modelBuilder.Configurations.Add(new PainelControleWbsMap());
            modelBuilder.Configurations.Add(new ConfiguracaoModuloMap());
            modelBuilder.Configurations.Add(new ExpedienteMap());
        }
        private void OnModelCreatingAnuidade(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new AnuidadeCobrancaMap());
            modelBuilder.Configurations.Add(new AnuidadeCobrancaExercicioMap());
            modelBuilder.Configurations.Add(new AnuidadeCobrancaHistoricoMap());
            modelBuilder.Configurations.Add(new AnuidadeCobrancaDocumentoMap());
        }
        private void OnModelCreatingArt(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new VinculoContratualMap());
            modelBuilder.Configurations.Add(new ContratanteArtMap());
            modelBuilder.Configurations.Add(new UnidadeAtividadeArtMap());
            modelBuilder.Configurations.Add(new UnidadeAdministrativaMap());
            modelBuilder.Configurations.Add(new TituloProfissionalArtMap());
            modelBuilder.Configurations.Add(new TipoObraServicoArtMap());
            modelBuilder.Configurations.Add(new ObraServicoArtMultiplaMensalMap());
            modelBuilder.Configurations.Add(new ObraServicoArtMap());
            modelBuilder.Configurations.Add(new NumeroArtRaMap());
            modelBuilder.Configurations.Add(new NivelOperacaoArtMap());
            modelBuilder.Configurations.Add(new GrupoClassificacaoAtividadeArtMap());
            modelBuilder.Configurations.Add(new GrupoArtMap());
            modelBuilder.Configurations.Add(new EnderecoArtMap());
            modelBuilder.Configurations.Add(new ClassificacaoAtividadeArtMap());
            modelBuilder.Configurations.Add(new AtividadeTecnicaArtMap());
            modelBuilder.Configurations.Add(new AtividadeArtMap());
            modelBuilder.Configurations.Add(new ArtQuantidadeAtividadeContratanteMap());
            modelBuilder.Configurations.Add(new ArtMap());
            modelBuilder.Configurations.Add(new ArtMotivoIndeferimentoSubstituicaoMap());
            modelBuilder.Configurations.Add(new ArtSubstituicaoMap());
            modelBuilder.Configurations.Add(new CubAtividadeTipoObraServicoArtMap());
            modelBuilder.Configurations.Add(new ReferenciaCalculoCubMap());
            modelBuilder.Configurations.Add(new UnidadeAtividadeArtHistoricoMap());
            modelBuilder.Configurations.Add(new FinalidadeArtMap());
            modelBuilder.Configurations.Add(new TipoObraServicoArtHistoricoMap());
            modelBuilder.Configurations.Add(new AtividadeTipoObraServicoTipoArtMap());
            modelBuilder.Configurations.Add(new ArtSistemaLegadoLogMap());
        }
        private void OnModelCreatingAtendimento(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new TituloProcessoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new TituloCertidaoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new SolicitacaoSituacaoMap());
            modelBuilder.Configurations.Add(new SolicitacaoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new SolicitacaoPessoaJuridicaItemMap());
            modelBuilder.Configurations.Add(new SolicitacaoMotivoMap());
            modelBuilder.Configurations.Add(new SolicitacaoMap());
            modelBuilder.Configurations.Add(new SolicitacaoPFExclusaoResponsabilidadeMap());
            modelBuilder.Configurations.Add(new SolicitacaoItemRegistroMap());
            modelBuilder.Configurations.Add(new SolicitacaoItemMap());
            modelBuilder.Configurations.Add(new SolicitacaoItemArtMap());
            modelBuilder.Configurations.Add(new ProcessoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new ProcessoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new ProcessoMap());
            modelBuilder.Configurations.Add(new HistoricoProcessoMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaJuridicaComponenteEmpresaMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaJuridicaAtividadeEconomicaMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaJuridicaResponsavelTecnicoMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaJuridicaResponsavelTecnicoEmOutraEmpresaMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoOperacionalMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoOperacionalContratanteMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoOperacionalContratanteAtividadeMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoTecnicoMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoTecnicoContratanteMap());
            modelBuilder.Configurations.Add(new CertidaoAcervoTecnicoContratanteAtividadeMap());
            modelBuilder.Configurations.Add(new CarteiraProfissionalSistemaMap());
            modelBuilder.Configurations.Add(new AreaResponsavelProcessoMap());
            modelBuilder.Configurations.Add(new AnexoProcessoMap());
            modelBuilder.Configurations.Add(new FaixaPontuacaoEmpresaEspecialMap());
            modelBuilder.Configurations.Add(new CertidaoPessoaFisicaAnotacaoCursoMap());
        }
        private void OnModelCreatingAutenticacao(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new UsuarioMap());
            modelBuilder.Configurations.Add(new UsuarioHistoricoSenhaMap());
            modelBuilder.Configurations.Add(new UsuarioHistoricoRedefinirSenhaMap());
            modelBuilder.Configurations.Add(new UsuarioGrupoAcessoPerfilMap());
            modelBuilder.Configurations.Add(new PerfilMap());
            modelBuilder.Configurations.Add(new ModuloMap());
            modelBuilder.Configurations.Add(new MetodoMap());
            modelBuilder.Configurations.Add(new GrupoAcessoPerfilMap());
            modelBuilder.Configurations.Add(new GrupoAcessoMap());
            modelBuilder.Configurations.Add(new UsuarioWbsMap());
            modelBuilder.Configurations.Add(new UsuarioWbsUrlMap());
            modelBuilder.Configurations.Add(new WbsLogAcessoMap());
            modelBuilder.Configurations.Add(new PerfilMetodoMap());
            modelBuilder.Configurations.Add(new UsuarioConfiguracaoNotificacaoMap());
            modelBuilder.Configurations.Add(new UsuarioHistoricoLoginMap());
            modelBuilder.Configurations.Add(new UsuarioHistoricoLogAcessoMap());
            modelBuilder.Configurations.Add(new UsuarioAcessoGovBrMap());
        }
        private void OnModelCreatingReuniao(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new AgendaReuniaoMap());
            modelBuilder.Configurations.Add(new AgendaReuniaoHistoricoMap());
            modelBuilder.Configurations.Add(new ReuniaoAtaMap());
            modelBuilder.Configurations.Add(new ReuniaoPautaMap());
            modelBuilder.Configurations.Add(new ReuniaoConfiguradorPautaMap());
            modelBuilder.Configurations.Add(new ReuniaoPautaItemMap());
            modelBuilder.Configurations.Add(new ReuniaoConvocacaoMap());
            modelBuilder.Configurations.Add(new ReuniaoConvocadoMap());
            modelBuilder.Configurations.Add(new ReuniaoConvocadoHistoricoMap());
            modelBuilder.Configurations.Add(new ReuniaoMap());
            modelBuilder.Configurations.Add(new ReuniaoItemMap());
            modelBuilder.Configurations.Add(new ReuniaoDecisaoItemMap());
            modelBuilder.Configurations.Add(new ReuniaoItemHistoricoMap());
            modelBuilder.Configurations.Add(new ReuniaoSituacaoMap());
            modelBuilder.Configurations.Add(new ReuniaoParticipanteMap());
            modelBuilder.Configurations.Add(new ReuniaoVotacaoMap());
            modelBuilder.Configurations.Add(new ReuniaoVotacaoItemMap());
            modelBuilder.Configurations.Add(new ReuniaoVotacaoParticipanteMap());
            modelBuilder.Configurations.Add(new ReuniaoVotacaoOpcaoMap());
        }
        private void OnModelCreatingCadastro(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new VotacaoConselheiroFederalMap());
            modelBuilder.Configurations.Add(new ValorMap());
            modelBuilder.Configurations.Add(new UnidadeFederativaMap());
            modelBuilder.Configurations.Add(new TituloProfissionalMap());
            modelBuilder.Configurations.Add(new TipoMap());
            modelBuilder.Configurations.Add(new TelefoneMap());
            modelBuilder.Configurations.Add(new TarefaMap());
            modelBuilder.Configurations.Add(new SumarioAnexoMap());
            modelBuilder.Configurations.Add(new SalarioMinimoMap());
            modelBuilder.Configurations.Add(new RestricaoMap());
            modelBuilder.Configurations.Add(new RespostaMap());
            modelBuilder.Configurations.Add(new QualificacaoPJMap());
            modelBuilder.Configurations.Add(new QuadroTecnicoMap());
            modelBuilder.Configurations.Add(new ProtocoloMap());
            modelBuilder.Configurations.Add(new ProfissionalTituloMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaMovimentoMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaAnalistaTecnicoMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaConselheiroMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaConselheiroLicenciamentoMap());
            modelBuilder.Configurations.Add(new PessoaMap());
            modelBuilder.Configurations.Add(new PessoaJuridicaMap());
            modelBuilder.Configurations.Add(new PessoaJuridicaMovimentoMap());
            modelBuilder.Configurations.Add(new PessoaFisicaMap());
            modelBuilder.Configurations.Add(new PerguntaMap());
            modelBuilder.Configurations.Add(new PaisMap());
            modelBuilder.Configurations.Add(new OrgaoEmissorMap());
            modelBuilder.Configurations.Add(new NaturezaJuridicaMap());
            modelBuilder.Configurations.Add(new MunicipioMap());
            modelBuilder.Configurations.Add(new MunicipioAgrupadorMap());
            modelBuilder.Configurations.Add(new MensagemPadraoMap());
            modelBuilder.Configurations.Add(new InstituicaoCursoMap());
            modelBuilder.Configurations.Add(new InstituicaoCampusMap());
            modelBuilder.Configurations.Add(new FeriadoMap());
            modelBuilder.Configurations.Add(new FeriadoAnoMap());
            modelBuilder.Configurations.Add(new EntidadeClasseModalidadeMap());
            modelBuilder.Configurations.Add(new EntidadeClasseMap());
            modelBuilder.Configurations.Add(new EnqueteRespostaMap());
            modelBuilder.Configurations.Add(new EnqueteMap());
            modelBuilder.Configurations.Add(new EnderecoMap());
            modelBuilder.Configurations.Add(new EmpresaSistemaMovimentoMap());
            modelBuilder.Configurations.Add(new EmpresaSistemaMap());
            modelBuilder.Configurations.Add(new CursoMap());
            modelBuilder.Configurations.Add(new CoordenadaGeograficaMap());
            modelBuilder.Configurations.Add(new ConvenioMap());
            modelBuilder.Configurations.Add(new ComponenteEmpresaMap());
            modelBuilder.Configurations.Add(new CnaeMap());
            modelBuilder.Configurations.Add(new AtividadeEconomicaPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new ApontamentoMap());
            modelBuilder.Configurations.Add(new AnexoMap());
            modelBuilder.Configurations.Add(new ProfissionalTituloRenovacaoTercoMap());
            modelBuilder.Configurations.Add(new OpcaoProfissionalRenovacaoTercoMap());
            modelBuilder.Configurations.Add(new EntidadeClasseCalendarioRenovacaoTercoMap());
            modelBuilder.Configurations.Add(new CalendarioRenovacaoTercoMap());
            modelBuilder.Configurations.Add(new RelatorioPostagemMap());
            modelBuilder.Configurations.Add(new ControlePostagemMap());
            modelBuilder.Configurations.Add(new UrlCurriculoMap());
            modelBuilder.Configurations.Add(new IdiomaMap());
            modelBuilder.Configurations.Add(new IdiomaCurriculoMap());
            modelBuilder.Configurations.Add(new CursoCurriculoMap());
            modelBuilder.Configurations.Add(new CurriculoMap());
            modelBuilder.Configurations.Add(new MotivoDevolucaoARMap());
            modelBuilder.Configurations.Add(new ConvenioCorreiosMap());
            modelBuilder.Configurations.Add(new AvaliacaoRespostaPessoaMap());
            modelBuilder.Configurations.Add(new AvaliacaoPessoaMap());
            modelBuilder.Configurations.Add(new AvaliacaoPerguntaMap());
            modelBuilder.Configurations.Add(new AvaliacaoMap());
            modelBuilder.Configurations.Add(new NoticiaMap());
            modelBuilder.Configurations.Add(new NoticiaLidaMap());
            modelBuilder.Configurations.Add(new PessoaLogEmailMap());
            modelBuilder.Configurations.Add(new MetadadoMap());
            modelBuilder.Configurations.Add(new DocumentoMap());
            modelBuilder.Configurations.Add(new DocumentoServicoMap());
            modelBuilder.Configurations.Add(new MensagemValidacaoMap());
            modelBuilder.Configurations.Add(new OrgaoJulgadorMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaSituacaoConfeaMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaSituacaoConfeaLogTransmissaoMap());
            modelBuilder.Configurations.Add(new CartorioMap());
            modelBuilder.Configurations.Add(new TarefaClassificacaoMap());
            modelBuilder.Configurations.Add(new TarefaAnotacaoMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaAnotacaoCursoMap());
            modelBuilder.Configurations.Add(new ProfissionalSistemaMovimentoRAMap());
            modelBuilder.Configurations.Add(new PessoaAtualizacaoCadastralMap());
            modelBuilder.Configurations.Add(new CalendarioMap());
            modelBuilder.Configurations.Add(new CalendarioPerfilMap());
            modelBuilder.Configurations.Add(new MotivoMap());
            modelBuilder.Configurations.Add(new EstruturaBasicaMap());
            modelBuilder.Configurations.Add(new EstruturaBasicaPessoaMap());
        }
        private void OnModelCreatingDepartamentoAssessoriaTecnica(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new VotacaoProcessoMap());
            modelBuilder.Configurations.Add(new RestricaoRelatoMap());
            modelBuilder.Configurations.Add(new RespostaRelatoPlenarioMap());
            modelBuilder.Configurations.Add(new RespostaRelatoCamaraMap());
            modelBuilder.Configurations.Add(new ResponsavelTecnicoProcessoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new RelatoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new RelatoPessoaJuridicaItemMap());
            modelBuilder.Configurations.Add(new RelatoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new RelatoPessoaFisicaItemMap());
            modelBuilder.Configurations.Add(new RelatoMap());
            modelBuilder.Configurations.Add(new HistoricoRelatoMap());
            modelBuilder.Configurations.Add(new DiligenciaRelatoMap());
            modelBuilder.Configurations.Add(new ArtProcessoPessoaFisicaMap());
            modelBuilder.Configurations.Add(new ArtProcessoPessoaJuridicaMap());
            modelBuilder.Configurations.Add(new ProcessoPFExclusaoResponsabilidadeMap());
            modelBuilder.Configurations.Add(new AreaDiligenciaMap());
            modelBuilder.Configurations.Add(new AprovacaoAdReferendumMap());
        }
        private void OnModelCreatingDividaAtiva(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new DividaAtivaCertidaoMap());
            modelBuilder.Configurations.Add(new DividaAtivaAIMap());
            modelBuilder.Configurations.Add(new DividaAtivaAnuidadeMap());
            modelBuilder.Configurations.Add(new DividaAtivaAtualizacaoPassoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCADINMap());
            modelBuilder.Configurations.Add(new DividaAtivaCADINHistoricoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCartaCobrancaMap());
            modelBuilder.Configurations.Add(new DividaAtivaNotificacaoInscricaoMap());
            modelBuilder.Configurations.Add(new DividaAtivaTermoInscricaoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaExecucaoFiscalMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaPagamentoMap());
            modelBuilder.Configurations.Add(new DividaAtivaMap());
            modelBuilder.Configurations.Add(new DividaAtivaLivroMap());
            modelBuilder.Configurations.Add(new DividaAtivaMemoriaCalculoMap());
            modelBuilder.Configurations.Add(new DividaAtivaTermoConfissaoMap());
            modelBuilder.Configurations.Add(new DividaAtivaTermoConfissaoHistoricoMap());
            modelBuilder.Configurations.Add(new DividaAtivaTermoConfissaoParcelaMap());
            modelBuilder.Configurations.Add(new DividaAtivaHistoricoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaExecucaoFiscalMovimentoMap());
            modelBuilder.Configurations.Add(new DividaAtivaMemoriaCalculoAcrescimoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaMemoriaCalculoMap());
            modelBuilder.Configurations.Add(new DividaAtivaPagamentoMemoriaCalculoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaControlePagamentoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaExecucaoFiscalMemoriaCalculoMap());
            modelBuilder.Configurations.Add(new DividaAtivaExecucaoFiscalAcompanhamentoMap());
            modelBuilder.Configurations.Add(new DividaAtivaExecucaoFiscalAcompanhamentoItemMap());
            modelBuilder.Configurations.Add(new ExecucaoFiscalAcompanhamentoTipoMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaExecFiscMemoriaPagMap());
            modelBuilder.Configurations.Add(new DividaAtivaCobrancaExecFiscMemoriaPagItemMap());
            modelBuilder.Configurations.Add(new DividaAtivaTCRescindidoMap());
            modelBuilder.Configurations.Add(new DividaAtivaParcelaRescindidaMap());
            modelBuilder.Configurations.Add(new DiariaPrestacaoContaMap());
            modelBuilder.Configurations.Add(new DiariaPrestacaoContaItemMap());
            modelBuilder.Configurations.Add(new DiariaDevolucaoValorMap());
            modelBuilder.Configurations.Add(new DiariaDevolucaoValorItemMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoBloqueioMap());
            modelBuilder.Configurations.Add(new DiariaPrestacaoContaAnaliseMap());
            modelBuilder.Configurations.Add(new DiariaReembolsoMap());
            modelBuilder.Configurations.Add(new DiariaReembolsoHistoricoMap());
        }
        private void OnModelCreatingEleicao(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new CadernoVotacaoMap());
            modelBuilder.Configurations.Add(new LocalVotacaoMap());
            modelBuilder.Configurations.Add(new OpcaoLocalVotacaoMap());
            modelBuilder.Configurations.Add(new CalendarioEleitoralMap());
        }
        private void OnModelCreatingFinanceiro(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new TituloMovimentoMap());
            modelBuilder.Configurations.Add(new TituloMap());
            modelBuilder.Configurations.Add(new TipoCriterioCobrancaMap());
            modelBuilder.Configurations.Add(new SolicitacaoBaixaAnuidadeParcelaHistoricoMap());
            modelBuilder.Configurations.Add(new SolicitacaoBaixaAnuidadeParcelaMap());
            modelBuilder.Configurations.Add(new SolicitacaoBaixaAnuidadeMap());
            modelBuilder.Configurations.Add(new SolicitacaoBaixaAnuidadeAnoMap());
            modelBuilder.Configurations.Add(new ServicoCriterioCobrancaMap());
            modelBuilder.Configurations.Add(new RemessaMap());
            modelBuilder.Configurations.Add(new PlanoContasContabilMap());
            modelBuilder.Configurations.Add(new NaturezaFinanceiraMap());
            modelBuilder.Configurations.Add(new ItemGrupoParticionamentoMap());
            modelBuilder.Configurations.Add(new INPCMap());
            modelBuilder.Configurations.Add(new GuiaMap());
            modelBuilder.Configurations.Add(new GrupoParticionamentoMap());
            modelBuilder.Configurations.Add(new FaixaCriterioCobrancaMap());
            modelBuilder.Configurations.Add(new CriterioCobrancaMap());
            modelBuilder.Configurations.Add(new ContaBancariaMap());
            modelBuilder.Configurations.Add(new ContaBancariaConvenioMap());
            modelBuilder.Configurations.Add(new CaixaMap());
            modelBuilder.Configurations.Add(new BoletoMap());
            modelBuilder.Configurations.Add(new BoletoHistoricoMap());
            modelBuilder.Configurations.Add(new BancoMap());
            modelBuilder.Configurations.Add(new ArquivoRetornoTituloMovimentoMap());
            modelBuilder.Configurations.Add(new ArquivoRetornoCaixaMensagemMap());
            modelBuilder.Configurations.Add(new ArquivoRetornoMap());
            modelBuilder.Configurations.Add(new AnuidadeProfissionalParcelaMap());
            modelBuilder.Configurations.Add(new AnuidadeProfissionalMap());
            modelBuilder.Configurations.Add(new AnuidadeEmpresaParcelaMap());
            modelBuilder.Configurations.Add(new AnuidadeEmpresaMap());
            modelBuilder.Configurations.Add(new AcrescimoDecrescimoMap());
            modelBuilder.Configurations.Add(new AnuidadeAutomaticaAuditoriaMap());
            modelBuilder.Configurations.Add(new BoletoLogTransmissaoMap());
            modelBuilder.Configurations.Add(new AnuidadeProfissionalLogTransmissaoConfeaMap());
            modelBuilder.Configurations.Add(new BoletoBancoBrasilLogApiMap());
            modelBuilder.Configurations.Add(new BoletoBancoBrasilListaMap());
            modelBuilder.Configurations.Add(new BoletoBancoBrasilDetalheMap());
            modelBuilder.Configurations.Add(new BoletoBancoBrasilConsultaListaMap());
            modelBuilder.Configurations.Add(new ChavePixMap());
        }
        private void OnModelCreatingFiscalizacao(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new TipoCedulaRuralMap());
            modelBuilder.Configurations.Add(new PenalidadeMap());
            modelBuilder.Configurations.Add(new IrregularidadeFiscalizadaMap());
            modelBuilder.Configurations.Add(new InfracaoMap());
            modelBuilder.Configurations.Add(new EnderecoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new ResponsavelFichaVisitaMap());
            modelBuilder.Configurations.Add(new IrregularidadeAtividadeResponsavelFichaVisitaMap());
            modelBuilder.Configurations.Add(new FichaVisitaMap());
            modelBuilder.Configurations.Add(new FichaVisitaCedulaRuralItemMap());
            modelBuilder.Configurations.Add(new AtividadeResponsavelFichaVisitaMap());
            modelBuilder.Configurations.Add(new ArtRrtAtividadeResponsavelFichaVisitaMap());
            modelBuilder.Configurations.Add(new HistoricoDenunciaFiscalizacaoMap());
            modelBuilder.Configurations.Add(new DenunciaFiscalizacaoMap());
            modelBuilder.Configurations.Add(new ApontamentoDenunciaFiscalizacaoMap());
            modelBuilder.Configurations.Add(new DefesaRecursoMap());
            modelBuilder.Configurations.Add(new ArtRrtDefesaRecursoMap());
            modelBuilder.Configurations.Add(new HistoricoComunicadoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new DefesaComunicadoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new ComunicadoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new AcaoComunicadoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new MotivoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new FaseExecucaoFiscalizacaoMap());
            modelBuilder.Configurations.Add(new AtividadeFiscalizadaMap());
            modelBuilder.Configurations.Add(new HistoricoAutoInfracaoMap());
            modelBuilder.Configurations.Add(new DefesaAutoInfracaoMap());
            modelBuilder.Configurations.Add(new AutoInfracaoMap());
            modelBuilder.Configurations.Add(new AutoInfracaoInstrucaoMap());
            modelBuilder.Configurations.Add(new AutoInfracaoComplementacaoMap());
            modelBuilder.Configurations.Add(new TipoFinalidadeCedulaRuralMap());
            modelBuilder.Configurations.Add(new FichaVisitaMobileLogTransmissaoMap());
            modelBuilder.Configurations.Add(new FichaVisitaSituacaoMap());
        }
        private void OnModelCreatingGestaoPessoal(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new TipoAfastamentoColaboradorMap());
            modelBuilder.Configurations.Add(new FolhaPagamentoMap());
            modelBuilder.Configurations.Add(new ColaboradorMap());
            modelBuilder.Configurations.Add(new ColaboradorAreaLotacaoRamalMap());
            modelBuilder.Configurations.Add(new ColaboradorEnquadramentoFuncionalMap());
            modelBuilder.Configurations.Add(new ColaboradorHistoricoMap());            
            modelBuilder.Configurations.Add(new ColaboradorAfastamentoMap());
            modelBuilder.Configurations.Add(new ColaboradorAcessoForaExpedienteMap());
        }
        private void OnModelCreatingOuvidoria(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new ServicoManifestoMap());
            modelBuilder.Configurations.Add(new ManifestoTipoMap());
            modelBuilder.Configurations.Add(new ManifestoTarefaMap());
            modelBuilder.Configurations.Add(new ManifestoMap());
        }
        private void OnModelCreatingProcesso(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new ProcessoAdministrativoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmHistoricoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmHistoricoDocumentoMap());
            modelBuilder.Configurations.Add(new ProcessoMotivoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmInteressadoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmNivelAcessoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmPostagemMap());
            modelBuilder.Configurations.Add(new ProcessoAdmMonitorMap());
            modelBuilder.Configurations.Add(new ProcessoAdmHistoricoEmailMap());
            modelBuilder.Configurations.Add(new ProcessoAdmControleAssinaturaMap());
            modelBuilder.Configurations.Add(new ProcessoAdmDocumentoVersaoArquivoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmDocumentoMetadadoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmDocumentoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmVolumeMap());
            modelBuilder.Configurations.Add(new ProcessoAdmLogGeracaoPdfMap());
            modelBuilder.Configurations.Add(new ProcessoAdmLogGeracaoPdfDocumentoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmDocumentoCienciaMap());
            modelBuilder.Configurations.Add(new ProcessoAdmRelacionadoMap());
            modelBuilder.Configurations.Add(new ProcessoAdmTipoPublicacaoMap());
            modelBuilder.Configurations.Add(new TipoPublicacaoProcessoAdmMap());
            modelBuilder.Configurations.Add(new ProcessoAutoInfracaoMap());
            modelBuilder.Configurations.Add(new ProcessoAIHistoricoMap());
            modelBuilder.Configurations.Add(new ProcessoAIRecursoMap());
            modelBuilder.Configurations.Add(new ProcessoAIRecursoDocumentoMap());
            modelBuilder.Configurations.Add(new ProcessoAIJulgamentoMap());
            modelBuilder.Configurations.Add(new ProcessoAIJulgamentoRelatorMap());
            modelBuilder.Configurations.Add(new ProcessoAIJulgamentoInstrucaoTecnicaMap());
            modelBuilder.Configurations.Add(new ProcessoAIInstanciaJulgadoraMap());
            modelBuilder.Configurations.Add(new ProcessoAIConfissaoDividaMap());
            modelBuilder.Configurations.Add(new ProcessoAIConfissaoDividaParcelaMap());
            modelBuilder.Configurations.Add(new ProcessoAIProcessoAdmDocumentoMap());
            modelBuilder.Configurations.Add(new ProcessoAIJulgamentoOficioMap());
            modelBuilder.Configurations.Add(new ClassificacaoProcessoAdmMap());
            modelBuilder.Configurations.Add(new ProcessoAIDistribuicaoLoteMap());
            modelBuilder.Configurations.Add(new ProcessoAIDistribuicaoLoteProcessoMap());
            modelBuilder.Configurations.Add(new ProcessoAIDistribuicaoLoteProfissionalMap());
            modelBuilder.Configurations.Add(new ProcessoAIJulgamentoHistoricoPenalidadeMap());
        }

        private void OnModelCreatingPostagem(DbModelBuilder modelBuilder) 
        {
            modelBuilder.Configurations.Add(new PublicacaoDiarioOficialMap());
        }
        private void OnModelCreatingReceituario(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new ReceitaAgronomicaRecomendacaoTecnicaMap());
            modelBuilder.Configurations.Add(new ReceitaAgronomicaProdutorMap());
            modelBuilder.Configurations.Add(new ReceitaAgronomicaMap());
            modelBuilder.Configurations.Add(new ProdutoCulturaDiagnosticoMap());
            modelBuilder.Configurations.Add(new ProdutoComercialMap());
            modelBuilder.Configurations.Add(new NumeroBlocoReceitaAgronomicaMap());
            modelBuilder.Configurations.Add(new ModalidadeAplicacaoMap());
            modelBuilder.Configurations.Add(new LocalDescarteEmbalagemMap());
            modelBuilder.Configurations.Add(new DiagnosticoMap());
            modelBuilder.Configurations.Add(new CulturaMap());
            modelBuilder.Configurations.Add(new ClasseToxicologicaMap());
            modelBuilder.Configurations.Add(new ClasseAgronomicaMap());
            modelBuilder.Configurations.Add(new BlocoReceitaAgronomicaMap());
            modelBuilder.Configurations.Add(new UnidadeMedidaAgrotoxicoMap());
            modelBuilder.Configurations.Add(new ReceitaAgroCredenciamentoMap());
            modelBuilder.Configurations.Add(new ReceitaAgroCredenciamentoProfissionalMap());
            modelBuilder.Configurations.Add(new ReceitaAgroExternaMap());
            modelBuilder.Configurations.Add(new ReceitaAgroExternaRecomendacaoTecnicaMap());
            modelBuilder.Configurations.Add(new ReceitaAgroExternaSituacaoMap());
            modelBuilder.Configurations.Add(new ReceitaAgroExternaSituacaoMensagemMap());
        }
        private void OnModelCreatingRecuperacaoCredito(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new RecuperacaoCreditoMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoCalendarioMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoParcelaMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoParcelaTermoMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoDividaAtivaMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoAnuidadeMap());
            modelBuilder.Configurations.Add(new RecuperacaoCreditoSituacaoMap());
        }
        private void OnModelCreatingDiaria(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new DiariaAlcadaAprovacaoMap());
            modelBuilder.Configurations.Add(new DiariaAlcadaAprovacaoAprovadorMap());
            modelBuilder.Configurations.Add(new DiariaEspeciePagamentoMap());
            modelBuilder.Configurations.Add(new DiariaAutorizadorMap());
            modelBuilder.Configurations.Add(new DiariaDocumentoMap());
            modelBuilder.Configurations.Add(new DiariaDeslocamentoTerrestreMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoHistoricoMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoRoteiroMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoRoteiroCalculoMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoAprovacaoMap());
            modelBuilder.Configurations.Add(new DiariaMotivoMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoDisponibilidadeOrcamentariaMap());
            modelBuilder.Configurations.Add(new DiariaSolicitacaoAnexoMap());
            modelBuilder.Configurations.Add(new DiariaCotacaoMap());
            modelBuilder.Configurations.Add(new DiariaCotacaoPassagemMap());
            modelBuilder.Configurations.Add(new DiariaCotacaoHistoricoMap());
        }
    }
}