namespace Domain.Logic.Interfaces.Service.Modules.Reuniao.Convocacao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Reuniao.Convocacao;
    using Entities.Reuniao.Pauta;
    using System;
    using System.Collections.Generic;

    public interface IReuniaoConvocacaoService : IBaseService<ReuniaoConvocacao>
    {
        ReuniaoConvocacao ObterPorID(int reuniaoPautaID);
        ReuniaoPauta ObterPautaParaGerarConvocacao(int reuniaoPautaID);
        ReuniaoConvocacao Gerar(int reuniaoPautaID, string texto, List<ReuniaoConvocado> convocados, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao ObterParaAlterar(int reuniaoConvocacaoID);
        ReuniaoConvocacao Alterar(int reuniaoConvocacaoID, string texto, List<ReuniaoConvocado> convocados, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao AdicionarConvocados(int reuniaoConvocacaoID, ReuniaoConvocado convocado, List<int> conselheirosOuIntegrantes, int? pessoaAreaPresidenteID, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao CancelarConvocado(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao Enviar(int reuniaoConvocacaoID, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        ReuniaoConvocado ObterConvocadoParaReenviarConvocacao(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao Reenviar(int reuniaoConvocacaoID, Guid id, string email, string texto, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        ReuniaoConvocacao SolicitarConvocacaoSuplente(int reuniaoConvocacaoID, Guid id, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
    }
}