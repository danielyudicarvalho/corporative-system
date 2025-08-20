using Commons.Util;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Processo.Administrativo;
using Domain.Logic.Interfaces.Infra.Architecture;
using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
using Domain.Logic.Interfaces.Service.Modules.Administracao;
using Domain.Logic.Interfaces.Service.Modules.Cadastro;
using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo.Classificacao;

namespace Domain.Logic.Services.Processo.Administrativo.Classificacao
{
    public class ClassificarProcessoAdministrativoService : BaseProcessoAdministrativoService, IClassificarProcessoAdministrativoService
    {
        public ClassificarProcessoAdministrativoService(IProcessoAdministrativoRepository repository, IEnviarEmail enviarEmail, IUsuarioRepository usuarioRepository, INotificacaoService notificacaoService,
            IMensagemPadraoService mensagemPadraoService, IConfiguracaoSistemaService configuracaoSistemaService) : base(repository, usuarioRepository, enviarEmail, notificacaoService, mensagemPadraoService,configuracaoSistemaService)
        {
        }

        public ProcessoAdministrativo Classificar(int processoAdministrativoID, int? classificacaoProcessoAdmID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterPorId(processoAdministrativoID);

            if (!processo.EhValido) return processo;

            processo.Classificar(classificacaoProcessoAdmID, usuarioLogado);

            if (!processo.EhValido) return processo;

            processo.EhValido = Repository.Atualizar(processo);

            if (processo.EhValido)
            {
                var msg = classificacaoProcessoAdmID.HasValue
                    ? "Processo Administrativo classificado com sucesso!"
                    : "Classificação removida com sucesso!";

                processo.AdicionarMensagem(msg, ETipoMensagem.SUCESSO);
            }
            else
            {
                var msg = classificacaoProcessoAdmID.HasValue
                    ? "Não foi possível classificar o processo administrativo!"
                    : "Não foi possível remover a classificação do processo administrativo!";

                processo.AdicionarQuebraDeRegra(msg);
            }

            return processo;
        }
    }
}
