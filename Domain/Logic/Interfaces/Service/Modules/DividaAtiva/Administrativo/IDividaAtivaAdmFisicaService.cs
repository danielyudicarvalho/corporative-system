namespace Domain.Logic.Interfaces.Service.Modules.DividaAtiva.Administrativo
{
    using Architecture;
    using ConstantTypes.DividaAtiva;
    using Entities.Autenticacao;
    using Entities.DividaAtiva;
    using System;

    public interface IDividaAtivaAdmFisicaService : IBaseService<DividaAtiva>
    {
        DividaAtiva Nova(DividaAtiva dividaAtiva, string numeroProcesso, int pessoaID, UsuarioLogado usuarioLogado);
        DividaAtiva ObterParaInformarDadosPasso1Ou2(int dividaAtivaID);
        DividaAtiva AlterarDadosCadastrais(DividaAtiva dividaAtiva, UsuarioLogado usuarioLogado);
        DividaAtivaAnuidade ConfigurarValoresPasso2(int exercicio, decimal valorAnuidade, DateTime dataRecebimentoDivida);
        decimal ObterValorAnuidadePasso2(int dividaAtivaID, int exercicio);
        DividaAtiva SalvarDadosPasso2(DividaAtiva dividaAtivaPasso, UsuarioLogado usuarioLogado);
        DateTime CalcularDataTermoInicialPasso2(DateTime data);
        decimal CalcularValorAtualizadoMultaAIPasso2(DateTime dataTermoInicial, DateTime dataAutuacao, decimal valorMulta);
        DividaAtiva ObterParaInformarDadosDosPassosMaioresQue2(int dividaAtivaID);
        DividaAtiva SalvarDadosPasso3(int dividaAtivaID, DividaAtivaCartaCobranca dividaAtivaCartaCobranca, decimal valor, UsuarioLogado usuarioLogado);
        DividaAtiva SalvarDadosPasso4(int dividaAtivaID, DividaAtivaCertidao certidaoDividaAtiva,decimal valor,UsuarioLogado usuarioLogado);
        DividaAtiva InformarCadin(int dividaAtivaID, bool foiEnviadoAoCadin, DividaAtivaCADIN cadin,UsuarioLogado usuarioLogado);
        DividaAtiva ObterParaInformarDadosDosPasso6(int dividaAtivaID);
        DividaAtiva SalvarDadosPasso6(int dividaAtivaID, DateTime? dataEnvioProtesto, DateTime? dataProtesto, int? cartorioID, UsuarioLogado usuarioLogado);
        DividaAtiva SalvarPasso8(int dividaAtivaID, UsuarioLogado usuarioLogado);
        DividaAtiva ObterParaInformarPagamento(int dividaAtivaID);
        DividaAtiva InformarPagamento(int dividaAtivaID,bool estaEmPagamento, string nossoNumero, ETipoCobrancaDividaAtiva tipoCobranca,UsuarioLogado usuarioLogado);
    }
}