namespace Application.Logic.Atendimento.Processo
{
    using System.Web.Mvc;
    using Commons.Util;
    using System.Collections.Generic;
    using Domain.Logic.Entities;
    using Domain.Logic.Interfaces.Repository.Modules.Atendimento.Processo;
    using Domain.Logic.Entities.Atendimento;
    using Architecture;
    using Interfaces.Modules.Atendimento.Processo;
    using ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Application.ViewModel.Processo.Atendimento;
    using Domain.Logic.Interfaces.Service.Modules.Atendimento.Processo;
    using global::AutoMapper;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Poco.Atendimento.Processo;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using System.Linq;
    public class ProcessoAtendimentoApplication : BaseApplication<Processo>, IProcessoAtendimentoApplication
    {
        private readonly IProcessoAtendimentoService service;
        private readonly IProcessoAtendimentoRepository repository;

        public ProcessoAtendimentoApplication(IProcessoAtendimentoService service, IProcessoAtendimentoRepository repository)
        {
            this.service = service;
            this.repository = repository;
        }

        public ProcessoViewModel GerarProcessoAdm(int processoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.GerarProcessoAdm(processoID, usuarioLogado);

            var viewModel = Mapper.Map<ProcessoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            
            return viewModel;
        }

        public GerarPdfProcessoAtendimentoViewModel ObterDocumentosParaMergeDoPDF(int processoID)
        {
            var processo = service.ObterDocumentosParaMergeDoPDF(processoID);

            var viewModel = Mapper.Map<GerarPdfProcessoAtendimentoViewModel>(processo);
            viewModel.AdicionarMensagens(processo.ObterMensagens());
            viewModel.EhValido = processo.EhValido;
            return viewModel;
        }

        public GerarPdfProcessoAtendimentoViewModel GerarPdf(GerarPdfProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var gerarPdf = service.GerarPdf(Mapper.Map<GerarPdfProcessoAtendimentoPoco>(viewModel), usuarioLogado);

            viewModel.EhValido = gerarPdf.EhValido;
            viewModel.NovoPdf = gerarPdf.NovoPdf;
            viewModel.AdicionarMensagens(gerarPdf.ObterMensagens());
            return viewModel;
        }

        public AutorizarRejeitarRelatoViewModel ObterParaAutorizarRelato(int processoID, UsuarioLogado usuarioLogado)
        {
            Entidade = service.ObterParaAutorizarRejeitarRelato(processoID, usuarioLogado);
            var viewModel = Mapper.Map<AutorizarRejeitarRelatoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AutorizarRejeitarRelatoViewModel AutorizarRejeitarRelato(AutorizarRejeitarRelatoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = viewModel.SituacaoAutorizacao == ESituacaoAutorizacaoRelato.Autorizado
                ? service.AutorizarRelato(viewModel.ProcessoID, usuarioLogado)
                : service.RejeitarRelato(viewModel.ProcessoID, viewModel.Motivo, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioCapaProcesso(GerarPdfProcessoAtendimentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DAT/Capa"
            };

            if (viewModel.SolicitacoesItensSelecionadas.Any())
                viewModel.SolicitacoesItensSelecionadas.ForEach(d => relatorio.AdicionarParametro("solicitaItemIDs", d.ToString()));
            else
                relatorio.AdicionarParametro("solicitaItemIDs", "0");

            if (viewModel.AnexosProcessoSelecionados.Any())
                viewModel.AnexosProcessoSelecionados.ForEach(d => relatorio.AdicionarParametro("anexoProcessoIDs", d.ToString()));
            else
                relatorio.AdicionarParametro("anexoProcessoIDs", "0");

            if (viewModel.RelatosSelcionados.Any())
                viewModel.RelatosSelcionados.ForEach(d => relatorio.AdicionarParametro("relatoIDs", d.ToString()));
            else
                relatorio.AdicionarParametro("relatoIDs", "0");

            if (viewModel.DiligenciasSelecionadas.Any())
                viewModel.DiligenciasSelecionadas.ForEach(d => relatorio.AdicionarParametro("diligenciaIDs", d.ToString()));
            else
                relatorio.AdicionarParametro("diligenciaIDs", "0");

            relatorio.AdicionarParametro("id", viewModel.ProcessoID.ToString());
            relatorio.AdicionarParametro("NomeUsuario", usuarioLogado.Nome);
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioDiligencia(int historicoRelatoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DAT/Diligencia"
            };
            relatorio.AdicionarParametro("HistoricoRelatoID", historicoRelatoID.ToString());
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioRelato(int historicoRelatoID)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = "DAT/Relato"
            };
            relatorio.AdicionarParametro("HistoricoRelatoID", historicoRelatoID.ToString());
            return relatorio;
        }

        public IList<Select2> ObterProcessosPorNumeroProtocoloCpfNome(Select2Query param)
        {
            if (string.IsNullOrWhiteSpace(param?.q.RemoveMascara())) return new List<Select2>();

            return repository.ObterPorNumeroProtocoloOuCpfCnpjOuNome(param.q).Take(100).ToList()
                .Select(p => new Select2(p.ProcessoID, $"{p.ObterNumeroProtocoloFormatado()} - {p.ObterCpfCnpjNomeSolicitante()}")).ToList();
        }

        public IList<SelectListItem> ObterPorIDSelectList(int processoID)
        {
            Entidade = repository.ObterPorID(processoID);

            if (Entidade == null) return null;

            return new List<SelectListItem>
            {
                new SelectListItem {  Text = $"{Entidade.ObterNumeroProtocoloFormatado()} - {Entidade.ObterCpfCnpjNomeSolicitante()}", Value = Entidade.ProcessoID.ToString()}
            };
        }
    }
}