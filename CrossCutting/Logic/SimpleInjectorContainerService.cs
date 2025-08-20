namespace CrossCutting.Logic
{
    using Domain.Logic.Interfaces.Service.Modules.Indicador.DividaAtiva;
    using Domain.Logic.Services.Indicador.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia.Decisao;
    using Domain.Logic.Services.Reuniao.Incumbencia;
    using Domain.Logic.Services.Reuniao.Incumbencia.Decisao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Cobranca;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art.RepositorioNacional;
    using Domain.Logic.Interfaces.Service.Modules.Art.Tos;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Certidao.PJ;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Processo;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Solicitacao;
    using Domain.Logic.Interfaces.Service.Modules.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Calendario;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Judicial;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Noticia;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Service.Modules.Diaria;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Service.Modules.Eleicao;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.Executiva;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.DividaAtiva.TermoConfissao;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Endereco;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using Domain.Logic.Interfaces.Service.Modules.GestaoDocumento;
    using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Folha;
    using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Holerite;
    using Domain.Logic.Interfaces.Service.Modules.Postagem;
    using Domain.Logic.Interfaces.Service.Modules.Processo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ConsultaPublica;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.ControlePostagem;
    using Domain.Logic.Interfaces.Service.Modules.Processo.AutoInfracao;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario.Credenciamento;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa;
    using Domain.Logic.Interfaces.Service.Modules.RecuperacaoCredito;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Agenda;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Art;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Tarefa;
    using Domain.Logic.Services.Administracao;
    using Domain.Logic.Services.Administracao.Area;
    using Domain.Logic.Services.Anuidade;
    using Domain.Logic.Services.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Services.Anuidade.Cobranca;
    using Domain.Logic.Services.Anuidade.Empresa;
    using Domain.Logic.Services.Anuidade.Profissional;
    using Domain.Logic.Services.Anuidade.Renegociacao;
    using Domain.Logic.Services.Art;
    using Domain.Logic.Services.Art.Emissao;
    using Domain.Logic.Services.Art.RepositorioNacional;
    using Domain.Logic.Services.Art.Tos;
    using Domain.Logic.Services.Atendimento.Certidao.PF;
    using Domain.Logic.Services.Atendimento.Certidao.PJ;
    using Domain.Logic.Services.Atendimento.Processo;
    using Domain.Logic.Services.Atendimento.Solicitacao;
    using Domain.Logic.Services.Autenticacao;
    using Domain.Logic.Services.Cadastro;
    using Domain.Logic.Services.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Services.Cadastro.Arquivo.Documento;
    using Domain.Logic.Services.Cadastro.Calendario;
    using Domain.Logic.Services.Cadastro.Estrutura;
    using Domain.Logic.Services.Cadastro.Judicial;
    using Domain.Logic.Services.Cadastro.Noticia;
    using Domain.Logic.Services.Cadastro.Pessoa.Simplificada;
    using Domain.Logic.Services.Cadastro.PessoaFisica;
    using Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Services.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Services.Cadastro.RenovacaoTerco;
    using Domain.Logic.Services.Diaria;
    using Domain.Logic.Services.Diaria.Cotacao;
    using Domain.Logic.Services.Diaria.DevolucaoValor;
    using Domain.Logic.Services.Diaria.Documento;
    using Domain.Logic.Services.Diaria.Especie;
    using Domain.Logic.Services.Diaria.Prestacao;
    using Domain.Logic.Services.Diaria.Reembolso;
    using Domain.Logic.Services.Diaria.Solicitacao;
    using Domain.Logic.Services.DividaAtiva;
    using Domain.Logic.Services.DividaAtiva.Administrativa;
    using Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca;
    using Domain.Logic.Services.DividaAtiva.Administrativa.Cobranca.CDA;
    using Domain.Logic.Services.DividaAtiva.Administrativa.Fisica;
    using Domain.Logic.Services.DividaAtiva.Executiva;
    using Domain.Logic.Services.DividaAtiva.MemoriaCalculo;
    using Domain.Logic.Services.DividaAtiva.TermoConfissao;
    using Domain.Logic.Services.Eleicao;
    using Domain.Logic.Services.Financeiro;
    using Domain.Logic.Services.Financeiro.Anuidade;
    using Domain.Logic.Services.Financeiro.Boleto;
    using Domain.Logic.Services.Financeiro.DividaAtiva.Administrativa.Cobranca;
    using Domain.Logic.Services.Financeiro.DividaAtiva.Executiva;
    using Domain.Logic.Services.Financeiro.DividaAtiva.TermoConfissao;
    using Domain.Logic.Services.Financeiro.Processo.AutoInfracao;
    using Domain.Logic.Services.Fiscalizacao.Auto;
    using Domain.Logic.Services.Fiscalizacao.Comunicado;
    using Domain.Logic.Services.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Services.Fiscalizacao.Endereco;
    using Domain.Logic.Services.Fiscalizacao.Ficha;
    using Domain.Logic.Services.GestaoDocumento;
    using Domain.Logic.Services.GestaoPessoal.Colaborador;
    using Domain.Logic.Services.GestaoPessoal.Folha;
    using Domain.Logic.Services.GestaoPessoal.Holerite;
    using Domain.Logic.Services.Postagem;
    using Domain.Logic.Services.Processo.Administrativo;
    using Domain.Logic.Services.Processo.Administrativo.Classificacao;
    using Domain.Logic.Services.Processo.Administrativo.ConsultaPublica;
    using Domain.Logic.Services.Processo.Administrativo.ControlePostagem;
    using Domain.Logic.Services.Processo.AutoInfracao;
    using Domain.Logic.Services.Receiturario;
    using Domain.Logic.Services.Receiturario.Bloco;
    using Domain.Logic.Services.Receiturario.Credenciamento;
    using Domain.Logic.Services.Receiturario.Externa;
    using Domain.Logic.Services.RecuperacaoCredito;
    using Domain.Logic.Services.RecuperacaoCredito.Passo2;
    using Domain.Logic.Services.Reuniao.Agenda;
    using Domain.Logic.Services.Reuniao.Convocacao;
    using Domain.Logic.Services.Reuniao.Pauta;
    using Domain.Logic.Services.Reuniao.Votacao;
    using Domain.Logic.Services.SistemaLegado.Art;
    using Domain.Logic.Services.SistemaLegado.Cadastro;
    using Domain.Logic.Services.SistemaLegado.Financeiro;
    using Domain.Logic.Services.Tarefa;
    using SimpleInjector;

    public static class SimpleInjectorContainerService
    {
        public static void Register(Container container, Lifestyle lifestyle = null)
        {
            lifestyle = lifestyle ?? Lifestyle.Scoped;
            RegisterAdministracao(container, lifestyle);
            RegisterAnuidade(container, lifestyle);
            RegisterEleicao(container, lifestyle);
            RegisterFiscalizacao(container, lifestyle);
            RegisterGestaoPessoal(container, lifestyle);
            RegisterFinanceiro(container, lifestyle);
            RegisterCadastro(container, lifestyle);
            RegisterArt(container, lifestyle);
            RegisterAutenticacao(container, lifestyle);
            RegisterReceituario(container, lifestyle);
            RegisterProcessoAdministrativo(container, lifestyle);
            RegisterProcessoAutoInfracao(container, lifestyle);
            RegisterAtendimento(container, lifestyle);
            RegisterDividaAtiva(container, lifestyle);
            RegisterPostagem(container, lifestyle);
            RegisterRecuperacaoCredito(container, lifestyle);
            RegisterDiaria(container, lifestyle);
            RegisterReuniao(container, lifestyle);
            RegisterGestaoDocumento(container, lifestyle);

            //Sistema Legado
            RegisterSistemaLegado(container, lifestyle);

            //
            RegisterIndicador(container, lifestyle);
        }

        private static void RegisterGestaoDocumento(Container container, Lifestyle lifestyle)
        {
            container.Register<IGeDocService, GeDocService>(lifestyle);
            container.Register<IGeDocPalavraChaveService, GeDocPalavraChaveService>(lifestyle);
        }
        private static void RegisterDiaria(Container container, Lifestyle lifestyle)
        {
            container.Register<IDiariaAlcadaAprovacaoService, DiariaAlcadaAprovacaoService>(lifestyle);
            container.Register<IDiariaEspeciePagamentoService, DiariaEspeciePagamentoService>(lifestyle);
            container.Register<IDiariaAutorizadorService, DiariaAutorizadorService>(lifestyle);
            container.Register<IDiariaDeslocamentoTerrestreService, DiariaDeslocamentoTerrestreService>(lifestyle);
            container.Register<IDiariaSolicitacaoService, DiariaSolicitacaoService>(lifestyle);
            container.Register<IAtualizarSituacaoDiariaSolicitacaoService, AtualizarSituacaoDiariaSolicitacaoService>(lifestyle);
            container.Register<IPrestacaoContaDiariaService, PrestacaoContaDiariaService>(lifestyle);
            container.Register<IDiariaDevolucaoSolicitacaoService, DiariaDevolucaoSolicitacaoService>(lifestyle);
            container.Register<IDiariaCotacaoPassagemService, DiariaCotacaoPassagemService>(lifestyle);
            container.Register<IDiariaReembolsoService, DiariaReembolsoService>(lifestyle);
            container.Register<IDiariaDocumentoService, DiariaDocumentoService>(lifestyle);
        }
        private static void RegisterReuniao(Container container, Lifestyle lifestyle)
        {
            container.Register<IAgendaReuniaoService, AgendaReuniaoService>(lifestyle);
            container.Register<IReuniaoConfiguradorPautaService, ReuniaoConfiguradorPautaService>(lifestyle);
            container.Register<IReuniaoPautaService,ReuniaoPautaService>(lifestyle);
            container.Register<IParticipanteReuniaoConvocacaoService, ParticipanteReuniaoConvocacaoService>(lifestyle);
            container.Register<IReuniaoConvocacaoService, ReuniaoConvocacaoService>(lifestyle);
            container.Register<IReuniaoService, ReuniaoService>(lifestyle);
            container.Register<IDecisaoReuniaoService, DecisaoReuniaoService>(lifestyle);
            container.Register<IIncumbenciaReuniaoService, IncumbenciaReuniaoService>(lifestyle);
        }
        private static void RegisterAdministracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IConfiguracaoSistemaService, ConfiguracaoSistemaService>(lifestyle);
            container.Register<IVersaoService, VersaoService>(lifestyle);
            container.Register<INotificacaoService, NotificacaoService>(lifestyle);
            container.Register<IAreaService, AreaService>(lifestyle);
            container.Register<IServicoService, ServicoService>(lifestyle);
        }
        private static void RegisterAnuidade(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnuidadeCobrancaService, AnuidadeCobrancaService>(lifestyle);
        }
        private static void RegisterArt(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtService, ArtService>(lifestyle);
            container.Register<IArtMotivoIndeferimentoSubstituicaoService, ArtMotivoIndeferimentoSubstituicaoService>(lifestyle);
            container.Register<IArtSubstituicaoService, ArtSubstituicaoService>(lifestyle);
            container.Register<ICubAtividadeTipoObraServicoArtService, CubAtividadeTipoObraServicoArtService>(lifestyle);
            container.Register<IGeraArtNacionalService, GeraArtNacionalService>(lifestyle);
            container.Register<IDeParaTipoObraServicoArtService, DeParaTipoObraServicoArtService>(lifestyle);
            container.Register<IAlterarSituacaoArtService, AlterarSituacaoArtService>(lifestyle);
            container.Register<IEmissaoArtService, EmissaoArtService>(lifestyle);
            container.Register<IArtJsonSincronizacaoMobileService, ArtJsonSincronizacaoMobileService>(lifestyle);
        }
        private static void RegisterCadastro(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnexoService, AnexoService>(lifestyle);
            container.Register<ISumarioAnexoService, SumarioAnexoService>(lifestyle);
            container.Register<IProtocoloService, ProtocoloService>(lifestyle);
            container.Register<IProfissionalSistemaService, ProfissionalSistemaService>(lifestyle);
            container.Register<IConselheiroProfissionalSistemaService, ConselheiroProfissionalSistemaService>(lifestyle);
            container.Register<IMensagemPadraoService, MensagemPadraoService>(lifestyle);
            container.Register<INoticiaService, NoticiaService>(lifestyle);
            container.Register<IPessoaService, PessoaService>(lifestyle);
            container.Register<IProfissionalTituloRenovacaoTercoService, ProfissionalTituloRenovacaoTercoService>(lifestyle);
            container.Register<IDocumentoService, DocumentoService>(lifestyle);
            container.Register<IEmpresaSistemaService, EmpresaSistemaService>(lifestyle);
            container.Register<IPessoaSimplificadaService, PessoaSimplificadaService>(lifestyle);
            container.Register<IOrgaoJulgadorService, OrgaoJulgadorService>(lifestyle);
            container.Register<IProfissionalSistemaSituacaoConfeaService, ProfissionalSistemaSituacaoConfeaService>(lifestyle);
            container.Register<ICartorioService, CartorioService>(lifestyle);
            container.Register<IFaixaPontuacaoEmpresaEspecialService, FaixaPontuacaoEmpresaEspecialService>(lifestyle);
            container.Register<ITarefaService, TarefaService>(lifestyle);
            container.Register<IPessoaFisicaService, PessoaFisicaService>(lifestyle);
            container.Register<IOpcaoRenovacaoTercoService, OpcaoRenovacaoTercoService>(lifestyle);
            container.Register<IFeriadoService, FeriadoService>(lifestyle);
            container.Register<IRestricaoService, RestricaoService>(lifestyle);
            container.Register<ICalendarioService, CalendarioService>(lifestyle);
            container.Register<IEstruturaBasicaService, EstruturaBasicaService>(lifestyle);
            container.Register<IProfissionalSistemaJsonSincronizacaoMobileService, ProfissionalSistemaJsonSincronizacaoMobileService>(lifestyle);
        }
        private static void RegisterDividaAtiva(Container container, Lifestyle lifestyle)
        {
            container.Register<IDividaAtivaAdmFisicaService, DividaAtivaAdmFisicaService>(lifestyle);
            container.Register<IDividaAtivaTermoConfissaoService, DividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<IDividaAtivaCobrancaExecucaoFiscalService, DividaAtivaCobrancaExecucaoFiscalService>(lifestyle);
            container.Register<IDividaAtivaAdmService, DividaAtivaAdmService>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaAnuidadeService, GerarProcessoDividaAtivaAnuidadeService>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaAutoInfracaoService, GerarProcessoDividaAtivaAutoInfracaoService>(lifestyle);
            container.Register<IAtualizarAndamentoDividaAtivaAdmService, AtualizarAndamentoDividaAtivaAdmService>(lifestyle);
            container.Register<IDividaAtivaMemoriaCalculoService, DividaAtivaMemoriaCalculoService>(lifestyle);
            container.Register<ICartaCobrancaDividaAtivaService, CartaCobrancaDividaAtivaService>(lifestyle);
            container.Register<ICertidaoDividaAtivaAdmService, CertidaoDividaAtivaAdmService>(lifestyle);
            container.Register<IProtestoDividaAtivaAdmService, ProtestoDividaAtivaAdmService>(lifestyle);
            container.Register<ICADINDividaAtivaAdmService, CADINDividaAtivaAdmService>(lifestyle);
            container.Register<IBoletoCobrancaDividaAtivaAdmService, BoletoCobrancaDividaAtivaAdmService>(lifestyle);
            container.Register<IGerar2ViaBoletoDividaAtivaAdmService, Gerar2ViaBoletoDividaAtivaAdmService>(lifestyle);
            container.Register<IAtualizarSituacaoDividaAtivaAdmService, AtualizarSituacaoDividaAtivaAdmService>(lifestyle);
            container.Register<ISolicitarAssinaturaDividaAtivaTermoConfissaoService, SolicitarAssinaturaDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<ICancelarDividaAtivaTermoConfissaoService, CancelarDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<IAtualizarSituacaoTermoConfissaoDividaAtivaService, AtualizarSituacaoTermoConfissaoDividaAtivaService>(lifestyle);
            container.Register<IRescindirDividaAtivaTermoConfissaoService, RescindirDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<IGerarBoletoDividaAtivaCobrancaExecucaoFiscalService, GerarBoletoDividaAtivaCobrancaExecucaoFiscalService>(lifestyle);
            container.Register<IGerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService, Gerar2ViaBoletoDividaAtivaCobrancaExecucaoFiscalService>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaRecuperacaoCreditoService, GerarProcessoDividaAtivaRecuperacaoCreditoService>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaTermoConfissaoService, GerarProcessoDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<IAlterarDataTermoInicialDividaAtivaAdmService, AlterarDataTermoInicialDividaAtivaAdmService>(lifestyle);
            container.Register<IDividaAtivaLivroService, DividaAtivaLivroService>(lifestyle);
            container.Register<ICalculoDataTermoInicialDividaAtivaAIService, CalculoDataTermoInicialDividaAtivaAIService>(lifestyle);
            container.Register<INotificacaoInscricaoDividaAtivaService, NotificacaoInscricaoDividaAtivaService>(lifestyle);
            container.Register<ITermoInscricaoDividaAtivaService, TermoInscricaoDividaAtivaService>(lifestyle);
            container.Register<IGerarBoletoDividaAtivaTermoConfissaoService,GerarBoletoDividaAtivaTermoConfissaoService>(lifestyle);
        }
        private static void RegisterEleicao(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaLocalVotacaoService, ConsultaLocalVotacaoService>(lifestyle);
            container.Register<IRealizarOpcaoLocalVotacaoService, RealizarOpcaoLocalVotacaoService>(lifestyle);
        }
        private static void RegisterFiscalizacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IDefesaRecursoService, DefesaRecursoService>(lifestyle);
            container.Register<IArtRrtDefesaRecursoService, ArtDefesaRecursoService>(lifestyle);
            container.Register<IDefesaComunicadoFiscalizacaoService, DefesaComunicadoFiscalizacaoService>(lifestyle);
            container.Register<IDefesaAutoInfracaoService, DefesaAutoInfracaoService>(lifestyle);
            container.Register<IComunicadoFiscalizacaoService, ComunicadoFiscalizacaoService>(lifestyle);
            container.Register<IEnderecoFiscalizacaoService, EnderecoFiscalizacaoService>(lifestyle);
            container.Register<IConsultaEnderecoFiscalizacaoService, ConsultaEnderecoFiscalizacaoService>(lifestyle);
            container.Register<IFichaVisitaMobileService, FichaVisitaMobileService>(lifestyle);
            container.Register<IFichaVisitaMobileLogTransmissaoService, FichaVisitaMobileLogTransmissaoService>(lifestyle);
            container.Register<IAutoInfracaoService, AutoInfracaoService>(lifestyle);
            container.Register<IFichaVisitaService, FichaVisitaService>(lifestyle);
        }
        private static void RegisterFinanceiro(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnuidadeEmpresaService, AnuidadeEmpresaService>(lifestyle);
            container.Register<IAtualizarAnuidadeService, AtualizarAnuidadeService>(lifestyle);
            container.Register<IValidaAnuidadeEmpresaService, ValidaAnuidadeEmpresaService>(lifestyle);
            container.Register<IGeraAnuidadeProfissionalService, GeraAnuidadeProfissionalService>(lifestyle);
            container.Register<IGeraAnuidadeProfissionalServiceTest, GeraAnuidadeProfissionalService>(lifestyle);
            container.Register<IParcelarAnuidadeService, ParcelarAnuidadeService>(lifestyle);
            container.Register<IParcelarAnuidadeServiceTest, ParcelarAnuidadeService>(lifestyle);
            container.Register<IBoletoService, BoletoService>(lifestyle);
            container.Register<IValidaAnuidadeProfissionalService, ValidaAnuidadeProfissionalService>(lifestyle);
            container.Register<IAnuidadeProfissionalService, AnuidadeProfissionalService>(lifestyle);
            container.Register<ITituloFinanceiroService, TituloFinanceiroService>(lifestyle);
            container.Register<IGeraAnuidadeEmpresaService, GeraAnuidadeEmpresaService>(lifestyle);
            container.Register<IRenegociacaoAnuidadeService, RenegociacaoAnuidadeService>(lifestyle);
            container.Register<IRenegociacaoAnuidadeServiceTest, RenegociacaoAnuidadeService>(lifestyle);
            container.Register<ISolicitacaoBaixaAnuidadeService, SolicitacaoBaixaAnuidadeService>(lifestyle);
            container.Register<IAprovarSolicitacaoBaixaAnuidadeService, AprovarSolicitacaoBaixaAnuidadeService>(lifestyle);
            container.Register<ITransmitirBoletoService, TransmitirBoletoService>(lifestyle);
            container.Register<IINPCService, INPCService>(lifestyle);
            container.Register<IGeraTituloProcessoAIService, GeraTituloProcessoAIService>(lifestyle);
            container.Register<IGerarTituloDividaAtivaTermoConfissaoService, GerarTituloDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<IBaixarBoletoPorRetornoBancarioService, BaixarBoletoPorRetornoBancarioService>(lifestyle);
            container.Register<IAtualizarAnuidadeBaixadaPorRetornoOnlineService, AtualizarAnuidadeBaixadaPorRetornoOnlineService>(lifestyle);
            container.Register<IGerar2ViaBoletoDividaAtivaTermoConfissaoService, Gerar2ViaBoletoDividaAtivaTermoConfissaoService>(lifestyle);
            container.Register<ITituloFinanceiroArtService, TituloFinanceiroArtService>(lifestyle);
            container.Register<IBoletoBancoBrasilLogApiService, BoletoBancoBrasilLogApiService>(lifestyle);
            container.Register<IBoletoBancoBrasilListaService, BoletoBancoBrasilListaService>(lifestyle);
            container.Register<IGerarBoletoAnuidadeService, GerarBoletoAnuidadeService>(lifestyle);
        }
        private static void RegisterGestaoPessoal(Container container, Lifestyle lifestyle)
        {
            container.Register<IFolhaPagamentoService, FolhaPagamentoService>(lifestyle);
            container.Register<IHoleriteService, HoleriteService>(lifestyle);
            container.Register<IColaboradorService, ColaboradorService>(lifestyle);
        }
        private static void RegisterSistemaLegado(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtSistemaLegadoService, ArtSistemaLegadoService>(lifestyle);
            container.Register<IAnuidadeEmpresaSistemaLegadoService, AnuidadeEmpresaSistemaLegadoService>(lifestyle);
            container.Register<IEmpresaSistemaLegadoService, EmpresaSistemaLegadoService>(lifestyle);
        }
        private static void RegisterAutenticacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IUsuarioService, UsuarioService>(lifestyle);
            container.Register<IUsuarioWbsService, UsuarioWbsService>(lifestyle);
            container.Register<IMetodoService, MetodoService>(lifestyle);
            container.Register<IUsuarioAcessoGovBrService, UsuarioAcessoGovBrService>(lifestyle);
            container.Register<IWbsLogAcessoService, WbsLogAcessoService>(lifestyle);
            container.Register<IPerfilService, PerfilService>(lifestyle);
            container.Register<ITokenService, TokenService>(lifestyle); 
        }
        private static void RegisterReceituario(Container container, Lifestyle lifestyle)
        {
            container.Register<IReceitaAgronomicaService, ReceitaAgronomicaService>(lifestyle);
            container.Register<IReceitaAgroCredenciamentoService, ReceitaAgroCredenciamentoService>(lifestyle);
            container.Register<IReceitaAgroExternaService, ReceitaAgroExternaService>(lifestyle);
            container.Register<IProcessarReceitaAgroExternaService, ProcessarReceitaAgroExternaService>(lifestyle);
            container.Register<IBlocoReceitaAgronomicaService, BlocoReceitaAgronomicaService>(lifestyle);
        }        

        private static void RegisterProcessoAdministrativo(Container container, Lifestyle lifestyle)
        {
            container.Register<IBaseProcessoAdministrativoService, BaseProcessoAdministrativoService>(lifestyle);
            container.Register<INovoProcessoAdministrativoService, NovoProcessoAdministrativoService>(lifestyle);
            container.Register<ITramitarProcessoAdministrativoService, TramitarProcessoAdministrativoService>(lifestyle);
            container.Register<IMonitorarProcessoAdministrativoService, MonitorarProcessoAdministrativoService>(lifestyle);
            container.Register<IReceberProcessoAdministrativoService, ReceberProcessoAdministrativoService>(lifestyle);
            container.Register<IAtribuirProcessoAdministrativoService, AtribuirProcessoAdministrativoService>(lifestyle);
            container.Register<IAlterarProcessoAdministrativoService, AlterarProcessoAdministrativoService>(lifestyle);
            container.Register<IAndamentoProcessoAdministrativoService, AndamentoProcessoAdministrativoService>(lifestyle);
            container.Register<ICredencialAcessoProcessoAdministrativoService, CredencialAcessoProcessoAdministrativoService>(lifestyle);
            container.Register<IDocumentoProcessoAdministrativoService, DocumentoProcessoAdministrativoService>(lifestyle);
            container.Register<IImpedimentoProcessoAdministrativoService, ImpedimentoProcessoAdministrativoService>(lifestyle);
            container.Register<IArquivarDesarquivarProcessoAdministrativoService, ArquivarDesarquivarProcessoAdministrativoService>(lifestyle);
            container.Register<IProcessoAdmLogGeracaoPdfService, ProcessoAdmLogGeracaoPdfService>(lifestyle);
            container.Register<ICienciaDocumentoProcessoAdministrativoService, CienciaDocumentoProcessoAdministrativoService>(lifestyle);
            container.Register<IAnexoProcessoAdministrativoService, AnexoProcessoAdministrativoService>(lifestyle);
            container.Register<IConsultaPublicaProcessoAdministrativoService, ConsultaPublicaProcessoAdministrativoService>(lifestyle);
            container.Register<IRelacionarProcessoAdministrativoService, RelacionarProcessoAdministrativoService>(lifestyle);
            container.Register<IAssociarProcessoTipoPublicacaoService, AssociarProcessoTipoPublicacaoService>(lifestyle);
            container.Register<IConsultaProcessoAdmService, ConsultaProcessoAdmService>(lifestyle);
            container.Register<IProcessoAdmPostagemService, ProcessoAdmPostagemService>(lifestyle);
            container.Register<IClassificacaoProcessoAdmService, ClassificacaoProcessoAdmService>(lifestyle);
            container.Register<IClassificarProcessoAdministrativoService, ClassificarProcessoAdministrativoService>(lifestyle);
            container.Register<IVolumeProcessoAdministrativoService, VolumeProcessoAdministrativoService>(lifestyle);
        }
        private static void RegisterProcessoAutoInfracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAutoInfracaoService, ProcessoAutoInfracaoService>(lifestyle);
            container.Register<IAtualizarProcessoAIService, AtualizarProcessoAIService>(lifestyle);
            container.Register<IDistribuirEmLoteProcessoAIService, DistribuirEmLoteProcessoAIService>(lifestyle);
            container.Register<IAtualizarDataPrevisaoTermoInicialProcessoAIService, AtualizarDataPrevisaoTermoInicialProcessoAIService>(lifestyle);
        }
        private static void RegisterAtendimento(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAtendimentoService, ProcessoAtendimentoService>(lifestyle);
            container.Register<ICertidaoPessoaFisicaService, CertidaoPessoaFisicaService>(lifestyle);
            container.Register<ICertidaoPessoaJuridicaService, CertidaoPessoaJuridicaService>(lifestyle);
            container.Register<IAlterarSituacaoSolicitacaoService, AlterarSituacaoSolicitacaoService>(lifestyle);
        }
        private static void RegisterPostagem(Container container, Lifestyle lifestyle)
        {
            container.Register<IPublicacaoDiarioOficialService, PublicacaoDiarioOficialService>(lifestyle);
            container.Register<IControlePostagemService, ControlePostagemService>(lifestyle);
        }
        private static void RegisterRecuperacaoCredito(Container container, Lifestyle lifestyle)
        {
            container.Register<IRecuperacaoCreditoService, RecuperacaoCreditoService>(lifestyle);
            container.Register<IDividaRecuperacaoCreditoService, DividaRecuperacaoCreditoService>(lifestyle);
            container.Register<IParcelamentoRecuperacaoCreditoService, ParcelamentoRecuperacaoCreditoService>(lifestyle);
            container.Register<ICancelarRecuperacaoCreditoService, CancelarRecuperacaoCreditoService>(lifestyle);
            container.Register<IGerarBoletoResidualRecuperacaoCreditoService, GerarBoletoResidualRecuperacaoCreditoService>(lifestyle);
        }

        private static void RegisterIndicador(Container container, Lifestyle lifestyle)
        {
            container.Register<IIndicadorDividaAtivaAdmAReceberService, IndicadorDividaAtivaAdmAReceberService>(lifestyle);
            container.Register<IIndicadorDividaAtivaExecutivaAReceberService, IndicadorDividaAtivaExecutivaAReceberService>(lifestyle);
        }
    }
}