namespace Application.ViewModel.Processo.Administrativo.Documento
{
    using Base;
    using System.Collections.Generic;
    using System.Linq;
    using Commons.Util.PDF;
    using System.ComponentModel.DataAnnotations;
    using Visualizar;
    using System;

    public class ProcessoAdmLogGeracaoPdfViewModel : BaseViewModel
    {
        public Guid Id { get; set; }
        public int ProcessoAdmLogGeracaoPdfID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public List<int> DocumentosSelecionados { get; set; } = new List<int>();

        [Display(Name = "Com capa?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComCapa { get; set; }

        [Display(Name = "Com histórico do processo?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComHistoricoProcesso { get; set; }

        public List<ProcessoAdmLogGeracaoPdfDocumentoViewModel> DocumentosValidosParaGeracao { get; set; } = new List<ProcessoAdmLogGeracaoPdfDocumentoViewModel>();
        public IList<VisualizarProcessoAdmVolumeViewModel> Volumes { get; set; } = new List<VisualizarProcessoAdmVolumeViewModel>();

        public List<DocumentoPdf> DocumentosPDF { get; set; } = new List<DocumentoPdf>();
        public byte[] NovoPdf { get; set; }

        public void EstadoValidoGerarPdf()
        {
            if (!DocumentosSelecionados.Any()) AdicionarQuebraDeRegra("Obrigatório informar ao menos 1 documento!");
        }
    }
}