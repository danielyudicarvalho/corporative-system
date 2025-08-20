namespace Application.Interfaces.Modules.Financeiro.Boleto
{
    using Architecture;
    using BoletoNet;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;

    public interface IBoletoNetApplication : IBaseApplication<Boleto>
    {
        BoletoBancario GerarBoletoBancario(int boletoID, UsuarioLogado usuario);
        List<BoletoBancario> ObterBoletosImpressao(List<int> boletos);
        List<Boleto> ObterBoletosNoFormatoBoletoNET(List<int> boletos);
        BoletoBancario GerarBoletoBancario(int boletoID);
        BoletoBancario GerarBoletoBancarioConsultaPublica(int boletoID, string nossoNumero);
    }
}