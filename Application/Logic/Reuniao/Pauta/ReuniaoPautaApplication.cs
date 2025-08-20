namespace Application.Logic.Reuniao.Pauta
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Pauta;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Pauta;
    using global::AutoMapper;
    using Interfaces.Modules.Reuniao.Pauta;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Reuniao.Pauta.Inserir;
    using ViewModel.Reuniao.Pauta.Visualizar;

    public class ReuniaoPautaApplication : BaseApplication<ReuniaoPauta>, IReuniaoPautaApplication
    {
        private readonly IReuniaoPautaRepository _repository;
        private readonly IReuniaoPautaService _service;

        public ReuniaoPautaApplication(IReuniaoPautaRepository repository, IReuniaoPautaService service)
        {
            _repository = repository;
            _service = service;
        }

        public VisualizarReuniaoPautaViewModel ObterParaVisualizarPauta(int reuniaoPautaID)
        {
            return Mapper.Map<VisualizarReuniaoPautaViewModel>(_repository.ObterPorID(reuniaoPautaID));
        }

        public VisualizarReuniaoPautaViewModel Inserir(int agendaReuniaoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(agendaReuniaoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel Cancelar(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(reuniaoPautaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public InserirPautaItemViewModel InserirItem(InserirPautaItemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirItem(Mapper.Map<ReuniaoPautaItem>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public InserirPautaItemViewModel ObterItemParaEditar(int reuniaoPautaID, int reuniaoPautaItemID)
        {
            var item = _service.ObterItemParaEditar(reuniaoPautaID, reuniaoPautaItemID);

            var viewModel = Mapper.Map<InserirPautaItemViewModel>(item);
            viewModel.AdicionarMensagens(item.ObterMensagens());
            return viewModel;
        }

        public InserirPautaItemViewModel EditarItem(InserirPautaItemViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.EditarItem(Mapper.Map<ReuniaoPautaItem>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel CancelarItem(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarItem(reuniaoPautaID, reuniaoPautaItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel InserirItensProcessoAtendimento(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirItensProcessoAtendimento(reuniaoPautaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel InserirItensProcessoAI(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirItensProcessoAI(reuniaoPautaID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel MoverItemOuSubItemParaCima(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MoverItemOuSubItemParaCima(reuniaoPautaID, reuniaoPautaItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarReuniaoPautaViewModel MoverItemOuSubItemParaBaixo(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MoverItemOuSubItemParaBaixo(reuniaoPautaID, reuniaoPautaItemID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReuniaoPautaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public CarregarProcessosReuniaoPautaItemViewModel ObterProcessosParaVisualizacaoPorPautaItemPaiID(int reuniaoPautaID, int reuniaoPautaItemPaiID, int ultimaOrdem)
        {
            Entidade = _service.ObterPorID(reuniaoPautaID);

            var viewModel = new CarregarProcessosReuniaoPautaItemViewModel { ReuniaoPautaItemPaiID = reuniaoPautaItemPaiID };
            if (Entidade == null) return viewModel;

            viewModel.MaiorOrdem = Entidade.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == reuniaoPautaItemPaiID).Select(x => x.Ordem).DefaultIfEmpty(0).Max();
            viewModel.ItensFilhos = Mapper.Map<List<VisualizarReuniaoPautaItemViewModel>>(Entidade.ItensAtivos.Where(x => x.ReuniaoPautaItemPaiID == reuniaoPautaItemPaiID && x.Ordem > ultimaOrdem).Take(50));
            return viewModel;
        }

        public bool ExisteRelatorio(int reuniaoPautaID)
        {
            return _repository.Existe(x => x.ReuniaoPautaID == reuniaoPautaID);
        }

        public EmissorDeRelatorio EmitirRelatorio(int reuniaoPautaID)
        {
            var relatorio = new EmissorDeRelatorio("Reuniao/Pauta/Pauta");
            relatorio.AdicionarParametro("ReuniaoPautaID", reuniaoPautaID.ToString());
            return relatorio;
        }
    }
}