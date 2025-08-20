namespace Application.ViewModel.Receituario
{
    using Base;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Web.Mvc;
    using static System.DateTime;

    public class GerarExtratoEmissaoReceituarioBlocoViewModel : BaseViewModel
    {
        private const int LimiteDias = 30;
        public EmissorDeRelatorio EmissorDeRelatorio { get; set; }

        [Display(Name = "Tipo do Arquivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EFormatoImpressaoPdfExcel? FormatoImpressao { get; set; }

        [Display(Name = "Profissional:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? ProfissionalSistemaID { get; set; }
        public List<SelectListItem> Profissionais { get; set; } = new List<SelectListItem>();

        [Display(Name = "Período:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? PeriodoInicial { get; set; }

        [Display(Name = "Período:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? PeriodoFinal { get; set; }

        internal void EstadoValido()
        {
            if (!FormatoImpressao.HasValue || FormatoImpressao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>tipo do arquivo</strong>!");

            if (!PeriodoInicial.HasValue || PeriodoInicial == MinValue || !PeriodoFinal.HasValue || PeriodoFinal == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>período inicial e final</strong>!");
            else if (PeriodoFinal < PeriodoInicial)
                AdicionarQuebraDeRegra("O período <strong>final</strong> não pode ser menor que o <strong>inicial</strong>!");
            else
            {
                var diferencaDias = PeriodoFinal.Value.Subtract(PeriodoInicial.Value).Days;
                if (diferencaDias > LimiteDias) AdicionarQuebraDeRegra($"Não é permitido informar um período maior que <strong>{LimiteDias}</strong> dias!");
            }

            if (!UsuarioLogado.EhFuncionarioDoCrea || ProfissionalSistemaID.HasValue) return;

            AdicionarQuebraDeRegra("Obrigatório informar o <strong>profissional do sistema</strong>!");
        }
    }
}