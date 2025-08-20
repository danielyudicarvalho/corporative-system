namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia
{
    using Commons.Util.PDF;
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Architecture;
    using Entities.Reuniao.Votacao;
    public interface IIncumbenciaReuniaoService : IBaseService<Reuniao>
    {
        Reuniao GerarProcessoAdministrativo(Guid codigo, DocumentoPdf relatorioPauta, DocumentoPdf relatorioListaPresenca, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        Reuniao GerarAta(Guid codigo, UsuarioLogado usuarioLogado);
    }
}
