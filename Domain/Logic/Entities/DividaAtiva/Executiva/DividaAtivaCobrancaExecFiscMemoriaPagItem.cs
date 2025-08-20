namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Acompanhamento;
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes.DividaAtiva;
    using MemoriaCalculo;
    using Processo;
    using System;
    using static System.DateTime;

    public class DividaAtivaCobrancaExecFiscMemoriaPagItem : BaseEntity
    {
        public DividaAtivaCobrancaExecFiscMemoriaPagItem() { }

        public DividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem tipo, DividaAtivaExecucaoFiscalAcompanhamentoItem acompanhamento, DividaAtivaMemoriaCalculo memoriaCalculoAcompanhamento, int usuarioID)
        {
            TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID = tipo;
            Acompanhamento = acompanhamento;
            DividaAtivaExecucaoFiscalAcompanhamentoItemID = acompanhamento.DividaAtivaExecucaoFiscalAcompanhamentoItemID;
            MemoriaCalculoAcompanhamento = memoriaCalculoAcompanhamento;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public DividaAtivaCobrancaExecFiscMemoriaPagItem(ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem tipo, ProcessoMotivo motivo, decimal valorDesconto, string justificativa, int usuarioID)
        {
            TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID = tipo;
            Motivo = motivo;
            ProcessoMotivoID = motivo.ProcessoMotivoID;
            ValorDesconto = valorDesconto;
            Justificativa = justificativa;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int DividaAtivaCobrancaExecFiscMemoriaPagItemID { get; set; }
        public int DividaAtivaCobrancaExecFiscMemoriaPagID { get; set; }
        public ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID { get; set; }
        public int? DividaAtivaExecucaoFiscalAcompanhamentoItemID { get; set; }
        public int? MemoriaCalculoAcompanhamentoID { get; set; }
        public decimal? ValorDesconto { get; set; }
        public string Justificativa { get; set; }
        public int? ProcessoMotivoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual DividaAtivaCobrancaExecFiscMemoriaPag ExecucaoFiscalMemoriaPagamento { get; set; }
        public virtual DividaAtivaExecucaoFiscalAcompanhamentoItem Acompanhamento { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculoAcompanhamento { get; set; }
        public virtual ProcessoMotivo Motivo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            switch (TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID)
            {
                case ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento:
                    if (!DividaAtivaExecucaoFiscalAcompanhamentoItemID.HasValue)
                        AdicionarQuebraDeRegra("Obrigatório informar o Acompanhamento!");

                    if (MemoriaCalculoAcompanhamento == null)
                        AdicionarQuebraDeRegra("Obrigatório informar a Memória de Cálculo do Acompanhamento!");
                    break;
                case ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto:
                    if (!ProcessoMotivoID.HasValue)
                        AdicionarQuebraDeRegra("Obrigatório informar o Motivo do Desconto!");

                    if (!ValorDesconto.HasValue || ValorDesconto <= 0)
                        AdicionarQuebraDeRegra("Obrigatório informar o Valor do Desconto!");

                    if (string.IsNullOrWhiteSpace(Justificativa))
                        AdicionarQuebraDeRegra("Obrigatório informar a Justificativa do Desconto!");
                    break;
                default:
                    AdicionarQuebraDeRegra("Obrigatório informar o Tipo!");
                    break;
            }

            return EhValido;
        }

        internal string ObterDescricaoParaMemoriaCalculo()
        {
            return $"<br><b>{TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID.Descricao()}</b> <br>Motivo: <b>{Motivo?.Descricao}</b> <br>Justificativa: <b>{Justificativa}</b> <br>Valor do Desconto: <b>{ValorDesconto:C}</b>";
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}