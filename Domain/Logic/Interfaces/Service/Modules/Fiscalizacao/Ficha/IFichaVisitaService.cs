namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha
{
    using System.Collections.Generic;
    using Entities.Poco;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Architecture;
    using Domain.Logic.ConstantTypes;

    public interface IFichaVisitaService : IBaseService<FichaVisita>
    {
        FichaVisita Assinar(int responsavelFichaVisitaID, Anexo anexo,List<Firma> firmas,string nomeBanco, UsuarioLogado usuarioLogado);
        FichaVisita AnalisarConclusao(int fichaVisitaID,EBoleano aprovou ,List<int> motivosIds,string justificativa, UsuarioLogado usuarioLogado);
    }
}
