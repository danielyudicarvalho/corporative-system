namespace Application.Interfaces.Modules.Financeiro.Boleto
{
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Architecture;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using ViewModel.Financeiro.Boleto;
    using ViewModel.Financeiro.Boleto.WbsBancos;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    public interface ITransmitirBoletoApplication : IBaseApplication<Boleto>
    {
        List<BoletoWbsBancoViewModel> ObterBoletosAguardandoTransmissao(TransmissaoBoletoBancoViewModel viewModel);
        List<RegistroBoletoBB> ObterBoletosAguardandoTransmissaoBancoDoBrasil(TransmissaoBoletoBancoViewModel viewModel);
        BoletoViewModel Transmitir(Envelope boletoRetornoCaixa, UsuarioLogado usuarioLogado, EOperacao operacao, int boletoID);
        BoletoViewModel Transmitir(RetornoRegistroBoletoBB boletoRetornoBB, int boletoID, UsuarioLogado usuarioLogado);
        BoletoViewModel Baixar(RetornoBaixaBoletoBB baixa, int boletoID, UsuarioLogado usuarioLogado);
        bool MarcarParaEmTransmissao(List<int> boletosIDs);
        bool DesmarcarEmTransmissao(List<int> boletosIDs);
        bool MarcarParaEmTransmissao(List<BoletoWbsBancoViewModel> boletos);
        bool DesmarcarEmTransmissao(List<BoletoWbsBancoViewModel> boletos);
        bool DesmarcarBoletosTravadosEmTransmissao(EBanco banco);
        BoletoWbsBancoViewModel ObterBoletoPendenteAguardandoTransmissao(int boletoID, EBanco banco);
        RegistroBoletoBB ObterBoletoPendenteAguardandoTransmissaoDoBancoDoBrasil(int boletoID);
        BoletoWbsBancoViewModel ObterBoletoPorNossoNumero(string nossoNumero);
        TransmissaoBoletoBancoViewModel ObterBoletosAguardandoTransmissaoParaIndex(TransmissaoBoletoBancoViewModel viewModel);
        void GravarLogBoleto(BoletoWbsBancoViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}