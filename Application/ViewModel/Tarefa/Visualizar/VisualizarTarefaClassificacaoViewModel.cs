using System;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Visualizar
{
    public class VisualizarTarefaClassificacaoViewModel
    {
        public int TarefaID { get; set; }
        public ETipoClassificacaoTarefa TarefaTipoValorID { get; set; }
        public int Sprint { get; set; }
        public ESituacaoClassificacaoTarefa SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public int UsuarioResponsavelID { get; set; }
        public string UsuarioResponsavel { get; set; }
    }
}
