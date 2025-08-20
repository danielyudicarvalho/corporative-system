namespace Application.Logic.Reuniao.Votacao
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Votacao;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Votacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Reuniao.Votacao;
    using ViewModel.Reuniao.Votacao.Visualizar;
    public class ReuniaoApplication : BaseApplication<Reuniao>, IReuniaoApplication
    {
        private readonly IReuniaoService _service;

        private string UrlRelatorioConvocacao => "Reuniao/RelatorioConvocacao";

        public ReuniaoApplication(IReuniaoService service)
        {
            _service = service;
        }

        public void IniciarReuniao(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.IniciarReuniao(reuniaoPautaID, usuarioLogado);
        }

        public VisualizarReuniaoViewModel Cancelar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel Encerrar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Encerrar(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel ObterParaVisualizar(Guid codigo)
        {
            Entidade = _service.ObterPorCodigo(codigo);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarVotacaoViewModel ObterParaGerenciarVotacao(Guid codigo, int? reuniaoVotacaoID)
        {
            Entidade = _service.ObterPorCodigo(codigo);
            var votacao = reuniaoVotacaoID.HasValue ? Entidade.ObterVotacaoPorID(reuniaoVotacaoID.Value) : Entidade.Votacoes.LastOrDefault();
            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(votacao);
            viewModel = viewModel ?? new GerenciarVotacaoViewModel();
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public CarregarProcessosReuniaoItemViewModel ObterProcessosParaVisualizacaoPorItemPaiID(Guid codigo, int reuniaoItemPaiID, int ultimaOrdem)
        {
            Entidade = _service.ObterPorCodigo(codigo);

            var viewModel = new CarregarProcessosReuniaoItemViewModel { ReuniaoItemPaiID = reuniaoItemPaiID, SituacaoValorID = Entidade.SituacaoValorID, Codigo = Entidade.Codigo };
            if (Entidade == null) return viewModel;

            viewModel.ExibirAcoes = !Entidade.PossuiItemAguardandoVotacaoOuEmVotacao();
            viewModel.MaiorOrdem = Entidade.Itens.Where(x => x.ReuniaoItemPaiID == reuniaoItemPaiID).Select(x => x.Ordem).DefaultIfEmpty(0).Max();
            viewModel.Filhos = Mapper.Map<List<VisualizarReuniaoItemViewModel>>(Entidade.Itens.Where(x => x.ReuniaoItemPaiID == reuniaoItemPaiID && x.Ordem > ultimaOrdem).Take(50));
            return viewModel;
        }

        public VisualizarReuniaoViewModel PresidirReuniao(Guid codigo, Guid codigoParticipante, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.PresidirReuniao(codigo, codigoParticipante, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel ParticiparVotacao(Guid codigo, Guid codigoParticipante, bool participar, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ParticiparVotacao(codigo, codigoParticipante, participar, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel IniciarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.IniciarVerificacaoQuorum(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ConfirmarPresencaViewModel ConfirmarPresenca(ConfirmarPresencaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ConfirmarPresenca(viewModel.Codigo, viewModel.Senha, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            if (viewModel.EhValido) viewModel.CodigoParticipante = Entidade.Participantes.Last(p => p.UsuarioID == usuarioLogado.UsuarioID).Codigo;
            return viewModel;
        }

        public VisualizarReuniaoViewModel EncerrarVerificacaoQuorum(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EncerrarVerificacaoQuorum(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public PedirVistasReuniaoViewModel ObterItemParaPedirVistas(Guid codigo, int reuniaoItemID)
        {
            var item = _service.ObterItemParaPedirVistas(codigo, reuniaoItemID);

            if (item.EhValido) return Mapper.Map<PedirVistasReuniaoViewModel>(item);

            var viewModel = new PedirVistasReuniaoViewModel();
            viewModel.AdicionarQuebrasDeRegra(item.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel PedirVistas(PedirVistasReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.PedirVistas(viewModel.Codigo, viewModel.ReuniaoItemID, viewModel.ReuniaoParticipanteCodigo ?? Guid.Empty, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public ItemReuniaoViewModel ObterParaEditarItemSubitem(Guid codigo, int reuniaoItemID)
        {
            Entidade = _service.ObterParaEditarItemSubitem(codigo, reuniaoItemID);

            var viewModel = new ItemReuniaoViewModel { Codigo = codigo, ReuniaoItemID = reuniaoItemID };
            viewModel.EhValido = Entidade.EhValido;

            if (Entidade.EhValido)
            {
                var item = Entidade.Itens.First(i => i.ReuniaoItemID == reuniaoItemID);

                viewModel.Resumo = item.Resumo;
                viewModel.AcaoValorID = item.AcaoValorID;

                if (item.ItemPai != null)
                    viewModel.ResumoItemPai = $"{item.ItemPai.OrdemCompleta} - {item.ItemPai.Resumo}";
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ItemReuniaoViewModel EditarItem(ItemReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EditarItem(viewModel.Codigo, viewModel.ReuniaoItemID, viewModel.Resumo, viewModel.AcaoValorID, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarReuniaoViewModel RemoverPedidoVistas(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RemoverPedidoVistas(codigo, reuniaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel RemoverItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RemoverItemOuSubitem(codigo, reuniaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel ReativarItemOuSubitem(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ReativarItemOuSubitem(codigo, reuniaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel MoverItemOuSubitemParaCima(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MoverItemOuSubitemParaCima(codigo, reuniaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoViewModel MoverItemOuSubitemParaBaixo(Guid codigo, int reuniaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MoverItemOuSubitemParaBaixo(codigo, reuniaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ColocarEmVotacaoReuniaoViewModel ObterParaColocarEmVotacao(Guid codigo)
        {
            Entidade = _service.ObterParaColocarEmVotacao(codigo);
            var viewModel = Mapper.Map<ColocarEmVotacaoReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ColocarEmVotacaoReuniaoViewModel ObterItensAtivosParaColocarEmVotacao(Guid codigo, int reuniaoItemPaiID)
        {
            Entidade = _service.ObterParaColocarEmVotacao(codigo);
            var viewModel = Mapper.Map<ColocarEmVotacaoReuniaoViewModel>(Entidade);
            if (Entidade.ItensAtivos.Any())
                viewModel.ItensDoGrupo = Mapper.Map<List<VisualizarReuniaoItemViewModel>>(Entidade.ObterItensAtivosParaVotacaoPorReuniaoItemPaiID(reuniaoItemPaiID));
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ColocarEmVotacaoReuniaoViewModel ColocarEmVotacao(ColocarEmVotacaoReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ColocarEmVotacao(viewModel.Codigo, viewModel.TipoVotacaoValorID ?? 0, viewModel.ItensSelecionados, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarVotacaoViewModel IniciarVotacao(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.IniciarVotacao(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.Votacoes.LastOrDefault());
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VotarReuniaoViewModel ObterParaVotar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaVotar(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VotarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VotarReuniaoViewModel Votar(VotarReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Votar(viewModel.Codigo, viewModel.VotoValorID, viewModel.ReuniaoVotacaoOpcaoID, viewModel.Senha, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (viewModel.EhValido) viewModel.CodigoParticipante = Entidade.Participantes.Last(p => p.UsuarioID == usuarioLogado.UsuarioID).Codigo;
            return viewModel;
        }

        public GerenciarVotacaoViewModel CancelarVotacao(Guid codigo, int reuniaoVotacaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarVotacao(codigo, reuniaoVotacaoID, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.ObterVotacaoPorID(reuniaoVotacaoID));
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarVotacaoViewModel CancelarItemVotacao(Guid codigo, int reuniaoVotacaoItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarItemVotacao(codigo, reuniaoVotacaoItemID, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.Votacoes.LastOrDefault());
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarVotacaoViewModel EncerrarVotacao(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EncerrarVotacao(codigo, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.Votacoes.LastOrDefault());
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VotarReuniaoViewModel ObterParaPresidenteVotar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaPresidenteVotar(codigo, usuarioLogado);

            var viewModel = Mapper.Map<VotarReuniaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VotarReuniaoViewModel VotarPresidente(VotarReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.VotarPresidente(viewModel.Codigo, viewModel.VotoValorID, viewModel.ReuniaoVotacaoOpcaoID, viewModel.Senha, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            if (viewModel.EhValido)
            {
                viewModel.DescricaoOpcaoVotada = Entidade.Votacoes.Last().OpcaoMaisVotada?.Descricao;
                viewModel.CodigoParticipante = Entidade.Participantes.Last(p => p.UsuarioID == usuarioLogado.UsuarioID).Codigo;
            }

            return viewModel;
        }

        public PainelVerificacaoQuorumVotacaoViewModel ObterParaAcompanharVotacao(Guid codigo)
        {
            Entidade = _service.ObterPorCodigo(codigo);

            var viewModel = Mapper.Map<PainelVerificacaoQuorumVotacaoViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ItemReuniaoViewModel ObterParaInserirItemSubitem(Guid codigo, int? reuniaoItemPaiID)
        {
            Entidade = _service.ObterParaInserirItemSubitem(codigo, reuniaoItemPaiID);

            var viewModel = new ItemReuniaoViewModel { Codigo = codigo, ReuniaoItemID = reuniaoItemPaiID ?? 0 };
            viewModel.EhValido = Entidade.EhValido;

            if (Entidade.EhValido && reuniaoItemPaiID.HasValue)
            {
                var itemPai = Entidade.ItensAtivos.First(i => i.ReuniaoItemID == reuniaoItemPaiID.Value);
                viewModel.ResumoItemPai = $"{itemPai.OrdemCompleta} - {itemPai.Resumo}";
            }

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public ItemReuniaoViewModel InserirItemSubitem(ItemReuniaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirItemSubitem(viewModel.Codigo, viewModel.ReuniaoItemID > 0 ? viewModel.ReuniaoItemID : (int?)null, viewModel.AcaoValorID ?? 0, viewModel.Resumo, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public GerenciarVotacaoViewModel AdicionarOpcaoVotacao(AdicionarOpcaoVotacaoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AdicionarOpcaoVotacao(viewModel.Codigo, viewModel.Descricao, usuarioLogado);

            var viewModelGerenciar = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.Votacoes.LastOrDefault());
            viewModelGerenciar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelGerenciar;
        }

        public GerenciarVotacaoViewModel CancelarOpcaoVotacao(Guid codigo, int reuniaoVotacaoOpcaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarOpcaoVotacao(codigo, reuniaoVotacaoOpcaoID, usuarioLogado);

            var viewModel = Mapper.Map<GerenciarVotacaoViewModel>(Entidade.Votacoes.LastOrDefault());
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EmissorDeRelatorio EmitirRelatorioConvocacao(int id, UsuarioLogado usuarioLogado)
        {
            var relatorio = new EmissorDeRelatorio
            {
                Formato = EFormatoImpressao.PDF,
                Arquivo = UrlRelatorioConvocacao                
            };

            relatorio.AdicionarParametro("reuniaoConvocacaoID",id.ToString());
            relatorio.AdicionarParametro("usuarioLogado", usuarioLogado?.Nome);

            return relatorio;
        }
    }
}