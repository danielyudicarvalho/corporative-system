namespace Application.ViewModel.Fiscalizacao.FichaVisita
{
    using Base;
    using Commons.Util.PDF;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using ViewModel.Cadastro.Arquivo.Anexo;

    public class FichaVisitaViewModel : BaseViewModel
    {
        public FichaVisita FichaVisita { get; set; }
        public AnexoViewModel AnexoViewModel { get; set; }
        public DocumentoPdf RelatorioFichaComAnexos { get; set; }
    }
}