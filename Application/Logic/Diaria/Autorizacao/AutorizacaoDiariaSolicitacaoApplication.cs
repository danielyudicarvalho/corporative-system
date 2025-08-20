namespace Application.Logic.Diaria.Solicitacao
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using ViewModel.Diaria.Solicitacao.Autorizacao;
    public partial class DiariaSolicitacaoApplication
    {
        public EmissorDeRelatorio EmitirRelatorioSolicitacao(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            return EmitirRelatorioSolicitacao(diariaSolicitacaoID.ToString(), null, usuarioLogado.UsuarioID.ToString());
        }

        public EmissorDeRelatorio EmitirRelatorioSolicitacao(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            return EmitirRelatorioSolicitacao(viewModel.DiariaSolicitacaoID.ToString(), viewModel.JustificativaAutorizacao, usuarioLogado.UsuarioID.ToString());
        }

        public AutorizarIndeferirDiariaSolicitacaoViewModel Indeferir(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Indeferir(Mapper.Map<DiariaSolicitacao>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AutorizarIndeferirDiariaSolicitacaoViewModel Autorizar(AutorizarIndeferirDiariaSolicitacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Autorizar(Mapper.Map<DiariaSolicitacao>(viewModel), nomeBanco, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AutorizacaoDiariaSolicitacaoViewModel Autorizar(AutorizacaoDiariaSolicitacaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Autorizar(Mapper.Map<List<DiariaSolicitacao>>(viewModel.SolicitacoesSelecionadas), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        private EmissorDeRelatorio EmitirRelatorioSolicitacao(string diariaSolicitacaoID, string justificativaAutorizacao, string usuarioID)
        {
            var relatorio = new EmissorDeRelatorio { Formato = EFormatoImpressao.PDF, Arquivo = "Diaria/Solicitacao/SolicitacaoDiaria" };

            relatorio.AdicionarParametro("diariaSolicitacaoID", diariaSolicitacaoID);
            relatorio.AdicionarParametro("usuarioAutorizadorID", usuarioID);
            relatorio.AdicionarParametro("justificativaAutorizacao", justificativaAutorizacao);

            return relatorio;
        }
    }
}