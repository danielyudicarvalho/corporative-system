namespace Domain.Logic.Interfaces.Service.Modules.Postagem
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Service.Architecture;
    using System.Collections.Generic;

    public interface IPublicacaoDiarioOficialService : IBaseService<PublicacaoDiarioOficial>
    {
        PublicacaoDiarioOficial Inserir(PublicacaoDiarioOficial publicacaoDiarioOficial,Anexo anexoPublicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);

        PublicacaoDiarioOficial ObterParaVincularAutoDeInfracao(int publicacaoDiarioOficialID);

        PublicacaoDiarioOficial VincularAutoDeInfracao(int publicacaoDiarioOficialID, List<int> autosIDs, UsuarioLogado usuarioLogado);


    }
}
