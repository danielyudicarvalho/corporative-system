namespace Domain.Logic.Services.Anuidade
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Anuidade;
    using Interfaces.Service.Modules.Anuidade.Empresa;
    using Interfaces.Service.Modules.Anuidade.Profissional;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class AtualizarAnuidadeService : BaseService<Titulo>, IAtualizarAnuidadeService
    {
        private new readonly ITituloFinanceiroRepository _repository;
        private readonly IAnuidadeEmpresaService _anuidadeEmpresaService;
        private readonly IAnuidadeProfissionalService _anuidadeProfissionalService;
        private readonly IGeraAnuidadeEmpresaService _geraAnuidadeEmpresaService;
        private readonly IGeraAnuidadeProfissionalService _geraAnuidadeProfissionalService;
        private readonly IRenegociacaoAnuidadeService _renegociacaoAnuidadeService;

        public AtualizarAnuidadeService(ITituloFinanceiroRepository repository, IGeraAnuidadeEmpresaService geraAnuidadeEmpresaService,
            IGeraAnuidadeProfissionalService geraAnuidadeProfissionalService, IAnuidadeEmpresaService anuidadeEmpresaService, IRenegociacaoAnuidadeService renegociacaoAnuidadeService,
            IAnuidadeProfissionalService anuidadeProfissionalService) : base(repository)
        {
            _geraAnuidadeEmpresaService = geraAnuidadeEmpresaService;
            _geraAnuidadeProfissionalService = geraAnuidadeProfissionalService;
            _anuidadeEmpresaService = anuidadeEmpresaService;
            _renegociacaoAnuidadeService = renegociacaoAnuidadeService;
            _anuidadeProfissionalService = anuidadeProfissionalService;
            _repository = repository;
        }

        public Titulo AtualizarAnuidade(int tituloID, UsuarioLogado usuarioLogado)
        {
            var titulo = _repository.ObterPorID(tituloID);
            if (titulo == null)
            {
                titulo = new Titulo { TituloID = tituloID };
                titulo.AdicionarMensagem("Anuidade não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                titulo.EhValido = false;
                return titulo;
            }

            titulo.ValidarAtualizacaoDeTituloDeAnuidade();
            if (!titulo.EhValido) return titulo;

            using (var transacao = new TransactionScope())
            {
                titulo = titulo.Pessoa is EmpresaSistema ? AtualizarAnuidadeEmpresa(titulo, usuarioLogado) : AtualizarAnuidadeProfissional(titulo, usuarioLogado);
                if (!titulo.EhValido) return titulo;

                titulo.AdicionarMensagem("Anuidade atualizada com sucesso!", ETipoMensagem.SUCESSO);
                transacao.Complete();
            }

            return titulo;
        }

        private Titulo AtualizarAnuidadeEmpresa(Titulo tituloAnuidade, UsuarioLogado usuarioLogado)
        {
            if (tituloAnuidade.EhRenegociacao)
            {
                tituloAnuidade = _renegociacaoAnuidadeService.CancelarRenegociacao(tituloAnuidade.TituloID, usuarioLogado);
                if (!tituloAnuidade.EhValido) return tituloAnuidade;
            }
            else
            {
                var anuidade = tituloAnuidade.AnuidadesEmpresaAtivas.Last(x => x.Ano == Today.Year);
                anuidade = _anuidadeEmpresaService.Cancelar(anuidade.AnuidadeEmpresaID, usuarioLogado);
                if (!anuidade.EhValido)
                {
                    tituloAnuidade.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                    return tituloAnuidade;
                }
            }

            return _geraAnuidadeEmpresaService.GerarAnuidadeIndividual(tituloAnuidade.Pessoa as EmpresaSistema, Today.Year, usuarioLogado);
        }
        private Titulo AtualizarAnuidadeProfissional(Titulo tituloAnuidade, UsuarioLogado usuarioLogado)
        {
            if (tituloAnuidade.EhRenegociacao)
            {
                tituloAnuidade = _renegociacaoAnuidadeService.CancelarRenegociacao(tituloAnuidade.TituloID, usuarioLogado);
                if (!tituloAnuidade.EhValido) return tituloAnuidade;
            }
            else
            {
                var anuidade = tituloAnuidade.AnuidadesProfissionalAtivas.Last(x => x.Ano == Today.Year);
                anuidade = _anuidadeProfissionalService.Cancelar(anuidade.AnuidadeProfissionalID, usuarioLogado);
                if (!anuidade.EhValido)
                {
                    tituloAnuidade.AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                    return tituloAnuidade;
                }
            }

            return _geraAnuidadeProfissionalService.GerarAnuidadeIndividual(tituloAnuidade.Pessoa as ProfissionalSistema, Today.Year, usuarioLogado);
        }
    }
}