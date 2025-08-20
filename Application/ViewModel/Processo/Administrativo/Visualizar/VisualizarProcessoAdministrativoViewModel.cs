namespace Application.ViewModel.Processo.Administrativo.Visualizar
{
    using Administracao;
    using Administracao.Servico;
    using Autenticacao.Usuario;
    using Base;
    using Cadastro;
    using Documento;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using NivelAcesso;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    public class VisualizarProcessoAdministrativoViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Natureza do Processo:")]
        public ENaturezaProcessoAdministrativo NaturezaProcesso { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocoloFormatado { get; set; }

        [Display(Name = "Data da Geração do Protocolo:")]
        public DateTime? DataGeracaoProtocolo { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public long? ProtocoloID { get; set; }

        public string AreaInteressadaDescricao { get; set; }

        [Display(Name = "Área Interessada:")]
        public int AreaInteressadaID { get; set; }

        [Display(Name = "Área Atual:")]
        public int AreaAtualID { get; set; }

        [Display(Name = "Área de Origem:")]
        public int AreaOrigemID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoProcessoAdministrativo SituacaoValorID { get; set; }

        [Display(Name = "Nível de Acesso:")]
        public ENivelAcessoProcessoAdministrativo NivelAcessoValorID { get; set; }

        [Display(Name = "Serviço:")]
        public int ServicoID { get; set; }

        [Display(Name = "Usuário Recebimento:")]
        public int? UsuarioRecebimentoAtualID { get; set; }

        [Display(Name = "Usuário Atribuição:")]
        public int? UsuarioAtribuicaoID { get; set; }

        [Display(Name = "Motivo:")]
        public int? ProcessoMotivoID { get; set; }

        [Display(Name = "Usuário:")]
        public int UsuarioCadastroID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Última Ação:")]
        public EAcaoProcessoAdministrativo UltimaAcaoValorID { get; set; }

        [Display(Name = "Assunto:")]
        public string Assunto { get; set; }

        [Display(Name = "Classificação:")]
        public string ClassificacaoDescricao { get; set; }
        public int? ClassificacaoProcessoAdmID { get; set; }
        public bool PossuiDocumentosValidosParaMergePDF { get; protected set; }

        public Guid IdGuid => Id;


        public IList<VisualizarProcessoAdmVolumeViewModel> Volumes { get; set; } = new List<VisualizarProcessoAdmVolumeViewModel>();
        public IList<VisualizarProcessoAdmAnexadoViewModel> ProcessosAnexos { get; set; } = new List<VisualizarProcessoAdmAnexadoViewModel>();
        public IEnumerable<ProcessoAdmInteressadoViewModel> Interessados { get; set; } = new List<ProcessoAdmInteressadoViewModel>();
        public IEnumerable<ProcessoAdmMonitorViewModel> Monitores { get; set; } = new List<ProcessoAdmMonitorViewModel>();
        public IEnumerable<ProcessoAdmNivelAcessoViewModel> NivelAcessos { get; set; } = new List<ProcessoAdmNivelAcessoViewModel>();
        public IEnumerable<ProcessoAdmHistoricoViewModel> Historicos { get; set; } = new List<ProcessoAdmHistoricoViewModel>();
        public IList<VisualizarProcessoAdmHistoricoProcessoAnexadoViewModel> HistoricosAnexos { get; set; } = new List<VisualizarProcessoAdmHistoricoProcessoAnexadoViewModel>();
        public IEnumerable<ProcessoAdmRelacionadoViewModel> ProcessosRelacionados => ProcessosOrigemRelacionados.Union(ProcessosDestinoRelacionados);
        public IEnumerable<ProcessoAdmRelacionadoViewModel> ProcessosOrigemRelacionados { get; set; } = new List<ProcessoAdmRelacionadoViewModel>();
        public IEnumerable<ProcessoAdmRelacionadoViewModel> ProcessosDestinoRelacionados { get; set; } = new List<ProcessoAdmRelacionadoViewModel>();
        public IEnumerable<ProcessoAdmTipoPublicacaoViewModel> TipoPublicacoes { get; set; } = new List<ProcessoAdmTipoPublicacaoViewModel>();
        public IEnumerable<ProcessoAdmMonitorViewModel> MonitoresComSituacao(ESituacao situacao) => Monitores.Where(a => a.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmNivelAcessoViewModel> NivelAcessosComSituacao(ESituacao situacao) => NivelAcessos.Where(a => a.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmInteressadoViewModel> InteressadosComSituacao(ESituacao situacao) => Interessados.Where(a => a.SituacaoValorID == situacao);
        public IList<ProcessoAdmDocumentoViewModel> DocumentosEmEdicao { get; set; } = new List<ProcessoAdmDocumentoViewModel>();
        public IEnumerable<ProcessoAdmRelacionadoViewModel> ProcessosRelacionadosComSituacao(ESituacao situacao) => ProcessosRelacionados.Where(x => x.SituacaoValorID == situacao);
        public IEnumerable<ProcessoAdmTipoPublicacaoViewModel> TipoPublicacoesComSituacao(ESituacaoProcessoAdmTipoPublicacao situacao) => TipoPublicacoes.Where(x => x.SituacaoValorID == situacao);

        public ProtocoloViewModel Protocolo { get; set; }
        public UsuarioViewModel UsuarioRecebimentoAtual { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioAtualizacao { get; set; }
        public AreaViewModel AreaAtual { get; set; }
        public AreaViewModel AreaOrigem { get; set; }
        public ServicoViewModel Servico { get; set; }
        public UsuarioViewModel UsuarioAtribuicao { get; set; }

        public bool EstaAtivo => SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO;

        public bool PossuiDocumentosAtivos { get; set; }
        public bool PossuiDocumentosNaoFinalizadosParaAreaAtua { get; set; }
        public bool PodeInserirMonitor => UsuarioEstaLogado && (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Público________Interno || UsuarioLogado.EhFuncionarioDoCrea);
        public bool PodeSerTramitado => UsuarioEstaLogado && EstaAtivo && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UltimaAcaoValorID != EAcaoProcessoAdministrativo.Tramitar;
        public bool PodeSerRecebido => UsuarioEstaLogado && EstaAtivo && !UsuarioRecebimentoAtualID.HasValue && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UltimaAcaoValorID == EAcaoProcessoAdministrativo.Tramitar;
        public bool PodeSerAtribuido => UsuarioEstaLogado && EstaAtivo && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;
        public bool PodeSerAlterado => UsuarioEstaLogado && EstaAtivo && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;
        public bool PodeInteragirNoProcesso => UsuarioEstaLogado && EstaAtivo && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;
        public bool PodeInterromperRemoverImpedimento => PodeRealizarOperacao && new[] { ESituacaoProcessoAdministrativo.ATIVO, ESituacaoProcessoAdministrativo.INTERROMPIDO }.Contains(SituacaoValorID);
        public bool PodeSerArquivadoDesarquivado => PodeRealizarOperacao && new[] { ESituacaoProcessoAdministrativo.ATIVO, ESituacaoProcessoAdministrativo.ARQUIVADO }.Contains(SituacaoValorID);
        public bool PodeAnexar => UsuarioEstaLogado && EstaAtivo && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;
        public bool PodeIncluirOuAlterarDocumento => PodeRealizarOperacao && EstaAtivo;
        public bool PodeGerarPdf => UsuarioEstaLogado && PossuiDocumentosValidosParaMergePDF
                                                      && (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || NivelAcessosComSituacao(ESituacao.ATIVO).Any(na => na.UsuarioID == UsuarioLogado.UsuarioID));
        public bool PodeSolicitarCiencia => SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO && PodeRealizarOperacao;
        public bool RedirecionarIndex { get; set; }
        public bool PodeAssociarTipoPublicacao => PodeInteragirNoProcesso && NivelAcessoValorID == ENivelAcessoProcessoAdministrativo.Público________Externo;
        public bool PodeExcluirAssociacaoTipoPublicacao => UsuarioEstaLogado && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID) && UsuarioRecebimentoAtualID.HasValue;
        private bool PodeRealizarOperacao => UsuarioEstaLogado
                                             && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID)
                                             && UsuarioRecebimentoAtualID.HasValue
                                             && (NivelAcessoValorID != ENivelAcessoProcessoAdministrativo.Restrito || NivelAcessosComSituacao(ESituacao.ATIVO).Any(na => na.UsuarioID == UsuarioLogado.UsuarioID));
    }
}