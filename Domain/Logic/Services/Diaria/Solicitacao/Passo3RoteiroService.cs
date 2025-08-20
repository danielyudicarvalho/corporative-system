namespace Domain.Logic.Services.Diaria.Solicitacao
{
    using Entities.Autenticacao;
    using Entities.Diaria.Solicitacao;
    using System.Linq;

    public partial class DiariaSolicitacaoService
    {
        public DiariaSolicitacao InformarRoteiro(int diariaSolicitacaoID, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.InformarRoteiro(usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            AtualizarPasso(solicitacao);
            return solicitacao;
        }

        public DiariaSolicitacao AdicionarRoteiro(DiariaSolicitacaoRoteiro roteiro, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(roteiro.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            roteiro = PreencherObjetosParaAdicionarRoteiro(roteiro);

            solicitacao.AdicionarRoteiro(roteiro, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Roteiro {roteiro} adicionado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível adicionar o roteiro {roteiro}!");

            return solicitacao;
        }

        public DiariaSolicitacao AlterarRoteiro(DiariaSolicitacaoRoteiro roteiro, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(roteiro.DiariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            roteiro = PreencherObjetosParaAdicionarRoteiro(roteiro);

            solicitacao.AlterarRoteiro(roteiro, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Roteiro {roteiro.Numero} atualizado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível atualizar o roteiro {roteiro.Numero}!");

            return solicitacao;
        }

        public DiariaSolicitacaoRoteiro ObterRoteiroParaAlterar(int diariaSolicitacaoID, int numero)
        {
            var roteiro = new DiariaSolicitacaoRoteiro();

            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido)
            {
                roteiro.AdicionarMensagens(solicitacao.ObterMensagens());
                return roteiro;
            }

            roteiro = solicitacao.RoteirosValidos.LastOrDefault(r => r.Numero == numero);
            if (roteiro != null) return roteiro;

            roteiro = new DiariaSolicitacaoRoteiro();
            roteiro.AdicionarQuebraDeRegra($"Não foi possível obter o roteiro {numero}!");
            return roteiro;
        }

        public DiariaSolicitacao MarcarRoteiroParaSerCancelado(int diariaSolicitacaoID, int numero, UsuarioLogado usuarioLogado)
        {
            var solicitacao = ObterPorID(diariaSolicitacaoID);
            if (!solicitacao.EhValido) return solicitacao;

            solicitacao.MarcarRoteiroParaSerCancelado(numero, usuarioLogado.UsuarioID);
            if (!solicitacao.EhValido) return solicitacao;

            if (_repository.Atualizar(solicitacao))
                solicitacao.AdicionarMensagemDeSucesso($"Roteiro {numero} cancelado com sucesso!");
            else
                solicitacao.AdicionarQuebraDeRegra($"Não foi possível cancelar o roteiro {numero}!");

            return solicitacao;
        }

        private DiariaSolicitacaoRoteiro PreencherObjetosParaAdicionarRoteiro(DiariaSolicitacaoRoteiro roteiro)
        {
            if (roteiro.ComDeslocamentoTerrestre)
            {
                roteiro.DeslocamentoTerrestre = _deslocamentoTerrestreRepository.ObterDeslocamentoTerrestreAtivo(roteiro.MunicipioOrigemID, roteiro.MunicipioDestinoID);
                roteiro.DiariaDeslocamentoTerrestreID = roteiro.DeslocamentoTerrestre?.DiariaDeslocamentoTerrestreID;
            }

            roteiro.MunicipioOrigem = _municipioRepository.ObterPorID(roteiro.MunicipioOrigemID);
            roteiro.MunicipioDestino = _municipioRepository.ObterPorID(roteiro.MunicipioDestinoID);
            return roteiro;
        }
    }
}