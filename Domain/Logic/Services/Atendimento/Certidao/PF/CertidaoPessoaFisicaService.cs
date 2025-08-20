namespace Domain.Logic.Services.Atendimento.Certidao.PF
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Art;
    using Entities.Atendimento.Certidao.PF;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Atendimento.Certidao.PF;
    using Interfaces.Repository.Modules.Atendimento.Processo;
    using Interfaces.Repository.Modules.Processo.AutoInfracao;
    using Interfaces.Repository.Modules.SistemaLegado.Art;
    using Interfaces.Service.Modules.Atendimento.Certidao.PF;
    using Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Domain.Logic.Interfaces.Service.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;


    public partial class CertidaoPessoaFisicaService : BaseService<CertidaoPessoaFisica>, ICertidaoPessoaFisicaService
    {
        private readonly ICertidaoPessoaFisicaRepository repository;
        private readonly IProcessoAutoInfracaoRepository processoAIRepository;
        private readonly IProfissionalSistemaService profissionalSistemaService;
        private readonly IArtRepository artRepository;
        private readonly IArtSistemaLegadoRepository artLegadoRepository;
        private readonly IProcessoAtendimentoRepository processoAtendimentoRepository;
        private readonly IAnexoService anexoService;
        private readonly IEnviarEmail enviarEmail;
        private readonly IConfiguracaoSistemaService configuracaoSistemaService;
        private readonly IMensagemPadraoService mensagemPadraoService;

        public CertidaoPessoaFisicaService(ICertidaoPessoaFisicaRepository repository, IProfissionalSistemaService profissionalSistemaService, IProcessoAutoInfracaoRepository processoAiRepository,
            IArtRepository artRepository, IArtSistemaLegadoRepository artLegadoRepository, IProcessoAtendimentoRepository processoAtendimentoRepository, IAnexoService anexoService, IEnviarEmail enviarEmail, IConfiguracaoSistemaService configuracaoSistemaService, IMensagemPadraoService mensagemPadraoService) : base(repository)
        {
            this.repository = repository;
            this.profissionalSistemaService = profissionalSistemaService;
            processoAIRepository = processoAiRepository;
            this.artRepository = artRepository;
            this.artLegadoRepository = artLegadoRepository;
            this.processoAtendimentoRepository = processoAtendimentoRepository;
            this.anexoService = anexoService;
            this.enviarEmail = enviarEmail;
            this.configuracaoSistemaService = configuracaoSistemaService;
            this.mensagemPadraoService = mensagemPadraoService;
        }

        public CertidaoPessoaFisica Nova(CertidaoPessoaFisica certidaoPessoaFisica, UsuarioLogado usuarioLogado)
        {
            certidaoPessoaFisica = ValidarEConfigurarNovaCertidao(certidaoPessoaFisica, usuarioLogado);
            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            if (repository.Inserir(certidaoPessoaFisica))
                certidaoPessoaFisica.AdicionarMensagemDeSucesso("Certidão gerada com sucesso!");
            else
                certidaoPessoaFisica.AdicionarQuebraDeRegra("Não foi possível gerar a certidão!");
            return certidaoPessoaFisica;
        }

        public CertidaoPessoaFisica ValidarImpressaoCertidaoDeRegistroDesatualizada(string numero, UsuarioLogado usuarioLogado)
        {
            var certidaoRegistro = ObterPorNumero(numero);
            if (!certidaoRegistro.EhValido) return certidaoRegistro;

            if (!usuarioLogado.EhFuncionarioDoCrea)
                certidaoRegistro.AdicionarQuebraDeRegra("Esta impressão só é permitida para Funcionários do CREA-MS!");

            certidaoRegistro.VerificaSePermiteImpressaoCertidaoDeRegistroDesatualizada();
            return certidaoRegistro;
        }

        public DateTime ObterDataDeValidadeCertidao(ProfissionalSistema profissional)
        {
            if (profissional == null) return MinValue;

            var dataAnuidade = profissional.ObterDataValidadeAnuidadeProfissional();
            var datas = new List<DateTime> { dataAnuidade };

            if (profissional.RecuperacoesCreditoAtivasEmAberto.Any())
            {
                var dataRecuperacaoCredito = profissional.ObterMenorDataDeValidadeDaParcelaSemPagamentoDasRecuperacoesDeCreditosAtivas();
                datas.Add(dataRecuperacaoCredito);
            }

            if (profissional.PossuiTermoDeConfissaoEmPagamento()) 
            { 
                datas.Add(profissional.ObterMenorDataDeValidadeDaParcelaSemPagamentoTermoDeconfissaoAtivos());
            }

            var processosAutoInfracao = processoAIRepository.ObterProcessosComConfissaoDividaEmPagamentoPorInteressado(profissional.CpfCnpj);
            if (!processosAutoInfracao.Any()) return datas.Min();

            var dataProcesso = processosAutoInfracao.ToList().Select(x => x.ObterMenorDataDeValidadeDaParcelaSemPagamentoDaConfissaoDeDivida() ?? dataAnuidade).Min();
            datas.Add(dataProcesso);
            return datas.Min();
        }

        private CertidaoPessoaFisica EstadoValidoEmitirCertidao(CertidaoPessoaFisica certidaoPessoaFisica)
        {
            certidaoPessoaFisica = certidaoPessoaFisica ?? new CertidaoPessoaFisica();

            if (certidaoPessoaFisica.ProfissionalPessoaID <= 0)
            {
                certidaoPessoaFisica.AdicionarQuebraDeRegra("Informe o Profissional do Sistema!");
                return certidaoPessoaFisica;
            }

            if (certidaoPessoaFisica.TipoCertidaoPFValorID <= 0)
            {
                certidaoPessoaFisica.AdicionarQuebraDeRegra("Informe o Tipo da Certidão!");
                return certidaoPessoaFisica;
            }

            if (certidaoPessoaFisica.EhCat && !certidaoPessoaFisica.Cats.Any())
            {
                certidaoPessoaFisica.AdicionarQuebraDeRegra("Informe a(s) ART(s) que compõem a CAT!");
                return certidaoPessoaFisica;
            }

            return certidaoPessoaFisica;
        }
        private CertidaoPessoaFisica ObterValidarProfissionalSistema(CertidaoPessoaFisica certidaoPessoaFisica)
        {
            certidaoPessoaFisica.ProfissionalSistema = profissionalSistemaService.ObterProfissionalValidoParaEmissaoDeCertidao(certidaoPessoaFisica.ProfissionalPessoaID, certidaoPessoaFisica.TipoCertidaoPFValorID);
            if (certidaoPessoaFisica.ProfissionalSistema.EhValido) return certidaoPessoaFisica;


            certidaoPessoaFisica.AdicionarQuebrasDeRegra(certidaoPessoaFisica.ProfissionalSistema.ObterMensagens());
            return certidaoPessoaFisica;
        }
        private CertidaoPessoaFisica ObtemValidandoART(CertidaoPessoaFisica certidaoPessoaFisica)
        {

            var cats = certidaoPessoaFisica.Cats.ToList();
            certidaoPessoaFisica.Cats = new List<CertidaoAcervoTecnico>();

            foreach (var cat in cats)
            {
                if (cat.OrigemArtValorID == EOrigemArt.eCrea)
                    ObterEValidarArtECrea(certidaoPessoaFisica, cat.ArtID ?? 0);
                else
                    ObterEValidarArtLegado(certidaoPessoaFisica, cat.ArtID ?? 0);
            }

            return certidaoPessoaFisica;
        }
        private void ObterEValidarArtECrea(CertidaoPessoaFisica certidaoPessoaFisica, int artID)
        {
            var art = artRepository.ObterPorID(artID);
            if (art == null)
            {
                certidaoPessoaFisica.AdicionarQuebraDeRegra($"Não foi possível obter {(certidaoPessoaFisica.Cats.Count == 1 ? "a ART informada" : "uma ou mais ART's informadas")}!");
                return;
            }

            art.VerificaSePodeSerInclusaNaCAT(certidaoPessoaFisica.ProfissionalPessoaID);
            if (art.EhValido)
                certidaoPessoaFisica.Cats.Add(new CertidaoAcervoTecnico(art, null));
            else
                certidaoPessoaFisica.AdicionarQuebrasDeRegra(art.ObterMensagens());
        }
        private void ObterEValidarArtLegado(CertidaoPessoaFisica certidaoPessoaFisica, int artID)
        {
            var artLegado = artLegadoRepository.ObterPorID(artID);

            if (artLegado == null)
            {
                certidaoPessoaFisica.AdicionarQuebraDeRegra($"Não foi possível obter {(certidaoPessoaFisica.Cats.Count == 1 ? "a ART informada" : "uma ou mais ART's informadas")}!");
                return;
            }
            artLegado.VerificaSeEstaComSituacao(ESituacaoART.BAIXADA);

            if (artLegado.EhValido)
                certidaoPessoaFisica.Cats.Add(new CertidaoAcervoTecnico(artLegado));
            else
                certidaoPessoaFisica.AdicionarQuebrasDeRegra(artLegado.ObterMensagens());
        }
        private CertidaoPessoaFisica ValidarEConfigurarNovaCertidao(CertidaoPessoaFisica certidaoPessoaFisica, UsuarioLogado usuarioLogado)
        {
            certidaoPessoaFisica = EstadoValidoEmitirCertidao(certidaoPessoaFisica);
            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            certidaoPessoaFisica = ObterValidarProfissionalSistema(certidaoPessoaFisica);
            if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

            if (!certidaoPessoaFisica.EhCat)
            {
                certidaoPessoaFisica.ConfigurarParaEmissao(usuarioLogado.UsuarioID);
                certidaoPessoaFisica.DataValidade = ObterDataDeValidadeCertidao(certidaoPessoaFisica.ProfissionalSistema);
            }
            else
            {
                certidaoPessoaFisica = ObtemValidandoART(certidaoPessoaFisica);
                if (!certidaoPessoaFisica.EhValido) return certidaoPessoaFisica;

                certidaoPessoaFisica.ConfigurarParaEmissaoDeCAT(usuarioLogado.UsuarioID);
            }

            certidaoPessoaFisica.EstadoValido();
            return certidaoPessoaFisica;
        }
        public CertidaoPessoaFisica ValidarImpressaoCertidaoDeRegistro(string numero, UsuarioLogado usuarioLogado)
        {
            var certidaoRegistro = ObterPorNumero(numero);
            if (!certidaoRegistro.EhValido) return certidaoRegistro;

            certidaoRegistro.VerificaSePermiteImpressaoCertidaoDeRegistro();
            if (!certidaoRegistro.EhValido) return certidaoRegistro;

            var certidaoContraprova = new CertidaoPessoaFisica { ProfissionalPessoaID = certidaoRegistro.ProfissionalPessoaID, TipoCertidaoPFValorID = certidaoRegistro.TipoCertidaoPFValorID };
            certidaoContraprova = ValidarEConfigurarNovaCertidao(certidaoContraprova, usuarioLogado);
            if (certidaoContraprova.EhValido && certidaoRegistro.PermiteImpressaoPorContraProva(certidaoContraprova)) return certidaoRegistro;

            certidaoRegistro.InformarContraProva(certidaoContraprova, usuarioLogado.UsuarioID);
            if (!certidaoRegistro.ValidarDesatualizacao()) return certidaoRegistro;

            repository.Atualizar(certidaoRegistro);
            certidaoRegistro.AdicionarQuebraDeRegra($"A certidão { certidaoRegistro.CertidaoPessoaFisicaIDNumero} está desatualizada. Uma nova certidão deve ser gerada!");
            return certidaoRegistro;
        }
        private CertidaoPessoaFisica ObterPorNumero(string numero)
        {
            var certidaoPF = repository.ObterPorNumero(new Guid(numero));
            if (certidaoPF != null) return certidaoPF;

            certidaoPF = new CertidaoPessoaFisica();
            certidaoPF.AdicionarQuebraDeRegra("Não foi possível obter a Certidão PF!");
            return certidaoPF;
        }

        public CertidaoPessoaFisica ObterPorID(int certidaoPessoaFisicaID)
        {
            var certidaoPessoaFisica = repository.ObterPorID(certidaoPessoaFisicaID);
            
            if (certidaoPessoaFisica != null) return certidaoPessoaFisica;
            
            certidaoPessoaFisica = new CertidaoPessoaFisica();
            certidaoPessoaFisica.AdicionarQuebraDeRegra("Registro de Atestado não encontrado!");
            return certidaoPessoaFisica;
        }


        protected string ObterLinkEmailParaAcessarCat(int id)
        {

            var configuracaoSistema = configuracaoSistemaService.ObterConfiguracaoAtiva();

            return $"{configuracaoSistema?.EnderecoDaAplicacao}/CertidaoPF?certidaoPessoaFisicaID={id}";
        }
    }
}