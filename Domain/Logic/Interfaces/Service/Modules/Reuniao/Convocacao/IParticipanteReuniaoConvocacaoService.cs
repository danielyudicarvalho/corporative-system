namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Architecture;
    public interface IParticipanteReuniaoConvocacaoService : IBaseService<ReuniaoConvocacao>
    {
        ReuniaoConvocacao RegistrarLeitura(Guid id, UsuarioLogado usuarioLogado);

        ReuniaoConvocacao RegistrarPresenca(Guid id, UsuarioLogado usuarioLogado);

        ReuniaoConvocacao RegistrarAusencia(Guid id,string justificativa,Anexo anexo,string nomeBanco, UsuarioLogado usuarioLogado);

    }
}
