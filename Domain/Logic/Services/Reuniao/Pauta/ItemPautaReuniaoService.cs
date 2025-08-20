namespace Domain.Logic.Services.Reuniao.Pauta
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Pauta;
    using System.Linq;

    public partial class ReuniaoPautaService
    {
        public ReuniaoPauta InserirItem(ReuniaoPautaItem item, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(item.ReuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.AdicionarItem(item, usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso($"Item {item.Resumo} da pauta da {pauta.Agenda?.ObterDescricao()} cadastrada com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra($"Não foi possível cadastrar o item da pauta {pauta.Agenda.ObterDescricao()}!");

            return pauta;
        }

        public ReuniaoPauta InserirItensProcessoAI(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.AdicionarItensAI(_processoAutoInfracaoRepository.ObterProcessosAguardandoDecisaoPorAreaID(pauta.ObterAreaID()).ToList(), usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso("Processos de AI cadastrados com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra("Não foi possível cadastrar os processos de AI!");

            return pauta;
        }

        public ReuniaoPauta InserirItensProcessoAtendimento(int reuniaoPautaID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.AdicionarItensProcessoAtendimento(_processoAtendimentoRepository.ObterProcessosQueEstaoAguardandoAprovacao(pauta.ObterAreaID()).ToList(), usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso("Processos do Atendimento cadastrados com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra("Não foi possível cadastrar os processos do Atendimento");

            return pauta;
        }

        public ReuniaoPautaItem ObterItemParaEditar(int reuniaoPautaID, int reuniaoPautaItemID)
        {
            var item = new ReuniaoPautaItem();

            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido)
            {
                item.AdicionarQuebrasDeRegra(pauta.ObterMensagens());
                return item;
            }

            pauta.VerificaSeItemPodeSerEditado(reuniaoPautaItemID);
            if (pauta.EhValido) return pauta.ObterItemPorID(reuniaoPautaItemID);

            item.AdicionarQuebrasDeRegra(pauta.ObterMensagens());
            return item;
        }

        public ReuniaoPauta EditarItem(ReuniaoPautaItem item, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(item.ReuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.EditarItem(item, usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso("Item atualizado com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra("Não foi possível atualizar item!");

            return pauta;
        }

        public ReuniaoPauta CancelarItem(int reuniaoPautaID, int reuniaoPautaItemID, UsuarioLogado usuarioLogado)
        {
            var pauta = ObterPorID(reuniaoPautaID);
            if (!pauta.EhValido) return pauta;

            pauta.CancelarItem(reuniaoPautaItemID, usuarioLogado.UsuarioID);
            if (!pauta.EhValido) return pauta;

            if (_repository.Atualizar(pauta))
                pauta.AdicionarMensagemDeSucesso("Item cancelado com sucesso!");
            else
                pauta.AdicionarQuebraDeRegra("Não foi possível cancelar o item!");

            return pauta;
        }
    }
}