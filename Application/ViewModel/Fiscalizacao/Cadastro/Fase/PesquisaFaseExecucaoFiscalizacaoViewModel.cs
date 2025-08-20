using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Application.ViewModel.Fiscalizacao.Cadastro.Fase
{
    public class PesquisaFaseExecucaoFiscalizacaoViewModel : BaseViewModel
    {
        [StringLength(256, ErrorMessage = "Máximo 200 caracteres!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoFaseExecucaoFiscalizada? SituacaoValorID { get; set; }

        public IQueryable<FaseExecucaoFiscalizacao> Fases { get; set; }
    }
}
