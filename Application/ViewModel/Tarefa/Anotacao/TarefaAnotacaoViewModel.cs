using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Anotacao
{
    public class TarefaAnotacaoViewModel : BaseViewModel
    {
        public int AnotacaoTarefaID { get; set; }

        [Display(Name = "Descrição:"),AllowHtml]
        public string Descricao { get; set; }

        [Display(Name = "Versão:")]
        [Required(ErrorMessage = "Informe a Versão!")]
        public int? VersaoID { get; set; }

        [Display(Name = "Tipo da versão:")]
        [Required(ErrorMessage = "Informe o tipo da versão!")]
        public ETipoVersao? TipoVersaoValorID { get; set; }

        [Display(Name = "Situação:")]
        [Required(ErrorMessage = "Informe a Situação!")]
        public ESituacaoAnotacaoTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Ambiente de Teste:")]
        [Required(ErrorMessage = "Informe o Ambiente de Teste!")]
        public EAmbienteTeste? AmbienteTesteValorID { get; set; }

        [Display(Name = "Usuário:")]
        [Required(ErrorMessage = "Informe o Usuário Responsável!")]
        public int? UsuarioResponsavelAnotacaoID { get; set; }
    }
}



