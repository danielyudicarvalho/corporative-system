namespace Application.Logic.Anuidade.Cobranca
{
    using Application.Architecture;
    using Application.Interfaces.Modules.Anuidade.Cobranca;
    using Application.ViewModel.Anuidade.Cobranca.Divida;
    using global::AutoMapper;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Cobranca;
    using Domain.Logic.ConstantTypes;
    using Commons.Util;
    using System.Data.Entity;
    using Application.ViewModel.Anuidade.Cobranca.EnviarDividaAtiva;
    public class ConsultaAnuidadeCobrancaParaEnviarParaDividaApplication : BasePaginacaoPredicadoApplication<ConsultaCobrancaParaEnviarParaDividaAtivaViewModel, AnuidadeCobranca>, IConsultaAnuidadeCobrancaParaEnviarParaDividaApplication
    {

        private readonly IAnuidadeCobrancaRepository repository;

        public ConsultaAnuidadeCobrancaParaEnviarParaDividaApplication(IAnuidadeCobrancaRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaCobrancaParaEnviarParaDividaAtivaViewModel ConsultarPaginacao(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Cobrancas = Mapper.Map<List<EnviarDividaAtivaAnuidadeCobrancaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.DataAtualizacao.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaCobrancaParaEnviarParaDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA);


            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpj = viewModel.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpj))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpj)));

            if (!string.IsNullOrWhiteSpace(viewModel.Nome))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.Nome.Contains(viewModel.Nome)));

            if (viewModel.Exercicio.HasValue)
                Predicado = Predicado.And(x => x.Exercicios.Any(t=>t.SituacaoValorID == ESituacaoAnuidadeCobrancaExercicio.ATIVO && t.Exercicio == viewModel.Exercicio));


            if (viewModel.PeriodoInicial.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value >= viewModel.PeriodoInicial);

            if (viewModel.PeriodoFinal.HasValue)
                Predicado = Predicado.And(x => DbFunctions.TruncateTime(x.DataAtualizacao).Value <= viewModel.PeriodoFinal);
        }

       

       
    }
}
