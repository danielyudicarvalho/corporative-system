namespace Application.Logic.Receiturario
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using ViewModel.Receituario.Manutencao;

    public class ConsultaReceitaAgronomicaApplication : BasePaginacaoPredicadoApplication<PesquisaReceitaAgronomicaViewModel, ReceitaAgronomica>, IConsultaReceitaAgronomicaApplication
    {
        private readonly IReceitaAgronomicaRepository repository;

        public ConsultaReceitaAgronomicaApplication(IReceitaAgronomicaRepository repository)
        {
            this.repository = repository;
        }

        public new PesquisaReceitaAgronomicaViewModel ConsultarPaginacao(PesquisaReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Receitas = Mapper.Map<IEnumerable<ResultadoPesquisaReceitaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ReceitaAgronomicaID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(PesquisaReceitaAgronomicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(r => r.Excluido == false);

            if (!usuarioLogado.EhFuncionarioDoCrea)
                Predicado = Predicado.And(e => e.ProfissionalID == usuarioLogado.PessoaID);

            if (!string.IsNullOrEmpty(viewModel.NomeProfissional))
                Predicado = Predicado.And(a => a.NomeProfissional.Contains(viewModel.NomeProfissional) || a.ProfissionalSistema.Nome.Contains(viewModel.NomeProfissional));

            viewModel.CpfProfissional = viewModel.CpfProfissional.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfProfissional))
                Predicado = Predicado.And(e => e.CpfProfissional == viewModel.CpfProfissional || e.ProfissionalSistema.CpfCnpj == viewModel.CpfProfissional);

            if (!string.IsNullOrEmpty(viewModel.CulturaDescricao))
                Predicado = Predicado.And(e => e.CulturaDescricao.Contains(viewModel.CulturaDescricao) || e.Cultura.Nome.Contains(viewModel.CulturaDescricao));

            viewModel.NumeroReceita = viewModel.NumeroReceita.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.NumeroReceita))
                Predicado = Predicado.And(e => e.NumeroReceita == viewModel.NumeroReceita);

            if (!string.IsNullOrEmpty(viewModel.NumeroReceitaExterno))
                Predicado = Predicado.And(e => e.NumeroReceitaExterno == viewModel.NumeroReceitaExterno);

            if (!string.IsNullOrWhiteSpace(viewModel.NumeroArt) && viewModel.NumeroArt.Length > 2)
                Predicado = Predicado.And(a => a.Art.Numero.Contains(viewModel.NumeroArt));

            if (viewModel.ProfissionalID != 0)
                Predicado = Predicado.And(e => e.ProfissionalID == viewModel.ProfissionalID);

            if (viewModel.SituacaoValorID.HasValue)
                Predicado = Predicado.And(e => e.SituacaoValorID == viewModel.SituacaoValorID);

            if (viewModel.DataEmissaoInicial.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataEmissao).Value >= viewModel.DataEmissaoInicial);

            if (viewModel.DataEmissaoFinal.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataEmissao).Value <= viewModel.DataEmissaoFinal);

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpj))
                Predicado = Predicado.And(a => a.ReceitaAgronomicaProdutor.CpfCnpj == viewModel.CpfCnpj);

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(e => e.ReceitaAgronomicaProdutor.Nome.Contains(viewModel.Nome));

            if (viewModel.PessoaCredenciadaID.HasValue)
                Predicado = Predicado.And(x => x.ReceitaAgroExterna.ProfissionalCredenciado.ReceitaAgroCredenciamento.UsuarioWbs.PessoaID == viewModel.PessoaCredenciadaID);

            if (!string.IsNullOrEmpty(viewModel.Propriedade))
                Predicado = Predicado.And(e => e.ReceitaAgronomicaProdutor.Propriedade.Contains(viewModel.Propriedade));

            if (!string.IsNullOrEmpty(viewModel.Localizacao))
                Predicado = Predicado.And(e => e.ReceitaAgronomicaProdutor.Propriedade.Contains(viewModel.Localizacao));

            if (!string.IsNullOrEmpty(viewModel.InscricaoEstadual))
                Predicado = Predicado.And(e => e.ReceitaAgronomicaProdutor.InscricaoEstadual.Equals(viewModel.InscricaoEstadual));

            if (viewModel.MunicipioID.HasValue)
                Predicado = Predicado.And(e => e.ReceitaAgronomicaProdutor.MunicipioID == viewModel.MunicipioID.Value);
        }
    }
}