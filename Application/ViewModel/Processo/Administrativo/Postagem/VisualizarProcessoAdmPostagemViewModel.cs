namespace Application.ViewModel.Processo.Administrativo.Postagem
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Postagem;

    public class VisualizarProcessoAdmPostagemViewModel : BaseViewModel
    {
        public string NumeroProtocolo { get; set; }
        public int ProcessoAdmPostagemID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string AreaCadastro { get; set; }
        public int? UltimoControlePostagemID { get; set; }
        public string PessoaNome { get; set; }
        public int? ProcessoAIJulgamentoID { get; set; }
        public ETipoPublicacaoDiarioOficial? TipoPublicacaoDiarioOficialValorID { get; set; }
        public int? ProcessoAdmDocumentoDiarioOficialID { get; set; }
        public DateTime? DataPublicacao { get; set; }
        public int? Edicao { get; set; }
        public int? Secao { get; set; }
        public int? Pagina { get; set; }
        public string Link { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoProcessoAdmPostagem SituacaoValorID { get; set; }
        public ESituacaoPostagem SituacaoPostagemValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool SituacaoPostagemPermiteInformarNumeroAR { get; protected set; }
        public bool SituacaoPostagemPermiteCancelarAR { get; protected set; }
        public string NumeroARComMascara { get; protected set; }
        public VisualizarControlePostagemViewModel UltimoControlePostagem { get; set; }

        public List<VisualizarControlePostagemViewModel> Postagens { get; set; } = new List<VisualizarControlePostagemViewModel>();
    }
}