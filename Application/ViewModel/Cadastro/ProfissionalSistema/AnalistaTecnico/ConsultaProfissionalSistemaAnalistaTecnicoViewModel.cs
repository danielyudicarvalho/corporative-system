namespace Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ConsultaProfissionalSistemaAnalistaTecnicoViewModel : BaseViewModel
    {
        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Tipo Autorização:")]
        public ETipoAutorizacaoAnalistaTecnico? TipoAutorizacaoValorID { get; set; }

        [Display(Name = "Situação Autorização:")]
        public ESituacaoAutorizacaoAnalistaTecnico? SituacaoAutorizacaoValorID { get; set; }

        public List<ResultadoConsultaProfissionalSistemaAnalistaTecnicoViewModel> Analistas { get; set; } = new List<ResultadoConsultaProfissionalSistemaAnalistaTecnicoViewModel>();
    }
}
