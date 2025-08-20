namespace Application.Logic.Art.Emissao
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Art.Multipla;
    using ViewModel.Art.Visualizar;

    public partial class EmissaoArtApplication
    {
        public ContratanteArtMultiplaViewModel ObterParaInformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<ContratanteArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ContratanteArtMultiplaViewModel AdicionarOuEditarContratanteMultiplaMensal(ContratanteArtMultiplaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarOuEditarContratanteMultiplaMensal(Mapper.Map<ContratanteArt>(viewModel), usuarioLogado);

            viewModel.Contratantes = Mapper.Map<List<VisualizarContratanteArtViewModel>>(Entidade.Contratantes);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ContratanteArtMultiplaViewModel ObterContratanteMultiplaMensalParaEditar(int artID, int contratanteArtID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido) return Mapper.Map<ContratanteArtMultiplaViewModel>(Entidade.ObterContratantePorID(contratanteArtID));

            var viewModel = Mapper.Map<ContratanteArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ContratanteArtMultiplaViewModel RemoverContratanteMultiplaMensal(int artID, int contratanteArtID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RemoverContratanteMultiplaMensal(artID, contratanteArtID, usuarioLogado);

            var viewModel = Mapper.Map<ContratanteArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ContratanteArtMultiplaViewModel InformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarContratanteMultiplaMensal(artID, usuarioLogado);

            var viewModel = Mapper.Map<ContratanteArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public QuantidadeArtMultiplaViewModel ObterParaQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<QuantidadeArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public QuantidadeArtMultiplaViewModel ObterContratanteMultiplaMensalParaAdicionarQuantidadeAtividade(int artID, int contratanteArtID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido) return Mapper.Map<QuantidadeArtMultiplaViewModel>(Entidade.ObterContratantePorID(contratanteArtID));

            var viewModel = Mapper.Map<QuantidadeArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public QuantidadeArtMultiplaViewModel AdicionarQuantidadeAtividadeContratanteMultiplaMensal(QuantidadeArtMultiplaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarQuantidadeAtividadeContratanteMultiplaMensal(Mapper.Map<ContratanteArt>(viewModel), usuarioLogado);

            viewModel = Mapper.Map<QuantidadeArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public QuantidadeArtMultiplaViewModel InformarQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarQuantidadeAtividadeMultiplaMensal(artID, usuarioLogado);

            var viewModel = Mapper.Map<QuantidadeArtMultiplaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnderecoArtMultiplaViewModel ObterEnderecoDaPessoaParaNaMultiplaMensal(int pessoaID)
        {
            var pessoa = _pessoaRepository.ObterPorID(pessoaID);
            if (pessoa == null || !pessoa.EnderecosValidos.Any()) return null;

            var endereco = Mapper.Map<EnderecoArtMultiplaViewModel>(pessoa.EnderecosValidos.Last());
            endereco.PaisID = endereco.PaisID ?? EPais.Brasil;
            return endereco;
        }
    }
}