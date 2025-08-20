namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using Entities.Financeiro.Poco.Boleto.BB.Lista;

    public interface IBoletoBancoBrasilListaService : IBaseService<BoletoBancoBrasilLista>
    {
        BoletoBancoBrasilConsultaLista InserirBoletos(RetornoListaBoletosBB retorno, ConsultaListaBoletosBB consulta, UsuarioLogado usuarioLogado);
        BoletoBancoBrasilLista MarcarComoProcessadoNaoLiquidado(int boletoBancoBrasilListaID, string mensagem, UsuarioLogado usuarioLogado);
    }
}