namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.Manutencao;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Documento;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public class ConsultaProcessoAdmDocumentoCienciaApplication : BasePaginacaoPredicadoApplication<ConsultaDocumentoCienciaViewModel, ProcessoAdmDocumentoCiencia>, IConsultaProcessoAdmDocumentoCienciaApplication
    {
        private readonly IProcessoAdmDocumentoCienciaRepository _repository;

        public ConsultaProcessoAdmDocumentoCienciaApplication(IProcessoAdmDocumentoCienciaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaDocumentoCienciaViewModel ConsultarPaginacao(ConsultaDocumentoCienciaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta(ConsultaDocumentoCienciaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            throw new NotImplementedException();
        }

        public List<ProcessoAdmDocumentoCienciaViewModel> ObterDocumentosPendentesDeVisto(UsuarioLogado usuarioLogado)
        {
            return Mapper.Map<List<ProcessoAdmDocumentoCienciaViewModel>>(_repository.ObterDocumentosPendentesDeVisto(usuarioLogado.UsuarioID, usuarioLogado.PessoaAreas.Select(pa => pa.AreaID).ToList()));
        }

        public ConsultaDocumentoCienciaViewModel ConsultaDocumentoCienciaRealizadaPaginacao(ConsultaDocumentoCienciaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaDocumentoCienciaRealizadaPaginacao(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.CienciasJaRealizadas = Mapper.Map<List<ProcessoAdmDocumentoCienciaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.DataVisto.Value, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        private void PrepararParametrosDaConsultaDocumentoCienciaRealizadaPaginacao(ConsultaDocumentoCienciaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(c => c.SituacaoValorID == ESituacaoProcessoAdmDocumentoCiencia.ATIVO && c.UsuarioVistoID == usuarioLogado.UsuarioID);
        }
    }
}