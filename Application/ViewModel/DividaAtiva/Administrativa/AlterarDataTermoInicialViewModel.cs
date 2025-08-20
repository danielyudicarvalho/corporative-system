namespace Application.ViewModel.DividaAtiva.Administrativa
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Base;
    public class AlterarDataTermoInicialViewModel : BaseViewModel
    {
        public int DividaAtivaID { get; set; }

        [Display(Name = "Data Termo Inicial:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataTermoInicial { get; set; }

        [Display(Name = "Data de Início do Cálculo de Juros:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public DateTime? DataInicioJuros { get; set; }

        [Display(Name = "Justificativa:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public string Descricao { get; set; }
    }
}
