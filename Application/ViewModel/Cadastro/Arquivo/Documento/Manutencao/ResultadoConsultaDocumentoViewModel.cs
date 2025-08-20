namespace Application.ViewModel.Cadastro.Arquivo.Documento.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;

    public class ResultadoConsultaDocumentoViewModel : BaseViewModel
    {
        public int DocumentoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoDocumento SituacaoValorID { get; set; }
        public bool PodeSerCancelado { get; set; }
        public bool PodeSerAtivado { get; set; }
        public bool PodeVincularOuDesvincularServico { get; set; }

        public List<ResultadoConsultaDocumentoServicoViewModel> Servicos { get; set; } = new List<ResultadoConsultaDocumentoServicoViewModel>();
    }
}