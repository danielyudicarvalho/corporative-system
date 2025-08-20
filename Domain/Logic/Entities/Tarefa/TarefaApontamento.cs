namespace Domain.Logic.Entities.Tarefa
{
    using System.Linq;
    using ConstantTypes;
    using Autenticacao;
    using static System.DateTime;
    public partial class Tarefa
    {
        private void EncerraUltimoApontamento()
        {
            UltimoApontamento.SituacaoValorApontamentoID = ESituacao.ENCERRADA;
        }

        internal void VerificaSePodeAtribuir(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoTarefa.ATIVA);

            if (!EhValido) return;

            UltimoApontamento.VerificaSePodeVisualizarApontamento(usuarioLogado);

            if (UltimoApontamento.EhValido) return;

            AdicionarQuebrasDeRegra(UltimoApontamento.ObterMensagens());
        }

        internal void Atribuir(int usuarioID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAtribuir(usuarioLogado);

            if (!EhValido) return;

            EncerraUltimoApontamento();

            var apontamento = new Apontamento
            {
                SituacaoValorAcaoID = ESituacaoAcaoApontamento.PENDENTE,
                SituacaoValorApontamentoID = ESituacao.PENDENTE,
                AreaID = UltimoApontamento.AreaID,
                DataCadastro = Now,
                UsuarioID = usuarioID,
                UsuarioCadastroID = usuarioLogado.UsuarioID
            };

            AdicionarApontamento(apontamento);

        }

        internal void VerificaSePodeTransferir(int areaID, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoTarefa.ATIVA);

            if (!EhValido) return;

            UltimoApontamento.VerificaSePodeTransferir(areaID, usuarioLogado);

            if (UltimoApontamento.EhValido) return;

            AdicionarQuebrasDeRegra(UltimoApontamento.ObterMensagens());
        }


        internal void Transferir(int areaID, int servicoID, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeTransferir(areaID, usuarioLogado);

            if (!EhValido) return;

            EncerraUltimoApontamento();

            var apontamento = new Apontamento
            {
                SituacaoValorAcaoID = ESituacaoAcaoApontamento.TRANSFERIDA,
                SituacaoValorApontamentoID = ESituacao.PENDENTE,
                AreaID = areaID,
                DataCadastro = Now,
                ServicoID = servicoID,
                UsuarioCadastroID = usuarioLogado.UsuarioID
            };

            AdicionarApontamento(apontamento);

        }

        internal void VerificaSePodeInterar(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoTarefa.ATIVA);

            if (!EhValido) return;

            UltimoApontamento.VerificaSePodeInteragir(usuarioLogado);

            if (UltimoApontamento.EhValido) return;

            AdicionarQuebrasDeRegra(UltimoApontamento.ObterMensagens());
        }

        internal void Inteirar(Apontamento apontamento, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeInterar(usuarioLogado);

            if (!apontamento.EstadoValidoIterar())
            {
                AdicionarQuebrasDeRegra(apontamento.ObterMensagens());
                return;
            }

            apontamento.DataCadastro = Now;
            apontamento.UsuarioCadastroID = usuarioLogado.UsuarioID;
            apontamento.UsuarioID = usuarioLogado.UsuarioID;
            apontamento.AreaID = UltimoApontamento.AreaID;
            apontamento.ConfiguarSituacaoApontamentoParaInteirar();

            EncerraUltimoApontamento();

            AdicionarApontamento(apontamento);

            if (EhValido && UltimoApontamento.SituacaoEncerraTarefa())
                SituacaoValorID = ESituacaoTarefa.ENCERRADA;
        }

        internal void VerificaSePodeAutorizar(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoTarefa.ATIVA);

            if (!EhValido) return;

            UltimoApontamento.VerificaSePodeAutorizar(usuarioLogado);

            if (UltimoApontamento.EhValido) return;

            AdicionarQuebrasDeRegra(UltimoApontamento.ObterMensagens());
        }


        public void Autorizar(ESituacaoAcaoApontamento situacaoValorAcaoID, string descricao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeAutorizar(usuarioLogado);

            if (!EhValido) return;


            EncerraUltimoApontamento();

            UltimoApontamento.Autorizar(situacaoValorAcaoID, descricao, usuarioLogado.UsuarioID);

            if (!UltimoApontamento.EhValido)
            {
                AdicionarQuebrasDeRegra(ObterMensagens());
                return;
            }

            if (situacaoValorAcaoID != ESituacaoAcaoApontamento.AUTORIZADA)
            {
                SituacaoValorID = ESituacaoTarefa.NÃO_AUTORIZADA;
                return;
            }

            if (Apontamentos.Any(x => x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO && x.SituacaoValorApontamentoID == ESituacao.AGUARDANDO_RESPOSTA && x.UsuarioID != null))
            {
                var apontamentoAguardando = Apontamentos.First(x => x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO && x.SituacaoValorApontamentoID == ESituacao.AGUARDANDO_RESPOSTA && x.UsuarioID != null);
                apontamentoAguardando.SituacaoValorApontamentoID = ESituacao.PENDENTE;
                UltimoApontamentoID = apontamentoAguardando.ApontamentoID;
            }
            else
            {
                var apontamentoAguardando = Apontamentos.First(x => x.SituacaoValorAcaoID == ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO && x.SituacaoValorApontamentoID == ESituacao.AGUARDANDO_RESPOSTA && x.UsuarioID == null);
                apontamentoAguardando.SituacaoValorApontamentoID = ESituacao.PENDENTE;
                apontamentoAguardando.SituacaoValorAcaoID = ESituacaoAcaoApontamento.PENDENTE;
                UltimoApontamentoID = apontamentoAguardando.ApontamentoID;
            }
        }

    }
}
