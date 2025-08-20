namespace Application.Logic.RecuperacaoCredito
{
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using global::AutoMapper;
    using ViewModel.RecuperacaoCredito.Passo5;

    public partial class RecuperacaoCreditoApplication
    {
        public RecuperacaoCreditoPasso5ViewModel ObterParaFinalizar(int recuperacaoCreditoID)
        {
            Entidade = _service.ObterPorIDValidandoPasso(recuperacaoCreditoID, EPassoRecuperacaoCredito.Passo_5________Finalizar);

            var viewModel = Mapper.Map<RecuperacaoCreditoPasso5ViewModel>(Entidade);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public RecuperacaoCreditoPasso5ViewModel SalvarDadosPasso5(RecuperacaoCreditoPasso5ViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarPasso5(viewModel.RecuperacaoCreditoID, Mapper.Map<Anexo>(viewModel.Anexo), nomeBanco, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioTermoConfissao(RecuperacaoCreditoPasso5ViewModel viewModel)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "RecuperacaoCredito/TermoConfissaoRC"
            };

            relatorio.AdicionarParametro("RecuperacaoCreditoID", viewModel.RecuperacaoCreditoID.ToString());
            relatorio.AdicionarParametro("UsuarioIDRepresentanteLegal", viewModel.UsuarioRepresentanteLegalID.ToString());
            relatorio.AdicionarParametro("UsuarioColaboradorCREAID", viewModel.UsuarioColaboradorCREAID.ToString());
            relatorio.AdicionarParametro("UsuarioIDTestemunhaUm", viewModel.UsuarioPrimeiraTestemunhaID.ToString());
            relatorio.AdicionarParametro("UsuarioIDTestemunhaDois", viewModel.UsuarioSegundaTestemunhaID.ToString());
            return relatorio;
        }
    }
}