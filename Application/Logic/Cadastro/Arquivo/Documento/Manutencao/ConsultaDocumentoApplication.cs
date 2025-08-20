namespace Application.Logic.Cadastro.Arquivo.Documento.Manutencao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.Arquivo.Documento.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Cadastro.Arquivo.Documento.Manutencao;

    public class ConsultaDocumentoApplication : BasePaginacaoPredicadoApplication<ConsultaDocumentoViewModel, Domain.Logic.Entities.Cadastro.Arquivo.Documento>, IConsultaDocumentoApplication
    {
        private readonly IDocumentoRepository _repository;

        public ConsultaDocumentoApplication(IDocumentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDocumentoViewModel ConsultarPaginacao(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Documentos = Mapper.Map<IEnumerable<ResultadoConsultaDocumentoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DocumentoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDocumentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            if (!string.IsNullOrWhiteSpace(viewModel.Descricao))
                Predicado = Predicado.And(p => p.Descricao.Contains(viewModel.Descricao));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(p => p.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(p => p.Servicos.Any(s => s.ServicoID == viewModel.ServicoID));

            if (viewModel.AreaID.HasValue)
                Predicado = Predicado.And(p => p.Servicos.Any(s => s.Servico.AreaID == viewModel.AreaID));
        }
    }
}