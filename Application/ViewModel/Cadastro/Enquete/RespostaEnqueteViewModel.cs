using System.Collections.Generic;

namespace Application.ViewModel.Cadastro.Enquete
{
    public class RespostaEnqueteViewModel
    {
        private List<ItemRespostaEnqueteViewModel> respostas;
        public List<ItemRespostaEnqueteViewModel> Respostas
        {
            get { return respostas ?? (respostas = new List<ItemRespostaEnqueteViewModel>()); }
            set { respostas = value; }
        }

        public bool EhMultiplaEscolha { get; set; }

        public Domain.Logic.Entities.Cadastro.Enquete  Enquete { get; set; }
    }
}
