namespace Application.Logic.Diaria.Solicitacao
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Diaria.Solicitacao;
    using global::AutoMapper;
    using System.Linq;
    using ViewModel.Diaria.Solicitacao.Passo.Roteiro;

    public partial class DiariaSolicitacaoApplication
    {
        public Passo3RoteiroViewModel ObterParaAlterarRoteiro(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);

            var viewModel = Mapper.Map<Passo3RoteiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Passo3RoteiroViewModel InformarRoteiro(Passo3RoteiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarRoteiro(viewModel.DiariaSolicitacaoID, usuarioLogado);

            viewModel = Mapper.Map<Passo3RoteiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AdicionarDiariaSolicitacaoRoteiroViewModel ObterParaAdicionarRoteiro(int diariaSolicitacaoID)
        {
            Entidade = _service.ObterParaAlterar(diariaSolicitacaoID);
            var viewModel = new AdicionarDiariaSolicitacaoRoteiroViewModel { DiariaSolicitacaoID = diariaSolicitacaoID };
            if (!Entidade.EhValido)
            {
                viewModel.EhValido = false;
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                return viewModel;
            }

            if (!Entidade.RoteirosValidos.Any()) return viewModel;

            var ultimoRoteiro = Mapper.Map<AdicionarDiariaSolicitacaoRoteiroViewModel>(Entidade.RoteirosValidos.OrderBy(r => r.Numero).Last());
            viewModel.DiariaSolicitacaoID = diariaSolicitacaoID;
            viewModel.DataInicio = ultimoRoteiro.DataFim;
            viewModel.HoraInicio = ultimoRoteiro.HoraFim;
            viewModel.UFOrigemID = ultimoRoteiro.UFDestinoID;
            viewModel.DataHoraFimRoteiroAnterior = ultimoRoteiro.DataHoraFim;
            viewModel.MunicipioOrigemID = ultimoRoteiro.MunicipioDestinoID;
            viewModel.PrimeiroMunicipioOrigemID = Entidade.RoteirosValidos.OrderBy(r => r.Numero).First().MunicipioOrigemID;
            viewModel.AuxilioTrasladoJaInformado = Entidade.RoteirosValidos.Any(r => r.AuxilioTraslado);
            return viewModel;
        }

        public AdicionarDiariaSolicitacaoRoteiroViewModel ObterRoteiroParaAlterar(int diariaSolicitacaoID, int numero)
        {
            var roteiro = _service.ObterRoteiroParaAlterar(diariaSolicitacaoID, numero);

            var viewModel = Mapper.Map<AdicionarDiariaSolicitacaoRoteiroViewModel>(roteiro);
            viewModel.AdicionarMensagens(roteiro.ObterMensagens());
            if (!viewModel.EhValido) return viewModel;

            const int qtdRoteirosValidosPermitePegarInformacaoRoteiroAnterior = 1;
            if (roteiro.Solicitacao.RoteirosValidos.Count() > qtdRoteirosValidosPermitePegarInformacaoRoteiroAnterior)
            {
                if (roteiro.Solicitacao.RoteirosValidos.Min(r => r.Numero) != roteiro.Numero)
                    viewModel.PrimeiroMunicipioOrigemID = roteiro.Solicitacao.RoteirosValidos.OrderBy(r => r.Numero).First().MunicipioOrigemID;

                viewModel.DataHoraFimRoteiroAnterior = roteiro.Solicitacao.RoteirosValidos.LastOrDefault(r => r.Numero < roteiro.Numero)?.DataHoraFim;
                viewModel.AuxilioTrasladoJaInformado = roteiro.Solicitacao.RoteirosValidos.Any(r => r.AuxilioTraslado && r.Numero != roteiro.Numero);
            }

            viewModel.UtilizarInicioPermanenciaPrevisaoVoo = viewModel.DataHoraPrevisaoVoo == viewModel.DataHoraInicio;
            return viewModel;
        }

        public Passo3RoteiroViewModel AdicionarAlterarRoteiro(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = viewModel.Numero == 0 ? _service.AdicionarRoteiro(Mapper.Map<DiariaSolicitacaoRoteiro>(viewModel), usuarioLogado) : _service.AlterarRoteiro(Mapper.Map<DiariaSolicitacaoRoteiro>(viewModel), usuarioLogado);

            var viewModelPasso3 = Mapper.Map<Passo3RoteiroViewModel>(Entidade);
            viewModelPasso3.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso3;
        }

        public Passo3RoteiroViewModel MarcarRoteiroParaSerCancelado(AdicionarDiariaSolicitacaoRoteiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.MarcarRoteiroParaSerCancelado(viewModel.DiariaSolicitacaoID, viewModel.Numero, usuarioLogado);

            var viewModelPasso3 = Mapper.Map<Passo3RoteiroViewModel>(Entidade);
            viewModelPasso3.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelPasso3;
        }
    }
}