namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using Entities.DividaAtiva.TermoConfissao;
    using System;

    public interface IGerarProcessoDividaAtivaRecuperacaoCreditoService : IBaseService<DividaAtiva>
    {
        DividaAtiva Gerar(int recuperacaoCreditoID, UsuarioLogado usuarioLogado);
        DividaAtivaParcelaRescindida ObterValorCorrigidoDaParcela(decimal valor, DateTime dataVencimento);
    }
}