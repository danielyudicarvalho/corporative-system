namespace Application.ViewModel.Diaria.Manutencao.Cotacao.AguardandoAutorizacao
{
    using Application.ViewModel.Diaria.Solicitacao.Autorizacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    public class ConsultaCotacaoAguardandoAutorizacaoViewModel : AutorizacaoDiariaSolicitacaoViewModel
    {
        public List<Guid> CotacoesAutorizar { get; set; } = new List<Guid>();

        public void EstadoValidoAutorizar()
        {
            if (CotacoesAutorizar.Any()) return;

            AdicionarQuebraDeRegra("Obrigatório informar ao menos uma cotação!");
        }
    }
}