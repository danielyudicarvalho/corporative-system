namespace Application.Logic.Art
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::AutoMapper;
    using Interfaces.Modules.Art;
    using Interfaces.Modules.SistemaLegado.Art;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using ViewModel.Art;
    using static System.DateTime;

    public class ConsultaArtSolicitacaoApplication : IConsultaArtSolicitacaoApplication
    {
        private readonly IArtRepository _repository;
        private readonly IConsultaArtSistemaLegadoSolicitacaoApplication _consultaArtLegadoApp;
        private Expression<Func<Art, bool>> _predicadoArt = PredicateBuilder.New<Art>();

        public ConsultaArtSolicitacaoApplication(IArtRepository repository, IConsultaArtSistemaLegadoSolicitacaoApplication consultaArtLegadoApp)
        {
            _repository = repository;
            _consultaArtLegadoApp = consultaArtLegadoApp;
        }

        public PesquisaArtViewModel ObterArtsBaixadasComSistemaLegadoParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.ValidarPesquisaArtSolicitacao(usuarioLogado);
            if (!viewModel.EhValido) return viewModel;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            _predicadoArt = _predicadoArt.And(a => a.SituacaoValorID == ESituacaoART.BAIXADA);

            viewModel.Resultado = Mapper.Map<List<ResultadoConsultaArtSolicitacaoViewModel>>(_repository.ObterSomenteComPredicado(_predicadoArt));
            viewModel = _consultaArtLegadoApp.ObterArtsBaixadasParaEfetuarSolicitacao(viewModel, usuarioLogado);
            return viewModel;
        }

        public PesquisaArtViewModel ObterArtsAtivasComSistemaLegadoParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.ValidarPesquisaArtSolicitacao(usuarioLogado);
            if (!viewModel.EhValido) return viewModel;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            _predicadoArt = _predicadoArt.And(a => a.SituacaoValorID == ESituacaoART.ATIVA);

            viewModel.Resultado = Mapper.Map<List<ResultadoConsultaArtSolicitacaoViewModel>>(_repository.ObterSomenteComPredicado(_predicadoArt));
            viewModel = _consultaArtLegadoApp.ObterArtsAtivasParaEfetuarSolicitacao(viewModel, usuarioLogado);
            return viewModel;
        }

        public PesquisaArtViewModel ObterArtsConcluidasAposterioriParaEfetuarSolicitacao(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel.ValidarPesquisaArtSolicitacao(usuarioLogado);
            if (!viewModel.EhValido) return viewModel;

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            _predicadoArt = _predicadoArt.And(a => a.SituacaoValorID == ESituacaoART.CONCLUÍDA && a.EhAposteriori && !a.Excluido);

            viewModel.Resultado = Mapper.Map<List<ResultadoConsultaArtSolicitacaoViewModel>>(_repository.ObterSomenteComPredicado(_predicadoArt));
            viewModel = _consultaArtLegadoApp.ObterArtsAtivasParaEfetuarSolicitacao(viewModel, usuarioLogado);
            return viewModel;
        }

        private void PrepararParametrosDaConsulta(PesquisaArtViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            _predicadoArt = c => true;

            if (!usuarioLogado.EhFuncionarioDoCrea)
            {
                if (usuarioLogado.PessoaJuridicaID.HasValue)
                    _predicadoArt = _predicadoArt.And(a => a.CnpjEmpresaContratada == usuarioLogado.CNPJ);
                else
                    _predicadoArt = _predicadoArt.And(a => a.ProfissionalID == usuarioLogado.PessoaID);
            }

            if (viewModel == null) return;

            if (!string.IsNullOrWhiteSpace(viewModel.Numero))
                _predicadoArt = _predicadoArt.And(a => a.Numero == viewModel.Numero);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                _predicadoArt = _predicadoArt.And(a => a.Profissional.CpfCnpj == viewModel.CpfProfissional || a.CpfProfissional == viewModel.CpfProfissional);

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                _predicadoArt = _predicadoArt.And(a => a.Profissional.Nome.Contains(viewModel.NomeProfissional) || a.NomeProfissional.Contains(viewModel.NomeProfissional));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeContratante))
                _predicadoArt = _predicadoArt.And(a => a.Contratantes.Any(c => c.NomeContratante.Contains(viewModel.NomeContratante)));

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjContratante))
            {
                viewModel.CpfCnpjContratante = viewModel.CpfCnpjContratante.RemoveMascara();
                _predicadoArt = _predicadoArt.And(a => a.Contratantes.Any(c => c.CpfCnpjContratante.Contains(viewModel.CpfCnpjContratante)));
            }

            if (viewModel.DataConclusaoInicial.HasValue && viewModel.DataConclusaoInicial != MinValue)
                _predicadoArt = _predicadoArt.And(a => DbFunctions.TruncateTime(a.DataCadastro).Value >= viewModel.DataConclusaoInicial);

            if (viewModel.DataConclusaoFinal.HasValue && viewModel.DataConclusaoFinal != MinValue)
                _predicadoArt = _predicadoArt.And(a => DbFunctions.TruncateTime(a.DataCadastro).Value <= viewModel.DataConclusaoFinal);

            if (viewModel.TipoArtValorID.HasValue && viewModel.TipoArtValorID != 0)
                _predicadoArt = _predicadoArt.And(a => a.TipoArtValorID == viewModel.TipoArtValorID);
        }
    }
}