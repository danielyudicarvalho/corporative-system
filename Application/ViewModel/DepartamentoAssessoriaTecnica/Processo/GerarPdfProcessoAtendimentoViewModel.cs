namespace Application.ViewModel.DepartamentoAssessoriaTecnica.Processo
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Commons.Util.PDF;
    using Atendimento.Solicitacao;

    public class GerarPdfProcessoAtendimentoViewModel : BaseViewModel
    {
        public GerarPdfProcessoAtendimentoViewModel()
        {
            SolicitacoesItensSelecionadas = new List<int>();
            AnexosProcessoSelecionados = new List<int>();
            RelatosSelcionados = new List<int>();
            DiligenciasSelecionadas = new List<int>();
            DocumentosPDF = new List<DocumentoPdf>();
            RelatosValidosParaGeracaoDePDF = new List<HistoricoRelatoViewModel>();
            SolicitacaoItemValidasParaGeracaoDePDF = new List<SolicitacaoItemViewModel>();
            AnexosProcessoValidosParaGeracaoDePDF = new List<AnexoProcessoViewModel>();
            DiligenciasValidasParaGeracaoDePDF = new List<HistoricoRelatoViewModel>();
        }

        public int ProcessoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public List<int> SolicitacoesItensSelecionadas { get; set; }
        public List<int> AnexosProcessoSelecionados { get; set; }
        public List<int> RelatosSelcionados { get; set; }
        public List<int> DiligenciasSelecionadas { get; set; }

        [Display(Name = "Com histórico do processo?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComHistoricoProcesso { get; set; }

        public List<HistoricoRelatoViewModel> RelatosValidosParaGeracaoDePDF { get; set; }
        public List<SolicitacaoItemViewModel> SolicitacaoItemValidasParaGeracaoDePDF { get; set; }
        public List<AnexoProcessoViewModel> AnexosProcessoValidosParaGeracaoDePDF { get; set; }
        public List<HistoricoRelatoViewModel> DiligenciasValidasParaGeracaoDePDF { get; set; }

        public List<DocumentoPdf> DocumentosPDF { get; set; }
        public byte[] NovoPdf { get; set; }
    }
}