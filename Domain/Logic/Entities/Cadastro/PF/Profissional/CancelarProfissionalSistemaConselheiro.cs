namespace Domain.Logic.Entities.Cadastro.PF.Profissional
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Autenticacao;
    using ConstantTypes.Cadastro;
    using System.Linq;
    public partial class ProfissionalSistemaConselheiro
    {
        public bool PodeSerCancelado()
        {
            return new[] { ESituacaoProfissionalSistemaConselheiro.ATIVO, ESituacaoProfissionalSistemaConselheiro.LICENCIADO }.Contains(SituacaoValorID);
        }

        internal void Cancelar(Motivo motivo, string justificativa, int usuarioID)
        {
            if (!PodeSerCancelado())
            {
                AdicionarQuebraDeRegra($"Não é permitido cancelar o conselheiro {Profissional?.Nome} pois o mesmo está {SituacaoValorID.Descricao()}!");
                return;
            }

            Motivo = motivo;
            MotivoID = motivo?.MotivoID;
            Justificativa = justificativa;

            VerificaSeInformouMotivoJustificativa(ESituacaoProfissionalSistemaConselheiro.CANCELADO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);

            InativarColaboradorCancelarUsuarioConselheiro(usuarioID);
            if (!EhValido) return;

            var suplente = SuplentesAtivos.LastOrDefault();
            if (suplente == null) return;

            suplente.Cancelar(motivo, justificativa, usuarioID);
            if (!suplente.EhValido) AdicionarQuebrasDeRegra(suplente.ObterMensagens());
        }

        private void InativarColaboradorCancelarUsuarioConselheiro(int usuarioID)
        {
            if (Profissional.ColaboradoresAtivos.Any())
            {
                var colaborador = Profissional.ColaboradoresAtivos.Last();
                colaborador.Inativar(usuarioID);
                if (!colaborador.EhValido) AdicionarQuebrasDeRegra(colaborador.ObterMensagens());
            }

            var usuario = Profissional.Usuarios.LastOrDefault(u => u.PossuiPerfilAtivo(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO));
            if (usuario != null)
            {
                usuario.CancelarUsuarioGrupoAcesso(EGrupoAcesso.CREA, EPerfil.CONSELHEIRO, usuarioID);
                if (!usuario.EhValido) AdicionarQuebrasDeRegra(usuario.ObterMensagens());
            }
        }
        private void VerificaSeInformouMotivoJustificativa(ESituacaoProfissionalSistemaConselheiro situacaoValorID)
        {
            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (Motivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");
            else
            {
                Motivo.VerificaSePodeSerUtilizado(ETipoMotivo.Atualizar_Situação_Conselheiro, (int)situacaoValorID);
                if (!Motivo.EhValido) AdicionarQuebrasDeRegra(Motivo.ObterMensagens());
            }
        }
    }
}