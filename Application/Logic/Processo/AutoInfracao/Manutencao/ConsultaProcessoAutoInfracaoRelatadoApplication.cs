namespace Application.Logic.Processo.AutoInfracao.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.AutoInfracao.Manutencao;
    public partial class ConsultaProcessoAutoInfracaoApplication
    {
        public ConsultaProcessoAutoInfracaoViewModel ConsultarProcessosRelatadoPaginacao(ConsultaProcessoAutoInfracaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaRelatado(viewModel, usuarioLogado.PessoaID);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.ProcessosAutoInfracao = Mapper.Map<List<ResultadoConsultaProcessoAutoInfracaoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAutoInfracaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        private void PrepararParametrosDaConsultaRelatado(ConsultaProcessoAutoInfracaoViewModel viewModel, int relatorPessoaID)
        {
            Predicado = c => true;

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                viewModel.NumeroProtocolo = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.ProcessoAdministrativo.NumeroProtocolo.Equals(soNumeros));
            }

            viewModel.CpfCnpjAutuado = viewModel.CpfCnpjAutuado.RemoveMascara();

            if (!string.IsNullOrWhiteSpace(viewModel.CpfCnpjAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.CpfCnpj.Equals(viewModel.CpfCnpjAutuado)));

            if (!string.IsNullOrWhiteSpace(viewModel.NomeAutuado))
                Predicado = Predicado.And(x => x.ProcessoAdministrativo.Interessados.Any(i => i.Nome.ToLower().Contains(viewModel.NomeAutuado.ToLower())));

            if (viewModel.IrregularidadeFiscalizadaID.HasValue)
                Predicado = Predicado.And(x => x.IrregularidadeFiscalizadaID == viewModel.IrregularidadeFiscalizadaID);

            if (viewModel.TipoProcessoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoProcessoValorID == viewModel.TipoProcessoValorID);

            Predicado = Predicado.And(x => x.Julgamentos.Any(j => j.SituacaoValorID == ESituacaoProcessoAIJulgamento.ATIVO 
                                                                  && (viewModel.NivelInstancia == null || j.NivelInstanciaValorID == viewModel.NivelInstancia) 
                                                                  && (viewModel.ProcessoInstanciaID == null || j.ProcessoAIInstanciaJulgadoraID == viewModel.ProcessoInstanciaID) 
                                                                  && j.RelatorProcessoID == relatorPessoaID));
        }
    }
}