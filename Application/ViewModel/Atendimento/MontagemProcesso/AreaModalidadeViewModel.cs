namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using System.Collections.Generic;

    public class AreaModalidadeViewModel
    {
        public AreaModalidadeViewModel()
        {
            Modalidades = new List<int>();
        }

        public int AreaID { get; set; }
        public List<int> Modalidades { get; set; }
    }
}