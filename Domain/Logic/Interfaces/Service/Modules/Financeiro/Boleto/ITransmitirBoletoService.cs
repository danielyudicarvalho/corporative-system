using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;

namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto
{
    using Architecture;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    using Entities.Autenticacao;
    using Entities.Financeiro.Poco;
    using System.Collections.Generic;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    using Domain.Logic.ConstantTypes.Financeiro;
    public interface ITransmitirBoletoService : IBaseService<Boleto>
    {
        Boleto Transmitir(BoletoRetornoCaixa boletoRetornoCaixa, UsuarioLogado usuarioLogado);
        Boleto Transmitir(RetornoRegistroBoletoBB registroBoletoBB, UsuarioLogado usuarioLogado);
        Boleto Baixar(RetornoBaixaBoletoBB baixa, UsuarioLogado usuarioLogado);
        bool MarcarParaEmTransmissao(List<int> boletos);
        Boleto ObterBoletoPendenteAguardandoInclusao(int boletoID,EBanco banco);
        bool DesmarcarEmTransmissao(List<int> list);
        bool DesmarcarBoletosTravadosEmTransmissao(EBanco banco);
        ConsultaBoletoTransmissao ObterEValidarBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissaoCaixa);
        void GravarLogBoleto(int boletoID, BoletoRetornoCaixa boletoRetornoCaixa, UsuarioLogado usuarioLogado);
    }
}