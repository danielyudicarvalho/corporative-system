namespace Application.ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco
{
    using Base;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;

    public class VisualizarOpcaoProfissionalRenovacaoTercoViewModel : BaseViewModel
    {
        public string CPF { get; set; }
        public string Nome { get; set; }
        public bool PodeRealizarOpcaoTitulo { get; set; }
        public bool PodeRealizarOpcaoEntidadeClasse { get; set; }
        public List<OpcaoProfissionalRenovacaoTerco> Opcoes { get; set; } = new List<OpcaoProfissionalRenovacaoTerco>();
    }
}