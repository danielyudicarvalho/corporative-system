namespace Domain.Logic.Entities.Cadastro
{
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public partial class Pessoa
    {       

        public bool PossuiTermoDeConfissaoEmPagamento() 
        {
            return TermosDeConfissaoAtivos.Any(t => t.ParcelasAtivas.Any(p => !p.ParcelaEstaPaga));
        }      


        public DateTime ObterMenorDataDeValidadeDaParcelaSemPagamentoTermoDeconfissaoAtivos()
        {
            return TermosDeConfissaoAtivos.Where(t=> t.ParcelasAtivas.Any(p=>!p.ParcelaEstaPaga))
                .Select(rc => rc.ObterMenorDataVencimentoSemPagamento()).DefaultIfEmpty(MinValue).Min();
        }

        private void VerificaSePossuiTermoDeConfissaoComParcelaVencidaSemPagamento() 
        {
            if (PossuiTermoDeConfissaoEmPagamento() && TermosDeConfissaoAtivos.Any(t => t.PossuiParcelaEmAtraso()))
                AdicionarQuebraDeRegra($"{Nome} possui termo de confissão de dívda ativa com parcelamento em atraso!");

        }

        private void VerificaSePossuiTermoDeConfissaoComNenhumaParcelaPaga()
        {
            if (PossuiTermoDeConfissaoEmPagamento() && TermosDeConfissaoAtivos.Any(t => t.NaoQuitouNenhumaParcela))
                AdicionarQuebraDeRegra($"{Nome} possui termo de confissão de dívda ativa pendente de pagamento!");

        }       

        internal void VerificaSeEstaEmDiaComTermoDeConfissaoDeDividaAtiva() 
        {
            if (!PossuiTermoDeConfissaoEmPagamento()) return;

            VerificaSePossuiTermoDeConfissaoComParcelaVencidaSemPagamento();

            VerificaSePossuiTermoDeConfissaoComNenhumaParcelaPaga();
        }
    }
}