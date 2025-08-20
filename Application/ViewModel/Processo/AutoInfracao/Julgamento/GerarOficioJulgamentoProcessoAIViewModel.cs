namespace Application.ViewModel.Processo.AutoInfracao.Julgamento
{
    using Base;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;

    public class GerarOficioJulgamentoProcessoAIViewModel : BaseViewModel
    {
        public GerarOficioJulgamentoProcessoAIViewModel()
        {
            Usuarios = new List<SelectListItem>();
        }

        public int ProcessoAutoInfracaoID { get; set; }

        [Display(Name = "Oficio:"), Required(ErrorMessage = "Campo obrigatório!")]
        public string Oficio { get; set; }

        [Display(Name = "Usuário Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? UsuarioDeveAssinarID { get; set; }
        public IEnumerable<SelectListItem> Usuarios { get; set; }

        [Display(Name = "Tipo da Assinatura:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoAssinaturaDocumento? TipoAssinaturaValorID { get; set; }
    }
}