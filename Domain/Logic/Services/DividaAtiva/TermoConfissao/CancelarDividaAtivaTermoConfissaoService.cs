namespace Domain.Logic.Services.DividaAtiva.TermoConfissao
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using Interfaces.Repository.Modules.DividaAtiva;
    using Interfaces.Service.Modules.DividaAtiva.TermoConfissao;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Transactions;

    public class CancelarDividaAtivaTermoConfissaoService : BaseDividaAtivaTermoConfissaoService, ICancelarDividaAtivaTermoConfissaoService
    {
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;

        public CancelarDividaAtivaTermoConfissaoService(IDividaAtivaTermoConfissaoRepository repository, IDocumentoProcessoAdministrativoService documentoProcessoAdmService) : base(repository)
        {
            this.documentoProcessoAdmService = documentoProcessoAdmService;
        }

        public DividaAtivaTermoConfissao Cancelar(int dividaAtivaTermoConfissaoID, UsuarioLogado usuarioLogado)
        {
            var termoConfissao = ObterPorID(dividaAtivaTermoConfissaoID);
            if (!termoConfissao.EhValido) return termoConfissao;

            using (var transacao = new TransactionScope())
            {
                termoConfissao = CancelarPagamentos(termoConfissao, usuarioLogado.UsuarioID);
                if (!termoConfissao.EhValido) return termoConfissao;

                termoConfissao = ExcluirDocumentoTermoConfissao(termoConfissao, usuarioLogado);
                if (!termoConfissao.EhValido) return termoConfissao;

                termoConfissao.EhValido = repository.Atualizar(termoConfissao);
                if (termoConfissao.EhValido) transacao.Complete();
            }

            termoConfissao.AdicionarMensagem(termoConfissao.EhValido ? $"Termo de confissão {termoConfissao.Numero} cancelado com sucesso!" : $"Não foi possível cancelar o termo de confissão {termoConfissao.Numero}!", termoConfissao.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return termoConfissao;
        }

        private DividaAtivaTermoConfissao CancelarPagamentos(DividaAtivaTermoConfissao termoConfissao, int usuarioID)
        {
            foreach (var pagamento in termoConfissao.PagamentosAtivos)
            {
                foreach (var controlePagamento in pagamento.ControlesDePagamentosAtivos)
                {
                    controlePagamento.Cobranca.CancelarPagamento(usuarioID);
                    if (controlePagamento.Cobranca.EhValido) continue;

                    termoConfissao.AdicionarQuebrasDeRegra(controlePagamento.Cobranca.ObterMensagens());
                    return termoConfissao;
                }
            }

            return termoConfissao;
        }
        private DividaAtivaTermoConfissao ExcluirDocumentoTermoConfissao(DividaAtivaTermoConfissao termoConfissao, UsuarioLogado usuarioLogado)
        {
            if (termoConfissao.DocumentoTermoConfissao == null) return termoConfissao;

            var processoAdministrativo = documentoProcessoAdmService.ExcluirDocumento(termoConfissao.DocumentoTermoConfissao, usuarioLogado);
            if (processoAdministrativo.EhValido) return termoConfissao;

            termoConfissao.AdicionarQuebrasDeRegra(processoAdministrativo.ObterMensagens());
            return termoConfissao;
        }
    }
}