namespace Application.ViewModel.Tarefa.Apontamento
{
    using Base;
    using Visualizar;
    public class ApontamentoViewModel : BaseViewModel
    {
        public bool PodeAlterarServico { get; set; }

        public Domain.Logic.Entities.Tarefa.Apontamento Apontamento { get; set; }

        public VisualizarTarefaViewModel TarefaViewModel { get; set; }
    }
}