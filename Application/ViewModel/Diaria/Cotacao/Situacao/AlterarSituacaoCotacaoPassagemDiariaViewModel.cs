namespace Application.ViewModel.Diaria.Cotacao.Situacao
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AlterarSituacaoCotacaoPassagemDiariaViewModel
    {
        public int DiariaCotacaoPassagemID { get; set; }
        public DateTime DataPassagem { get; set; }
        public decimal ValorPassagem { get; set; }
        public EMeioTransporte MeioTransporteValorID { get; set; }

        [Display(Name = "Código da Reserva:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(20, ErrorMessage = "Máximo de 20 caracteres!")]
        public string CodigoReserva { get; set; }

        [Display(Name = "E-ticket:"), StringLength(20, ErrorMessage = "Máximo de 20 caracteres!")]
        public string Eticket { get; set; }
        public string Roteiro { get; set; }
        public NovoAnexoViewModel AnexoPassagem { get; set; }
    }
}