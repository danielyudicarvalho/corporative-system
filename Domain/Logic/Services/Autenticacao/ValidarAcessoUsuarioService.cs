namespace Domain.Logic.Services.Autenticacao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Linq;
    using static System.DateTime;
    partial class UsuarioService
    {
        public Usuario ValidarAcesso(int grupoAcessoPerfilID, UsuarioLogado usuarioLogado)
        {
            var usuario = ObterPorID(usuarioLogado.UsuarioID);
            if (!usuario.EhValido) return usuario;

            var grupoAcesso = grupoAcessoPerfilRepository.ObterPorID(grupoAcessoPerfilID);

            if (grupoAcesso == null)
            {
                usuario.AdicionarQuebraDeRegra("O Grupo Acesso Perfil não foi informado!");
                return usuario;
            }

            if (grupoAcesso.Perfil.ValidaAfastamento)
            {
                usuario.PessoaFisica.VerificaSeNaoPossuiAfastamentoValido();
                if (!usuario.PessoaFisica.EhValido)
                    usuario.AdicionarQuebrasDeRegra(usuario.PessoaFisica.ObterMensagens());
            }

            if (grupoAcesso.Perfil.ValidaHorarioAcesso)
                ValidarExpediente(grupoAcesso.PerfilID,usuario);

            return usuario;
        }

        private void ValidarExpediente(int perfilID,Usuario usuario)
        {
            var expedientes = expedienteRepository.ObterValidos().ToList(); //expedienteRepository.ObterValidoPorPerfil(perfilID);         

            Expediente expediente;

            if (expedientes.Any(e => e.Data == Today))
                expediente = expedientes.First(e => e.Data == Today);
            else if(expedientes.Any(e => e.PerfilID == perfilID))
                expediente = expedientes.First(e => e.PerfilID == perfilID);
            else
                expediente = expedientes.LastOrDefault(e=>e.Data == null && e.PerfilID == null);

            if (expediente == null)
            {
                usuario.AdicionarQuebraDeRegra("Expediente não foi encontrado!");
                return;
            }

            expediente.VerificaSeHorarioEstaDentroDoExpediente();

            if (!expediente.EhValido && !usuario.PessoaFisica.PermiteAcessoForaDoExpediente(Now))
                usuario.AdicionarQuebrasDeRegra(expediente.ObterMensagens());

            if (!feriadoRepository.PossuiExpediente(Today) && !usuario.PessoaFisica.PermiteAcessoForaDoExpediente(Now))
                usuario.AdicionarQuebraDeRegra($"Hoje ({Today}) não há expediente no conselho!");

        }
    }
}
