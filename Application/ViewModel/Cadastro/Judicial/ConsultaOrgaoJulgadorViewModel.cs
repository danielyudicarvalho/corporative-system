namespace Application.ViewModel.Cadastro.Judicial
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class ConsultaOrgaoJulgadorViewModel : BaseViewModel
    {
        public int OrgaoJulgadorID { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoOrgaoJulgador? SituacaoValorID { get; set; }

        public List<VisualizarOrgaoJulgadorViewModel> Orgaos { get; set; }
    }
}
