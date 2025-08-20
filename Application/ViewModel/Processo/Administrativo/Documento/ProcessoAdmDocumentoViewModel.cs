namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using Administracao;
    using Autenticacao.Usuario;
    using Base;
    using Cadastro.Arquivo.Anexo;
    using Cadastro.Arquivo.Anexo.Sumario;
    using Cadastro.Arquivo.Documento;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Visualizar;
    public class ProcessoAdmDocumentoViewModel : BaseViewModel
    {
        public int ProcessoAdmDocumentoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public int? DocumentoID { get; set; }
        public string CodigoVerificador { get; set; }
        public Guid? SumarioAnexoArquivoID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public ESituacaoProcessoAdmDocumento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public bool EhAnexo { get; set; }
        public int AreaCadastroID { get; set; }
        public DateTime? DataVisto { get; set; }
        public int? UsuarioAssinadorID { get; set; }
        public DateTime? DataOperacaoAssinatura { get; set; }
        public string IdentificacaoVisualizacao { get; protected set; }
        public int? ProcessoAdmDocumentoOrigemID { get; protected set; }

        public bool PodeInteragirNoProcesso { get; private set; }
        public bool PodeSolicitarCiencia { get; private set; }

        //Processo ADM
        public int AreaAtualID { get; protected set; }
        public string NumeroProtocoloFormatado { get; set; }
        public bool DeveAssinar => AssinaturasAtivas.Any(x => !x.DataAssinatura.HasValue);
        public bool JaFoiAssinado => AssinaturasAtivas.Any() && AssinaturasAtivas.All(x => x.DataAssinatura.HasValue);
        public bool PossuiSolicitacaoAssinaturaAtiva => AssinaturasAtivas.Any();
        public bool PossuiSolicitacaoCienciaAtiva => CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO).Any();
        public List<ProcessoAdmDocumentoCienciaViewModel> CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia situacao) => Ciencias.Where(c => c.SituacaoValorID == situacao).ToList();

        public NovoAnexoViewModel Anexo { get; set; }
        public SumarioAnexoViewModel SumarioAnexo { get; set; }
        public DocumentoViewModel Documento { get; set; }
        public AreaViewModel AreaCadastro { get; set; }
        public UsuarioViewModel UsuarioCadastro { get; set; }
        public UsuarioViewModel UsuarioFinalizacao { get; set; }

        public List<ProcessoAdmControleAssinaturaViewModel> Assinaturas { get; set; } = new List<ProcessoAdmControleAssinaturaViewModel>();
        public List<ProcessoAdmControleAssinaturaViewModel> AssinaturasAtivas { get; set; } = new List<ProcessoAdmControleAssinaturaViewModel>();
        public List<ProcessoAdmDocumentoMetadadoViewModel> Metadados { get; set; } = new List<ProcessoAdmDocumentoMetadadoViewModel>();
        public List<ProcessoAdmDocumentoCienciaViewModel> Ciencias { get; set; } = new List<ProcessoAdmDocumentoCienciaViewModel>();
        public bool PodeExcluirCiencia => UsuarioLogado != null
                                          && SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                                          && CienciasComSituacao(ESituacaoProcessoAdmDocumentoCiencia.ATIVO)
                                              .Any(c => c.PodeSerExcluida)
                                          && UsuarioLogado.PessoaAreas.Any(pa => pa.AreaID == AreaAtualID);

        internal void ConfigurarPermissoesVisualizar(bool podeInteragirNoProcesso, bool podeSolicitarCiencia)
        {
            PodeInteragirNoProcesso = podeInteragirNoProcesso;
            PodeSolicitarCiencia = podeSolicitarCiencia;
        }       
    }
}