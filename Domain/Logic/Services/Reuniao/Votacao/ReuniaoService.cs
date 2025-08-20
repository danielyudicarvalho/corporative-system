namespace Domain.Logic.Services.Reuniao.Votacao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Reuniao.Votacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Reuniao.Pauta;
    using Interfaces.Repository.Modules.Reuniao.Votacao;
    using Interfaces.Service.Modules.Autenticacao;
    using Interfaces.Service.Modules.Reuniao.Votacao;
    using System;
    using System.Linq;

    public partial class ReuniaoService : BaseService<Reuniao>, IReuniaoService
    {
        private new readonly IReuniaoRepository _repository;
        private readonly IReuniaoPautaRepository _reuniaoPautaRepository;
        private readonly IAreaRepository _areaRepository;
        private readonly IProfissionalSistemaRepository _profissionalSistemaRepository;
        private readonly IUsuarioService usuarioService;
        private readonly IConselheiroRepository _conselheiroRepository;


        public ReuniaoService(IReuniaoRepository repository, IReuniaoPautaRepository reuniaoPautaRepository, IAreaRepository areaRepository, IProfissionalSistemaRepository profissionalSistemaRepository, IUsuarioService usuarioService, IConselheiroRepository conselheiroRepository) : base(repository)
        {
            _repository = repository;
            _reuniaoPautaRepository = reuniaoPautaRepository;
            _areaRepository = areaRepository;
            _profissionalSistemaRepository = profissionalSistemaRepository;
            this.usuarioService = usuarioService;
            _conselheiroRepository = conselheiroRepository;
        }

        public Reuniao Cancelar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.Cancelar(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Reunião cancelada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível cancelar a reunião!");

            return reuniao;
        }

        public Reuniao Encerrar(Guid codigo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.Encerrar(usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso("Reunião encerrada com sucesso!");
            else
                reuniao.AdicionarQuebraDeRegra("Não foi possível encerrar a reunião!");

            return reuniao;
        }


        public Reuniao ObterPorCodigo(Guid codigo)
        {
            var reuniao = _repository.ObterPorCodigo(codigo);
            if (reuniao != null) return reuniao;

            reuniao = new Reuniao();
            reuniao.AdicionarQuebraDeRegra("Não foi possível localizar a reunião!");
            return reuniao;
        }

        public Reuniao PresidirReuniao(Guid codigo, Guid codigoParticipante, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.PresidirReuniao(codigoParticipante, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var participante = reuniao.ParticipantesAtivos.First(p => p.Codigo == codigoParticipante);
            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo().ToUpper()} participante {participante.Usuario?.Nome} foi selecionad{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} para presidir a reunião!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível selecionar {participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} participante {participante.Usuario?.Nome} para presidir a reunião!");

            return reuniao;
        }

        public Reuniao ParticiparVotacao(Guid codigo, Guid codigoParticipante, bool participar, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);
            if (!reuniao.EhValido) return reuniao;

            reuniao.ParticiparVotacao(codigoParticipante, participar, usuarioLogado.UsuarioID);
            if (!reuniao.EhValido) return reuniao;

            var participante = reuniao.ParticipantesAtivos.First(p => p.Codigo == codigoParticipante);
            if (_repository.Atualizar(reuniao))
                reuniao.AdicionarMensagemDeSucesso($"{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo().ToUpper()} participante {participante.Usuario?.Nome} está {(participar ? $"selecionad{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} para participar" : $"desselecionad{participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} da participação")} da votação na reunião!");
            else
                reuniao.AdicionarQuebraDeRegra($"Não foi possível {(participar ? "selecionar" : "desselecionar")} {participante.Usuario?.PessoaFisica?.ObterVogalDeAcordoComSexo()} participante {participante.Usuario?.Nome} {(participar ? "para participar" : " da participação")} da votação na reunião!");

            return reuniao;
        }
    }
}