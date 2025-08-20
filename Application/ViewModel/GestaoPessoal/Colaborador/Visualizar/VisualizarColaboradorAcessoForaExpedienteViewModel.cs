using Domain.Logic.ConstantTypes;
using System;

namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    public class VisualizarColaboradorAcessoForaExpedienteViewModel
    {
        public int ColaboradorAcessoForaExpedienteID { get; set; }
        public int ColaboradorID { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public ESituacaoColaboradorAcesso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }      
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PodeCancelar { get; set; }
    }
}
