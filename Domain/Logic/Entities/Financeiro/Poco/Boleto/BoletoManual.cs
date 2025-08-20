namespace Domain.Logic.Entities.Financeiro.Poco.Boleto
{
    using System;
    using Cadastro;
    public class BoletoManual
    {
        // salva tudo no campo Mensagem concatenado por <br>
        public string MensagemLinha1 { get; set; } 
        public string MensagemLinha2 { get; set; }
        public string MensagemLinha3 { get; set; }
        public string MensagemLinha4 { get; set; }

        public int PagadorPessoaID { get; set; }
        public Pessoa PagadorPessoa { get; set; }
        
        public int TipoCriterioCobrancaID { get; set; }

        public decimal Valor { get; set; }
        public int? FaixaCriterioCobrancaID { get; set; } // obrigatório preenchimento quando o critério for por faixa

        public DateTime DataVencimento { get; set; }
                                
        public int QuantidadeParcelas { get; set; }
    }
}