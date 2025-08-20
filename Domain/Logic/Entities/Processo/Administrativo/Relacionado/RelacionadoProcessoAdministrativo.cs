namespace Domain.Logic.Entities.Processo.Administrativo
{
    using Autenticacao;
    using ConstantTypes;
    using Relacionado;
    using System.Linq;

    public partial class ProcessoAdministrativo
    {
        public void RelacionarProcesso(ProcessoAdministrativo processoRelacionado, UsuarioLogado usuarioLogado)
        {
            if (!ValidarRelacionarProcesso(processoRelacionado, usuarioLogado)) return;

            var processoAdmRelacionado = new ProcessoAdmRelacionado(processoRelacionado.ProcessoAdministrativoID, processoRelacionado.AreaAtualID, usuarioLogado.UsuarioID);
            if (processoAdmRelacionado.EstadoValido())
            {
                ProcessosOrigemRelacionados.Add(processoAdmRelacionado);
                AtribuirUsuarioEDataAtualizacao(usuarioLogado.UsuarioID);
            }
            else
            {
                AdicionarMensagens(processoAdmRelacionado.ObterMensagens());
                EhValido = false;
            }
        }

        public void ExcluirRelacionamento(int processoAdmRelacionadoID, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);
            if (!EhValido) return;

            var processoAdmRelacionado = ProcessosOrigemRelacionados.FirstOrDefault(x => x.ProcessoAdmRelacionadoID == processoAdmRelacionadoID)
                                         ?? ProcessosDestinoRelacionados.FirstOrDefault(x => x.ProcessoAdmRelacionadoID == processoAdmRelacionadoID);

            if (processoAdmRelacionado == null)
            {
                AdicionarQuebraDeRegra("Processo relacionado não encontrado!");
                return;
            }

            processoAdmRelacionado.Excluir(usuarioLogado.UsuarioID, AreaAtualID);
            if (processoAdmRelacionado.EhValido) return;

            AdicionarMensagens(processoAdmRelacionado.ObterMensagens());
            EhValido = false;
        }

        private bool ValidarRelacionarProcesso(ProcessoAdministrativo processoRelacionado, UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            VerificaSePodeInteragirNoProcesso(usuarioLogado);

            if (processoRelacionado == null || processoRelacionado.ProcessoAdministrativoID == 0)
            {
                AdicionarQuebraDeRegra("Processo não encontrado!");
                return EhValido;
            }

            processoRelacionado.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (processoRelacionado.EhRestrito)
                processoRelacionado.VerificaSeUsuarioEstaNoNivelDeAcesso(usuarioLogado);
            
            if (!processoRelacionado.EhValido)
            {
                AdicionarMensagens(processoRelacionado.ObterMensagens());
                EhValido = false;
            }

            if (processoRelacionado.NumeroProtocolo.Equals(NumeroProtocolo))
                AdicionarQuebraDeRegra("Não é permitido relacionar o processo nele mesmo!");

            if (ProcessosOrigemRelacionados.Any(x => x.ProcessoAdministrativoRelacionadoID == processoRelacionado.ProcessoAdministrativoID && x.SituacaoValorID == ESituacao.ATIVO)
                || ProcessosDestinoRelacionados.Any(x => x.ProcessoAdministrativoID == processoRelacionado.ProcessoAdministrativoID && x.SituacaoValorID == ESituacao.ATIVO))
                AdicionarQuebraDeRegra($"O processo nº {processoRelacionado.NumeroProtocoloFormatado} já foi relacionado ao processo {NumeroProtocoloFormatado}!");

            return EhValido;
        }
    }
}