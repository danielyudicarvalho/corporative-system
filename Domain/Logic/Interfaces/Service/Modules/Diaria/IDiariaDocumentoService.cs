namespace Domain.Logic.Interfaces.Service.Modules.Diaria
{
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Documento;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using Architecture;
    public interface IDiariaDocumentoService : IBaseService<DiariaSolicitacao>
    {
        DiariaSolicitacao ObterParaInformarEmpenho(int diariaSolicitacaoID);

        DiariaSolicitacao InformarEmpenho(int diariaSolicitacaoID,List<int> usuarios, List<Anexo> anexos, ETipoAssinaturaDocumento tipoAssinatura, string nomeBanco, UsuarioLogado usuarioLogado);

        DiariaDocumento ObterTextoPadraoAutorizacaoParaPagamento(int diariaSolicitacaoID);

        DiariaSolicitacao InformarAutorizacaoParaPagamento(int diariaSolicitacaoID, string autorizacao, int primeiroUsuario, int segundoUsuario, ETipoAssinaturaDocumento tipoAssinatura, UsuarioLogado usuarioLogado);
    }
}
