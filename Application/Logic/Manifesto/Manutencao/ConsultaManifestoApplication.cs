namespace Application.Logic.Manifesto.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Ouvidoria;
    using Domain.Logic.Interfaces.Repository.Modules.Manifesto;
    using global::AutoMapper;
    using Interfaces.Modules.Manifesto;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Ouvidoria.Manifesto.Manutencao;

    public class ConsultaManifestoApplication : BasePaginacaoPredicadoApplication<ConsultaManifestoViewModel, Manifesto>, IConsultaManifestoApplication
    {
        private readonly IManifestoRepository _repository;

        public ConsultaManifestoApplication(IManifestoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaManifestoViewModel ConsultarPaginacao(ConsultaManifestoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Manifestos = Mapper.Map<List<ResultadoConsultaManifestoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ManifestoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaManifestoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            if (viewModel == null) return;

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                Predicado = Predicado.And(x => x.Pessoa.CpfCnpj == viewModel.CpfCnpj || x.CpfCnpj == viewModel.CpfCnpj);

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.Pessoa.Nome.Contains(viewModel.Nome) || x.NomeManifestante.Contains(viewModel.Nome));

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(x => x.ProtocoloManifesto.NumeroProtocolo == viewModel.NumeroProtocolo);

            if (viewModel.DataInicial.HasValue)
                Predicado = Predicado.And(x => x.DataCadastro >= viewModel.DataInicial);

            if (viewModel.DataFinal.HasValue)
            {
                var dataFinal = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(x => x.DataCadastro < dataFinal);
            }

            if (viewModel.Anonima.HasValue)
                Predicado = Predicado.And(x => x.Anonimo == (viewModel.Anonima == EBoleano.SIM));

            if (viewModel.Sigilosa.HasValue)
                Predicado = Predicado.And(x => x.Sigiloso == (viewModel.Sigilosa == EBoleano.SIM));

            if (viewModel.OrigemManifestoValorID.HasValue)
                Predicado = Predicado.And(x => x.OrigemManifestoValorID == viewModel.OrigemManifestoValorID);

            if (viewModel.AssuntoID.HasValue)
                Predicado = Predicado.And(x => x.ServicoIDAssunto == viewModel.AssuntoID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(x => x.SituacaoValorID == viewModel.SituacaoValorID);
        }
    }
}