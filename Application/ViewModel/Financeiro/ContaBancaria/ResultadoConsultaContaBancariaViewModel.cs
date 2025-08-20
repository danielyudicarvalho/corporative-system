namespace Application.ViewModel.Financeiro.ContaBancaria
{
    using Domain.Logic.ConstantTypes.Financeiro;

    public class ResultadoConsultaContaBancariaViewModel
    {
        public int PessoaID { get; set; }
        public int ContaBancariaID { get; set; }
        public string NomeBanco { get; set; }
        public EContaBancaria ContaBancariaValorID { get; set; }
        public string AgenciaNumero { get; set; }
        public string AgenciaDigito { get; set; }
        public string ContaNumero { get; set; }
        public string ContaDigito { get; set; }
        public int? CodigoOperacao { get; set; }

        public string AgenciaNumeroDigito => $"{AgenciaNumero}{(!string.IsNullOrWhiteSpace(AgenciaDigito) ? $"-{AgenciaDigito}" : string.Empty)}";
        public string ContaNumeroDigito => $"{ContaNumero}{(!string.IsNullOrWhiteSpace(ContaDigito) ? $"-{ContaDigito}" : string.Empty)}";

        public override string ToString()
        {
            return $"Agência: {AgenciaNumeroDigito} Conta: {ContaNumeroDigito}";
        }
    }
}