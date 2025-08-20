namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;

    public interface IGerarProcessoDividaAtivaAnuidadeService : IBaseService<DividaAtiva>
    {
        AnuidadeCobranca ObterPorIDParaEncaminharParaDividaAtiva(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        DividaAtiva Gerar(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int exercicio, decimal valorDevido);
        DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int exercicio, decimal valorDevido, DateTime dataRecebimento);
        DividaAtivaAnuidade ObterValorCorrigidoAnuidadeEPrescricao(int anuidadeCobrancaID, int exercicio, decimal valorDevido, int usuarioID);
    }
}