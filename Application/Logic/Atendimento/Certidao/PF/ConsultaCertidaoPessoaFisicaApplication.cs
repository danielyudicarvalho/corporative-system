namespace Application.Logic.Atendimento.Certidao.PF
{
    using System.Linq;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Certidao.PF;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Atendimento.Certidao.PF;
    public class ConsultaCertidaoPessoaFisicaApplication : BasePaginacaoPredicadoApplication<ConsultaCertidaoPFViewModel, CertidaoPessoaFisica>, IConsultaCertidaoPessoaFisicaApplication
    {
        private readonly ICertidaoPessoaFisicaRepository _repository;

        public ConsultaCertidaoPessoaFisicaApplication(ICertidaoPessoaFisicaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaCertidaoPFViewModel ConsultarPaginacao(ConsultaCertidaoPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Certidoes = Mapper.Map<IEnumerable<ResultadoConsultaCertidaoPessoaFisicaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.CertidaoPessoaFisicaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCertidaoPFViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            Predicado = Predicado.And(x => x.SituacaoValorID != ESituacaoCertidaoPessoaFisica.CONTRAPROVA);

            if (viewModel == null) return;

            if (!usuarioLogado.EhFuncionarioDoCrea)
                viewModel.ProfissionalPessoaID = usuarioLogado.PessoaID;

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(e => e.ProfissionalSistema.Nome.Contains(viewModel.Nome));

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(e => e.ProfissionalSistema.CpfCnpj == viewModel.CpfCnpj);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(e => e.DataCadastro >= viewModel.DataInicio);

            if (viewModel.DataFinal.HasValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(e => e.DataCadastro < data);
            }

            if (viewModel.ProfissionalPessoaID.HasValue)
                Predicado = Predicado.And(e => e.ProfissionalPessoaID == viewModel.ProfissionalPessoaID);

            if (viewModel.CertidaoPessoaFisicaID.HasValue)
                Predicado = Predicado.And(e => e.CertidaoPessoaFisicaID == viewModel.CertidaoPessoaFisicaID);

            if (viewModel.TipoCertidaoPFValorID.HasValue)
                Predicado = Predicado.And(e => e.TipoCertidaoPFValorID == viewModel.TipoCertidaoPFValorID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == (ESituacaoCertidaoPessoaFisica)viewModel.SituacaoValorID);

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
                Predicado = Predicado.And(e => e.Processo.Solicitacao.Protocolo.NumeroProtocolo == viewModel.NumeroProtocolo);

            if (!string.IsNullOrEmpty(viewModel.NumeroArt))
                Predicado = Predicado.And(x => x.Cats.Any(c => c.Numero.Equals(viewModel.NumeroArt)));

        }
    }
}