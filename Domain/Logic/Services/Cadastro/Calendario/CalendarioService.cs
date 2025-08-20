namespace Domain.Logic.Services.Cadastro.Calendario
{
    using Commons.Util;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Calendario;
    using Entities.Cadastro.Calendario;
    public class CalendarioService : BaseService<Calendario>, ICalendarioService
    {
        private readonly ICalendarioRepository repository;
        public CalendarioService(ICalendarioRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public Calendario Inserir(Calendario calendario, UsuarioLogado usuarioLogado)
        {
            VerificaSeJaExisteCalendarioCadastradoParaOTipoEPeriodo(calendario);

            if (!calendario.EhValido) return calendario;

            var novoCalendario = new Calendario(calendario.Descricao, calendario.DataInicio, calendario.DataFim, calendario.TipoCalendarioValorID, usuarioLogado.UsuarioID);

            foreach (var perfil in calendario.Perfis)
                novoCalendario.AdicionarPerfil(perfil.PerfilID, perfil.MetodoID, usuarioLogado.UsuarioID);

            if (!novoCalendario.EstadoValido()) return novoCalendario;

            if (repository.Inserir(novoCalendario))
                novoCalendario.AdicionarMensagemDeSucesso($"Calendário {novoCalendario.TipoCalendarioValorID.Descricao()} cadastrado com sucesso!");
            else
                novoCalendario.AdicionarQuebraDeRegra($"Não foi possível cadastar o calendário {novoCalendario.TipoCalendarioValorID.Descricao()}!");

            return novoCalendario;
        }

        public Calendario Editar(Calendario calendario, UsuarioLogado usuarioLogado)
        {
            VerificaSeJaExisteCalendarioCadastradoParaOTipoEPeriodo(calendario);

            if (!calendario.EhValido) return calendario;

            var calendarioBD = ObterPorIDValidando(calendario.CalendarioID);
            if (!calendarioBD.EhValido) return calendarioBD;

            calendarioBD.Editar(calendario, usuarioLogado.UsuarioID);

            if (!calendarioBD.EhValido || !calendarioBD.EstadoValido()) return calendarioBD;

            if (repository.Atualizar(calendarioBD))
                calendarioBD.AdicionarMensagemDeSucesso($"Calendário {calendarioBD.TipoCalendarioValorID.Descricao()} atualizado com sucesso!");
            else
                calendarioBD.AdicionarQuebraDeRegra($"Não foi possível atualizar o calendário {calendarioBD.TipoCalendarioValorID.Descricao()}!");


            return calendarioBD;

        }

        public Calendario Cancelar(int calendarioID, UsuarioLogado usuarioLogado)
        {
            var calendario = ObterPorIDValidando(calendarioID);
            if (!calendario.EhValido) return calendario;

           calendario.Cancelar(usuarioLogado.UsuarioID);

            if (!calendario.EhValido) return calendario;

            if (repository.Atualizar(calendario))
                calendario.AdicionarMensagemDeSucesso($"Calendário {calendario.TipoCalendarioValorID.Descricao()} canceldao com sucesso!");
            else
                calendario.AdicionarQuebraDeRegra($"Não foi possível cancelar o calendário {calendario.TipoCalendarioValorID.Descricao()}!");

            return calendario;
        }

        public Calendario ObterParaEditar(int id)
        {
            var calendario = ObterPorIDValidando(id);
            if (calendario.EhValido)
                calendario.VerificaSePodeEditar();
            return calendario;
        }

        private Calendario ObterPorIDValidando(int calendarioID)
        {
            var calendario = repository.ObterPorID(calendarioID);
            if (calendario == null)
            {
                calendario = new Calendario();
                calendario.AdicionarQuebraDeRegra("Calendário não encontrado!");
            }

            return calendario;
        }

        private void VerificaSeJaExisteCalendarioCadastradoParaOTipoEPeriodo(Calendario calendario)
        {
            if (repository.ExisteDiferenteDeCanceladoPorTipoEPeriodo(calendario.CalendarioID, calendario.TipoCalendarioValorID, calendario.DataInicio, calendario.DataFim))
                calendario.AdicionarQuebraDeRegra($"Já existe um calendário do tipo {calendario.TipoCalendarioValorID.Descricao()} para o período {calendario.DataInicio.ToShortDateString()} a {calendario.DataFim.ToShortDateString()}!");
        }
    }
}
