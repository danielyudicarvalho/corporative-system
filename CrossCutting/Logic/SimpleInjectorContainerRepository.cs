namespace CrossCutting.Logic
{
    using Data.Logic.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Indicador.DividaAtiva;
    using Data.Logic.Modules.Administracao;
    using Data.Logic.Modules.Anuidade;
    using Data.Logic.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Data.Logic.Modules.Anuidade.Cobranca;
    using Data.Logic.Modules.Anuidade.Empresa;
    using Data.Logic.Modules.Anuidade.Profissional;
    using Data.Logic.Modules.Art;
    using Data.Logic.Modules.Art.Cub;
    using Data.Logic.Modules.Art.Tos;
    using Data.Logic.Modules.Atendimento.Certidao.PF;
    using Data.Logic.Modules.Atendimento.Certidao.PJ;
    using Data.Logic.Modules.Atendimento.Processo;
    using Data.Logic.Modules.Atendimento.Solicitacao;
    using Data.Logic.Modules.Autenticacao;
    using Data.Logic.Modules.Cadastro;
    using Data.Logic.Modules.Cadastro.Arquivo.Anexo;
    using Data.Logic.Modules.Cadastro.Arquivo.Documento;
    using Data.Logic.Modules.Cadastro.Avaliacao;
    using Data.Logic.Modules.Cadastro.Correios;
    using Data.Logic.Modules.Cadastro.Estrutura;
    using Data.Logic.Modules.Cadastro.Judicial;
    using Data.Logic.Modules.Cadastro.Municipio;
    using Data.Logic.Modules.Cadastro.Noticia;
    using Data.Logic.Modules.Cadastro.PessoaFisica;
    using Data.Logic.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Data.Logic.Modules.Cadastro.PessoaJuridica;
    using Data.Logic.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Data.Logic.Modules.Cadastro.Postagem;
    using Data.Logic.Modules.Cadastro.RenovacaoTerco;
    using Data.Logic.Modules.Diaria;
    using Data.Logic.Modules.DividaAtiva;
    using Data.Logic.Modules.Eleicao;
    using Data.Logic.Modules.Financeiro;
    using Data.Logic.Modules.Financeiro.Boleto;
    using Data.Logic.Modules.Fiscalizacao.Auto;
    using Data.Logic.Modules.Fiscalizacao.Cadastro;
    using Data.Logic.Modules.Fiscalizacao.Comunicado;
    using Data.Logic.Modules.Fiscalizacao.DefesaRecurso;
    using Data.Logic.Modules.Fiscalizacao.Endereco;
    using Data.Logic.Modules.Fiscalizacao.Ficha;
    using Data.Logic.Modules.GestaoDocumento;
    using Data.Logic.Modules.GestaoPessoal;
    using Data.Logic.Modules.GestaoPessoal.VetorRH;
    using Data.Logic.Modules.Manifesto;
    using Data.Logic.Modules.Processo;
    using Data.Logic.Modules.Processo.Administrativo;
    using Data.Logic.Modules.Processo.Administrativo.Classificacao;
    using Data.Logic.Modules.Processo.AutoInfracao;
    using Data.Logic.Modules.Receiturario;
    using Data.Logic.Modules.Receiturario.Credenciamento;
    using Data.Logic.Modules.Receiturario.Externa;
    using Data.Logic.Modules.RecuperacaoCredito;
    using Data.Logic.Modules.Reuniao.Agenda;
    using Data.Logic.Modules.Reuniao.Convocacao;
    using Data.Logic.Modules.Reuniao.Pauta;
    using Data.Logic.Modules.Reuniao.Votacao;
    using Data.Logic.Modules.SistemaLegado.Art;
    using Data.Logic.Modules.SistemaLegado.Cadastro;
    using Data.Logic.Modules.SistemaLegado.Financeiro;
    using Data.Logic.Modules.SistemaLegado.Juridico;
    using Data.Logic.Modules.SistemaLegado.Portal;
    using Data.Logic.Modules.Tarefa;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;
    using Domain.Logic.Interfaces.Repository.Modules.Art.Tos;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Solicitacao;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Avalicao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Correios;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Municipio;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Noticia;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using Domain.Logic.Interfaces.Repository.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Endereco;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoDocumento;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal.VetorRH;
    using Domain.Logic.Interfaces.Repository.Modules.Manifesto;
    using Domain.Logic.Interfaces.Repository.Modules.Processo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo.Classificacao;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Externa;
    using Domain.Logic.Interfaces.Repository.Modules.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Art;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Juridico;
    using Domain.Logic.Interfaces.Repository.Modules.SistemaLegado.Portal;
    using Domain.Logic.Interfaces.Repository.Modules.Tarefa;
    using SimpleInjector;
    using Domain.Logic.Interfaces.Repository.Modules.Postagem;
    using Data.Logic.Modules.Postagem;

    public static class SimpleInjectorContainerRepository
    {
        public static void Register(Container container, Lifestyle lifestyle = null)
        {
            lifestyle = lifestyle ?? Lifestyle.Scoped;

            RegisterAdministracao(container, lifestyle);
            RegisterAnuidade(container, lifestyle);
            RegisterArt(container, lifestyle);
            RegisterAtendimento(container, lifestyle);
            RegisterAutenticacao(container, lifestyle);
            RegisterCadastro(container, lifestyle);
            RegisterDividaAtiva(container, lifestyle);
            RegisterEleicao(container, lifestyle);
            RegisterFiscalizacao(container, lifestyle);
            RegisterFinanceiro(container, lifestyle);
            RegisterGestaoPessoal(container, lifestyle);
            RegisterReceituario(container, lifestyle);
            RegisterProcesso(container, lifestyle);
            RegisterPostagem(container, lifestyle);
            RegisterRecuperacaoCredito(container, lifestyle);
            RegisterDiaria(container, lifestyle);
            RegisterReuniao(container, lifestyle);
            RegisterOuvidoria(container, lifestyle);
            RegisterGestaoDocumento(container, lifestyle);

            //Sistema Legado
            RegisterSistemaLegado(container, lifestyle);

            RegisterIndicador(container, lifestyle);
        }

        private static void RegisterGestaoDocumento(Container container, Lifestyle lifestyle)
        {
            container.Register<IGeDocRepository, GeDocRepository>(lifestyle);
            container.Register<IGeDocPalavraChaveRepository, GeDocPalavraChaveRepository>(lifestyle);
        }
        private static void RegisterOuvidoria(Container container, Lifestyle lifestyle)
        {
            container.Register<IManifestoRepository, ManifestoRepository>(lifestyle);
        }
        private static void RegisterReuniao(Container container, Lifestyle lifestyle)
        {
            container.Register<IAgendaReuniaoRepository, AgendaReuniaoRepository>(lifestyle);
            container.Register<IReuniaoConfiguradorPautaRepository, ReuniaoConfiguradorPautaRepository>(lifestyle);
            container.Register<IReuniaoPautaRepository, ReuniaoPautaRepository>(lifestyle);
            container.Register<IReuniaoConvocadoRepository, ReuniaoConvocadoRepository>(lifestyle);
            container.Register<IReuniaoConvocacaoRepository, ReuniaoConvocacaoRepository>(lifestyle);
            container.Register<IReuniaoRepository, ReuniaoRepository>(lifestyle);
            container.Register<IReuniaoVotacaoItemRepository, ReuniaoVotacaoItemRepository>(lifestyle);
        }
        private static void RegisterDiaria(Container container, Lifestyle lifestyle)
        {
            container.Register<IDiariaAlcadaAprovacaoRepository, DiariaAlcadaAprovacaoRepository>(lifestyle);
            container.Register<IDiariaEspeciePagamentoRepository, DiariaEspeciePagamentoRepository>(lifestyle);
            container.Register<IDiariaAutorizadorRepository, DiariaAutorizadorRepository>(lifestyle);
            container.Register<IDiariaDeslocamentoTerrestreRepository, DiariaDeslocamentoTerrestreRepository>(lifestyle);
            container.Register<IDiariaSolicitacaoRepository, DiariaSolicitacaoRepository>(lifestyle);
            container.Register<IDiariaMotivoRepository, DiariaMotivoRepository>(lifestyle);
            container.Register<IDiariaPrestacaoContaRepository, DiariaPrestacaoContaRepository>(lifestyle);
            container.Register<IDiariaReembolsoRepository, DiariaReembolsoRepository>(lifestyle);
        }
        private static void RegisterAdministracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IAreaRepository, AreaRepository>(lifestyle);
            container.Register<IConfiguracaoSistemaRepository, ConfiguracaoSistemaRepository>(lifestyle);
            container.Register<IVersaoRepository, VersaoRepository>(lifestyle);
            container.Register<IServicoRepository, ServicoRepository>(lifestyle);
            container.Register<ICargoRepository, CargoRepository>(lifestyle);
            container.Register<IPainelControleWbsRepository, PainelControleWbsRepository>(lifestyle);
            container.Register<INotificacaoRepository, NotificacaoRepository>(lifestyle);
            container.Register<IConfiguracaoModuloRepository, ConfiguracaoModuloRepository>(lifestyle);
            container.Register<IPessoaAreaRepository, PessoaAreaRepository>(lifestyle);
            container.Register<IExpedienteRepository, ExpedienteRepository>(lifestyle);
        }
        private static void RegisterAnuidade(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnuidadeCobrancaRepository, AnuidadeCobrancaRepository>(lifestyle);
            container.Register<IAnuidadeCobrancaExercicioRepository, AnuidadeCobrancaExercicioRepository>(lifestyle);
        }
        private static void RegisterArt(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtRepository, ArtRepository>(lifestyle);
            container.Register<IArtMotivoIndeferimentoSubstituicaoRepository, ArtMotivoIndeferimentoSubstituicaoRepository>(lifestyle);
            container.Register<IArtSubstituicaoRepository, ArtSubstituicaoRepository>(lifestyle);
            container.Register<IAtividadeArtRepository, AtividadeArtRepository>(lifestyle);
            container.Register<ICubAtividadeTipoObraServicoArtRepository, CubAtividadeTipoObraServicoArtRepository>(lifestyle);
            container.Register<ITipoObraServicoArtRepository, TipoObraServicoArtRepository>(lifestyle);
            container.Register<IGrupoArtRepository, GrupoArtRepository>(lifestyle);
            container.Register<IReferenciaCalculoCubRepository, ReferenciaCalculoCubRepository>(lifestyle);
            container.Register<IFinalidadeArtRepository, FinalidadeArtRepository>(lifestyle);
            container.Register<INivelOperacaoArtRepository, NivelOperacaoArtRepository>(lifestyle);
            container.Register<IUnidadeAtividadeArtRepository, UnidadeAtividadeArtRepository>(lifestyle);
            container.Register<IUnidadeAdministrativaRepository, UnidadeAdministrativaRepository>(lifestyle);
            container.Register<IContratanteArtRepository, ContratanteArtRepository>(lifestyle);
            container.Register<INumeroArtRaRepository, NumeroArtRaRepository>(lifestyle);
            container.Register<IArtSistemaLegadoLogRepository, ArtSistemaLegadoLogRepository>(lifestyle);
            container.Register<IArtJsonSincronizacaoMobileRepository, ArtJsonSincronizacaoMobileRepository>(lifestyle);
        }
        private static void RegisterCadastro(Container container, Lifestyle lifestyle)
        {
            container.Register<IOrgaoEmissorRepository,OrgaoEmissorRepository>(lifestyle);
            container.Register<IProtocoloRepository, ProtocoloRepository>(lifestyle);
            container.Register<IProfissionalSistemaRepository, ProfissionalSistemaRepository>(lifestyle);
            container.Register<IEmpresaSistemaRepository, EmpresaSistemaRepository>(lifestyle);
            container.Register<IAnexoRepository, AnexoRepository>(lifestyle);
            container.Register<IAnexoArquivoRepository, AnexoArquivoRepository>(lifestyle);
            container.Register<ISumarioAnexoRepository, SumarioAnexoRepository>(lifestyle);
            container.Register<IMensagemPadraoRepository, MensagemPadraoRepository>(lifestyle);
            container.Register<IFeriadoRepository, FeriadoRepository>(lifestyle);
            container.Register<IPessoaRepository, PessoaRepository>(lifestyle);
            container.Register<IMunicipioRepository, MunicipioRepository>(lifestyle);
            container.Register<IUnidadeFederativaRepository, UnidadeFederativaRepository>(lifestyle);
            container.Register<INoticiaRepository, NoticiaRepository>(lifestyle);
            container.Register<IPessoaLogEmailRepository, PessoaLogEmailRepository>(lifestyle);
            container.Register<IProfissionalTituloRenovacaoTercoRepository, ProfissionalTituloRenovacaoTercoRepository>(lifestyle);
            container.Register<IPessoaFisicaRepository, PessoaFisicaRepository>(lifestyle);
            container.Register<IDocumentoRepository, DocumentoRepository>(lifestyle);
            container.Register<IMetadadoRepository, MetadadoRepository>(lifestyle);
            container.Register<IRestricaoRepository, RestricaoRepository>(lifestyle);
            container.Register<ITelefoneRepository, TelefoneRepository>(lifestyle);
            container.Register<IEnderecoRepository, EnderecoRepository>(lifestyle);
            container.Register<IMensagemValidacaoRepository, MensagemValidacaoRepository>(lifestyle);
            container.Register<IMotivoDevolucaoArRepository, MotivoDevolucaoArRepository>(lifestyle);
            container.Register<IControlePostagemRepository, ControlePostagemRepository>(lifestyle);
            container.Register<IConvenioCorreiosRepository, ConvenioCorreiosRepository>(lifestyle);
            container.Register<IRelatorioPostagemRepository, RelatorioPostagemRepository>(lifestyle);
            container.Register<IOrgaoJulgadorRepository, OrgaoJulgadorRepository>(lifestyle);
            container.Register<ICartorioRepository, CartorioRepository>(lifestyle);
            container.Register<IFaixaPontuacaoEmpresaEspecialRepository, FaixaPontuacaoEmpresaEspecialRepository>(lifestyle);
            container.Register<ITarefaRepository, TarefaRepository>(lifestyle);
            container.Register<IValorRepository, ValorRepository>(lifestyle);
            container.Register<IAvaliacaoRepository, AvaliacaoRepository>(lifestyle);
            container.Register<IConvenioRepository, ConvenioRepository>(lifestyle);
            container.Register<IEntidadeClasseRepository, EntidadeClasseRepository>(lifestyle);
            container.Register<IPessoaJuridicaRepository, PessoaJuridicaRepository>(lifestyle);
            container.Register<IOpcaoProfissionalRenovacaoTercoRepository, OpcaoProfissionalRenovacaoTercoRepository>(lifestyle);
            container.Register<ICalendarioRenovacaoTercoRepository, CalendarioRenovacaoTercoRepository>(lifestyle);
            container.Register<IEntidadeClasseCalendarioRenovacaoTercoRepository, EntidadeClasseCalendarioRenovacaoTercoRepository>(lifestyle);
            container.Register<IConselheiroRepository, ConselheiroRepository>(lifestyle);
            container.Register<IMotivoRepository, MotivoRepository>(lifestyle);
            container.Register<IEstruturaBasicaRepository, EstruturaBasicaRepository>(lifestyle);
            container.Register<IFeriadoAnoRepository, FeriadoAnoRepository>(lifestyle);
            container.Register<ITituloProfissionalRepository, TituloProfissionalRepository>(lifestyle);
            container.Register<IProfissionalSistemaJsonSincronizacaoMobileRepository, ProfissionalSistemaJsonSincronizacaoMobileRepository>(lifestyle);
        }
        private static void RegisterDividaAtiva(Container container, Lifestyle lifestyle)
        {
            container.Register<IDividaAtivaRepository, DividaAtivaRepository>(lifestyle);
            container.Register<IDividaAtivaTermoConfissaoRepository, DividaAtivaTermoConfissaoRepository>(lifestyle);
            container.Register<IDividaAtivaCobrancaExecucaoFiscalRepository, DividaAtivaCobrancaExecucaoFiscalRepository>(lifestyle);
            container.Register<IDividaAtivaCobrancaRepository, DividaAtivaCobrancaRepository>(lifestyle);
            container.Register<IDividaAtivaMemoriaCalculoRepository, DividaAtivaMemoriaCalculoRepository>(lifestyle);
            container.Register<IExecucaoFiscalAcompanhamentoTipoRepository, ExecucaoFiscalAcompanhamentoTipoRepository>(lifestyle);
            container.Register<IDividaAtivaLivroRepository,DividaAtivaLivroRepository>(lifestyle);
        }
        private static void RegisterEleicao(Container container, Lifestyle lifestyle)
        {
            container.Register<ICadernoVotacaoRepository, CadernoVotacaoRepository>(lifestyle);
            container.Register<ICalendarioEleitoralRepository, CalendarioEleitoralRepository>(lifestyle);
        }
        private static void RegisterFiscalizacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IDefesaRecursoRepository, DefesaRecursoRepository>(lifestyle);
            container.Register<IArtRrtDefesaRecursoRepository, ArtRrtDefesaRecursoRepository>(lifestyle);
            container.Register<IDefesaComunicadoFiscalizacaoRepository, DefesaComunicadoFiscalizacaoRepository>(lifestyle);
            container.Register<IDefesaAutoInfracaoRepository, DefesaAutoInfracaoRepository>(lifestyle);
            container.Register<IAcaoComunicadoFiscalizacaoRepository, AcaoComunicadoFiscalizacaoRepository>(lifestyle);
            container.Register<IComunicadoFiscalizacaoRepository, ComunicadoFiscalizacaoRepository>(lifestyle);
            container.Register<IEnderecoFiscalizacaoRepository, EnderecoFiscalizacaoRepository>(lifestyle);
            container.Register<IMotivoFiscalizacaoRepository, MotivoFiscalizacaoRepository>(lifestyle);
            container.Register<IPenalidadeRepository, PenalidadeRepository>(lifestyle);
            container.Register<IAtividadeFiscalizadaRepository, AtividadeFiscalizadaRepository>(lifestyle);
            container.Register<IFaseExecucaoFiscalizacaoRepository, FaseExecucaoFiscalizacaoRepository>(lifestyle);
            container.Register<IFichaVisitaRepository, FichaVisitaRepository>(lifestyle);
            container.Register<IFichaVisitaMobileLogTransmissaoRepository, FichaVisitaMobileLogTransmissaoRepository>(lifestyle);
            container.Register<IIrregularidadeFiscalizadaRepository, IrregularidadeFiscalizadaRepository>(lifestyle);
            container.Register<IAutoInfracaoRepository, AutoInfracaoRepository>(lifestyle);
            container.Register<ICalendarioRepository, CalendarioRepository>(lifestyle);
        }
        private static void RegisterFinanceiro(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnuidadeEmpresaRepository, AnuidadeEmpresaRepository>(lifestyle);
            container.Register<IAnuidadeEmpresaParcelaRepository, AnuidadeEmpresaParcelaRepository>(lifestyle);
            container.Register<ICriterioCobrancaRepository, CriterioCobrancaRepository>(lifestyle);
            container.Register<IBoletoRepository, BoletoRepository>(lifestyle);
            container.Register<ICaixaRepository, CaixaRepository>(lifestyle);
            container.Register<ITituloFinanceiroRepository, TituloFinanceiroRepository>(lifestyle);
            container.Register<IAnuidadeAutomaticaAuditoriaRepository, AnuidadeAutomaticaAuditoriaRepository>(lifestyle);
            container.Register<IGuiaRepository, GuiaRepository>(lifestyle);
            container.Register<IAnuidadeProfissionalRepository, AnuidadeProfissionalRepository>(lifestyle);
            container.Register<IAnuidadeProfissionalParcelaRepository, AnuidadeProfissionalParcelaRepository>(lifestyle);
            container.Register<ISolicitacaoBaixaAnuidadeRepository, SolicitacaoBaixaAnuidadeRepository>(lifestyle);
            container.Register<ITipoCriterioCobrancaRepository, TipoCriterioCobrancaRepository>(lifestyle);
            container.Register<IINPCRepository, INPCRepository>(lifestyle);
            container.Register<IBancoRepository, BancoRepository>(lifestyle);
            container.Register<IArquivoRetornoCaixaRepository, ArquivoRetornoCaixaRepository>(lifestyle);
            container.Register<IBoletoBancoBrasilLogApiRepository, BoletoBancoBrasilLogApiRepository>(lifestyle);
            container.Register<IBoletoBancoBrasilListaRepository, BoletoBancoBrasilListaRepository>(lifestyle);
        }
        private static void RegisterGestaoPessoal(Container container, Lifestyle lifestyle)
        {
            container.Register<ICodigoCalculoRepository, CodigoCalculoRepository>(lifestyle);
            container.Register<IFolhaPagamentoRepository, FolhaPagamentoRepository>(lifestyle);
            container.Register<IColaboradorRepository, ColaboradorRepository>(lifestyle);
            container.Register<IRamalGestaoPessoalRepository, RamalGestaoPessoalRepository>(lifestyle);
            container.Register<ITipoAfastamentoColaboradorRepository, TipoAfastamentoColaboradorRepository>(lifestyle);
        }
        private static void RegisterSistemaLegado(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtSistemaLegadoRepository, ArtSistemaLegadoRepository>(lifestyle);
            container.Register<IAnuidadeEmpresaSistemaLegadoRepository, AnuidadeEmpresaSistemaLegadoRepository>(lifestyle);
            container.Register<IAnuidadeProfissionalSistemaLegadoRepository, AnuidadeProfissionalSistemaLegadoRepository>(lifestyle);
            container.Register<IEmpresaSistemaLegadoRepository, EmpresaSistemaLegadoRepository>(lifestyle);
            container.Register<IBoletoSistemaLegadoRepository, BoletoGaleraRepository>(lifestyle);
            container.Register<IBoletoRetornoSistemaLegadoRepository, BoletoRetornoGaleraRepository>(lifestyle);
            container.Register<ICDASistemaLegadoRepository, CDASistemaLegadoRepository>(lifestyle);
            container.Register<IUsuarioPortalLegadoRepository, UsuarioPortalLegadoRepository>(lifestyle);
            container.Register<IProfissionalSistemaLegadoRepository, ProfissionalSistemaLegadoRepository>(lifestyle);
            container.Register<IArtCidadeSistemaLegadoRepository, ArtCidadeSistemaLegadoRepository>(lifestyle);
            container.Register<IArtEntidadeSistemaLegadoRepository, ArtEntidadeSistemaLegadoRepository>(lifestyle);
            container.Register<ITituloProfissionalSistemaLegadoRepository, TituloProfissionalSistemaLegadoRepository>(lifestyle);
            container.Register<IAtividadeArtSistemaLegadoRepository, AtividadeArtSistemaLegadoRepository>(lifestyle);
            container.Register<IClassificacaoArtSistemaLegadoRepository, ClassificacaoArtSistemaLegadoRepository>(lifestyle);
            container.Register<INivelArtSistemaLegadoRepository, NivelArtSistemaLegadoRepository>(lifestyle);
            container.Register<IUnidadeMedidaArtSistemaLegadoRepository, UnidadeMedidaArtSistemaLegadoRepository>(lifestyle);
        }
        private static void RegisterAutenticacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IPerfilRepository, PerfilRepository>(lifestyle);
            container.Register<IUsuarioRepository, UsuarioRepository>(lifestyle);
            container.Register<IUsuarioWbsRepository, UsuarioWbsRepository>(lifestyle);
            container.Register<IGrupoAcessoPerfilRepository, GrupoAcessoPerfilRepository>(lifestyle);
            container.Register<IMetodoRepository, MetodoRepository>(lifestyle);
            container.Register<IUsuarioAcessoGovBrRepository, UsuarioAcessoGovBrRepository>(lifestyle);
            container.Register<IWbsLogAcessoRepository, WbsLogAcessoRepository>(lifestyle);
            container.Register<ITokenRepository, TokenRepository>(lifestyle);
        }
        private static void RegisterProcessoAdministrativo(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAdministrativoRepository, ProcessoAdministrativoRepository>(lifestyle);
            container.Register<IProcessoAdmInteressadoRepository, ProcessoAdmInteressadoRepository>(lifestyle);
            container.Register<IProcessoAdmDocumentoRepository, ProcessoAdmDocumentoRepository>(lifestyle);
            container.Register<IProcessoAdmLogGeracaoPdfRepository, ProcessoAdmLogGeracaoPdfRepository>(lifestyle);
            container.Register<IProcessoAdmControleAssinaturaRepository, ProcessoAdmControleAssinaturaRepository>(lifestyle);
            container.Register<IProcessoAdmDocumentoCienciaRepository, ProcessoAdmDocumentoCienciaRepository>(lifestyle);
            container.Register<ITipoPublicacaoProcessoAdmRepository, TipoPublicacaoProcessoAdmRepository>(lifestyle);
            container.Register<IProcessoAdmTipoPublicacaoRepository, ProcessoAdmTipoPublicacaoRepository>(lifestyle);
            container.Register<IProcessoAdmPostagemRepository, ProcessoAdmPostagemRepository>(lifestyle);
            container.Register<IClassificacaoProcessoAdmRepository, ClassificacaoProcessoAdmRepository>(lifestyle);
        }
        private static void RegisterReceituario(Container container, Lifestyle lifestyle)
        {
            container.Register<IReceitaAgronomicaRepository, ReceitaAgronomicaRepository>(lifestyle);
            container.Register<IReceitaAgroCredenciamentoRepository, ReceitaAgroCredenciamentoRepository>(lifestyle);
            container.Register<IReceitaAgroExternaRepository, ReceitaAgroExternaRepository>(lifestyle);
            container.Register<ILocalDescarteEmbalagemRepository, LocalDescarteEmbalagemRepository>(lifestyle);
            container.Register<IUnidadeMedidaAgrotoxicoRepository, UnidadeMedidaAgrotoxicoRepository>(lifestyle);
            container.Register<IReceitaAgronomicaRecomendacaoTecnicaRepository, ReceitaAgronomicaRecomendacaoTecnicaRepository>(lifestyle);
            container.Register<IBlocoReceitaAgronomicaRepository, BlocoReceitaAgronomicaRepository>(lifestyle);
            container.Register<INumeroBlocoReceitaAgronomicaRepository, NumeroBlocoReceitaAgronomicaRepository>(lifestyle);
        }
        private static void RegisterProcessoAutoInfracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAutoInfracaoRepository, ProcessoAutoInfracaoRepository>(lifestyle);
            container.Register<IProcessoAIInstanciaJulgadoraRepository, ProcessoAIInstanciaJulgadoraRepository>(lifestyle);
            container.Register<IProcessoAIConfissaoDividaParcelaRepository, ProcessoAIConfissaoDividaParcelaRepository>(lifestyle);
            container.Register<IProcessoAIDistribuicaoLoteRepository, ProcessoAIDistribuicaoLoteRepository>(lifestyle);
        }
        private static void RegisterAtendimento(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAtendimentoRepository, ProcessoAtendimentoRepository>(lifestyle);
            container.Register<ICertidaoPessoaFisicaRepository, CertidaoPessoaFisicaRepository>(lifestyle);
            container.Register<ICertidaoPessoaJuridicaRepository, CertidaoPessoaJuridicaRepository>(lifestyle);
            container.Register<ISolicitacaoRepository, SolicitacaoRepository>(lifestyle);
            container.Register<IProcessoPessoaFisicaRepository, ProcessoPessoaFisicaRepository>(lifestyle);
        }
        private static void RegisterProcesso(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoMotivoRepository, ProcessoMotivoRepository>(lifestyle);
            RegisterProcessoAdministrativo(container, lifestyle);
            RegisterProcessoAutoInfracao(container, lifestyle);
        }

        private static void RegisterPostagem(Container container, Lifestyle lifestyle)
        {
            container.Register<IPublicacaoDiarioOficialRepository, PublicacaoDiarioOficialRepository>(lifestyle);
        }

            private static void RegisterRecuperacaoCredito(Container container, Lifestyle lifestyle)
        {
            container.Register<IRecuperacaoCreditoRepository, RecuperacaoCreditoRepository>(lifestyle);
            container.Register<IRecuperacaoCreditoCalendarioRepository, RecuperacaoCreditoCalendarioRepository>(lifestyle);
        }

        private static void RegisterIndicador(Container container, Lifestyle lifestyle)
        {
            container.Register<IIndicadorDividaAtivaAdmAReceberRepository, IndicadorDividaAtivaAdmAReceberRepository>(lifestyle);
            container.Register<IIndicadorDividaAtivaExecutivaAReceberRepository, IndicadorDividaAtivaExecutivaAReceberRepository>(lifestyle);
        }
    }
}