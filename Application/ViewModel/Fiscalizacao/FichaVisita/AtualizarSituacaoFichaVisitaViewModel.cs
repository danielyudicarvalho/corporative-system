namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Base;
    using System.Web.Mvc;
    using Domain.Logic.ConstantTypes;
    using Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using ViewModel.Cadastro.Arquivo.Anexo;

    public class AtualizarSituacaoFichaVisitaViewModel : BaseViewModel
    {
        public int FichaVisitaID { get; set; }
        public int? ProcessoAdministrativoID { get; set; }

        [Display(Name = "Situação:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ESituacaoAtualizarSituacaoFichaVisita? SituacaoValorID { get; set; }

        [Display(Name = "Nº Processo Administrativo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string NumeroProcessoAdministrativo { get; set; }

        [Display(Name = "Incluir PDF da Ficha de Visita?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool IncluirPdfFichaVisita { get; set; }

        [Display(Name = "Incluir Anexos da Ficha de Visita?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool IncluirAnexosFichaVisita { get; set; }


        [Display(Name = "Motivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? MotivoFiscalizacaoID { get; set; }
        public IList<SelectListItem> Motivos { get; set; } = new List<SelectListItem>();


        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Justificativa { get; set; }


        public NovoAnexoViewModel AnexoFichaVisita { get; set; }
        public List<ProcessoAdmDocumentoViewModel> DocumentosProcessoAdm { get; set; } = new List<ProcessoAdmDocumentoViewModel>();
        public List<int> DocumentosSelecionadosProcessoAdm { get; set; } = new List<int>();

        
    }

    public enum ESituacaoAtualizarSituacaoFichaVisita
    {
        AGUARDANDO_ASSINATURA = ESituacaoFichaVisita.AGUARDANDO_ASSINATURA,
        AGUARDANDO_DECISÃO_DA_CÂMARA = ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA,
        PENDENTE = ESituacaoFichaVisita.PENDENTE,
        EM_ANÁLISE = ESituacaoFichaVisita.EM_ANÁLISE
    }
}