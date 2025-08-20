namespace Application.Interfaces.Modules.Reuniao.Convocacao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Convocacao;
    using System;
    using ViewModel.Reuniao.Convocacao;
    using ViewModel.Reuniao.Convocacao.Convocado;
    using ViewModel.Reuniao.Pauta.Visualizar;

    public interface IReuniaoConvocacaoApplication : IBaseApplication<ReuniaoConvocacao>
    {
        GerarOuAlterarConvocacaoViewModel ObterPautaParaGerarConvocacao(int reuniaoPautaID, string enderecoDaAplicacao);
        GerarOuAlterarConvocacaoViewModel ObterParaAlterar(int reuniaoConvocacaoID);
        GerarOuAlterarConvocacaoViewModel Gerar(GerarOuAlterarConvocacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        GerarOuAlterarConvocacaoViewModel Alterar(GerarOuAlterarConvocacaoViewModel viewModel, UsuarioLogado usuarioLogado);
        void AdicionarConvocado(AdicionarConvocadoConvocacaoGeradaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel CancelarConvocado(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel Enviar(int reuniaoConvocacaoID, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        ReenviarConvocacaoConvocadoViewModel ObterConvocadoParaReenviarConvocacao(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel Reenviar(ReenviarConvocacaoConvocadoViewModel viewModel, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        VisualizarReuniaoPautaViewModel SolicitarConvocacaoSuplente(int reuniaoConvocacaoID, Guid id, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        AdicionarConvocadoConvocacaoGeradaViewModel ObterParaAdicionarConvocado(int reuniaoConvocacaoID);
    }
}