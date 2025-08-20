namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using EspeciePagamento;
    using System;
    using static System.DateTime;

    public class DiariaSolicitacaoRoteiroCalculo : BaseEntity
    {
        public DiariaSolicitacaoRoteiroCalculo() { }

        public DiariaSolicitacaoRoteiroCalculo(DiariaEspeciePagamento especiePagamento, bool meiaDiaria, decimal quantidade, int usuarioID)
        {
            EspeciePagamento = especiePagamento;
            DiariaEspeciePagamentoID = especiePagamento.DiariaEspeciePagamentoID;
            Quantidade = quantidade;
            ValorUnitario = especiePagamento.Valor;

            ValorTotal = decimal.Round(ValorUnitario * quantidade, 2);
            ValorTotal = especiePagamento.ValorLimite.HasValue ? ValorTotal > especiePagamento.ValorLimite ? especiePagamento.ValorLimite.Value : ValorTotal : ValorTotal;

            MeiaDiaria = meiaDiaria;
            SituacaoValorID = ESituacaoDiariaSolicitacaoRoteiroCalculo.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int DiariaSolicitacaoRoteiroCalculoID { get; set; }
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public int DiariaEspeciePagamentoID { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Quantidade { get; set; }
        public bool MeiaDiaria { get; set; }
        public ESituacaoDiariaSolicitacaoRoteiroCalculo SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacaoRoteiro Roteiro { get; set; }
        public virtual DiariaEspeciePagamento EspeciePagamento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (DiariaEspeciePagamentoID <= 0 || EspeciePagamento == null)
                AdicionarQuebraDeRegra("Obrigatório informar a espécie de pagamento!");
            else
            {
                EspeciePagamento.VerificaSeEstaComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO);
                if (!EspeciePagamento.EhValido)
                    AdicionarQuebraDeRegra($"A espécie de pagamento do roteiro {Roteiro.Numero} não está {ESituacaoDiariaEspeciePagamento.ATIVO.Descricao()}!");
            }

            if (Quantidade <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade!");

            if (ValorUnitario <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor unitário!");

            if (ValorTotal <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor total!");
            else if (EspeciePagamento != null)
            {
                if (EspeciePagamento.EspecieValorID != EEspeciePagamento.Indenização_por_quilometro_rodado && ValorTotal != decimal.Round(ValorUnitario * Quantidade, 2))
                    AdicionarQuebraDeRegra($"O valor total deve ser {decimal.Round(ValorUnitario * Quantidade, 2)}!");
                else if (EspeciePagamento.EspecieValorID == EEspeciePagamento.Indenização_por_quilometro_rodado && ValorTotal < ValorUnitario)
                    AdicionarQuebraDeRegra("O valor total não pode ser menor que o valor unitário!");
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}