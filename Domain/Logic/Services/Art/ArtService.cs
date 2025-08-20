namespace Domain.Logic.Services.Art
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Financeiro;
    using Entities.Art;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Art;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Service.Modules.Art;
    using System.Collections.Generic;
    using static System.DateTime;

    public class ArtService : BaseService<Art>, IArtService
    {
        private readonly IArtRepository repository;
        private readonly ICriterioCobrancaRepository criterioCobrancaRepository;
        private readonly IProfissionalSistemaRepository profissionalSistemaRepository;
        private readonly IPessoaJuridicaRepository pessoaJuridicaRepository;

        public ArtService(IArtRepository repository, ICriterioCobrancaRepository criterioCobrancaRepository, IProfissionalSistemaRepository profissionalSistemaRepository, IPessoaJuridicaRepository pessoaJuridicaRepository) : base(repository)
        {
            this.repository = repository;
            this.criterioCobrancaRepository = criterioCobrancaRepository;
            this.profissionalSistemaRepository = profissionalSistemaRepository;
            this.pessoaJuridicaRepository = pessoaJuridicaRepository;
        }

        public Art ObterPorNumeroEProfissionalID(string numero, int profissionalID)
        {
            return repository.Obter(x => x.Numero == numero && x.ProfissionalID == profissionalID);
        }

        public Art ObterPorNumeroECpfProfissional(string numero, string cpf)
        {
            cpf = cpf.RemoveMascara();
            return repository.Obter(x => x.Numero == numero && x.Profissional.CpfCnpj == cpf);
        }

        public Art ObterPorNumero(string numero)
        {
            return repository.Obter(x => x.Numero == numero);
        }

        public Art Obter(int artID)
        {
            return ObterPorID(artID);
        }

        public Art Cancelar(Art art, UsuarioLogado usuarioLogado)
        {
            var artBanco = ObterPorID(art.ArtID);
            if (!artBanco.EhValido) return artBanco;

            PodeCancelarArt(artBanco, art.MotivoCancelamentoValorID);
            if (!artBanco.EhValido) return artBanco;

            artBanco.Cancelar(usuarioLogado.UsuarioID, art.MotivoCancelamentoValorID ?? 0);
            if (!artBanco.EhValido) return artBanco;

            if (repository.Atualizar(artBanco))
                artBanco.AdicionarMensagemDeSucesso($"A ART {artBanco.Numero} foi cancelada com sucesso!");
            else
                artBanco.AdicionarQuebraDeRegra($"Não foi possível cancelar a ART {artBanco.Numero}!");

            return artBanco;
        }

        public Art ConfigurarFaixaArt(Art art)
        {
            //var tipoCriterioCobranca = new TipoCriterioCobranca().ObterTipoCriterioCobracaART(art.TipoArtValorID, art.TipoParticipacaoTecnicaValorID ?? 0);
            //Somente obter este critério, pois nele contém as 3 faixas necessárias para realizar a obtenção da faixa
            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(ETipoCriterioCobranca.ART_Obra_ou_Serviço, (art.DataConclusao ?? Today).Year);
            if (criterioCobranca == null)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o critério para configurar a faixa!");
                return art;
            }

            var valorContrato = art.ObterValorContrato();
            if (art.TipoArtValorID != ETipoArt.CARGO__FUNÇÃO && valorContrato <= 0)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o valor do contrato!");
                return art;
            }

            var valor = criterioCobranca.ObterValorPelaFaixa(valorContrato);
            art.FaixaContrato = criterioCobranca.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(valor);
            art.FaixaCriterioCobrancaID = criterioCobranca.ObterFaixaCriterioCobrancaIDArtPeloValor(valorContrato);

            if (!art.FaixaCriterioCobrancaID.HasValue || art.FaixaContrato <= 0)
                art.AdicionarQuebraDeRegra("Não foi possível configurar a faixa!");

            return art;
        }

        public Art ConfigurarFaixaPagamentoArt(Art art, int criterioCobrancaID, decimal valor)
        {
            if (art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL) return art;

            if (art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
            {
                art.FaixaPagamento = 1;
                return art;
            }

            var criterioCobranca = criterioCobrancaRepository.ObterPorID(criterioCobrancaID);
            if (criterioCobranca == null)
            {
                art.AdicionarQuebraDeRegra("Não foi possível obter o critério para configurar a faixa de pagamento!");
                return art;
            }

            art.FaixaPagamento = criterioCobranca.ObterPosicaoFaixaCriterioCobrancaIDArtPeloValor(valor);

            if (art.FaixaPagamento <= 0) art.AdicionarQuebraDeRegra("Não foi possível configurar a faixa de pagamento!");

            return art;
        }

        public Art Excluir(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID);
            if (!art.EhValido) return art;

            art.Excluir(usuarioLogado);
            if (!art.EhValido) return art;

            if (repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso($"ART Id.{art.ArtID} excluída com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível excluir a ART Id.{art.ArtID}!");

            return art;
        }

        public Art ValidarImpressaoArt(int artID, UsuarioLogado usuarioLogado, IList<int> contratantes = null)
        {
            var art = ObterPorID(artID);

            if (!art.EhValido) return art;

            art.VerificaSePodeImprimirDocumentos(usuarioLogado);
            art.VerificaSeContratantePertenceArt(contratantes);

            return art;
        }

        public Art ValidarImpressaoBoleto(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID);

            if (!art.EhValido) return art;

            art.VerificaSeUsuarioPodeVisualizarArt(usuarioLogado);
            art.VerificaSePodeImprimirBoleto();

            return art;
        }

        public List<Art> ObterArtsCargoFuncaoInclusaoResponsavelTecnico(int pessoaJuridicaID, int profissionalID, EServicoPessoaJuridica? servicoID = null, string numero = null)
        {
            var arts = new List<Art>();
            if (profissionalID == 0 || pessoaJuridicaID == 0)
                return arts;

            var dataLimite = Now;
            dataLimite = dataLimite.AddMonths(-6);
            var pessoaJuridica = pessoaJuridicaRepository.ObterPorID(pessoaJuridicaID);
            var profissionalSistema = profissionalSistemaRepository.ObterPorID(profissionalID);

            if (profissionalSistema == null || pessoaJuridica == null) return arts;

            foreach (var art in repository.ObterTodasCargoFuncaoPagas(pessoaJuridica.CpfCnpj, profissionalSistema.CpfCnpj, numero))
            {
                art.SituacaoValorID = ESituacaoART.ATIVA;

                if (art.DataConclusao < dataLimite && servicoID != EServicoPessoaJuridica.Regularização)
                {
                    art.SituacaoValorID = ESituacaoART.PENDENTE;
                    art.AdicionarMensagem($"A data {art.DataConclusao.DateToStr()} da ART N° {art.Numero} é inferior á o período mínimo de 6 meses, informe uma ART com a data maior ou igual á {dataLimite.ToShortDateString()}!", ETipoMensagem.AVISO);
                }

                arts.Add(art);
            }

            return arts;
        }

        public Art BaixarPorSaldoVencidoRA(int artID, UsuarioLogado usuarioLogado)
        {
            var art = ObterPorID(artID);
            if (!art.EhValido) return art;

            art.BaixarPorSaldoVencidoRA(usuarioLogado.UsuarioID);
            if (!art.EhValido) return art;

            if (_repository.Atualizar(art))
                art.AdicionarMensagemDeSucesso($"ART nº {art.Numero} baixada com sucesso!");
            else
                art.AdicionarQuebraDeRegra($"Não foi possível baixar a ART nº {art.Numero}!");

            return art;
        }

        private void PodeCancelarArt(Art art, EMotivosCancelamentoART? motivoCancelamentoValorID)
        {
            if (!art.PermiteCancelamento())
            {
                art.EhValido = false;
                art.AdicionarMensagem($"A ART {art.Numero} não pode ser cancelada pois está com a situação {art.SituacaoValorID.Descricao()}!", ETipoMensagem.INFORMATIVO);
                return;
            }

            if (motivoCancelamentoValorID.HasValue) return;

            art.EhValido = false;
            art.AdicionarMensagem("Para realizar o cancelamento é obrigatório informar o motivo!", ETipoMensagem.INFORMATIVO);
        }
        private Art ObterPorID(int artID)
        {
            var art = repository.ObterPorID(artID);
            if (art != null) return art;

            art = new Art();
            art.AdicionarQuebraDeRegra("Não foi possível localizar a art!");
            return art;
        }
    }
}