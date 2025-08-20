namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;

    public interface IReuniaoConfiguradorPautaService : IBaseService<ReuniaoConfiguradorPauta>
    {
        ReuniaoConfiguradorPauta Inserir(EFinalidadeReuniao finalidadeValorID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, int? reuniaoConfiguradorPautaPaiID, UsuarioLogado usuarioLogado);
        ReuniaoConfiguradorPauta ObterParaEditar(int reuniaoConfiguradorPautaID);
        ReuniaoConfiguradorPauta Editar(int reuniaoConfiguradorPautaID, string descricao, int sequencia, bool deveHaverVotacao, ETipoVotacaoReuniao? tipoVotacaoValorID, UsuarioLogado usuarioLogado);
        ReuniaoConfiguradorPauta Cancelar(int reuniaoConfiguradorPautaID, UsuarioLogado usuarioLogado);
    }
}