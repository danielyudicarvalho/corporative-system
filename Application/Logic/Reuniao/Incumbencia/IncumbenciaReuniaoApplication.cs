using Commons.Util.PDF;

namespace Application.Logic.Reuniao.Incumbencia
{
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using global::AutoMapper;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Architecture;
    using Application.ViewModel.Reuniao.Incubencia;
    using Application.ViewModel.Reuniao.Incubencia.Decisao;
    using Application.Interfaces.Modules.Reuniao.Incumbencia;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia.Decisao;
    using Domain.Logic.ConstantTypes.Reuniao;
    public class IncumbenciaReuniaoApplication : BaseApplication<Reuniao>, IIncumbenciaReuniaoApplication
    {
        private readonly IDecisaoReuniaoService decisaoService;
        private readonly IIncumbenciaReuniaoService incumbenciaReuniaoService;

        public IncumbenciaReuniaoApplication(IDecisaoReuniaoService decisaoService, IIncumbenciaReuniaoService incumbenciaReuniaoService)
        {
            this.decisaoService = decisaoService;
            this.incumbenciaReuniaoService = incumbenciaReuniaoService;
        }
        public GerenciarIncumbenciaViewModel ObterPorCodigo(Guid codigo)
        {
            Entidade = decisaoService.ObterPorCodigo(codigo);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
        public GerenciarIncumbenciaViewModel GerarDecisaoGenerica(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.GerarDecisaoGenerica(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarIncumbenciaViewModel GerarDecisaoAI(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.GerarDecisaoProcessoAI(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarIncumbenciaViewModel GerarDecisaoAtendimento(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.GerarDecisaoProcessoAtendimento(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarIncumbenciaViewModel GerarDecisaoProcessoAdm(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.GerarDecisaoProcessoAdministrativo(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarIncumbenciaViewModel GerarProcessoAdministrativo(Guid codigo, DocumentoPdf relatorioPauta, DocumentoPdf relatorioListaPresenca, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = incumbenciaReuniaoService.GerarProcessoAdministrativo(codigo,relatorioPauta,relatorioListaPresenca,nomeBanco, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel; 
        }

        public GerenciarIncumbenciaViewModel GerarAta(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = incumbenciaReuniaoService.GerarAta(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public FinalizarDecisaoReuniaoViewModel ObterParaFinalizarDecisaoPorTipoProcesso(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.ObterPorCodigo(codigo);

            var viewModel = Mapper.Map<FinalizarDecisaoReuniaoViewModel>(Entidade);
            viewModel.Decisoes = Mapper.Map<List<VisualizarDecisaoReuniaoViewModel>>(Entidade.ObterDecisoesPendentesPorTipoProcesso(tipoProcesso).Take(20));
            if (tipoProcesso == ETipoProcessoReuniaoConfiguradorPauta.Processo_Administrativo)
            {
                viewModel.Decisoes.AddRange(Mapper.Map<List<VisualizarDecisaoReuniaoViewModel>>(Entidade
                    .ObterDecisoesPendentesPorTipoProcesso(ETipoProcessoReuniaoConfiguradorPauta
                        .Documento_do_Processo_ADM).Take(20)));
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public FinalizarDecisaoReuniaoViewModel FinalizarDecisaoGenerica(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.FinalizarDecisaoGenerica(viewModel.Codigo, viewModel.DecisoesSelecionadas, nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAI(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.FinalizarDecisaoProcessoAI(viewModel.Codigo, viewModel.DecisoesSelecionadas, nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAtendimento(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.FinalizarDecisaoProcessoAtendimento(viewModel.Codigo, viewModel.DecisoesSelecionadas, nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public FinalizarDecisaoReuniaoViewModel FinalizarDecisaoProcessoAdministrativo(FinalizarDecisaoReuniaoViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.FinalizarDecisaoProcessoAdministrativo(viewModel.Codigo, viewModel.DecisoesSelecionadas, nomeBanco, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public GerenciarIncumbenciaViewModel FinalizarDecisaoProcessoAI(Guid codigo, int reuniaoDecisaoItemID, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.FinalizarDecisaoProcessoAI(codigo,reuniaoDecisaoItemID,nomeBanco, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarIncumbenciaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarDecisaoReuniaoViewModel ObterParaEditarDecisao(Guid codigo, int reuniaoDecisaoItemID)
        {
            Entidade = decisaoService.ObterPorCodigo(codigo);
            var viewModel = Mapper.Map<EditarDecisaoReuniaoViewModel>(Entidade?.ObterDecisaoPorID(reuniaoDecisaoItemID));
            viewModel.Codigo = codigo;
            return viewModel;
        }

        public EditarDecisaoReuniaoViewModel EditarDecisao(EditarDecisaoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.EditarDecisao(viewModel.Codigo, Mapper.Map<ReuniaoDecisaoItem>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public InformarUltimoNumeroDecisaoViewModel InformarUltimoNumeroDecisao(InformarUltimoNumeroDecisaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = decisaoService.InformarUltimoNumeroDecisao(viewModel.Codigo, viewModel.UltimoNumero ?? 0, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;

        }

        public EmissorDeRelatorio EmitirRelatorioAta(int reuniaoAtaID)
        {
            var relatorio = new EmissorDeRelatorio("Reuniao/Ata/Ata",EFormatoImpressao.WORD);
            relatorio.AdicionarParametro("ataID", reuniaoAtaID.ToString());
            return relatorio;
        }

        public EmissorDeRelatorio EmitirRelatorioListaPresenca(Guid codigo)
        {
            var relatorio = new EmissorDeRelatorio("Reuniao/ListaPresenca");
            relatorio.AdicionarParametro("codigo", codigo.ToString());
            return relatorio;
        }

        public GerarPdfDecisoesViewModel GerarPdfDecisoesReuniaoPorTipo(Guid codigo, ETipoProcessoReuniaoConfiguradorPauta tipoProcesso, UsuarioLogado usuarioLogado)
        {
            var pdf = decisaoService.GerarPdfDecisoesReuniaoPorTipo(codigo, tipoProcesso, usuarioLogado);

            var viewModel = Mapper.Map<GerarPdfDecisoesViewModel>(pdf);
            viewModel.EhValido = pdf.EhValido;
            return viewModel;
        }
    }
}
