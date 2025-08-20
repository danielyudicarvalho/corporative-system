namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using System.Linq;
    using Commons.Util;
    using LinqKit;
    using System.Collections.Generic;
    using global::AutoMapper;
    using Architecture;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using  Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.ConstantTypes;
    public class ConsultaProfissionalSistemaAnalistaTecnicoApplication : BasePaginacaoPredicadoApplication<ConsultaProfissionalSistemaAnalistaTecnicoViewModel,ProfissionalSistema>, IConsultaProfissionalSistemaAnalistaTecnicoApplication
    {
        private readonly IProfissionalSistemaRepository repository;

        public ConsultaProfissionalSistemaAnalistaTecnicoApplication(IProfissionalSistemaRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaProfissionalSistemaAnalistaTecnicoViewModel ConsultarPaginacao(ConsultaProfissionalSistemaAnalistaTecnicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Analistas = Mapper.Map<List<ResultadoConsultaProfissionalSistemaAnalistaTecnicoViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(ConsultaProfissionalSistemaAnalistaTecnicoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            Predicado = Predicado.And(x => x.AutorizacoesAnalistaTecnicos.Any() || x.PessoasAreas.Any(a => a.Area.InstanciasJulgadoras.Any(i=>i.SituacaoValorID == ESituacao.ATIVO) && a.DataFinal == null));

            viewModel.Cpf = viewModel.Cpf.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.Cpf))
                Predicado = Predicado.And(x => x.CpfCnpj.Equals(viewModel.Cpf));

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.Nome.Contains(viewModel.Nome));

            if (viewModel.TipoAutorizacaoValorID.HasValue)
            {
                switch (viewModel.SituacaoAutorizacaoValorID)
                {
                    case null:
                        Predicado = Predicado.And(x => x.AutorizacoesAnalistaTecnicos.Any(a => a.TipoAutorizacaoValorID == viewModel.TipoAutorizacaoValorID));
                        break;
                    case ESituacaoAutorizacaoAnalistaTecnico.ATIVA:
                        Predicado = Predicado.And(x => x.AutorizacoesAnalistaTecnicos.Any(a => a.TipoAutorizacaoValorID == viewModel.TipoAutorizacaoValorID && a.DataFinal == null));
                        break;
                    case ESituacaoAutorizacaoAnalistaTecnico.FINALIZADA:
                        Predicado = Predicado.And(x => x.AutorizacoesAnalistaTecnicos.Any(a => a.TipoAutorizacaoValorID == viewModel.TipoAutorizacaoValorID) && x.AutorizacoesAnalistaTecnicos.All(a => a.TipoAutorizacaoValorID == viewModel.TipoAutorizacaoValorID && a.DataFinal != null));
                        break;
                }
            }

        }
    }
}
