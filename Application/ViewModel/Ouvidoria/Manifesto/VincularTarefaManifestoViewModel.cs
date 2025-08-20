namespace Application.ViewModel.Ouvidoria.Manifesto
{
    using Base;
    using Manutencao;
    using System.ComponentModel.DataAnnotations;

    public class VincularTarefaManifestoViewModel : BaseViewModel
    {
        public ConsultaManifestoViewModel ConsultaManifestoViewModel { get; set; }
        public int ManifestoID { get; set; }

        [Display(Name = "Número da Tarefa:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? TarefaID { get; set; }

        [Display(Name = "Nº do Protocolo:")]
        public string NumeroProtocolo { get; set; }
    }
}