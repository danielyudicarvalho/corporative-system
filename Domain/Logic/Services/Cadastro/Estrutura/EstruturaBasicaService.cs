namespace Domain.Logic.Services.Cadastro.Estrutura
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Estrutura;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Estrutura;
    public partial class EstruturaBasicaService : BaseService<EstruturaBasica>, IEstruturaBasicaService
    {
        private readonly IEstruturaBasicaRepository repository;
        private readonly IAreaRepository areaRepository;
        private readonly ICalendarioRepository calendarioRepository;
        private readonly IPessoaFisicaRepository pessoaFisicaRepository;
        public EstruturaBasicaService(IEstruturaBasicaRepository repository, IAreaRepository areaRepository, ICalendarioRepository calendarioRepository, IPessoaFisicaRepository pessoaFisicaRepository) : base(repository)
        {
            this.repository = repository;
            this.areaRepository = areaRepository;
            this.calendarioRepository = calendarioRepository;
            this.pessoaFisicaRepository = pessoaFisicaRepository;
        }

        public EstruturaBasica Inserir(EstruturaBasica estrutura, UsuarioLogado usuarioLogado)
        {
            VerificaSeCalendarioJaFoiUtilizadoParaArea(estrutura);

            if (!estrutura.EhValido) return estrutura;

            var novaEstrutura = new EstruturaBasica(areaRepository.ObterPorID(estrutura.AreaID),calendarioRepository.ObterPorID(estrutura.CalendarioID),usuarioLogado.UsuarioID);

            if (!novaEstrutura.EstadoValido()) return novaEstrutura;

            if(repository.Inserir(novaEstrutura))
                novaEstrutura.AdicionarMensagemDeSucesso("Estrutura básica cadastrada com sucesso!");
            else
                novaEstrutura.AdicionarQuebraDeRegra("Não foi possível cadastar a estrutura básica!");

            return novaEstrutura;
        }

        public EstruturaBasica Cancelar(int estruturaBasicaID, UsuarioLogado usuarioLogado)
        {
            var estrutura = ObterValidandoPorID(estruturaBasicaID);

            if (!estrutura.EhValido) return estrutura;

            estrutura.Cancelar(usuarioLogado.UsuarioID);

            if (!estrutura.EhValido) return estrutura;

            if (repository.Atualizar(estrutura))
                estrutura.AdicionarMensagemDeSucesso("Estrutura cancelada com sucesso!");
            else
                estrutura.AdicionarQuebraDeRegra("Não foi cancelar a estrutura básica!");

            return estrutura;
        }

        private void VerificaSeCalendarioJaFoiUtilizadoParaArea(EstruturaBasica estrutura)
        {
            if(!repository.ExisteAtivoPorCalendarioEArea(estrutura.CalendarioID,estrutura.AreaID)) return;

            estrutura.AdicionarQuebraDeRegra("Já existe uma estrutura ativa para esta área e calendário!");
        }
    }
}
