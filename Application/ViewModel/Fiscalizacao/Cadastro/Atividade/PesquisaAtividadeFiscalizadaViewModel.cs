using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Cadastro;

namespace Application.ViewModel.Fiscalizacao.Cadastro.Atividade
{
    public class PesquisaAtividadeFiscalizadaViewModel : BaseViewModel
    {
        [StringLength(256, ErrorMessage = "Máximo 200 caracteres!")]
        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoAtividadeFiscalizada? SituacaoValorID { get; set; }

        public IQueryable<AtividadeFiscalizada> Atividades { get; set; }
    }
}
