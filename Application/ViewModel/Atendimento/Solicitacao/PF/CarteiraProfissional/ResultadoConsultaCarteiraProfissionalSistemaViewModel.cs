namespace Application.ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional
{
    using System;

    public class ResultadoConsultaCarteiraProfissionalSistemaViewModel
    {
        public int ProcessoID { get; set; }
        public string NumeroProtocoloFormatado { get; set; }
        public string ProfissionalSistema { get; set; }
        public string Servico { get; set; }
        public DateTime DataCadastroProtocolo { get; set; }
        public DateTime? DataConfeccao { get; set; }
        public DateTime? DataEnvioInspetoria { get; set; }
        public string MunicipioInspetoria { get; set; }
        public DateTime? DataEntrega { get; set; }
        public DateTime? DataDevolucao { get; set; }
        public int PessoaID { get; set; }
    }
}