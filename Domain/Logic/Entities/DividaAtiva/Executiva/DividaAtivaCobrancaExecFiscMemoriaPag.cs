namespace Domain.Logic.Entities.DividaAtiva.Executiva
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes.DividaAtiva;
    using MemoriaCalculo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using TermoConfissao;
    public class DividaAtivaCobrancaExecFiscMemoriaPag : BaseEntity
    {
        public int DividaAtivaCobrancaExecFiscMemoriaPagID { get; set; }
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public int MemoriaCalculoAcaoID { get; set; }
        public int MemoriaCalculoFinalID { get; set; }
        public int? DividaAtivaTermoConfissaoID { get; set; }

        public decimal ValorAtualizadoSemDesconto { get; set; }
        public decimal ValorHonorarioSucumbencia { get; set; }
        public int PercentualHonorarioSucumbencia { get; set; }
        public decimal? ValorDesconto { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual DividaAtivaCobrancaExecucaoFiscal ExecucaoFiscal { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculoAcao { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculoFinal { get; set; }
        public virtual  DividaAtivaTermoConfissao TermoConfissao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public virtual ICollection<DividaAtivaCobrancaExecFiscMemoriaPagItem> Itens { get; set; } = new List<DividaAtivaCobrancaExecFiscMemoriaPagItem>();

        public IEnumerable<DividaAtivaCobrancaExecFiscMemoriaPagItem> ItensDeDesconto => Itens.Where(i => i.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID == ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto);
        public IEnumerable<DividaAtivaCobrancaExecFiscMemoriaPagItem> ItensAcompanhamento => Itens.Where(i => i.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID == ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento);


        public IEnumerable<DividaAtivaCobrancaExecFiscMemoriaPagItem> ItensDeDescontoValido => Itens.Where(i => i.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID == ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto && (i.DividaAtivaExecucaoFiscalAcompanhamentoItemID == null || i.Acompanhamento?.SituacaoValorID == ConstantTypes.ESituacaoExecucaoFiscalAcompanhamento.ATIVO));
        public IEnumerable<DividaAtivaCobrancaExecFiscMemoriaPagItem> ItensAcompanhamentoValido => Itens.Where(i => i.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID == ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Acompanhamento && (i.DividaAtivaExecucaoFiscalAcompanhamentoItemID == null || i.Acompanhamento?.SituacaoValorID == ConstantTypes.ESituacaoExecucaoFiscalAcompanhamento.ATIVO));



        internal string ObterDescricaoCalculoHonorarioSucumbencia()
        {
            return $"Honorários ({PercentualHonorarioSucumbencia} %) <b>{ValorHonorarioSucumbencia:C}</b>.";
        }


        public override bool EstadoValido()
        {
            if (MemoriaCalculoAcao == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a Memória de Cálculo da Ação!");
                return EhValido;
            }

            if (MemoriaCalculoFinal == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a Memória de Cálculo Final!");
                return EhValido;
            }

            if (ValorAtualizadoSemDesconto <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor Atualizado Sem Desconto!");

            if (PercentualHonorarioSucumbencia > 0)
            {

                if (ValorHonorarioSucumbencia <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar o Valor do Honorário de Sucumbência!");
                else if (MemoriaCalculoAcao != null && ValorHonorarioSucumbencia !=
                         decimal.Round(MemoriaCalculoAcao.ValorAtualizado / 100 * PercentualHonorarioSucumbencia, 2))
                    AdicionarQuebraDeRegra(
                        "O Valor do Honorário de Sucumbência deve corresponder ao Percentual do Honorário de Sucumbência!");

                if (PercentualHonorarioSucumbencia <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar o Percentual do Honorário de Sucumbência!");
            }

            if (ItensDeDesconto.Any())
            {
                foreach (var desconto in ItensDeDesconto)
                {
                    desconto.EstadoValido();
                    if (desconto.EhValido) continue;

                    EhValido = false;
                    AdicionarMensagens(desconto.ObterMensagens());
                    return EhValido;
                }

                if (!ValorDesconto.HasValue || ValorDesconto <= 0)
                    AdicionarQuebraDeRegra("Obrigatório informar o Valor de Desconto!");
                else if (ValorDesconto != decimal.Round(ItensDeDesconto.Sum(i => i.ValorDesconto ?? 0), 2))
                    AdicionarQuebraDeRegra("O Valor de Desconto deve ser a soma dos descontos!");
            }

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        internal void AdicionarItem(DividaAtivaCobrancaExecFiscMemoriaPagItem item)
        {
            item.EstadoValido();
            if (item.EhValido)
            {
                Itens.Add(item);
                return;
            }

            EhValido = false;
            AdicionarMensagens(item.ObterMensagens());
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;

            foreach (var item  in Itens)
                item.ConfigurarCamposInsercao(usuarioID);
        }
    }
}