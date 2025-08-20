using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Classificacao.Mnt
{
    public class ResultadoConsultaClassificacaoTarefaViewModel
    {
        public int TarefaID { get; set; }
        public string TarefaAreaOrigem { get; set; }
        public string Area { get; set; }
        public string UsuarioClassificacao{ get; set; }
        public ESituacaoClassificacaoTarefa? SituacaoValorID { get; set; }
        public ETipoClassificacaoTarefa? TarefaTipoValorID { get; set; }
        public int? Sprint { get; set; }
    }
}
