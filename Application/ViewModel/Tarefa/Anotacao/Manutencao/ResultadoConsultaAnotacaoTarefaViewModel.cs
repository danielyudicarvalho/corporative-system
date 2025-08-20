using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Anotacao.Manutencao
{
    public class ResultadoConsultaAnotacaoTarefaViewModel
    {
        public int TarefaID { get; set; }
        public string AreaOrigem { get; set; }
        public string Area { get; set; }
        public string Versao { get; set; }
        public string UsuarioResponsavel { get; set; }
        public EAmbienteTeste? AmbienteTesteValorID { get; set; }
        public ESituacaoAnotacaoTarefa SituacaoValorID { get; set; }
    }
}