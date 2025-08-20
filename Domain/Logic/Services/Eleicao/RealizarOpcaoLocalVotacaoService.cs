namespace Domain.Logic.Services.Eleicao
{
    using System.Linq;
    using Commons.Util;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Eleicao;
    using Domain.Logic.Interfaces.Service.Modules.Eleicao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public class RealizarOpcaoLocalVotacaoService : BaseService<ProfissionalSistema>, IRealizarOpcaoLocalVotacaoService
    {
        private readonly ICalendarioEleitoralRepository calendarioEleitoralRepository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;
        public RealizarOpcaoLocalVotacaoService(ICalendarioEleitoralRepository calendarioEleitoralRepository, IProfissionalSistemaRepository profissionalSistemaRepository): base(profissionalSistemaRepository)
        {
            this.calendarioEleitoralRepository = calendarioEleitoralRepository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
        }

        public ProfissionalSistema RealizarOpcao(int localVotacaoID, UsuarioLogado usuarioLogado)
        {
            var profissional = ObterProfissionalParaRealizarOpcao(usuarioLogado);
            if (!profissional.EhValido) return profissional;

            var calendarioEleitoral = ObterEValidarCalendarioEleitoral(localVotacaoID);
            if (!calendarioEleitoral.EhValido)
            {
                profissional.AdicionarMensagens(calendarioEleitoral.ObterMensagens());
                profissional.EhValido = false;
                return profissional;
            }

            profissional.RealizarOpcaoLocalVotacao(calendarioEleitoral.CalendarioEleitoralID, localVotacaoID, usuarioLogado.UsuarioID);
            if (!profissional.EhValido)
                return profissional;

            if (profissionalSistemaRepository.Atualizar(profissional))
                profissional.AdicionarMensagem($"Opção realizada com sucesso. Protocolo nº:{profissional.OpcoesLocalVotacao.Last().Protocolo.ProtocoloFormatado}.", ETipoMensagem.SUCESSO);
            else
                profissional.AdicionarQuebraDeRegra("Não foi possível realizar a Opção do Local de Votação!");

            return profissional;
        }

        public ProfissionalSistema ObterProfissionalParaRealizarOpcao(UsuarioLogado usuarioLogado)
        {
           var profissional =  profissionalSistemaRepository.ObterPorID(usuarioLogado.PessoaID);

           if (profissional != null) return profissional;
           profissional = new ProfissionalSistema();
           profissional.AdicionarQuebraDeRegra("Somente Profissionais do Sistema CONFEA/CREA podem realizar opção de local de votacao!");
           return profissional;
        }

        private CalendarioEleitoral ObterEValidarCalendarioEleitoral(int localVotacaoID)
        {
            var calendarioEleitoral = calendarioEleitoralRepository.ObterPorLocalDeVotacaoID(localVotacaoID);
            if (calendarioEleitoral != null)
                calendarioEleitoral.VerificaSePodeRealizarOpcaoDeLocalDeVotacao(localVotacaoID);
            else
            {
                calendarioEleitoral = new CalendarioEleitoral();
                calendarioEleitoral.AdicionarQuebraDeRegra("Não existe Calendário Eleitoral para este Local!");
            }

            return calendarioEleitoral;
        }
    }
}
