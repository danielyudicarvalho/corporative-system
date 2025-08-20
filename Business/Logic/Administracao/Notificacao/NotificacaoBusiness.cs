namespace Business.Logic.Administracao.Notificacao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao.Notificacao;
    using Repository.Logic.Modules.Administracao.Notificacao;
    using Repository.Logic.Modules.IAdministracao.Notificacao;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class NotificacaoBusiness : BaseBusiness<Notificacao>
    {
        private readonly INotificacaoRepository repository;
        private readonly UsuarioBusiness usuarioBusiness;

        public IQueryable<Notificacao> Notificacoes { get; set; }

        public NotificacaoBusiness()
        {
            repository = new NotificacaoRepository();
            usuarioBusiness = new UsuarioBusiness();
        }

        public void Obter(int notificacaoID)
        {
            Entidade = repository.Obter(x => x.NotificacaoID == notificacaoID);
        }

        public IQueryable<Notificacao> Obter(int usuarioID, int perfilID)
        {

            return repository.ObterSomente(x =>
                            (x.Perfis.Any(y => y.PerfilID == perfilID) ||
                            x.Usuarios.Any(k => k.UsuarioID == usuarioID)) && (x.DataValidade == null || x.DataValidade >= Today) && !x.NotificacoesLidas.Any(u => u.UsuarioID == usuarioID && u.SituacaoValorID == ESituacao.EXCLUÍDO));

        }

        public void GeraNotificacao(int pessoaNotificadaID, string titulo, string mensagem)
        {
            Entidade = new Notificacao { Titulo = titulo, Mensagem = mensagem };

            var usuario = usuarioBusiness.ObterPorPessoaID(pessoaNotificadaID);

            if (usuario != null)
                Entidade.Usuarios.Add(usuario);
            else
            {
                var usuarios = usuarioBusiness.ObterUsuariosDaEmpresa(pessoaNotificadaID);
                foreach (var usu in usuarios)
                    Entidade.Usuarios.Add(usu);
            }

            Inserir();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.DataCadastro = Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;

            if (repository.InserirNotificacao(Entidade))
                AdicionarMensagem("Notificação cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possivel cadastrar a notificação.", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }


        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Titulo))
            {
                AdicionarMensagem("Informe o título.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (Entidade.Titulo.Length > 50)
            {
                AdicionarMensagem("O título deve conter no máximo 50 caracteres.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Mensagem))
            {
                AdicionarMensagem("Informe a mensagem.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!Entidade.Perfis.Any() && !Entidade.Usuarios.Any())
            {
                AdicionarMensagem("Informe pelo menos um perfil ou usuário.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}