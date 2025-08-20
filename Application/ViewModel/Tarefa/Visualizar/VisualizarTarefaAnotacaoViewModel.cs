using System;
using Application.ViewModel.Administracao.Versao;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Visualizar
{
    public class VisualizarTarefaAnotacaoViewModel
    {
        public int TarefaAnotacaoID { get; set; }
        public string Descricao { get; set; }
        public int? VersaoID { get; set; }
        public DateTime DataAnotacao { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public EAmbienteTeste? AmbienteTesteValorID { get; set; }
        public int UsuarioResponsavelID { get; set; }
        public string UsuarioResponsavel { get; set; }
        public int UsuarioCadastroID { get; set; }
        public string UsuarioCadastro { get; set; }
        public VisualizarVersaoViewModel Versao { get; set; }
    }
}
