namespace Application.ViewModel.Financeiro.TitulosReceber.Visualizar
{
    using System.Linq;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    public class VisualizarTituloFinanceiroViewModel : BaseViewModel
    {
        public int TituloID { get; set; }
        public string Cliente { get; set; }
        public ETipoTitulo TipoTituloValorID { get; set; }
        public string GrupoParticionamento { get; set; }
        public string NaturezaFinanceira { get; set; }
        public string CreditoPlanoContasContabil { get; set; }
        public string DebitoPlanoContasContabil { get; set; }
        public decimal Valor { get; set; }
        public decimal Saldo { get; set; }
        public ESituacaoTitulo SituacaoValorID { get; set; }
        public decimal ValorDesconto { get; set; }
        public decimal ValorMulta { get; set; }
        public decimal ValorJuros { get; set; }
        public string Observacao { get; set; }
        public int? RestricaoID { get; set; }
        public ETipoRestricao? TipoRestricaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public List<VisualizarTituloFinanceiroMovimentoViewModel> Movimentos { get; set; } = new List<VisualizarTituloFinanceiroMovimentoViewModel>();
        public List<VisualizarTituloFinanceiroCriterioViewModel> Criterios { get; set; } = new List<VisualizarTituloFinanceiroCriterioViewModel>();
        public List<VisualizarTituloFinanceiroOrigemViewModel> TitulosOrigem { get; set; } = new List<VisualizarTituloFinanceiroOrigemViewModel>();

        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosBaixaAutomatica => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).OrderByDescending(x=>x.NumeroParcela).ThenByDescending(t=>t.DataCredito);

        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosRetornoOnline => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE).OrderByDescending(x => x.NumeroParcela).ThenByDescending(t => t.DataCadastro);

        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosBaixaManual => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_MANUAL).OrderByDescending(x => x.NumeroParcela).ThenByDescending(t => t.DataCadastro);
        
        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosBaixaConfea => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_PELO_CONFEA).OrderByDescending(x => x.NumeroParcela).ThenByDescending(t => t.DataCadastro);

        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosBaixaSistemaLegado => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_PELO_SISTEMA_LEGADO).OrderByDescending(x => x.NumeroParcela).ThenByDescending(t => t.DataCadastro);

        public IEnumerable<VisualizarTituloFinanceiroMovimentoViewModel> MovimentosBaixaSolicitacao => Movimentos
            .Where(x => x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_SOLICITAÇÃO).OrderByDescending(x => x.NumeroParcela).ThenByDescending(t => t.DataCadastro);

    }

}