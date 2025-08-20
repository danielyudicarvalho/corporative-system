namespace Application.ViewModel.Financeiro.Boleto
{
    using Base;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.ComponentModel.DataAnnotations;
    using static System.DateTime;

    public class GerarRelatorioRetornoBoletoViewModel : BaseViewModel
    {
        private const int LimiteDias = 30;
        public EmissorDeRelatorio EmissorDeRelatorio { get; set; }

        [Display(Name = "Tipo do Relatório:"), Required(ErrorMessage = "Campo obrigatório!")]
        public ETipoRelatorioRetornoBoleto? TipoRelatorioRetornoBoleto { get; set; }

        [Display(Name = "Tipo do Arquivo:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EFormatoImpressaoPdfExcel? FormatoImpressao { get; set; }

        [Display(Name = "Período de Cadastro do Arquivo:")]
        public DateTime? PeriodoCadastroArquivoInicial { get; set; }

        [Display(Name = "Período de Cadastro do Arquivo:")]
        public DateTime? PeriodoCadastroArquivoFinal { get; set; }

        [Display(Name = "Tipo da Baixa:")]
        public ESituacaoRelatorioRetornoBoleto? SituacaoValorID { get; set; }

        [Display(Name = "Nosso Número:")]
        public string NossoNumero { get; set; }

        public void EstadoValido()
        {
            if (!FormatoImpressao.HasValue || FormatoImpressao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>tipo do arquivo</strong>!");

            if (!TipoRelatorioRetornoBoleto.HasValue || TipoRelatorioRetornoBoleto <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o <strong>tipo do relatório</strong>!");
            else
            {
                switch (TipoRelatorioRetornoBoleto)
                {
                    case ETipoRelatorioRetornoBoleto.NOSSO_NÚMERO when string.IsNullOrWhiteSpace(NossoNumero):
                        AdicionarQuebraDeRegra("Obrigatório informar o <strong>nosso número</strong>!");
                        break;
                    case ETipoRelatorioRetornoBoleto.PERÍODO:
                        if (!PeriodoCadastroArquivoInicial.HasValue || PeriodoCadastroArquivoInicial == MinValue || !PeriodoCadastroArquivoFinal.HasValue || PeriodoCadastroArquivoFinal == MinValue)
                            AdicionarQuebraDeRegra("Obrigatório informar o <strong>período de cadastro do arquivo de retorno</strong>!");
                        else if (PeriodoCadastroArquivoFinal < PeriodoCadastroArquivoInicial)
                            AdicionarQuebraDeRegra("O período <strong>final</strong> de cadastro do arquivo de retorno não pode ser menor que o <strong>inicial</strong>!");
                        else
                        {
                            var diferencaDias = PeriodoCadastroArquivoFinal.Value.Subtract(PeriodoCadastroArquivoInicial.Value).Days;
                            if (diferencaDias > LimiteDias)
                                AdicionarQuebraDeRegra($"Não é permitido informar um período maior que <strong>{LimiteDias}</strong> dias!");
                        }
                        break;
                }
            }
        }
    }

    public enum ESituacaoRelatorioRetornoBoleto
    {
        BAIXADO_AUTOMÁTICO = ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO,
        BAIXADO_POR_RETORNO_ONLINE = ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE
    }

    public enum ETipoRelatorioRetornoBoleto
    {
        PERÍODO = 1,
        NOSSO_NÚMERO = 2
    }
}