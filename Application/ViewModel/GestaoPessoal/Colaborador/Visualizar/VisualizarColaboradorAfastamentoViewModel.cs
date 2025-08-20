using Domain.Logic.ConstantTypes;
using System;

namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    public class VisualizarColaboradorAfastamentoViewModel 
    {
        public int ColaboradorAfastamentoID { get; set; }
        public int ColaboradorID { get; set; }
        public int TipoAfastamentoColaboradorID { get; set; }
        public ESituacaoAfastamentoColaborador SituacaoValorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataPrevisaoTermino { get; set; }
        public DateTime? DataTermino { get; set; }
        public bool PodeFinalizar { get; set; }
        public bool PodeCancelar { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public string TipoAfastamento { get; set; }        
        public  string UsuarioCadastro { get; set; }
        public  string UsuarioAtualizacao { get; set; }

    }
}
