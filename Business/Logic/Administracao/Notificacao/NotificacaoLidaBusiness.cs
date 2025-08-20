using System;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Administracao.Notificacao;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.Administracao.Notificacao;
using Repository.Logic.Modules.IAdministracao.Notificacao;

namespace Business.Logic.Administracao.Notificacao
{
    public class NotificacaoLidaBusiness : BaseBusiness<NotificacaoLida>
    {
        private readonly INotificacaoLidaRepository repository;

        public NotificacaoLidaBusiness()
        {
            repository = new NotificacaoLidaRepository();
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.SituacaoValorID = Entidade.SituacaoValorID == 0 ? ESituacao.ATIVO : Entidade.SituacaoValorID;
            Entidade.DataCadastro = DateTime.Now;

            if (repository.Inserir(Entidade)) return;

            AdicionarMensagem("Não foi possível inserir a notificação lida.", ETipoMensagem.ERRO);
            EhValido = false;
        }

        public void Excluir(int notificacaoID, int usuarioID)
        {
            Obter(notificacaoID, usuarioID);

            if (!EhValido) return;

            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacao.EXCLUÍDO;

            if (repository.Atualizar(Entidade)) return;

            AdicionarMensagem("Não foi possível excluir a notificação lida.", ETipoMensagem.ERRO);
            EhValido = false;

        }

        public void AtualizarNotificacaoLida(int notificacaoID)
        {
            if (Existe(notificacaoID, UsuarioLogado.UsuarioID)) return;

            Entidade = new NotificacaoLida { NotificacaoID = notificacaoID, UsuarioID = UsuarioLogado.UsuarioID };
            Inserir();
        }


        public void InativarNotificacaoLida(int notificacaoID)
        {
            if (!Existe(notificacaoID, UsuarioLogado.UsuarioID))
            {
                Entidade = new NotificacaoLida { NotificacaoID = notificacaoID, UsuarioID = UsuarioLogado.UsuarioID, DataAtualizacao = DateTime.Now, SituacaoValorID = ESituacao.EXCLUÍDO };
                Inserir();
            }
            else
                Excluir(notificacaoID, UsuarioLogado.UsuarioID);
        }

        public void Obter(int notificacaoID, int usuarioID)
        {
            Entidade = repository.Obter(x => x.UsuarioID == usuarioID && x.NotificacaoID == notificacaoID);

            if (Entidade != null) return;

            AdicionarMensagem("Notificação Lida não encontrada", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public bool Existe(int notificacaoID, int usuarioID)
        {
            return repository.Existe(x => x.UsuarioID == usuarioID && x.NotificacaoID == notificacaoID);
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
            if (Entidade.UsuarioID == 0)
            {
                AdicionarMensagem("Informe um Usuário.", ETipoMensagem.ERRO);
                EhValido = false;
            }

            if (Entidade.NotificacaoID == 0)
            {
                AdicionarMensagem("Informe a Notificação.", ETipoMensagem.ERRO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
