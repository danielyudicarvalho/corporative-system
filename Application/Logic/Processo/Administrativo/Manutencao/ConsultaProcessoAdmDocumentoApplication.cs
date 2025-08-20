namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.Manutencao;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Manutencao.Documento;

    public class ConsultaProcessoAdmDocumentoApplication : BasePaginacaoPredicadoApplication<ConsultaConsultaDocumentoPorMetadadoViewModel, ProcessoAdmDocumento>, IConsultaProcessoAdmDocumentoApplication
    {
        private readonly IProcessoAdmDocumentoRepository _repository;

        public ConsultaProcessoAdmDocumentoApplication(IProcessoAdmDocumentoRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaConsultaDocumentoPorMetadadoViewModel ConsultarPaginacao(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            throw new NotImplementedException();
        }

        public ConsultaConsultaDocumentoPorMetadadoViewModel ConsultaDocumentoPorMetadadoPaginacao(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsultaDocumentoPorMetadadoPaginacao(viewModel);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Documentos = Mapper.Map<List<ResultadoConsultaConsultaDocumentoPorMetadadoViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.ProcessoAdministrativoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }

        private void PrepararParametrosDaConsultaDocumentoPorMetadadoPaginacao(ConsultaConsultaDocumentoPorMetadadoViewModel viewModel)
        {
            if (viewModel?.DocumentoID == null) return;

            Predicado = c => true;
            Predicado = Predicado.And(p => p.DocumentoID == viewModel.DocumentoID);

            if (viewModel.ServicoID.HasValue)
                Predicado = Predicado.And(p => p.Processo.ServicoID == viewModel.ServicoID);

            if (viewModel.Documento == null) return;

            foreach (var metadado in viewModel.Documento.Metadados)
            {
                switch (metadado.TipoMetaDadoValorID)
                {
                    case ETipoMetadado.Data:
                        if (metadado.Data.HasValue)
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Data == metadado.Data));
                        break;
                    case ETipoMetadado.Logico:
                        if (metadado.Logico.HasValue)
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Logico.HasValue && metadado.Logico == EBoleano.SIM ? m.Logico.Value : !m.Logico.Value));
                        break;
                    case ETipoMetadado.Inteiro:
                        if (metadado.Inteiro.HasValue)
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Inteiro == metadado.Inteiro));
                        break;
                    case ETipoMetadado.Decimal:
                        if (metadado.Decimal.HasValue)
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Decimal == metadado.Decimal));
                        break;
                    case ETipoMetadado.CPF:
                    case ETipoMetadado.CNPJ:
                        metadado.Texto = metadado.Texto.RemoveMascara();
                        if (!string.IsNullOrWhiteSpace(metadado.Texto))
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Texto == metadado.Texto));
                        break;
                    case ETipoMetadado.Texto:
                        if (!string.IsNullOrWhiteSpace(metadado.Texto))
                            Predicado = Predicado.And(p => p.Metadados.Any(m => m.MetadadoID == metadado.MetadadoID && m.Texto.Contains(metadado.Texto)));
                        break;
                }
            }
        }
    }
}