namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class RecuperacaoCreditoParcelaTermo : BaseEntity
    {
        public int RecuperacaoCreditoParcelaTermoID { get; set; }
        public int RecuperacaoCreditoID { get; set; }
        public DateTime DataVencimento { get; set; }
        public int Numero { get; set; }
        public decimal ValorAtualDevido { get; set; }
        public decimal ValorJurosMora { get; set; }
        public decimal ValorINPC { get; set; }
        public ESituacaoRecuperacaoCreditoParcelaTermo SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual RecuperacaoCredito RecuperacaoCredito { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal void EstadoValido(int totalParcelasEmAberto, DateTime dataCelebracaoTermoConfissao, decimal valorParcelaTermoConfissao, List<RecuperacaoCreditoParcelaTermo> parcelas)
        {
            if (Numero <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Número!");

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Vencimento!");
            else if (DataVencimento < dataCelebracaoTermoConfissao)
                AdicionarQuebraDeRegra("A Data de Vencimento da parcela não pode ser menor que a Data da Celebração do Termo!");

            if (ValorJurosMora <= 0 && DataVencimento < Today)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor do Juros de Mora!");

            if (ValorAtualDevido <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Atual Devido!");
            else if (decimal.Round(ValorAtualDevido, 2) != decimal.Round(valorParcelaTermoConfissao + ValorJurosMora + ValorINPC, 2))
                AdicionarQuebraDeRegra("O Valor Atual Devido deve ser a soma do Valor da Parcela + Valor Juros de Mora + Valor INPC!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (!parcelas.Any() || !EhValido) return;

            if (parcelas.Any(p => p.Numero == Numero))
            {
                AdicionarQuebraDeRegra($"A parcela {Numero} já foi adicionada!");
                return;
            }

            if (parcelas.Any(p => p.Numero < Numero && p.DataVencimento > DataVencimento))
                AdicionarQuebraDeRegra($"A Data de Vencimento da parcela {Numero} não pode ser menor que a Data de Vencimento da Parcela {Numero - 1}!");

            if (EhValido && totalParcelasEmAberto < parcelas.Count + 1)
                AdicionarQuebraDeRegra($"O total de parcelas do termo não pode ser maior que {totalParcelasEmAberto}!");
        }

        internal void CalcularValores(decimal valorParcela, CriterioCobranca criterioCobranca, List<INPC> inpcs)
        {
            ValorINPC = new INPC().CalcularINPC(DataVencimento, Today, valorParcela, inpcs);
            ValorAtualDevido = valorParcela + ValorINPC;
            ValorJurosMora = criterioCobranca.CalcularValorJurosProRataDie(DataVencimento, Today, ValorAtualDevido);
            ValorAtualDevido += ValorJurosMora;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoRecuperacaoCreditoParcelaTermo.ATIVA;
        }
    }
}