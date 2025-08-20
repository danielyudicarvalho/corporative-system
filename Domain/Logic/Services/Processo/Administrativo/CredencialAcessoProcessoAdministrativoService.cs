namespace Domain.Logic.Services.Processo.Administrativo
{
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using Interfaces.Infra.Architecture;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Processo.Administrativo;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro;
    using Interfaces.Service.Modules.Processo.Administrativo;
    using System.Collections.Generic;

    public class CredencialAcessoProcessoAdministrativoService : BaseProcessoAdministrativoService, ICredencialAcessoProcessoAdministrativoService
    {
        public CredencialAcessoProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo AdicionarUsuario(int processoAdministrativoID, IList<int> IdUsuarios, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            ValidarUsuarios(processo, IdUsuarios);

            if (!processo.EhValido) return processo;

            foreach (var usuarioID in IdUsuarios)
                processo.AdicionarUsuarioNoNivelDeAcessoNoProcesso(usuarioID, usuarioLogado.UsuarioID);

            if (processo.EhValido)
            {
                processo.EhValido = Repository.Atualizar(processo);
                if (!processo.EhValido)
                    processo.AdicionarQuebraDeRegra("Não foi possível adicionar o(s) usuário(s) no processo administrativo!");
                else
                    processo.AdicionarMensagem("Usuário(s) adicionado(s) com sucesso!", ETipoMensagem.SUCESSO);
            }

            return processo;
        }

        public ProcessoAdministrativo ExcluirUsuario(int processoAdministrativoID, int usuarioID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);
            if (!processo.EhValido) return processo;

            processo.ExcluirUsuarioNoNivelDeAcessoNoProcesso(usuarioID, usuarioLogado);
            if (!processo.EhValido) return processo;

            processo.EhValido = Repository.Atualizar(processo);
            if (!processo.EhValido)
                processo.AdicionarQuebraDeRegra("Não foi possível remover o usuário no processo administrativo!");
            else
                processo.AdicionarMensagem("Usuário removido com sucesso!", ETipoMensagem.SUCESSO);

            return processo;
        }
    }
}
