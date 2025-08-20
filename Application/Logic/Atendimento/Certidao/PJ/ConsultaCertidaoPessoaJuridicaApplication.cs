namespace Application.Logic.Atendimento.Certidao.PJ
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Certidao.PJ;
    using global::AutoMapper;
    using Interfaces.Modules.Atendimento.Certidao.PJ;
    using LinqKit;
    using System.Collections.Generic;
    using ViewModel.Atendimento.Certidao.PJ;
    using static System.DateTime;

    public class ConsultaCertidaoPessoaJuridicaApplication : BasePaginacaoPredicadoApplication<ConsultaCertidaoPJViewModel, CertidaoPessoaJuridica>, IConsultaCertidaoPessoaJuridicaApplication
    {
        private readonly ICertidaoPessoaJuridicaRepository _repository;

        public ConsultaCertidaoPessoaJuridicaApplication(ICertidaoPessoaJuridicaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaCertidaoPJViewModel ConsultarPaginacao(ConsultaCertidaoPJViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Certidoes = Mapper.Map<IEnumerable<ResultadoConsultaCertidaoPJViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.CertidaoPessoaJuridicaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCertidaoPJViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID != ESituacaoCertidaoPessoaJuridica.CONTRAPROVA);
            if (viewModel == null) return;

            if (!usuarioLogado.EhFuncionarioDoCrea)
                Predicado = Predicado.And(e => e.EmpresaPessoaID == usuarioLogado.PessoaJuridicaID);

            if (!string.IsNullOrEmpty(viewModel.RazaoSocial))
                Predicado = Predicado.And(e => e.EmpresaSistema.RazaoSocial.Contains(viewModel.RazaoSocial));

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(e => e.EmpresaSistema.CpfCnpj == viewModel.CpfCnpj);

            if (viewModel.CertidaoPessoaJuridicaID.HasValue)
                Predicado = Predicado.And(e => e.CertidaoPessoaJuridicaID == viewModel.CertidaoPessoaJuridicaID);

            if (viewModel.DataInicio.HasValue && viewModel.DataInicio != MinValue)
                Predicado = Predicado.And(e => e.DataCadastro >= viewModel.DataInicio);

            if (viewModel.DataFinal.HasValue && viewModel.DataFinal != MinValue)
            {
                var data = viewModel.DataFinal.Value.AddDays(1);
                Predicado = Predicado.And(e => e.DataCadastro < data);
            }

            if (viewModel.TipoCertidaoPJValorID.HasValue)
                Predicado = Predicado.And(e => e.TipoCertidaoPJValorID == (ETipoCertidaoPJ)viewModel.TipoCertidaoPJValorID.Value);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == (ESituacaoCertidaoPessoaJuridica)viewModel.SituacaoValorID.Value);

            viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
            if (string.IsNullOrEmpty(viewModel.NumeroProtocolo)) return;

            Predicado = Predicado.And(e => e.Processo.Solicitacao.Protocolo.NumeroProtocolo == viewModel.NumeroProtocolo);
        }
    }
}