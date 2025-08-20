using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Application.ViewModel.Administracao.Versao;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using Domain.Logic.ConstantTypes.Tarefa;

namespace Application.ViewModel.Tarefa.Anotacao.Manutencao
{
    public class ConsultaAnotacaoTarefaViewModel : BaseViewModel
    {
        [Display(Name = "Área:")]
        public int? AreaID { get; set; }
        public List<SelectListItem> Areas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Área Filha:")]
        public int? AreaFilhaID { get; set; }
        public List<SelectListItem> AreasFilhas { get; set; } = new List<SelectListItem>();

        [Display(Name = "Número da Tarefa:")]
        public int? TarefaID { get; set; }

        [Display(Name = "Sem Anotação")]
        public EBoleano? SemAnotacao { get; set; }

        [Display(Name = "Usuário Resp. Anotação:")]
        public int? UsuarioResponsavelID { get; set; }
        public List<SelectListItem> Usuarios { get; set; } = new List<SelectListItem>();

        [Display(Name = "Situação da Anotação:")]
        public ESituacaoAnotacaoTarefa? SituacaoValorID { get; set; }

        [Display(Name = "Tipo Versão:")]
        public ETipoVersaoConsultaAnotacao? TipoVersaoValorID { get; set; }

        [Display(Name = "Ambiente de Teste:")]
        public EAmbienteTeste? AmbienteTesteValorID { get; set; }

        [Display(Name = "Versão:")]
        public int? VersaoID { get; set; }
        public List<VersaoViewModel> Versoes { get; set; } = new List<VersaoViewModel>();

        public List<ResultadoConsultaAnotacaoTarefaViewModel> Tarefas { get; set; } = new List<ResultadoConsultaAnotacaoTarefaViewModel>();

        public bool EstadoValido()
        {
            if (!AreaID.HasValue && !TarefaID.HasValue && !SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Informe a Área ou o Nº da Tarefa ou a Situação da Anotação!");

            return EhValido;
        }
    }
}