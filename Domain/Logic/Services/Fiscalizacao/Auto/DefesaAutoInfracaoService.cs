namespace Domain.Logic.Services.Fiscalizacao.Auto
{
    using Architecture;
    using Entities.Fiscalizacao.Auto;
    using Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Interfaces.Service.Modules.Fiscalizacao.Auto;
    using Entities.Cadastro;
    using Entities.Fiscalizacao.DefesaRecurso;
    using System.Linq;
    using Commons.Util;
    using ConstantTypes;
    using Interfaces.Infra.Architecture;
    using ConstantTypes.Cadastro;

    public class DefesaAutoInfracaoService : BaseService<DefesaAutoInfracao>, IDefesaAutoInfracaoService
    {
        private new readonly IDefesaAutoInfracaoRepository _repository;
        private readonly IEnviarEmail _enviarEmail;

        public DefesaAutoInfracaoService(IDefesaAutoInfracaoRepository defesaAutoInfracaoRepository, IEnviarEmail enviarEmail) : base(defesaAutoInfracaoRepository)
        {
            _repository = defesaAutoInfracaoRepository;
            _enviarEmail = enviarEmail;
        }

        public void ApresentarDefesa(DefesaRecurso defesaRecurso, Protocolo protocolo)
        {
            DefesaAutoInfracao defesaAutoInfracao = new DefesaAutoInfracao
            {
                DefesaRecurso = defesaRecurso,
                AutoInfracao = protocolo.AutosDeInfracao.Last()
            };

            defesaRecurso.EhValido = _repository.Inserir(defesaAutoInfracao);
            if (!defesaRecurso.EhValido)
            {
                defesaRecurso.AdicionarMensagem("Não foi possível salvar a defesa/recurso!", ETipoMensagem.ERRO);
                return;
            }

            defesaAutoInfracao.AutoInfracao.SituacaoValorID = ESituacaoAutoInfracao.DEFESA_APRESENTADA;
            defesaAutoInfracao.AutoInfracao.Historicos.Add(HistoricoAutoInfracao.MontarHistoricosApresentarDefesa(defesaAutoInfracao.AutoInfracao, defesaAutoInfracao));
            defesaRecurso.EhValido = _repository.Atualizar(defesaAutoInfracao);

            if (defesaRecurso.EhValido)
            {
                if (!string.IsNullOrEmpty(defesaAutoInfracao.AutoInfracao.Email))
                {

                    _enviarEmail.EnviarEmailNotificador(defesaAutoInfracao.AutoInfracao.Email, ETipoMensagemPadrao.Email_Comunicado_Aviso_Defesa_Analisada, new object[] {defesaAutoInfracao.AutoInfracao.Protocolo.ProtocoloFormatado, string.Empty});
                    defesaRecurso.EhValido = _enviarEmail.EhValido;
                    defesaRecurso.AdicionarMensagens(_enviarEmail.ObterMensagens());
                }

                if (!defesaRecurso.EhValido) return;
                defesaRecurso.AdicionarMensagem("Defesa/Recurso apresentada com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
                defesaRecurso.AdicionarMensagem("Não foi possível salvar a defesa/recurso!", ETipoMensagem.ERRO);
        }
    }
}