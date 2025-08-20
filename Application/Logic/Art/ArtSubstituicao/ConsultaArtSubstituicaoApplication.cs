namespace Application.Logic.Art.ArtSubstituicao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art.ArtSubstituicao;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Art.ArtSubstituicao;

    public class ConsultaArtSubstituicaoApplication : BasePaginacaoPredicadoApplication<ConsultaArtSubstituicaoViewModel, ArtSubstituicao>, IConsultaArtSubstituicaoApplication
    {
        private readonly IArtSubstituicaoRepository _repository;

        public ConsultaArtSubstituicaoApplication(IArtSubstituicaoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaArtSubstituicaoViewModel ConsultarPaginacao(ConsultaArtSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Substituicoes = Mapper.Map<IEnumerable<ResultadoPesquisaArtSubstituicaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ArtSubstituicaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaArtSubstituicaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            var numeroArtOrigem = viewModel.NumeroArtOrigem.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(numeroArtOrigem))
                Predicado = Predicado.And(x => x.Art.ArtSubstituida.Numero.StartsWith(numeroArtOrigem));

            var numeroArtSubstituta = viewModel.NumeroArtSubstituta.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(numeroArtSubstituta))
                Predicado = Predicado.And(x => x.Art.Numero.StartsWith(numeroArtSubstituta));

            if (viewModel.SituacaoAnaliseValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoAnaliseValorID == viewModel.SituacaoAnaliseValorID);

            if (viewModel.TipoArtValorID.HasValue)
                Predicado = Predicado.And(x => x.Art.TipoArtValorID == viewModel.TipoArtValorID);

            if (!usuarioLogado.EhFuncionarioDoCrea)
                Predicado = Predicado.And(x => x.UsuarioCadastro.PessoaID == usuarioLogado.PessoaID);
            else
            {
                var cpfProfissional = viewModel.CpfProfissional.RemoveMascara();
                if (!string.IsNullOrWhiteSpace(cpfProfissional))
                    Predicado = Predicado.And(x => x.UsuarioCadastro.PessoaFisica.CpfCnpj == cpfProfissional);

                if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                    Predicado = Predicado.And(x => x.UsuarioCadastro.PessoaFisica.Nome.Contains(viewModel.NomeProfissional));
            }
        }
    }
}