namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Postagem;
    using Entities.Fiscalizacao.Auto;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    public interface IAutoInfracaoService : IBaseService<AutoInfracao>
    {
        AutoInfracao ObterParaGerarProcesso(int autoInfracaoID);
        AutoInfracao CancelarNumeroAR(int autoInfracaoID, UsuarioLogado usuarioLogado);
        AutoInfracao InformarDevolucaoARRecebido(int autoInfracaoID, string nomeDoBancoArquivoAtivo, ReceberAR devolucaoRecebimentoAR, UsuarioLogado usuarioLogado);
        AutoInfracao ObterParaInformarDevolucaoARRecebido(int autoInfracaoID);
        AutoInfracao Instruir(int autoInfracaoID, string descricao, List<Anexo> anexos, string nomeBanco, UsuarioLogado usuarioLogado);
        AutoInfracao CancelarInstrucao(int autoInfracaoID, int autoInfracaoInstrucaoID, UsuarioLogado usuarioLogado);
        AutoInfracao ComplementarDefesa(AutoInfracaoComplementacao complementacao, UsuarioLogado usuarioLogado);
        AutoInfracao ComplementarInstrucao(AutoInfracaoComplementacao complementacao, UsuarioLogado usuarioLogado);
        AutoInfracao CancelarComplementacao(int autoInfracaoID, int autoInfracaoComplementacaoID, UsuarioLogado usuarioLogado);
    }
}