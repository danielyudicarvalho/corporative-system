namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using System.Collections.Generic;
    using System.Data.Entity;
    using Architecture;
    using Application.Interfaces.Modules.Processo.Administrativo.Manutencao;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Application.ViewModel.Processo.Administrativo.Documento.Assinatura;
    using global::AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using LinqKit;
    public class ConsultaProcessoAdmAssinaturaJaRealizadaApplication : BasePaginacaoPredicadoApplication<ConsultaDocumentoJaAssinadoProcessoAdmViewModel, ProcessoAdmControleAssinatura>, IConsultaProcessoAdmAssinaturaJaRealizadaApplication
    {
        private readonly IProcessoAdmControleAssinaturaRepository repository;

        public ConsultaProcessoAdmAssinaturaJaRealizadaApplication(IProcessoAdmControleAssinaturaRepository repository)
        {
            this.repository = repository;
        }


        public new ConsultaDocumentoJaAssinadoProcessoAdmViewModel ConsultarPaginacao(ConsultaDocumentoJaAssinadoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.AssinaturasJaRealizada = Mapper.Map<List<ProcessoAdmControleAssinaturaViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DataAssinatura.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDocumentoJaAssinadoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacao.ATIVO && x.UsuarioDeveAssinarID == usuarioLogado.UsuarioID && x.DataAssinatura.HasValue);

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloDocumentoAssinado))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocoloDocumentoAssinado.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocoloDocumentoAssinado.SoNumeros();
                Predicado = Predicado.And(x => x.Documento.Processo.NumeroProtocolo.Equals(viewModel.NumeroProtocoloDocumentoAssinado) || x.Documento.Processo.NumeroProtocolo.Equals(soNumeros) || x.Documento.Processo.NumeroProtocolo.Equals(numeroProtocoloSemMascara));
            }

            if (viewModel.TipoAssinaturaValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoAssinaturaValorID == viewModel.TipoAssinaturaValorID);

            if (viewModel.PeriodoAssinaturaInicial.HasValue)
                Predicado = Predicado.And(x => x.DataAssinatura.HasValue && DbFunctions.TruncateTime(x.DataAssinatura).Value >= viewModel.PeriodoAssinaturaInicial);

            if (viewModel.PeriodoAssinaturaFinal.HasValue)
                Predicado = Predicado.And(x => x.DataAssinatura.HasValue && DbFunctions.TruncateTime(x.DataAssinatura).Value <= viewModel.PeriodoAssinaturaFinal);
        }
    }
}
