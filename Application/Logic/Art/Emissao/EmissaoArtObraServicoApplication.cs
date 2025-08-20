namespace Application.Logic.Art.Emissao
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.Art;
    using ViewModel.Art.Emissao.AtividadeTecnica;
    using ViewModel.Art.ObraServico;
    public partial class EmissaoArtApplication
    {
        public ArtObraServicoDadosViewModel ObterParaInformarDadosDaObraServico(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido)
            {
                var obraServico = Entidade.Contratantes.FirstOrDefault()?.ObraServicoArt;
                return obraServico != null ? Mapper.Map<ArtObraServicoDadosViewModel>(obraServico) : Mapper.Map<ArtObraServicoDadosViewModel>(Entidade);
            }

            var viewModel = Mapper.Map<ArtObraServicoDadosViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoDadosViewModel InformarDadosObraServico(ArtObraServicoDadosViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDadosObraServico(viewModel.ArtID, Mapper.Map<ObraServicoArt>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoTipoParticipacaoTecnicaViewModel ObterParaInformarTipoParticipacaoTecnicaObraServico(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<ArtObraServicoTipoParticipacaoTecnicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoTipoParticipacaoTecnicaViewModel InformarTipoParticipacaoTecnicaObraServico(ArtObraServicoTipoParticipacaoTecnicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarTipoParticipacaoTecnicaObraServico(Mapper.Map<Art>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoDeclaracaoSubempreitadaViewModel ObterParaInformarDeclaracaoSubEmpreitada(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            var viewModel = Mapper.Map<ArtObraServicoDeclaracaoSubempreitadaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoDeclaracaoSubempreitadaViewModel InformarDeclaracaoSubEmpreitada(ArtObraServicoDeclaracaoSubempreitadaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarDeclaracaoSubEmpreitada(Mapper.Map<Art>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EnderecoArtViewModel ObterEnderecoComercialProfissionalOuEmpresaContratada(int artID, UsuarioLogado usuarioLogado)
        {
            EnderecoArtViewModel viewModel;
            Entidade = _service.ObterArtPendenteParaEmissao(artID, usuarioLogado);

            if (Entidade.EhValido)
                Entidade.VerificaSeProfissionalOuEmpresaContratadaPossuiEnderecoComercial();

            if (!Entidade.EhValido)
            {
                viewModel = new EnderecoArtViewModel();
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                return viewModel;
            }

            viewModel = Mapper.Map<EnderecoArtViewModel>(Entidade.EmpresaContratadaID.HasValue ? Entidade.EmpresaContratada.ObterEnderecoPorTipo(ETipoEndereco.CORRESPONDÊNCIA)
                : Entidade.Profissional.ObterEnderecoPorTipo(ETipoEndereco.COMERCIAL));

            if (viewModel?.MunicipioID != null)
                viewModel.PaisID = EPais.Brasil;

            return viewModel;
        }

        public ArtObraServicoComplementarSubstituicaoViewModel ObterParaComplementar(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaComplementar(artID, usuarioLogado);

            var viewModel = Mapper.Map<ArtObraServicoComplementarSubstituicaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoComplementarSubstituicaoViewModel Complementar(int artComplementadaID, ArtObraServicoComplementarSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Complementar(artComplementadaID, Mapper.Map<Art>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.ArtID = Entidade.EhValido ? Entidade.ArtID : viewModel.ArtID;
            return viewModel;

        }

        public ArtObraServicoComplementarSubstituicaoViewModel ObterParaSubstituirArtComplementar(int artID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaSubstituirArtComplementar(artID, usuarioLogado);

            var viewModel = Mapper.Map<ArtObraServicoComplementarSubstituicaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ArtObraServicoComplementarSubstituicaoViewModel SubstituirArtComplementar(ArtObraServicoComplementarSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SubstituirArtComplementar(Mapper.Map<Art>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AtividadeTecnicaArtViewModel ValidarAtividadeComplementar(NovaAtividadeTecnicaArtViewModel viewModel)
        {
            var atividadeTecnica = _service.ValidarAtividadeComplementar(Mapper.Map<AtividadeTecnicaArt>(viewModel));
            //A tos id deve ser mantida pois na validação pode torna-la como complemento e ainda não existiu a persistência na base.
            var tosID = viewModel.TipoObraServicoArtID;
            var viewModelAtividade = Mapper.Map<AtividadeTecnicaArtViewModel>(atividadeTecnica);
            viewModelAtividade.AdicionarMensagens(atividadeTecnica.ObterMensagens());
            viewModelAtividade.TipoObraServicoArtID = tosID;
            return viewModelAtividade;
        }
    }
}