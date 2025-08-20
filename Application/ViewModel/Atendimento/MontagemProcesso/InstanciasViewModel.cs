namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using System.Collections.Generic;

    public class InstanciasViewModel
    {
        public InstanciasViewModel()
        {
            Instancias = new List<AreaViewModel>();
            AreaModalidades = new List<AreaModalidadeViewModel>();
            Titulos = new List<TituloProfissional>();
            AreasResponsaveisProcesso = new List<AreaResponsavelProcesso>();
        }

        public int? AreaID { get; set; }
        public int ServicoID { get; set; }

        public List<AreaViewModel> Instancias { get; set; }
        public List<TituloProfissional> Titulos { get; set; }
        public List<AreaResponsavelProcesso> AreasResponsaveisProcesso { get; set; }
        public List<AreaModalidadeViewModel> AreaModalidades { get; set; }
    }
}