namespace CrossCutting.Logic
{
    using Application.Interfaces.Modules.DividaAtiva.Interessado;
    using Application.Logic.DividaAtiva.Interessado;
    using Application.Interfaces.Modules.Indicador.DividaAtiva;
    using Application.Logic.Indicador.DividaAtiva;
    using Application.Interfaces.Modules.DividaAtiva.Livro;
    using Application.Logic.DividaAtiva.Livro;
    using Application.Interfaces.Modules.Reuniao.Incumbencia;
    using Application.Logic.Reuniao.Incumbencia;
    using Application.Interfaces.Modules.Administracao;
    using Application.Interfaces.Modules.Administracao.Area;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Administracao.Servico;
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Art.ArtSubstituicao;
    using Application.Interfaces.Modules.Art.Atividade;
    using Application.Interfaces.Modules.Art.Cub;
    using Application.Interfaces.Modules.Art.RepositorioNacional;
    using Application.Interfaces.Modules.Art.Tos;
    using Application.Interfaces.Modules.Art.Tos.DePara;
    using Application.Interfaces.Modules.Atendimento.Certidao.PF;
    using Application.Interfaces.Modules.Atendimento.Certidao.PJ;
    using Application.Interfaces.Modules.Atendimento.Processo;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.Arquivo;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento;
    using Application.Interfaces.Modules.Cadastro.Arquivo.Documento.Manutencao;
    using Application.Interfaces.Modules.Cadastro.Avaliacao;
    using Application.Interfaces.Modules.Cadastro.Calendario;
    using Application.Interfaces.Modules.Cadastro.Cartorio;
    using Application.Interfaces.Modules.Cadastro.Correios;
    using Application.Interfaces.Modules.Cadastro.Estrutura;
    using Application.Interfaces.Modules.Cadastro.Feriado;
    using Application.Interfaces.Modules.Cadastro.Judicial;
    using Application.Interfaces.Modules.Cadastro.Noticia;
    using Application.Interfaces.Modules.Cadastro.Pessoa.Simplificada;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Cadastro.Postagem;
    using Application.Interfaces.Modules.Cadastro.RenovacaoTerco;
    using Application.Interfaces.Modules.Cadastro.Restricao;
    using Application.Interfaces.Modules.Diaria;
    using Application.Interfaces.Modules.Diaria.AlcadaAprovacao;
    using Application.Interfaces.Modules.Diaria.Autorizacao;
    using Application.Interfaces.Modules.Diaria.Cotacao;
    using Application.Interfaces.Modules.Diaria.DeslocamentoTerrestre;
    using Application.Interfaces.Modules.Diaria.DevolucaoValor;
    using Application.Interfaces.Modules.Diaria.Especie;
    using Application.Interfaces.Modules.Diaria.Manutencao.Cotacao;
    using Application.Interfaces.Modules.Diaria.Manutencao.Financeiro;
    using Application.Interfaces.Modules.Diaria.Manutencao.Solicitacao;
    using Application.Interfaces.Modules.Diaria.PrestacaoConta;
    using Application.Interfaces.Modules.Diaria.Reembolso;
    using Application.Interfaces.Modules.Diaria.Solicitacao;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa;
    using Application.Interfaces.Modules.DividaAtiva.Administrativa.Manutencao;
    using Application.Interfaces.Modules.DividaAtiva.ConsultaPublica;
    using Application.Interfaces.Modules.DividaAtiva.Executiva;
    using Application.Interfaces.Modules.DividaAtiva.Executiva.Manutencao;
    using Application.Interfaces.Modules.DividaAtiva.MemoriaCalculo;
    using Application.Interfaces.Modules.DividaAtiva.TermoConfissao;
    using Application.Interfaces.Modules.DividaAtiva.TermoConfissao.Manutencao;
    using Application.Interfaces.Modules.Eleicao;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.Interfaces.Modules.Financeiro.TituloFinanceiro;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Application.Interfaces.Modules.Fiscalizacao.Comunicado;
    using Application.Interfaces.Modules.Fiscalizacao.DefesaRecurso;
    using Application.Interfaces.Modules.Fiscalizacao.DefesaRecurso.Consulta;
    using Application.Interfaces.Modules.Fiscalizacao.Endereco;
    using Application.Interfaces.Modules.Fiscalizacao.Ficha;
    using Application.Interfaces.Modules.GestaoDocumento;
    using Application.Interfaces.Modules.GestaoPessoal.Colaborador;
    using Application.Interfaces.Modules.GestaoPessoal.Folha;
    using Application.Interfaces.Modules.GestaoPessoal.Holerite;
    using Application.Interfaces.Modules.GestaoPessoal.Ramal;
    using Application.Interfaces.Modules.GestaoPessoal.VetorRH;
    using Application.Interfaces.Modules.Manifesto;
    using Application.Interfaces.Modules.Postagem;
    using Application.Interfaces.Modules.Processo;
    using Application.Interfaces.Modules.Processo.Administrativo;
    using Application.Interfaces.Modules.Processo.Administrativo.Classificacao;
    using Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica;
    using Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica.Documento;
    using Application.Interfaces.Modules.Processo.Administrativo.ControlePostagem;
    using Application.Interfaces.Modules.Processo.Administrativo.ControlePostagem.Manutencao;
    using Application.Interfaces.Modules.Processo.Administrativo.Manutencao;
    using Application.Interfaces.Modules.Processo.Atendimento.Manutencao;
    using Application.Interfaces.Modules.Processo.AutoInfracao;
    using Application.Interfaces.Modules.Processo.AutoInfracao.ConsultaPublica;
    using Application.Interfaces.Modules.Processo.AutoInfracao.Distribuicao;
    using Application.Interfaces.Modules.Processo.AutoInfracao.Manutencao;
    using Application.Interfaces.Modules.Receiturario;
    using Application.Interfaces.Modules.Receiturario.Bloco;
    using Application.Interfaces.Modules.Receiturario.Credenciamento;
    using Application.Interfaces.Modules.Receiturario.Externa;
    using Application.Interfaces.Modules.RecuperacaoCredito;
    using Application.Interfaces.Modules.RecuperacaoCredito.Manutencao;
    using Application.Interfaces.Modules.Reuniao.Agenda;
    using Application.Interfaces.Modules.Reuniao.Convocacao;
    using Application.Interfaces.Modules.Reuniao.Convocacao.Convocado;
    using Application.Interfaces.Modules.Reuniao.Pauta;
    using Application.Interfaces.Modules.Reuniao.Votacao;
    using Application.Interfaces.Modules.SistemaLegado.Art;
    using Application.Interfaces.Modules.SistemaLegado.Cadastro;
    using Application.Interfaces.Modules.SistemaLegado.Financeiro;
    using Application.Interfaces.Modules.SistemaLegado.Juridico;
    using Application.Interfaces.Modules.SistemaLegado.Portal;
    using Application.Interfaces.Modules.Tarefa;
    using Application.Interfaces.Modules.Tarefa.Manutencao;
    using Application.Logic.Administracao;
    using Application.Logic.Administracao.Area;
    using Application.Logic.Administracao.Notificacao;
    using Application.Logic.Administracao.Servico;
    using Application.Logic.Anuidade;
    using Application.Logic.Anuidade.BaixaAnuidadeOutroCrea;
    using Application.Logic.Anuidade.Cobranca;
    using Application.Logic.Anuidade.Empresa;
    using Application.Logic.Anuidade.Profissional;
    using Application.Logic.Art;
    using Application.Logic.Art.ArtSubstituicao;
    using Application.Logic.Art.Atividade;
    using Application.Logic.Art.Cub;
    using Application.Logic.Art.Emissao;
    using Application.Logic.Art.Manutencao;
    using Application.Logic.Art.RepositorioNacional;
    using Application.Logic.Art.Tos;
    using Application.Logic.Art.Tos.DePara;
    using Application.Logic.Atendimento.Certidao.PF;
    using Application.Logic.Atendimento.Certidao.PJ;
    using Application.Logic.Atendimento.Processo;
    using Application.Logic.Autenticacao;
    using Application.Logic.Cadastro;
    using Application.Logic.Cadastro.Arquivo;
    using Application.Logic.Cadastro.Arquivo.Documento;
    using Application.Logic.Cadastro.Arquivo.Documento.Manutencao;
    using Application.Logic.Cadastro.Avaliacao;
    using Application.Logic.Cadastro.Calendario;
    using Application.Logic.Cadastro.Cartorio;
    using Application.Logic.Cadastro.Correios;
    using Application.Logic.Cadastro.Estrutura;
    using Application.Logic.Cadastro.Feriado;
    using Application.Logic.Cadastro.Judicial;
    using Application.Logic.Cadastro.Noticia;
    using Application.Logic.Cadastro.Pessoa.Simplificada;
    using Application.Logic.Cadastro.PessoaFisica;
    using Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema.Conselheiro;
    using Application.Logic.Cadastro.PessoaJuridica;
    using Application.Logic.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Logic.Cadastro.Postagem;
    using Application.Logic.Cadastro.RenovacaoTerco;
    using Application.Logic.Cadastro.Retricao;
    using Application.Logic.Diaria;
    using Application.Logic.Diaria.AlcadaAprovacao;
    using Application.Logic.Diaria.Autorizacao;
    using Application.Logic.Diaria.Cotacao;
    using Application.Logic.Diaria.DeslocamentoTerrestre;
    using Application.Logic.Diaria.DevolucaoValor;
    using Application.Logic.Diaria.Especie;
    using Application.Logic.Diaria.Manutencao.Cotacao;
    using Application.Logic.Diaria.Manutencao.Financeiro;
    using Application.Logic.Diaria.Manutencao.Solicitacao;
    using Application.Logic.Diaria.PrestacaoConta;
    using Application.Logic.Diaria.Reembolso;
    using Application.Logic.Diaria.Solicitacao;
    using Application.Logic.DividaAtiva.Administrativa;
    using Application.Logic.DividaAtiva.Administrativa.Fisica;
    using Application.Logic.DividaAtiva.Administrativa.Manutencao;
    using Application.Logic.DividaAtiva.ConsultaPublica;
    using Application.Logic.DividaAtiva.Executiva;
    using Application.Logic.DividaAtiva.Executiva.Manutencao;
    using Application.Logic.DividaAtiva.MemoriaCalculo;
    using Application.Logic.DividaAtiva.TermoConfissao;
    using Application.Logic.DividaAtiva.TermoConfissao.Manutencao;
    using Application.Logic.Eleicao;
    using Application.Logic.Financeiro;
    using Application.Logic.Financeiro.Boleto;
    using Application.Logic.Financeiro.TituloFinanceiro;
    using Application.Logic.Fiscalizacao.AutoInfracao;
    using Application.Logic.Fiscalizacao.Cadastro;
    using Application.Logic.Fiscalizacao.Comunicado;
    using Application.Logic.Fiscalizacao.DefesaRecurso;
    using Application.Logic.Fiscalizacao.DefesaRecurso.Consulta;
    using Application.Logic.Fiscalizacao.Endereco;
    using Application.Logic.Fiscalizacao.Ficha;
    using Application.Logic.GestaoDocumento;
    using Application.Logic.GestaoDocumento.ProcedimentoOuManual;
    using Application.Logic.GestaoPessoal.Colaborador;
    using Application.Logic.GestaoPessoal.Folha;
    using Application.Logic.GestaoPessoal.Holerite;
    using Application.Logic.GestaoPessoal.Ramal;
    using Application.Logic.GestaoPessoal.VetorRH;
    using Application.Logic.Manifesto.Manutencao;
    using Application.Logic.Postagem;
    using Application.Logic.Processo;
    using Application.Logic.Processo.Administrativo;
    using Application.Logic.Processo.Administrativo.Classificacao;
    using Application.Logic.Processo.Administrativo.ConsultaPublica;
    using Application.Logic.Processo.Administrativo.ConsultaPublica.Documento;
    using Application.Logic.Processo.Administrativo.ControlePostagem;
    using Application.Logic.Processo.Administrativo.ControlePostagem.Manutencao;
    using Application.Logic.Processo.Administrativo.Manutencao;
    using Application.Logic.Processo.Atendimento.Manutencao;
    using Application.Logic.Processo.AutoInfracao;
    using Application.Logic.Processo.AutoInfracao.ConsultaPublica;
    using Application.Logic.Processo.AutoInfracao.Distribuicao;
    using Application.Logic.Processo.AutoInfracao.Manutencao;
    using Application.Logic.Receiturario;
    using Application.Logic.Receiturario.Bloco;
    using Application.Logic.Receiturario.Credenciamento;
    using Application.Logic.Receiturario.Externa;
    using Application.Logic.RecuperacaoCredito;
    using Application.Logic.RecuperacaoCredito.Manutencao;
    using Application.Logic.Reuniao.Agenda;
    using Application.Logic.Reuniao.Convocacao;
    using Application.Logic.Reuniao.Convocacao.Convocado;
    using Application.Logic.Reuniao.Pauta;
    using Application.Logic.Reuniao.Votacao;
    using Application.Logic.SistemaLegado.Art;
    using Application.Logic.SistemaLegado.Cadastro;
    using Application.Logic.SistemaLegado.Financeiro;
    using Application.Logic.SistemaLegado.Juridico;
    using Application.Logic.SistemaLegado.Portal;
    using Application.Logic.Tarefa;
    using Application.Logic.Tarefa.Manutencao;
    using SimpleInjector;
    using Application.Logic.Postagem.DiarioOficial;
    using Application.Interfaces.Modules.Postagem.DiarioOficial;
    using Application.Interfaces.Modules.Autenticacao.Perfil;
    using Application.Logic.Autenticacao.Perfil;

    public static class SimpleInjectorContainerApplication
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

            //
            RegisterIndicador(container, lifestyle);
        }

        private static void RegisterGestaoDocumento(Container container, Lifestyle lifestyle)
        {
            container.Register<IGeDocApplication, GeDocApplication>(lifestyle);
            container.Register<IConsultaGeDocApplication, ConsultaGeDocApplication>(lifestyle);
            container.Register<IGeDocPalavraChaveApplication, GeDocPalavraChaveApplication>(lifestyle);
            container.Register<IConsultaProcedimentoOuManualApplication, ConsultaProcedimentoOuManualApplication>(lifestyle);
            container.Register<IConsultaPublicaProcedimentoOuManualApplication, ConsultaPublicaProcedimentoOuManualApplication>(lifestyle);
        }
        private static void RegisterOuvidoria(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaManifestoApplication, ConsultaManifestoApplication>(lifestyle);
            container.Register<IConsultaManifestoInteressadoApplication, ConsultaManifestoInteressadoApplication>(lifestyle);
        }
        private static void RegisterReuniao(Container container, Lifestyle lifestyle)
        {
            container.Register<IAgendaReuniaoApplication, AgendaReuniaoApplication>(lifestyle);
            container.Register<IConsultaAgendaReuniaoApplication, ConsultaAgendaReuniaoApplication>(lifestyle);
            container.Register<IConsultaEstruturaBasicaApplication, ConsultaEstruturaBasicaApplication>(lifestyle);
            container.Register<IReuniaoConfiguradorPautaApplication, ReuniaoConfiguradorPautaApplication>(lifestyle);
            container.Register<IReuniaoPautaApplication, ReuniaoPautaApplication>(lifestyle);
            container.Register<IReuniaoConvocadoApplication, ReuniaoConvocadoApplication>(lifestyle);
            container.Register<IReuniaoConvocacaoApplication, ReuniaoConvocacaoApplication>(lifestyle);
            container.Register<IConsultaConvocacoesConvocadoReuniaoApplication, ConsultaConvocacoesConvocadoReuniaoApplication>(lifestyle);
            container.Register<IReuniaoApplication, ReuniaoApplication>(lifestyle);
            container.Register<IConsultaReuniaoApplication,ConsultaReuniaoApplication>(lifestyle);
            container.Register<IIncumbenciaReuniaoApplication, IncumbenciaReuniaoApplication>(lifestyle);
            container.Register<IConsultaReuniaoVotacaoItemApplication,ConsultaReuniaoVotacaoItemApplication>(lifestyle);
        }
        private static void RegisterDiaria(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaDiariaAlcadaAprovacaoApplication, ConsultaDiariaAlcadaAprovacaoApplication>(lifestyle);
            container.Register<IDiariaAlcadaAprovacaoApplication, DiariaAlcadaAprovacaoApplication>(lifestyle);
            container.Register<IConsultaDiariaEspeciePagamentoApplication, ConsultaDiariaEspeciePagamentoApplication>(lifestyle);
            container.Register<IDiariaEspeciePagamentoApplication, DiariaEspeciePagamentoApplication>(lifestyle);
            container.Register<IDiariaAutorizadorApplication, DiariaAutorizadorApplication>(lifestyle);
            container.Register<IConsultaDiariaDeslocamentoTerrestreApplication, ConsultaDiariaDeslocamentoTerrestreApplication>(lifestyle);
            container.Register<IDiariaDeslocamentoTerrestreApplication, DiariaDeslocamentoTerrestreApplication>(lifestyle);
            container.Register<IConsultaDiariaSolicitacaoApplication, ConsultaDiariaSolicitacaoApplication>(lifestyle);
            container.Register<IDiariaSolicitacaoApplication, DiariaSolicitacaoApplication>(lifestyle);
            container.Register<IConsultaDiariaAprovacaoApplication, ConsultaDiariaAprovacaoApplication>(lifestyle);
            container.Register<IDiariaMotivoApplication, DiariaMotivoApplication>(lifestyle);
            container.Register<IConsultaDisponibilidadeOrcamDiariaApplication, ConsultaDisponibilidadeOrcamDiariaApplication>(lifestyle);
            container.Register<IConsultaDiariaAutorizacaoApplication, ConsultaDiariaAutorizacaoApplication>(lifestyle);
            container.Register<IConsultaDiariaAguardandoPagamentoApplication, ConsultaDiariaAguardandoPagamentoApplication>(lifestyle);
            container.Register<IConsultaDiariaPrestacaoContaAguardandoAnaliseApplication, ConsultaDiariaPrestacaoContaAguardandoAnaliseApplication>(lifestyle);
            container.Register<IDiariaPrestacaoContaApplication, DiariaPrestacaoContaApplication>(lifestyle);
            container.Register<IDiariaDevolucaoValorApplication, DiariaDevolucaoValorApplication>(lifestyle);
            container.Register<IConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication, ConsultaBeneficiarioSolicitacaoDiariaAguardandoPrestarContasApplication>(lifestyle);
            container.Register<IConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication, ConsultaBeneficiarioSolicitacaoDiariaAguardandoDevolucaoValorApplication>(lifestyle);
            container.Register<IConsultaDiariaGestaoFinanceiroApplication, ConsultaDiariaGestaoFinanceiroApplication>(lifestyle);
            container.Register<IConsultaDiariaBloqueioBeneficiarioApplication, ConsultaDiariaBloqueioBeneficiarioApplication>(lifestyle);
            container.Register<IConsultaDiariaDesbloqueioBeneficiarioApplication, ConsultaDiariaDesbloqueioBeneficiarioApplication>(lifestyle);
            container.Register<IConsultaDiariaGestaoCotacaoPassagensApplication, ConsultaDiariaGestaoCotacaoPassagensApplication>(lifestyle);
            container.Register<IDiariaCotacaoPassagemApplication, DiariaCotacaoPassagemApplication>(lifestyle);
            container.Register<IConsultaCotacaoAguardandoAutorizacaoApplication, ConsultaCotacaoAguardandoAutorizacaoApplication>(lifestyle);
            container.Register<IDiariaReembolsoApplication, DiariaReembolsoApplication>(lifestyle);
            container.Register<IConsultaDiariaAutorizacaoReembolsoApplication, ConsultaDiariaAutorizacaoReembolsoApplication>(lifestyle);
            container.Register<IConsultaDemonstrativoDiariaSolicitacaoApplication, ConsultaDemonstrativoDiariaSolicitacaoApplication>(lifestyle);
            container.Register<IDiariaDocumentoApplication, DiariaDocumentoApplication>(lifestyle);
            container.Register<IConsultaConferenciaDiariaPrestacaoContaApplication, ConsultaConferenciaDiariaPrestacaoContaApplication>(lifestyle);
        }
        private static void RegisterAdministracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IConfiguracaoSistemaApplication, ConfiguracaoSistemaApplication>(lifestyle);
            container.Register<IVersaoApplication, VersaoApplication>(lifestyle);
            container.Register<IAreaApplication, AreaApplication>(lifestyle);
            container.Register<IConsultaAreaApplication, ConsultaAreaApplication>(lifestyle);
            container.Register<IServicoApplication, ServicoApplication>(lifestyle);
            container.Register<IConsultaServicoApplication, ConsultaServicoApplication>(lifestyle);
            container.Register<ICargoApplication, CargoApplication>(lifestyle);
            container.Register<IPainelControleWbsApplication, PainelControleWbsApplication>(lifestyle);
            container.Register<IConsultaCaixaEntradaNotificacaoApplication, ConsultaCaixaEntradaNotificacaoApplication>(lifestyle);
            container.Register<IConsultaNotificacaoApplication, ConsultaNotificacaoApplication>(lifestyle);
            container.Register<INotificacaoApplication, NotificacaoApplication>(lifestyle);
            container.Register<IConfiguracaoModuloApplication, ConfiguracaoModuloApplication>(lifestyle);
        }
        private static void RegisterAnuidade(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaAnuidadeCobrancaApplication, ConsultaAnuidadeCobrancaApplication>(lifestyle);
            container.Register<IAnuidadeCobrancaApplication, AnuidadeCobrancaApplication>(lifestyle);
            container.Register<IPesquisaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication, ConsultaEmpresaProfissionalParaGerarCobrancaAnuidadeApplication>(lifestyle);
            container.Register<IConsultaAnuidadeCobrancaParaEnviarParaDividaApplication, ConsultaAnuidadeCobrancaParaEnviarParaDividaApplication>(lifestyle);
        }
        private static void RegisterArt(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtApplication, ArtApplication>(lifestyle);
            container.Register<IArtMotivoIndeferimentoSubstituicaoApplication, ArtMotivoIndeferimentoSubstituicaoApplication>(lifestyle);
            container.Register<IArtSubstituicaoApplication, ArtSubstituicaoApplication>(lifestyle);
            container.Register<IConsultaArtSubstituicaoApplication, ConsultaArtSubstituicaoApplication>(lifestyle);
            container.Register<IConsultaArtApplication, ConsultaArtApplication>(lifestyle);
            container.Register<IConsultaAtividadeArtApplication, ConsultaAtividadeArtApplication>(lifestyle);
            container.Register<ICubAtividadeTipoObraServicoArtApplication, CubAtividadeTipoObraServicoArtApplication>(lifestyle);
            container.Register<IPesquisaCubAtividadeTipoObraServicoArtApplication, PesquisaCubAtividadeTipoObraServicoArtApplication>(lifestyle);
            container.Register<IGrupoArtApplication, GrupoArtApplication>(lifestyle);
            container.Register<ITipoObraServicoArtApplication, TipoObraServicoArtApplication>(lifestyle);
            container.Register<IReferenciaCalculoCubApplication, ReferenciaCalculoCubApplication>(lifestyle);
            container.Register<IGeraArtNacionalApplication, GeraArtNacionalApplication>(lifestyle);
            container.Register<IConsultaDeParaTOSApplication, ConsultaDeParaTOSApplication>(lifestyle);
            container.Register<IDeParaTipoObraServicoArtApplication, DeParaTipoObraServicoArtApplication>(lifestyle);
            container.Register<IEmissaoArtApplication, EmissaoArtApplication>(lifestyle);
            container.Register<INivelOperacaoArtApplication, NivelOperacaoArtApplication>(lifestyle);
            container.Register<IFinalidadeArtApplication, FinalidadeArtApplication>(lifestyle);
            container.Register<IUnidadeAtividadeArtApplication, UnidadeAtividadeArtApplication>(lifestyle);
            container.Register<IUnidadeAdministrativaApplication, UnidadeAdministrativaApplication>(lifestyle);
            container.Register<IContratanteArtApplication, ContratanteArtApplication>(lifestyle);
            container.Register<IConsultaPublicaArtApplication, ConsultaPublicaArtApplication>(lifestyle);
            container.Register<IConsultaArtSolicitacaoApplication, ConsultaArtSolicitacaoApplication>(lifestyle);
            container.Register<IConsultaArtFiscalizacaoApplication, ConsultaArtFiscalizacaoApplication>(lifestyle);
            container.Register<IConsultaDeParaTOSProfissionalApplication, ConsultaDeParaTOSProfissionalApplication>(lifestyle);
            container.Register<IArtJsonSincronizacaoMobileApplication, ArtJsonSincronizacaoMobileApplication>(lifestyle);
        }
        private static void RegisterCadastro(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaPessoaFisicaApplication, ConsultaPessoaFisicaApplication>(lifestyle);
            container.Register<IOrgaoEmissorApplication,OrgaoEmissorApplication>(lifestyle);
            container.Register<IAnexoApplication, AnexoApplication>(lifestyle);
            container.Register<IProtocoloApplication, ProtocoloApplication>(lifestyle);
            container.Register<IProfissionalSistemaApplication, ProfissionalSistemaApplication>(lifestyle);
            container.Register<IConselheiroProfissionalSistemaApplication, ConselheiroProfissionalSistemaApplication>(lifestyle);
            container.Register<IEmpresaSistemaApplication, EmpresaSistemaApplication>(lifestyle);
            container.Register<IPessoaApplication, PessoaApplication>(lifestyle);
            container.Register<IMunicipioApplication, MunicipioApplication>(lifestyle);
            container.Register<INoticiaApplication, NoticiaApplication>(lifestyle);
            container.Register<IConsultaNoticiaApplication, ConsultaNoticiaApplication>(lifestyle);
            container.Register<IConsultaNoticiaHomeApplication, ConsultaNoticiaHomeApplication>(lifestyle);
            container.Register<IProfissionalTituloRenovacaoTercoApplication, ProfissionalTituloRenovacaoTercoApplication>(lifestyle);
            container.Register<IConsultaDocumentoApplication, ConsultaDocumentoApplication>(lifestyle);
            container.Register<IDocumentoApplication, DocumentoApplication>(lifestyle);
            container.Register<IMensagemPadraoApplication, MensagemPadraoApplication>(lifestyle);
            container.Register<IConsultaPessoaSimplificadaApplication, ConsultaPessoaSimplificadaApplication>(lifestyle);
            container.Register<IPessoaSimplificadaApplication, PessoaSimplificadaApplication>(lifestyle);
            container.Register<IPessoaJuridicaApplication, PessoaJuridicaApplication>(lifestyle);
            container.Register<IMotivoDevolucaoArApplication, MotivoDevolucaoArApplication>(lifestyle);
            container.Register<IConsultaRelatorioPostagemApplication, ConsultaRelatorioPostagemApplication>(lifestyle);
            container.Register<IOrgaoJulgadorApplication, OrgaoJulgadorApplication>(lifestyle);
            container.Register<IConsultaOrgaoJulgadorApplication, ConsultaOrgaoJulgadorApplication>(lifestyle);
            container.Register<IProfissionalSistemaSituacaoConfeaApplication, ProfissionalSistemaSituacaoConfeaApplication>(lifestyle);
            container.Register<IConsultaCartorioApplication, ConsultaCartorioApplication>(lifestyle);
            container.Register<ICartorioApplication, CartorioApplication>(lifestyle);
            container.Register<IPessoaFisicaApplication, PessoaFisicaApplication>(lifestyle);
            container.Register<IFaixaPontuacaoEmpresaEspecialApplication, FaixaPontuacaoEmpresaEspecialApplication>(lifestyle);
            container.Register<IConsultaApontamentoApplication, ConsultaApontamentoApplication>(lifestyle);
            container.Register<ITarefaApplication, TarefaApplication>(lifestyle);
            container.Register<IConsultaClassificacaoTarefaApplication, ConsultaClassificacaoTarefaApplication>(lifestyle);
            container.Register<IConsultaAnotacaoTarefaApplication, ConsultaAnotacaoTarefaApplication>(lifestyle);
            container.Register<IConsultaDestinoTarefaApplication, ConsultaDestinoTarefaApplication>(lifestyle);
            container.Register<IConsultaOrigemTarefaApplication, ConsultaOrigemTarefaApplication>(lifestyle);
            container.Register<IConsultaMinhasTarefasApplication, ConsultaMinhasTarefasApplication>(lifestyle);
            container.Register<IValorApplication, ValorApplication>(lifestyle);
            container.Register<IConsultaAvaliacaoApplication, ConsultaAvaliacaoApplication>(lifestyle);
            container.Register<IEntidadeClasseApplication, EntidadeClasseApplication>(lifestyle);
            container.Register<IConvenioApplication, ConvenioApplication>(lifestyle);
            container.Register<ICalendarioApplication, CalendarioApplication>(lifestyle);
            container.Register<IConsultaProfissionalSistemaAnalistaTecnicoApplication, ConsultaProfissionalSistemaAnalistaTecnicoApplication>(lifestyle);
            container.Register<IProfissionalSistemaAutorizacaoAnalistaTecnicoApplication, ProfissionalSistemaAutorizacaoAnalistaTecnicoApplication>(lifestyle);
            container.Register<IOpcaoRenovacaoTercoApplication, OpcaoRenovacaoTercoApplication>(lifestyle);
            container.Register<IConsultaProfissionalSistemaApplication, ConsultaProfissionalSistemaApplication>(lifestyle);
            container.Register<IConsultaConselheiroApplication, ConsultaConselheiroApplication>(lifestyle);
            container.Register<ICalendarioRenovacaoTercoApplication, CalendarioRenovacaoTercoApplication>(lifestyle);
            container.Register<IMotivoApplication, MotivoApplication>(lifestyle);
            container.Register<IConsultaCalendarioApplication, ConsultaCalendarioApplication>(lifestyle);
            container.Register<IEstruturaBasicaApplication, EstruturaBasicaApplication>(lifestyle);
            container.Register<IFeriadoApplication, FeriadoApplication>(lifestyle);
            container.Register<IConsultaFeriadoAnoApplication, ConsultaFeriadoAnoApplication>(lifestyle);
            container.Register<IRestricaoApplication, RestricaoApplication>(lifestyle);
            container.Register<ITituloProfissionalApplication, TituloProfissionalApplication>(lifestyle);
            container.Register<IConsultaRestricaoApplication, ConsultaRestricaoApplication>(lifestyle);
            container.Register<IProfissionalSistemaJsonSincronizacaoMobileApplication, ProfissionalSistemaJsonSincronizacaoMobileApplication>(lifestyle);
        }
        private static void RegisterDividaAtiva(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaDividaAtivaAdministrativaApplication, ConsultaDividaAtivaAdministrativaApplication>(lifestyle);
            container.Register<IDividaAtivaAdmFisicaApplication, DividaAtivaAdmFisicaApplication>(lifestyle);
            container.Register<IConsultaDividaAtivaTermoConfissaoApplication, ConsultaDividaAtivaTermoConfissaoApplication>(lifestyle);
            container.Register<IDividaAtivaTermoConfissaoApplication, DividaAtivaTermoConfissaoApplication>(lifestyle);
            container.Register<IConsultaDividaAtivaExecutivaApplication, ConsultaDividaAtivaExecutivaApplication>(lifestyle);
            container.Register<IDividaAtivaCobrancaExecucaoFiscalApplication, DividaAtivaCobrancaExecucaoFiscalApplication>(lifestyle);
            container.Register<IDividaAtivaAdmApplication, DividaAtivaAdmApplication>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaAnuidadeApplication, GerarProcessoDividaAtivaAnuidadeApplication>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaAutoInfracaoApplication, GerarProcessoDividaAtivaAutoInfracaoApplication>(lifestyle);
            container.Register<IConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication, ConsultaProcessosAIAguardandoGeracaoDividaAtivaApplication>(lifestyle);
            container.Register<IAtualizarAndamentoDividaAtivaAdmApplication, AtualizarAndamentoDividaAtivaAdmApplication>(lifestyle);
            container.Register<IConsultaPublicaDividaAtivaAdmApplication, ConsultaPublicaDividaAtivaAdmApplication>(lifestyle);
            container.Register<IConsultaInteressadoDividaAtivaAdministrativaApplication, ConsultaInteressadoDividaAtivaAdministrativaApplication>(lifestyle);
            container.Register<IConsultaInteressadoDividaAtivaExecutivaApplication, ConsultaInteressadoDividaAtivaExecutivaApplication>(lifestyle);
            container.Register<IConsultaInteressadoDividaAtivaTermoConfissaoApplication, ConsultaInteressadoDividaAtivaTermoConfissaoApplication>(lifestyle);
            container.Register<IConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication, ConsultaExecutadosParaEnvioDividaAtivaExecutivaApplication>(lifestyle);
            container.Register<IExecucaoFiscalAcompanhamentoTipoApplication, ExecucaoFiscalAcompanhamentoTipoApplication>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaRecuperacaoCreditoApplication, GerarProcessoDividaAtivaRecuperacaoCreditoApplication>(lifestyle);
            container.Register<IDividaAtivaMemoriaCalculoApplication, DividaAtivaMemoriaCalculoApplication>(lifestyle);
            container.Register<IGerarProcessoDividaAtivaTermoConfissaoApplication, GerarProcessoDividaAtivaTermoConfissaoApplication>(lifestyle);
            container.Register<IDividaAtivaLivroApplication, DividaAtivaLivroApplication>(lifestyle);
            container.Register<IConsultaDividaAtivaLivroApplication, ConsultaDividaAtivaLivroApplication>(lifestyle);
            container.Register<IConsultaDividaAtivaInsteressadoApplication, ConsultaDividaAtivaInsteressadoApplication>(lifestyle);
        }
        private static void RegisterEleicao(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaLocalVotacaoApplication, ConsultaLocalVotacaoApplication>(lifestyle);
            container.Register<ICalendarioEleitoralApplication, CalendarioEleitoralApplication>(lifestyle);
            container.Register<IOpcaoLocalVotacaoApplication, OpcaoLocalVotacaoApplication>(lifestyle);
        }
        private static void RegisterFiscalizacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IDefesaRecursoApplication, DefesaRecursoApplication>(lifestyle);
            container.Register<IConsultaDefesaRecursoApplication, DefesaRecursoApplicationConsulta>(lifestyle);
            container.Register<IArtRrtDefesaRecursoApplication, ArtRrtDefesaRecursoApplication>(lifestyle);
            container.Register<IDefesaComunicadoFiscalizacaoApplication, DefesaComunicadoFiscalizacaoApplication>(lifestyle);
            container.Register<IConsultaPublicaComunicadoFiscalizacaoApplication, ConsultaPublicaComunicadoFiscalizacaoApplication>(lifestyle);
            container.Register<IEnderecoFiscalizacaoApplication, EnderecoFiscalizacaoApplication>(lifestyle);
            container.Register<IConsultaEnderecoFiscalizacaoApplication, ConsultaEnderecoFiscalizacaoApplication>(lifestyle);
            container.Register<IMotivoFiscalizacaoApplication, MotivoFiscalizacaoApplication>(lifestyle);
            container.Register<IAtividadeFiscalizadaApplication, AtividadeFiscalizadaApplication>(lifestyle);
            container.Register<IFaseExecucaoFiscalizacaoApplication, FaseExecucaoFiscalizacaoApplication>(lifestyle);
            container.Register<IFichaVisitaApplication, FichaVisitaApplication>(lifestyle);
            container.Register<IFichaVisitaMobileLogTransmissaoApplication, FichaVisitaMobileLogTransmissaoApplication>(lifestyle);
            container.Register<IIrregularidadeFiscalizadaApplication, IrregularidadeFiscalizadaApplication>(lifestyle);
            container.Register<IAutoInfracaoApplication, AutoInfracaoApplication>(lifestyle);
            container.Register<IPenalidadeApplication, PenalidadeApplication>(lifestyle);
            container.Register<IConsultaAutoInfracaoParaPublicarDiarioOficiailApplication, ConsultaAutoInfracaoParaPublicarDiarioOficiailApplication>(lifestyle);
        }
        private static void RegisterFinanceiro(Container container, Lifestyle lifestyle)
        {
            container.Register<IAnuidadeEmpresaApplication, AnuidadeEmpresaApplication>(lifestyle);
            container.Register<IAtualizarAnuidadeApplication, AtualizarAnuidadeApplication>(lifestyle);
            container.Register<IValidaAnuidadeEmpresaApplication, ValidaAnuidadeEmpresaApplication>(lifestyle);
            container.Register<IGeraAnuidadeProfissionalApplication, GeraAnuidadeProfissionalApplication>(lifestyle);
            container.Register<IParcelarAnuidadeApplication, ParcelarAnuidadeApplication>(lifestyle);
            container.Register<IAnuidadeAutomaticaAuditoriaApplication, AnuidadeAutomaticaAuditoriaApplication>(lifestyle);
            container.Register<IAnuidadeProfissionalApplication, AnuidadeProfissionalApplication>(lifestyle);
            container.Register<IValidaAnuidadeProfissionalApplication, ValidaAnuidadeProfissionalApplication>(lifestyle);
            container.Register<ITituloFinanceiroApplication, TituloFinanceiroApplication>(lifestyle);
            container.Register<IGeraAnuidadeEmpresaApplication, GeraAnuidadeEmpresaApplication>(lifestyle);
            container.Register<IRenegociacaoAnuidadeApplication, RenegociacaoAnuidadeApplication>(lifestyle);
            container.Register<ISolicitacaoBaixaAnuidadeApplication, SolicitacaoBaixaAnuidadeApplication>(lifestyle);
            container.Register<IConsultaSolicitacaoBaixaAnuidadeApplication, ConsultaSolicitacaoBaixaAnuidadeApplication>(lifestyle);
            container.Register<IAnuidadeApplication, AnuidadeApplication>(lifestyle);
            container.Register<IBoletoApplication, BoletoApplication>(lifestyle);
            container.Register<ITipoCriterioCobrancaApplication, TipoCriterioCobrancaApplication>(lifestyle);
            container.Register<ITransmitirBoletoApplication, TransmitirBoletoApplication>(lifestyle);
            container.Register<IBancoApplication, BancoApplication>(lifestyle);
            container.Register<ICriterioCobrancaApplication, CriterioCobrancaApplication>(lifestyle);
            container.Register<IConsultaTituloFinanceiroApplication, ConsultaTituloFinanceiroApplication>(lifestyle);
            container.Register<IProcessamentoAposRecebimentoDeRetornoBancarioApplication, ProcessamentoAposRecebimentoDeRetornoBancarioApplication>(lifestyle);
            container.Register<IAtualizarAnuidadeBaixadaPorRetornoOnlineApplication, AtualizarAnuidadeBaixadaPorRetornoOnlineApplication>(lifestyle);
            container.Register<IConsultaBoletoApplication, ConsultaBoletoApplication>(lifestyle);
            container.Register<IConsultaBoletoInteressadoApplication, ConsultaBoletoInteressadoApplication>(lifestyle);
            container.Register<IConsultaPublicaBoletoApplication, ConsultaPublicaBoletoApplication>(lifestyle);
            container.Register<ITituloFinanceiroArtApplication, TituloFinanceiroArtApplication>(lifestyle);
            container.Register<IBoletoNetApplication, BoletoNetApplication>(lifestyle);
            container.Register<IBoletoBancoBrasilLogApiApplication, BoletoBancoBrasilLogApiApplication>(lifestyle);
            container.Register<IBoletoBancoBrasilListaApplication, BoletoBancoBrasilListaApplication>(lifestyle);
        }
        private static void RegisterGestaoPessoal(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaFolhaPagamentoApplication, ConsultaFolhaPagamentoApplication>(lifestyle);
            container.Register<IFolhaPagamentoApplication, FolhaPagamentoApplication>(lifestyle);
            container.Register<ICodigoCalculoApplication, CodigoCalculoApplication>(lifestyle);
            container.Register<IHoleriteApplication, HoleriteApplication>(lifestyle);
            container.Register<IColaboradorApplication, ColaboradorApplication>(lifestyle);
            container.Register<IConsultaColaboradorApplication, ConsultaColaboradorApplication>(lifestyle);
            container.Register<IConsultaRamalGestaoPessoalApplication, ConsultaRamalGestaoPessoalApplication>(lifestyle);
            container.Register<ITipoAfastamentoColaboradorApplication, TipoAfastamentoColaboradorApplication>(lifestyle);
        }
        private static void RegisterSistemaLegado(Container container, Lifestyle lifestyle)
        {
            container.Register<IArtSistemaLegadoApplication, ArtSistemaLegadoApplication>(lifestyle);
            container.Register<IAnuidadeEmpresaSistemaLegadoApplication, AnuidadeEmpresaSistemaLegadoApplication>(lifestyle);
            container.Register<IEmpresaSistemaLegadoApplication, EmpresaSistemaLegadoApplication>(lifestyle);
            container.Register<ICDASistemaLegadoApplication, CDASistemaLegadoApplication>(lifestyle);
            container.Register<IUsuarioPortalLegadoApplication, UsuarioPortalLegadoApplication>(lifestyle);
            container.Register<IBoletoSistemaLegadoApplication, BoletoSistemaLegadoApplication>(lifestyle);
            container.Register<IConsultaArtSistemaLegadoSolicitacaoApplication, ConsultaArtSistemaLegadoSolicitacaoApplication>(lifestyle);
            container.Register<IConsultaArtSistemaLegadoApplication, ConsultaArtSistemaLegadoApplication>(lifestyle);
            container.Register<IArtCidadeSistemaLegadoApplication, ArtCidadeSistemaLegadoApplication>(lifestyle);
            container.Register<IArtEntidadeSistemaLegadoApplication, ArtEntidadeSistemaLegadoApplication>(lifestyle);
            container.Register<IProfissionalSistemaLegadoApplication, ProfissionalSistemaLegadoApplication>(lifestyle);
            container.Register<ITituloProfissionalSistemaLegadoApplication, TituloProfissionalSistemaLegadoApplication>(lifestyle);
        }
        private static void RegisterAutenticacao(Container container, Lifestyle lifestyle)
        {
            container.Register<IUsuarioApplication, UsuarioApplication>(lifestyle);
            container.Register<IUsuarioWbsApplication, UsuarioWbsApplication>(lifestyle);
            container.Register<IMetodoApplication, MetodoApplication>(lifestyle);
            container.Register<IGrupoAcessoPerfilApplication, GrupoAcessoPerfilApplication>(lifestyle);
            container.Register<IPerfilApplication, PerfilApplication>(lifestyle);
            container.Register<IWbsLogAcessoApplication, WbsLogAcessoApplication>(lifestyle);
            container.Register<IUsuarioAcessoGovBrApplication, UsuarioAcessoGovBrApplication>(lifestyle);
            container.Register<IConsultaPerfilApplication, ConsultaPerfilApplication>(lifestyle);
            container.Register<ITokenApplication, TokenApplication>(lifestyle);
        }
        private static void RegisterProcessoAdministrativo(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaProcessoAdministrativoApplication, ConsultaProcessoAdministrativoApplication>(lifestyle);
            container.Register<IProcessoAdministrativoApplication, ProcessoAdministrativoApplication>(lifestyle);
            container.Register<IProcessoAdmInteressadoApplication, ProcessoAdmInteressadoApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmControleAssinaturaApplication, ConsultaProcessoAdmControleAssinaturaApplication>(lifestyle);
            container.Register<IProcessoAdmLogGeracaoPdfApplication, ProcessoAdmLogGeracaoPdfApplication>(lifestyle);
            container.Register<ICienciaDocumentoProcessoAdministrativoApplication, CienciaDocumentoProcessoAdministrativoApplication>(lifestyle);
            container.Register<IProcessoAdmDocumentoApplication, ProcessoAdmDocumentoApplication>(lifestyle);
            container.Register<IConsultaPublicaDocumentoProcessoAdministrativoApplication, ConsultaPublicaDocumentoProcessoAdministrativoApplication>(lifestyle);
            container.Register<IConsultaPublicaProcessoAdministrativoApplication, ConsultaPublicaProcessoAdministrativoApplication>(lifestyle);
            container.Register<ITipoPublicacaoProcessoAdmApplication, TipoPublicacaoProcessoAdmApplication>(lifestyle);
            container.Register<IConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication, ConsultaPublicaTipoPublicacaoProcessoAdministrativoApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmApplication, ConsultaProcessoAdmApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmVincularPostagemApplication, ConsultaProcessoAdmVincularPostagemApplication>(lifestyle);
            container.Register<IProcessoAdmPostagemApplication, ProcessoAdmPostagemApplication>(lifestyle);
            container.Register<IConsultaControlePostagemProcessoAdmApplication, ConsultaControlePostagemProcessoAdmApplication>(lifestyle);
            container.Register<IClassificacaoProcessoAdmApplication, ClassificacaoProcessoAdmApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmDocumentoApplication, ConsultaProcessoAdmDocumentoApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmDocumentoCienciaApplication, ConsultaProcessoAdmDocumentoCienciaApplication>(lifestyle);
            container.Register<IConsultaProcessoAdmAssinaturaJaRealizadaApplication, ConsultaProcessoAdmAssinaturaJaRealizadaApplication>(lifestyle);
        }
        private static void RegisterReceituario(Container container, Lifestyle lifestyle)
        {
            container.Register<IReceitaAgronomicaApplication, ReceitaAgronomicaApplication>(lifestyle);
            container.Register<IConsultaPublicaReceitaAgronomicaApplication, ConsultaPublicaReceitaAgronomicaApplication>(lifestyle);
            container.Register<IConsultaReceitaAgroCredenciamentoApplication, ConsultaReceitaAgroCredenciamentoApplication>(lifestyle);
            container.Register<IReceitaAgroCredenciamentoApplication, ReceitaAgroCredenciamentoApplication>(lifestyle);
            container.Register<IReceitaAgroExternaApplication, ReceitaAgroExternaApplication>(lifestyle);
            container.Register<IConsultaReceitaAgroExternaApplication, ConsultaReceitaAgroExternaApplication>(lifestyle);
            container.Register<IConsultaReceitaAgronomicaApplication, ConsultaReceitaAgronomicaApplication>(lifestyle);
            container.Register<IEmissaoReceitaAgronomicaApplication, EmissaoReceitaAgronomicaApplication>(lifestyle);
            container.Register<ILocalDescarteEmbalagemApplication, LocalDescarteEmbalagemApplication>(lifestyle);
            container.Register<IBlocoReceitaAgronomicaApplication, BlocoReceitaAgronomicaApplication>(lifestyle);
            container.Register<IConsultaBlocoReceitaAgronomicaApplication, ConsultaBlocoReceitaAgronomicaApplication>(lifestyle);
            container.Register<IConsultaPublicaNumeroBlocoReceitaAgronomicaApplication, ConsultaPublicaNumeroBlocoReceitaAgronomicaApplication>(lifestyle);
            container.Register<IUnidadeMedidaAgrotoxicoApplication, UnidadeMedidaAgrotoxicoApplication>(lifestyle);
        }
        private static void RegisterProcessoAutoInfracao(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAutoInfracaoApplication, ProcessoAutoInfracaoApplication>(lifestyle);
            container.Register<IProcessoAIInstanciaJulgadoraApplication, ProcessoAIInstanciaJulgadoraApplication>(lifestyle);
            container.Register<IConsultaProcessoAutoInfracaoApplication, ConsultaProcessoAutoInfracaoApplication>(lifestyle);
            container.Register<IConsultaProcessoAIEmpresaProfissionalApplication, ConsultaProcessoAIEmpresaProfissionalApplication>(lifestyle);
            container.Register<IConsultaPublicaProcessoAIApplication, ConsultaPublicaProcessoAIApplication>(lifestyle);
            container.Register<IConsultaProcessoAutoInfracaoJulgadoApplication, ConsultaProcessoAutoInfracaoJulgadoApplication>(lifestyle);
            container.Register<IDistribuirEmLoteProcessoAIApplication, DistribuirEmLoteProcessoAIApplication>(lifestyle);
            container.Register<IConsultaDistribuicaoLoteProcessoAIApplication, ConsultaDistribuicaoLoteProcessoAIApplication>(lifestyle);
            container.Register<IAtualizarDataPrevisaoTermoInicialProcessoAIApplication, AtualizarDataPrevisaoTermoInicialProcessoAIApplication>(lifestyle);
        }
        private static void RegisterAtendimento(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoAtendimentoApplication, ProcessoAtendimentoApplication>(lifestyle);
            container.Register<IConsultaCertidaoPessoaFisicaApplication, ConsultaCertidaoPessoaFisicaApplication>(lifestyle);
            container.Register<ICertidaoPessoaFisicaApplication, CertidaoPessoaFisicaApplication>(lifestyle);
            container.Register<ICertidaoPessoaJuridicaApplication, CertidaoPessoaJuridicaApplication>(lifestyle);
            container.Register<IConsultaCertidaoPessoaJuridicaApplication, ConsultaCertidaoPessoaJuridicaApplication>(lifestyle);
            container.Register<IConsultaPublicaCertidaoPessoaJuridicaApplication, ConsultaPublicaCertidaoPessoaJuridicaApplication>(lifestyle);
            container.Register<IConsultaPublicaCertidaoPessoaFisicaApplication, ConsultaPublicaCertidaoPessoaFisicaApplication>(lifestyle);
            container.Register<IConsultaCarteiraProfissionalSistemaApplication, ConsultaCarteiraProfissionalSistemaApplication>(lifestyle);
        }
        private static void RegisterProcesso(Container container, Lifestyle lifestyle)
        {
            container.Register<IProcessoMotivoApplication, ProcessoMotivoApplication>(lifestyle);

            RegisterProcessoAdministrativo(container, lifestyle);
            RegisterProcessoAutoInfracao(container, lifestyle);
            RegisterProcessoAtendimento(container, lifestyle);
        }
        private static void RegisterPostagem(Container container, Lifestyle lifestyle)
        {
            container.Register<IControlePostagemApplication, ControlePostagemApplication>(lifestyle);
            container.Register<IPublicacaoDiarioOficialApplication, PublicacaoDiarioOficialApplication>(lifestyle);
            container.Register<IConsultaPublicacaoDiarioOficialApplication, ConsultaPublicacaoDiarioOficialApplication>(lifestyle);
        }
        private static void RegisterProcessoAtendimento(Container container, Lifestyle lifestyle)
        {
            container.Register<IConsultaProcessoAtendimentoAguardandoAprovacaoRelatoApplication, ConsultaProcessoAtendimentoAguardandoRelatoApplication>(lifestyle);
            container.Register<IConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication, ConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication>(lifestyle);
            container.Register<IConsultaProcessoAtendimentoAguardandoValidacaoApplication, ConsultaProcessoAtendimentoAguardandoValidacaoApplication>(lifestyle);
            container.Register<IConsultaProcessoAtendimentoApplication, ConsultaProcessoAtendimentoApplication>(lifestyle);
            container.Register<IConsultaProcessoAtendimentoInteressadoApplication, ConsultaProcessoAtendimentoInteressadoApplication>(lifestyle);
        }
        private static void RegisterRecuperacaoCredito(Container container, Lifestyle lifestyle)
        {
            container.Register<IRecuperacaoCreditoApplication, RecuperacaoCreditoApplication>(lifestyle);
            container.Register<IConsultaRecuperacaoCreditoApplication, ConsultaRecuperacaoCreditoApplication>(lifestyle);
            container.Register<IConsultaInteressadoRecuperacaoCreditoApplication, ConsultaInteressadoRecuperacaoCreditoApplication>(lifestyle);
        }

        private static void RegisterIndicador(Container container, Lifestyle lifestyle)
        {
            container.Register<IIndicadorDividaAtivaAdmAReceberApplication, IndicadorDividaAtivaAdmAReceberApplication>(lifestyle);
            container.Register<IIndicadorDividaAtivaExecutivaAReceberApplication, IndicadorDividaAtivaExecutivaAReceberApplication>(lifestyle);
        }
    }
}