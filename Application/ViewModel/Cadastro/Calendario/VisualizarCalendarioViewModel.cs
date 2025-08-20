namespace Application.ViewModel.Cadastro.Calendario
{
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Base;
    using System;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    public class VisualizarCalendarioViewModel : BaseViewModel
    {
        public int CalendarioID { get; set; }
        public bool PodeEditar { get; protected set; }
        public bool PodeCancelar { get; protected set; }
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }
        [Display(Name = "Data Início:")]
        public DateTime DataInicio { get; set; }
        [Display(Name = "Data Final:")]
        public DateTime DataFim { get; set; }
        [Display(Name = "Tipo:")]
        public ETipoCalendario TipoCalendarioValorID { get; set; }
        [Display(Name = "Situação:")]
        public ESituacaoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }


        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        public List<VisualizarCalendarioPerfilViewModel> Perfis { get; set; } = new List<VisualizarCalendarioPerfilViewModel>();

        public VisualizarCalendarioPerfilViewModel ObterPorPerfilID(int perfilID)
        {
            return Perfis.FirstOrDefault(x => x.PerfilID == perfilID);
        }
    }
}
