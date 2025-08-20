namespace Application.ViewModel.GestaoDocumento.Passo.NivelAcesso
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Passo2NivelAcessoGeDocViewModel : PassoGeDocViewModel
    {
        [Display(Name = "Permite Consulta Externa?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool PermiteConsultaExterna { get; set; }

        [Display(Name = "Exibir no Acesso Rápido?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ExibirNoAcessoRapido { get; set; }

        public List<AdicionarNivelAcessoGeDocViewModel> Niveis { get; set; } = new List<AdicionarNivelAcessoGeDocViewModel>();
    }
}