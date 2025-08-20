namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva.TermoConfissao;
    using System;
    using System.Collections.Generic;

    public interface IAtualizarSituacaoTermoConfissaoDividaAtivaService : IBaseService<DividaAtivaTermoConfissao>
    {
        void AtualizarSituacao(Action<DividaAtivaTermoConfissao, int, int> atualizacao, Action<string> fimAtualizacao, List<KeyValuePair<int, byte[]>> relatorios, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
    }
}