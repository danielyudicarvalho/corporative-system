namespace Domain.Logic.Services.Administracao
{
    using System.Linq;
    using Domain.Logic.Interfaces.Repository.Modules.Autenticacao;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    public class ServicoService : BaseService<Servico>, IServicoService
    {
        private readonly IServicoRepository repository;
        private readonly IAreaRepository areaRepository;
        private readonly IUsuarioRepository usuarioRepository;
        public ServicoService(IServicoRepository repository, IAreaRepository areaRepository, IUsuarioRepository usuarioRepository) : base(repository)
        {
            this.repository = repository;
            this.areaRepository = areaRepository;
            this.usuarioRepository = usuarioRepository;
        }
        public Servico Inserir(Servico servico, UsuarioLogado usuarioLogado)
        {
            if (!servico.EstadoValido()) return servico;

            servico.ConfigurarCamposInsersao(usuarioLogado.UsuarioID);

            ConfiguarAreaParaInsercao(servico);
            ConfiguarUsuarioParaInsercao(servico);

            if (repository.Inserir(servico))
                servico.AdicionarMensagemDeSucesso("Serviço cadastrado com sucesso!");
            else
                servico.AdicionarQuebraDeRegra("Não foi possível cadastrar o serviço!");

            return servico;
        }

        public Servico Editar(Servico servico, UsuarioLogado usuarioLogado)
        {
            var servicoBD = Obter(servico.ServicoID);

            if (!servicoBD.EhValido) return servicoBD;

            servicoBD.Editar(servico,usuarioLogado.UsuarioID);

            ConfiguarUsuarioParaInsercao(servicoBD);
            ConfiguarAreaParaInsercao(servicoBD);

            if (!servicoBD.EstadoValido()) return servicoBD;

            if (repository.Atualizar(servicoBD))
                servicoBD.AdicionarMensagemDeSucesso("Serviço atualizado com sucesso!");
            else
                servicoBD.AdicionarQuebraDeRegra("Não foi possível atualizar o serviço!");

            return servicoBD;
        }

        public Servico Cancelar(int servicoID, UsuarioLogado usuarioLogado)
        {
            var servico = Obter(servicoID);

            if (!servico.EhValido) return servico;
            servico.Cancelar(usuarioLogado.UsuarioID);
            servico.UsuarioLogado = usuarioLogado;

            if (repository.Atualizar(servico))
                servico.AdicionarMensagemDeSucesso("Serviço cancelado com sucesso!");
            else
                servico.AdicionarQuebraDeRegra("Não foi cancelar o serviço!");

            return servico;
        }

        public Servico AdicionarAprovador(ServicoAprovador aprovador, UsuarioLogado usuarioLogado)
        {
            var servico = Obter(aprovador.ServicoID);

            if (!servico.EhValido) return servico;

            servico.AdicionarAprovador(aprovador.AreaID, aprovador.CargoID, aprovador.Ordem, usuarioLogado.UsuarioID);

            if (!servico.EhValido) return servico;

            if (repository.Atualizar(servico))
                servico.AdicionarMensagemDeSucesso("Aprovador cadastrado com sucesso!");
            else
                servico.AdicionarQuebraDeRegra("Não foi possível salvar o aprovador!");

            return servico;
        }

        public Servico CancelarAprovador(int servicoID, int servicoAprovadorID, UsuarioLogado usuarioLogado)
        {
            var servico = Obter(servicoID);

            if (!servico.EhValido) return servico;

            servico.CancelarAprovador(servicoAprovadorID, usuarioLogado.UsuarioID);

            if (!servico.EhValido) return servico;

            if (repository.Atualizar(servico))
                servico.AdicionarMensagemDeSucesso("Aprovador cancelado com sucesso!");
            else
                servico.AdicionarQuebraDeRegra("Não foi possível cancelar o aprovador!");

            return servico;
        }

        private void ConfiguarAreaParaInsercao(Servico servico)
        {
            if (!servico.AreasPermitidas.Any()) return;

            var areas = servico.AreasPermitidas.ToList();
            servico.AreasPermitidas.Clear();

            foreach (var id in areas.Select(x => x.AreaID))
                servico.AreasPermitidas.Add(areaRepository.ObterPorID(id));
        }

        private void ConfiguarUsuarioParaInsercao(Servico servico)
        {
            if(!servico.UsuariosPermitidos.Any()) return;

            var usuarios = servico.UsuariosPermitidos.ToList();
            servico.UsuariosPermitidos.Clear();

            foreach (var id in usuarios.Select(x=>x.UsuarioID))
                servico.UsuariosPermitidos.Add(usuarioRepository.ObterPorID(id));
        }

        private Servico Obter(int servicoID)
        {
            var servico = repository.ObterPorID(servicoID);

            if (servico != null) return servico;

            servico = new Servico();
            servico.AdicionarQuebraDeRegra("Serviço não encontrado!");
            return servico;
        }
    }
}
