namespace Application.Logic.Receiturario.Bloco
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Bloco;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Receituario.BlocoReceitaAgronomica;

    public class ConsultaBlocoReceitaAgronomicaApplication : BasePaginacaoPredicadoApplication<ConsultaBlocoReceitaAgronomicaViewModel, BlocoReceitaAgronomica>, IConsultaBlocoReceitaAgronomicaApplication
    {
        private readonly IBlocoReceitaAgronomicaRepository _repository;

        public ConsultaBlocoReceitaAgronomicaApplication(IBlocoReceitaAgronomicaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaBlocoReceitaAgronomicaViewModel ConsultarPaginacao(ConsultaBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Blocos = Mapper.Map<List<ResultadoConsultaBlocoReceitaAgronomicaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, b => b.BlocoReceitaAgronomicaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaBlocoReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = b => true;
            if (!usuarioLogado.EhFuncionarioDoCrea) Predicado = Predicado.And(b => b.ProfissionalID == usuarioLogado.PessoaID);

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfProfissional))
                Predicado = Predicado.And(b => b.CpfProfissional.StartsWith(viewModel.CpfProfissional) || b.ProfissionalSistema.CpfCnpj.StartsWith(viewModel.CpfProfissional));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeProfissional))
                Predicado = Predicado.And(b => b.NomeProfissional.Contains(viewModel.NomeProfissional) || b.ProfissionalSistema.Nome.Contains(viewModel.NomeProfissional));

            viewModel.NumeroRegistroVisto = viewModel.NumeroRegistroVisto.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroRegistroVisto))
                Predicado = Predicado.And(b => b.NumeroRegistroVisto.StartsWith(viewModel.NumeroRegistroVisto) || b.ProfissionalSistema.NumeroRegistro.StartsWith(viewModel.NumeroRegistroVisto) || b.ProfissionalSistema.NumeroVisto.StartsWith(viewModel.NumeroRegistroVisto));

            viewModel.NumeroArt = viewModel.NumeroArt.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroArt))
                Predicado = Predicado.And(b => b.NumeroArt.StartsWith(viewModel.NumeroArt));

            viewModel.NumeroReceita = viewModel.NumeroReceita.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.NumeroReceita))
                Predicado = Predicado.And(b => b.Numeros.Any(numero => numero.NumeroReceita.StartsWith(viewModel.NumeroReceita)));

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(b => b.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.PeriodoEmissaoInicial.HasValue)
                Predicado = Predicado.And(b => DbFunctions.TruncateTime(b.PeriodoEmissao).Value >= viewModel.PeriodoEmissaoInicial);

            if (viewModel.PeriodoEmissaoFinal.HasValue)
                Predicado = Predicado.And(b => DbFunctions.TruncateTime(b.PeriodoEmissao).Value <= viewModel.PeriodoEmissaoFinal);
        }
    }
}