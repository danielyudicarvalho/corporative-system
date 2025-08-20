namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    using Domain.Logic.Entities.Art;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class SolicitacaoPFRegistroAPosterioriViewModel : SolicitanteViewModel
    {
        public List<Art> Arts { get; set; } = new List<Art>();
        public int? ArtID { get; set; }
        public bool EhFuncionarioCrea { get; set; }
        public int SolicitacaoID { get; set; }
        public int ServicoID { get; set; }

        [Display(Name = "Com Baixa da ART?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComBaixaArt { get; set; }

        [Display(Name = "Com Registro de Atestado?"), Required(ErrorMessage = "Campo obrigatório!")]
        public bool ComRegistroAtestado { get; set; }
    }
}