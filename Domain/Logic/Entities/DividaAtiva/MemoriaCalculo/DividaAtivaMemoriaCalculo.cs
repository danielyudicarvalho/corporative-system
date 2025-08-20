namespace Domain.Logic.Entities.DividaAtiva.MemoriaCalculo
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes.Financeiro;
    using Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using TermoConfissao;
    using static System.DateTime;

    public class DividaAtivaMemoriaCalculo : BaseEntity
    {
        private const string MensagemPadraoCalculo = "Sem memória de cálculo";

        public DividaAtivaMemoriaCalculo() { }

        public DividaAtivaMemoriaCalculo(decimal valorOriginal, decimal valorAtualizado, int usuarioID, string calculo = null)
        {
            ValorAtualizado = valorAtualizado;
            ValorOriginal = valorOriginal;
            Calculo = calculo ?? MensagemPadraoCalculo;
            InformarUsuarioDataCadastro(usuarioID);
        }

        public DividaAtivaMemoriaCalculo(decimal valorOriginal, decimal valorAtualizado, int usuarioID, string calculo, List<DividaAtivaMemoriaCalculoAcrescimo> acrescimos)
        {
            ValorAtualizado = valorAtualizado;
            ValorOriginal = valorOriginal;
            Calculo = calculo ?? MensagemPadraoCalculo;
            InformarUsuarioDataCadastro(usuarioID);

            foreach (var acrescimoDecrescimo in acrescimos)
                AdicionarAcrescimo(acrescimoDecrescimo.AcrescimoDecrescimo, acrescimoDecrescimo.Valor);
        }

        public int DividaAtivaMemoriaCalculoID { get; set; }
        public decimal ValorOriginal { get; set; }
        public decimal ValorAtualizado { get; set; }
        public string Calculo { get; set; }
        public int? TipoCriterioCobrancaID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public decimal ValorOriginalAcompanhamento { get; set; }


        public decimal ObterSomatorioValorOriginalEAcompanhamento() 
        {
           return ValorOriginal + ValorOriginalAcompanhamento;
        }

        public virtual TipoCriterioCobranca TipoCriterioCobranca { get; set; }
        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<DividaAtivaTermoConfissao> TermosConfissao { get; set; } = new List<DividaAtivaTermoConfissao>();
        public virtual ICollection<DividaAtivaMemoriaCalculoAcrescimo> Acrescimos { get; set; } = new List<DividaAtivaMemoriaCalculoAcrescimo>();

        public IEnumerable<DividaAtivaMemoriaCalculoAcrescimo> AcrescimosPorTipo(EAcrescimoDecrescimo tipo) => Acrescimos.Where(x => x.AcrescimoDecrescimo?.AcrescimoDecrescimoValorID == tipo);

        public IEnumerable<DividaAtivaMemoriaCalculoAcrescimo> AcrescimosDeDesconto =>  AcrescimosPorTipo(EAcrescimoDecrescimo.Desconto);

        public IEnumerable<DividaAtivaMemoriaCalculoAcrescimo> AcrescimosSemDesconto => Acrescimos.Where(ac => ac.AcrescimoDecrescimo.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto);

        public decimal ObterValorTotalDesconto()
        {
          return  AcrescimosDeDesconto.Sum(x => x.Valor);
        }

        public decimal ObterValorDoAcrescimoPorTipo(EAcrescimoDecrescimo tipo)
        {
            return AcrescimosPorTipo(tipo).Any() ? AcrescimosPorTipo(tipo).Sum(v => v.Valor) : 0;
        }


        //Não mapeado
        public DividaAtiva DividaAtiva { get; set; }

        public override bool EstadoValido()
        {
            if (ValorOriginal <= 0)
                AdicionarQuebraDeRegra("Informe o Valor Original!");

            if (ValorAtualizado <= 0)
                AdicionarQuebraDeRegra("Informe o Valor Atualizado!");

            if (string.IsNullOrWhiteSpace(Calculo))
                AdicionarQuebraDeRegra("Informe a Memória de Cálculo!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            ValidarAcrescimos();
            return EhValido;
        }

        internal void InformarUsuarioDataCadastro(int usuarioID)
        {
            if (UsuarioCadastroID > 0) return;

            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }

        internal void AdicionarDescricaoValorAtualizado()
        {
            AdicionarDescricaoAoCalculo($"Valor total atualizado: <b>{ValorAtualizado:C}</b>.");
        }

        internal void AdicionarDescricaoSomaValorAtualizado()
        {
            AdicionarDescricaoAoCalculo($"Soma dos valores atualizados: <b>{ValorAtualizado:C}</b>.");
        }

        internal void AdicionarDescricaoAoCalculo(string descricao)
        {
            Calculo += $"<p>{descricao}</p>";
        }

        internal void AdicionarAoValorAtualizado(decimal valor)
        {
            ValorAtualizado += valor;
        }

        internal void DescontarDoValorAtualizado(decimal valor)
        {
            ValorAtualizado -= valor;
        }

        internal void AdicionarValorAcompanhamentoOriginal(decimal valor)
        {
            ValorOriginalAcompanhamento += valor;
        }

        internal void AdicionarAcrescimo(AcrescimoDecrescimo acrescimoDecrescimo, decimal valor)
        {
            var acresimo = new DividaAtivaMemoriaCalculoAcrescimo(acrescimoDecrescimo, valor);
            if (acresimo.EstadoValido())
            {
                Acrescimos.Add(acresimo);

                if (acrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto)
                    DescontarDoValorAtualizado(valor);
                else
                    AdicionarAoValorAtualizado(valor);

                return;
            }

            AdicionarQuebrasDeRegra(acresimo.ObterMensagens());            
        }

        internal decimal SomatorioDosAcrescimosComValorOriginal()
        {
            var valorAcrescimoSemDesconto = ValorOriginalAcompanhamento + Acrescimos.Where(ac => ac.AcrescimoDecrescimo.AcrescimoDecrescimoValorID != EAcrescimoDecrescimo.Desconto).Sum(x => x.Valor);
            var valor = ValorOriginal + valorAcrescimoSemDesconto;
            valor -= AcrescimosDeDesconto.Sum(ac => ac.Valor);

            return valor;
        }

        private void ValidarAcrescimos()
        {
            if (!Acrescimos.Any()) return;

            if (SomatorioDosAcrescimosComValorOriginal() != ValorAtualizado)
                AdicionarQuebraDeRegra($"O somatório dos acréscimos  com o valor Original {SomatorioDosAcrescimosComValorOriginal()}, deve ser igual ao  valor Atualizado {ValorAtualizado}!");

            foreach (var acrescimo in Acrescimos)
            {
                if (acrescimo.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(acrescimo.ObterMensagens());                
            }
        }
    }
}