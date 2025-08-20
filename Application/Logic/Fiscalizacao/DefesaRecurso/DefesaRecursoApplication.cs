namespace Application.Logic.Fiscalizacao.DefesaRecurso
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.DefesaRecurso;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Comunicado;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.DefesaRecurso;
    using global::AutoMapper;
    using Interfaces.Modules.Fiscalizacao.DefesaRecurso;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using ViewModel.Art;

    public class DefesaRecursoApplication : BaseApplication<DefesaRecurso>, IDefesaRecursoApplication
    {
        private readonly IDefesaRecursoService _service;
        private readonly IDefesaComunicadoFiscalizacaoService _defesaRecursoComunicadoFiscalizacaoService;
        private readonly IDefesaAutoInfracaoService _defesaAutoInfracaoService;
        private readonly IDefesaRecursoRepository _repository;
        private readonly IAnexoService _anexoService;

        public Relatorio EntidadeRelatorio { get; set; }
        public string UrlRelatorio => "Fiscalizacao/DefesaRecurso/DefesaRecurso";

        public DefesaRecursoApplication(IDefesaRecursoService service, IDefesaComunicadoFiscalizacaoService defesaRecursoComunicadoFiscalizacaoService, IDefesaAutoInfracaoService defesaAutoInfracaoService,
            IDefesaRecursoRepository repository, IAnexoService anexoService)
        {
            _service = service;
            _defesaRecursoComunicadoFiscalizacaoService = defesaRecursoComunicadoFiscalizacaoService;
            _defesaAutoInfracaoService = defesaAutoInfracaoService;
            _repository = repository;
            _anexoService = anexoService;
        }

        public bool PodeApresentarDefesa(Protocolo protocolo, string numero)
        {
            _service.PodeApresentarDefesa(protocolo, numero);
            return protocolo.EhValido;
        }

        public void ApresentarDefesaRecurso(Protocolo protocolo, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            using (var ts = new TransactionScope())
            {
                Entidade = _service.ApresentarDefesaRecurso(Entidade, protocolo, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!Entidade.EhValido) return;

                switch (protocolo.TipoProtocoloValorID)
                {
                    case ETipoProtocolo.Comunicado:
                        _defesaRecursoComunicadoFiscalizacaoService.ApresentarDefesa(Entidade, protocolo, enderecoDaAplicacao);
                        break;
                    case ETipoProtocolo.Auto_de_Infração:
                        _defesaAutoInfracaoService.ApresentarDefesa(Entidade, protocolo);
                        break;
                }

                if (Entidade.EhValido) ts.Complete();
            }
        }

        public bool ExisteRelatorio()
        {
            return _service.ExisteRelatorio(EntidadeRelatorio);
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            var relatorio = new EmissorDeRelatorio();

            if (!ExisteRelatorio()) return relatorio;

            relatorio.AdicionarParametro("DefesaRecursoID", EntidadeRelatorio.ID.ToString());
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        public List<Anexo> ObterAnexosPorDefesaRecurso(int defesaRecursoID)
        {
            Entidade = _repository.ObterPorID(defesaRecursoID);
            if (Entidade == null) return new List<Anexo>();

            Entidade.Anexos = _anexoService.ObterAtivosPorChaveENomeTabela(defesaRecursoID, typeof(DefesaRecurso).FullName);
            return Entidade.Anexos ?? new List<Anexo>();
        }

        public List<ResultadoPesquisaARTViewModel> ObterArts(int defesaRecursoID)
        {
            var arts = _repository.ObterPorID(defesaRecursoID)?.ArtsRrts?.Where(a => a.ArtID.HasValue)?.Select(a => a.Art)?.ToList();
            if (arts == null) return new List<ResultadoPesquisaARTViewModel>();

            return Mapper.Map<List<ResultadoPesquisaARTViewModel>>(arts);
        }
    }
}