namespace Domain.Logic.Services.Reuniao.Convocacao
{
    using Entities.Autenticacao;
    using Entities.Reuniao.Convocacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Notificacao = Entities.Administracao.Notificacao.Notificacao;

    public partial class ReuniaoConvocacaoService
    {
        public ReuniaoConvocacao Enviar(int reuniaoConvocacaoID, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.Enviar(usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            if (_repository.Atualizar(convocacao))
            {
                convocacao.AdicionarMensagemDeSucesso("Convocação enviada com sucesso!");
                convocacao.ConvocadosAtivos.ToList().ForEach(convocado => EnviarEmailNotificacaoConvocado(convocacao.Texto, convocacao.ObterAssuntoParaEnvioConvocacao(), convocacao.ObterTextoParaTituloNotificacaoEnvioConvocacao(), convocado, enderecoDaAplicacao, usuarioLogado));
            }
            else
                convocacao.AdicionarQuebraDeRegra("Não foi possível enviar a convocação!");

            return convocacao;
        }

        public ReuniaoConvocado ObterConvocadoParaReenviarConvocacao(int reuniaoConvocacaoID, Guid id, UsuarioLogado usuarioLogado)
        {
            var convocado = new ReuniaoConvocado();

            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (convocacao.EhValido)
            {
                convocado = convocacao.ObterConvocadoParaReenviarConvocacao(id);
                if (convocacao.EhValido) return convocado;

                convocado.AdicionarQuebrasDeRegra(convocacao.ObterMensagens());
                return convocado;
            }

            convocado.AdicionarQuebrasDeRegra(convocacao.ObterMensagens());
            return convocado;

        }

        public ReuniaoConvocacao Reenviar(int reuniaoConvocacaoID, Guid id, string email,string texto, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorID(reuniaoConvocacaoID);
            if (!convocacao.EhValido) return convocacao;

            convocacao.Reenviar(id, email,texto, usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            var convocado = convocacao.ConvocadosAtivos.First(c => c.Id == id);
            if (_repository.Atualizar(convocacao))
            {
                convocacao.AdicionarMensagemDeSucesso($"Convocação reenviada com sucesso para o convocado {convocado.Nome}!");
                EnviarEmailNotificacaoConvocado(texto, convocacao.ObterAssuntoParaEnvioConvocacao(), convocacao.ObterTextoParaTituloNotificacaoEnvioConvocacao(), convocado, enderecoDaAplicacao, usuarioLogado);
            }
            else
                convocacao.AdicionarQuebraDeRegra($"Não foi possível reenviar a convocação para o convocado {convocado.Nome}!");

            return convocacao;
        }

        private void EnviarEmailNotificacaoConvocado(string texto, string assunto, string tituloNotificacao, ReuniaoConvocado convocado, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            var textoEnvio = $"{texto}<br /> <a href='{enderecoDaAplicacao}/ReuniaoConvocado/{(convocado.UsuarioID.HasValue ? "Visualizar" : "VisualizarExterno")}/{convocado.Id}'>link para visualização da convocação</a>";

            _enviarEmail.EnviarEmailNotificador(convocado.Email, textoEnvio, true, assunto);

            if (!convocado.UsuarioID.HasValue) return;

            var notificacao = new Notificacao { Mensagem = textoEnvio, Titulo = tituloNotificacao, Usuarios = new List<Usuario> { convocado.Usuario } };
            _notificacaoService.Inserir(notificacao, usuarioLogado);
        }
    }
}