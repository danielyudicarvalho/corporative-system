namespace Application.ViewModel.Processo.Administrativo.Documento.Assinatura.Lote
{
    using Base;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Visualizar;
    public class SolicitarAssinaturaEmLoteProcessoAdmViewModel : BaseViewModel
    {
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public List<int> DocumentosSelecionados { get; set; } = new List<int>();

        [Display(Name = "Tipo da assinatura:")]
        [Required(ErrorMessage = "Informe o tipo da assinatura!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }

        [Display(Name = "Usuários:")]
        [Required(ErrorMessage = "Informe ao menos um usuário!")]
        public IList<int> UsuarioIds { get; set; }
        public IList<VisualizarProcessoAdmVolumeViewModel> Volumes { get; set; } = new List<VisualizarProcessoAdmVolumeViewModel>();
        public IList<VisualizarProcessoAdmDocumentoViewModel> MenuDocumentosAtivos { get; set; } = new List<VisualizarProcessoAdmDocumentoViewModel>();
    }
}
