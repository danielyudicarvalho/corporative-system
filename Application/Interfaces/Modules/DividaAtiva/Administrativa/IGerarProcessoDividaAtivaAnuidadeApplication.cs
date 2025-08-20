namespace Application.Interfaces.Modules.DividaAtiva.Administrativa
{
    using Application.ViewModel.Anuidade.Cobranca.Divida;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using System.Collections.Generic;
    using ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;

    public interface IGerarProcessoDividaAtivaAnuidadeApplication : IBaseApplication<DividaAtiva>
    {
        EnviarDividaAtivaAnuidadeCobrancaViewModel ObterPorIDParaEncaminharParaDividaAtiva(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        void Gerar(int anuidadeCobrancaID, UsuarioLogado usuarioLogado);
        ConsultaCobrancaParaEnviarParaDividaAtivaViewModel Gerar(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado);

        EnviarDividaAtivaAnuidadeCobrancaViewModel CalcularValorDevidoAnuidade(EnviarDividaAtivaAnuidadeCobrancaViewModel viewModel, int usuarioID);
    }
}