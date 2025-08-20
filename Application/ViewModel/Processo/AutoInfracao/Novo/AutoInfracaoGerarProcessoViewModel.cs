namespace Application.ViewModel.Processo.AutoInfracao.Novo
{
    using System;

    public class AutoInfracaoGerarProcessoViewModel
    {
        public int AutoInfracaoID { get; set; }
        public long ProtocoloID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string CpfCnpj { get; set; }
        public string NomeAutuado { get; set; }
        public string NomeFiscal { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}