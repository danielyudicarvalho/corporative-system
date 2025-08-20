namespace Domain.Logic.Services.DividaAtiva.Administrativa
{
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Interfaces.Repository.Modules.Cadastro;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.Administrativo;
    using Interfaces.Service.Modules.Financeiro;
    using System;
    using static System.DateTime;

    public class AlterarDataTermoInicialDividaAtivaAdmService : BaseDividaAtivaAdmService, IAlterarDataTermoInicialDividaAtivaAdmService
    {
        public AlterarDataTermoInicialDividaAtivaAdmService(IDividaAtivaRepository repository,
            IFeriadoRepository feriadoRepository,
            IINPCService inpcService,
            IRestricaoRepository restricaoRepository,
            ICalculoDataTermoInicialDividaAtivaAIService calculoDataTermoInicialDividaAtivaAIService)
            : base(repository, feriadoRepository, inpcService, restricaoRepository, calculoDataTermoInicialDividaAtivaAIService)
        {
        }

        public DividaAtiva AlterarDataTermoInicial(int dividaAtivaID, string justificativa, DateTime dataTermo, DateTime dataInicioJurus, UsuarioLogado usuarioLogado)
        {
            var divida = ObterPorID(dividaAtivaID);
            if (!divida.EhValido) return divida;

            divida.AtualizarDataTermoInicialDataInicioJurusValorDevido(justificativa, dataTermo, dataInicioJurus, CalcularValorAtualizadoMultaAI(dataTermo, divida.ProcessoAutoInfracao?.DataAutuacao ?? MinValue, divida.DividaAtivaAI?.ValorOriginal ?? 0), usuarioLogado.UsuarioID);
            if (!divida.EhValido) return divida;

            if (_repository.Atualizar(divida))
                divida.AdicionarMensagemDeSucesso("Data de início atualizada com sucesso!");
            else
                divida.AdicionarQuebraDeRegra("Não foi possível atualizar a data de iníco do termo!");

            return divida;
        }
    }
}