namespace Domain.Logic.Interfaces.Repository.Modules.DividaAtiva
{
    using System.Linq;
    using Architecture;
    using Entities.DividaAtiva.TermoConfissao;
    using System.Collections.Generic;
    public interface IDividaAtivaTermoConfissaoRepository : IBaseRepositorio<DividaAtivaTermoConfissao>
    {
        bool ExisteTermoAtivoPorNumeroProtocolo(string numeroProtocolo);
        bool ExisteTermoAtivoPorTitulo(int tituloID);
        List<DividaAtivaTermoConfissao> ObterTermosAguardandoAssinatura();
        List<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAbertoOuComRetornoOnline();
        List<DividaAtivaTermoConfissao> ObterTodosComSituacaoRescindidoNaFaseAdministrativa();
        List<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAberto();
        IQueryable<DividaAtivaTermoConfissao> ObterTermosComParcelasEmAbertoPorPessoaID(int pessoaID);
    }
}