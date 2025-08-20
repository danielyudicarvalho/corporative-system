namespace Application.Logic.Postagem
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Postagem;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Service.Modules.Postagem;
    using global::AutoMapper;
    using Interfaces.Modules.Postagem;
    using ViewModel.Fiscalizacao.Postagem;
    using ViewModel.Postagem;

    public class ControlePostagemApplication : BaseApplication<ControlePostagem>, IControlePostagemApplication
    {
        private readonly IControlePostagemService _service;

        public ControlePostagemApplication(IControlePostagemService service)
        {
            _service = service;
        }

        public ReceberARViewModel ReceberAR(ReceberARViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ReceberAR(Mapper.Map<ReceberAR>(viewModel), nomeDoBancoArquivoAtivo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ReceberARViewModel ReceberARSemAnexo(ReceberARViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ReceberARSemAnexo(Mapper.Map<ReceberAR>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InformarNumeroARPostagemViewModel InformarNumeroAR(InformarNumeroARPostagemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarNumeroAR(Mapper.Map<ControlePostagem>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.ControlePostagemID = Entidade.ControlePostagemID;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}