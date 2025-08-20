using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes.Atendimento;
using Domain.Logic.Entities.Cadastro.PF.Profissional;

namespace Application.ViewModel.Atendimento.Solicitacao.PF
{
    public class SelecaoTituloViewModel : SolicitanteViewModel
    {
        public SelecaoTituloViewModel()
        {
            TitulosProfissional = new List<int>();
            TitulosRevisaoAtribuicaoProfissional = new List<SelecaoTituloViewModel>();
        }

        public EServicoPF ServicoID { get; set; }
        public ProfissionalSistema Profissional { get; set; }
        public int SolicitacaoID { get; set; }

        [Display(Name = "Títulos:"), Required(ErrorMessage = "Selecione ao menos um título.")]
        public List<int> TitulosProfissional { get; set; }

        #region Revisao Atribuição
        public  int TituloProfissionalID { get; set; }
        public bool ComPermissaoGeorreferenciamento { get; set; }
        public List<SelecaoTituloViewModel> TitulosRevisaoAtribuicaoProfissional { get; set; }
        #endregion
    }
}