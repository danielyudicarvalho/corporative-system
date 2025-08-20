namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Administracao;
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Application.ViewModel.Processo.Administrativo.Documento;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Logic.Cadastro;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class FichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly IFichaVisitaRepository _repository;
        private readonly PessoaAreaBusiness _pessoaAreaBusiness;
        private readonly AnexoBusiness _anexoBusiness;

        public FichaVisitaBusiness()
        {
            _repository = new FichaVisitaRepository();
            _pessoaAreaBusiness = new PessoaAreaBusiness();
            _anexoBusiness = new AnexoBusiness();
        }

        public FichaVisita Obter(int id)
        {
            return _repository.ObterPorID(id);
        }

        public FichaVisita ObterFichaPorNumeroFichaVisitaMobile(string numeroFichaVisitaMobile)
        {
            return _repository.ObterFichaPorNumeroFichaVisitaMobile(numeroFichaVisitaMobile);
        }

        public AtualizarSituacaoFichaVisitaViewModel ObterParaAtualizarSituacaoParaPendenteOuAguardandoAssinatura(int fichaVisitaID)
        {
            var viewModel = new AtualizarSituacaoFichaVisitaViewModel();

            var fichaVisita = _repository.ObterPorID(fichaVisitaID);
            if (fichaVisita?.ProcessoAdministrativo == null || fichaVisita.SituacaoValorID != ESituacaoFichaVisita.AGUARDANDO_DECISÃO_DA_CÂMARA) return viewModel;

            viewModel.DocumentosProcessoAdm = Mapper.Map<List<ProcessoAdmDocumentoViewModel>>(fichaVisita.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO));
            return viewModel;
        }

        public List<ProcessoAdmDocumentoViewModel> ObterDocumentosAtivosDoProcessoAdmDaFichaDeVisita(int fichaVisitaID)
        {
            var fichaVisita = _repository.ObterPorID(fichaVisitaID);
            if (fichaVisita?.ProcessoAdministrativo == null) return new List<ProcessoAdmDocumentoViewModel>();

            var documentos = fichaVisita.ProcessoAdministrativo.DocumentosComSituacao(ESituacaoProcessoAdmDocumento.ATIVO).ToList();
            documentos.Where(doc => doc.EhAnexo).ToList().ForEach(documento => documento.Anexo = _anexoBusiness.Obter(documento.SumarioAnexo.ArquivoID));

            return Mapper.Map<List<ProcessoAdmDocumentoViewModel>>(documentos);
        }

        public IQueryable<FichaVisita> ObterFichasDeVisitaConcluidasQuePodemGerarComunicado(int? fiscalPessoaID)
        {
            return _repository.ObterFichasDeVisitaConcluidasQuePodemGerarComunicado(fiscalPessoaID);
        }

        public bool PodeEditar(int id)
        {
            Entidade = Obter(id);
            var podeEditar = PodeEditar();

            if (podeEditar)
            {
                var irregularidadeFiscalizadaBusiness = new IrregularidadeFiscalizadaBusiness();
                var informouTextoPadrao = false;
                Entidade.Responsaveis.ToList().ForEach(responsavel => responsavel.Atividades.ToList().ForEach(atividade => atividade.IrregularidadesFiscalizadas.ToList().ForEach(irregularidade =>
                {
                    if (!irregularidade.IrregularidadeFiscalizada.MensagemPadraoID.HasValue) return;

                    informouTextoPadrao = true;
                    irregularidade.ObservacaoAutoInfracao = irregularidadeFiscalizadaBusiness.ObterTextoPadraoPorAtividadeResponsavelFichaVisita(irregularidade.AtividadeResponsavelFichaVisitaID, irregularidade.IrregularidadeFiscalizadaID);
                })));

                if (informouTextoPadrao) _repository.Atualizar(Entidade);
            }

            return podeEditar;
        }

        public void NovaFicha()
        {
            Entidade = new FichaVisita { UsuarioCadastroID = UsuarioLogado.UsuarioID, DataCadastro = Now, SituacaoValorID = ESituacaoFichaVisita.PENDENTE };

            Inserir();
        }

        public void NovaFichaPorART(int artID)
        {
            var art = new ArtRepository().ObterPorID(artID);
            if (art == null)
            {
                AdicionarQuebraDeRegra("Art não encontrada!");
                return;
            }

            art.VerificaSePodeGerarNovaFichaVisita();
            if (!art.EhValido)
            {
                AdicionarQuebrasDeRegra(art.ObterMensagens());
                return;
            }

            Entidade = new FichaVisita(art, UsuarioLogado.UsuarioID);
            Inserir();
        }

        public void CopiarFicha(int fichaVisitaID)
        {
            var ficha = Obter(fichaVisitaID);
            if (ficha == null)
            {
                AdicionarQuebraDeRegra("Ficha de visita não encontrada!");
                return;
            }

            if (ficha.FichaEstaPendente)
            {
                AdicionarQuebraDeRegra("Ficha ainda está Pendente!");
                return;
            }

            Entidade = ficha.Clone();
            Entidade.SituacaoValorID = ESituacaoFichaVisita.PENDENTE;
            Entidade.DataCadastro = Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.TelefonesContratante.ToList().ForEach(telefoneContratante => telefoneContratante.AtribuirSituacaoUsuarioDataCadastro(Entidade.UsuarioCadastroID));
            Entidade.TelefonesProprietario.ToList().ForEach(telefoneProprietario => telefoneProprietario.AtribuirSituacaoUsuarioDataCadastro(Entidade.UsuarioCadastroID));

            foreach (var resp in Entidade.Responsaveis)
            {
                resp.UsuarioCadastroID = Entidade.UsuarioCadastroID;
                resp.DataCadastro = Now;
            }

            Inserir();
        }

        public void AtualizarFichaVisita()
        {
            if (Entidade == null || Entidade.FichaVisitaID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Ficha de Visita!");
                return;
            }

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Ficha de visita atualizada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível atualizar a ficha de visita!");
        }

        public void Arquivar()
        {
            if (Entidade == null || Entidade.FichaVisitaID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Ficha de Visita!");
                return;
            }

            var fichaVisita = Obter(Entidade.FichaVisitaID);
            if (fichaVisita == null)
            {
                AdicionarQuebraDeRegra("Ficha de Visita não encontrada!");
                return;
            }

            fichaVisita.VerificaSePodeArquivar();
            if (!fichaVisita.EhValido)
            {
                AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                return;
            }

            if (!Entidade.MotivoFiscalizacaoArquivamentoID.HasValue)
                AdicionarQuebraDeRegra("Informe o Tipo da Justificativa!");

            if (string.IsNullOrWhiteSpace(Entidade.JustificativaArquivamento))
                AdicionarQuebraDeRegra("Informe a Justificativa!");

            if (!EhValido) return;

            fichaVisita.Arquivar(Entidade, UsuarioLogado.UsuarioID);
            if (!fichaVisita.EhValido)
            {
                AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
                return;
            }

            if (_repository.Atualizar(fichaVisita))
                AdicionarMensagemDeSucesso("Ficha de vista arquivada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível arquivar a ficha de vista!");
        }

        public void SalvarFiscal(int fichaVisitaID, int? fiscalPessoaID)
        {
            if (!PodeEditar(fichaVisitaID) || Entidade.FiscalPessoaID == fiscalPessoaID) return;

            if (Entidade.FichaEhMobile() && Entidade.FiscalPessoaID != fiscalPessoaID)
            {
                AdicionarQuebraDeRegra("Não é permitido alterar o Agente Fiscal para Fichas de origem Mobile!");
                return;
            }

            if (fiscalPessoaID.HasValue)
            {
                var pessoasArea = _pessoaAreaBusiness.ObterPorPessoa(fiscalPessoaID.Value);
                if (pessoasArea == null || !pessoasArea.Any(x => x.CargoID == (int)ECargo.AGENTE_FISCAL))
                {
                    AdicionarQuebraDeRegra("Pessoa informada não possui o cargo de " + ECargo.AGENTE_FISCAL.Descricao() + "!");
                    return;
                }
            }

            Entidade.FiscalPessoaID = fiscalPessoaID;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Fiscal salvo com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível salvar o fiscal!");
        }

        public void VerificaSePodeGerarComunicado(int fichaVisitaID)
        {
            var fichaVisita = _repository.ObterPorID(fichaVisitaID);
            fichaVisita.VerificaSePodeGerarComunicado();

            if (fichaVisita.EhValido) return;

            AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
        }

        public void VerificaSePodeGerarAutoDeInfracao(int fichaVisitaID)
        {
            var fichaVisita = _repository.ObterPorID(fichaVisitaID);
            fichaVisita.VerificaSePodeGerarAutoInfracao();

            if (fichaVisita.EhValido) return;

            AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());
        }

        public bool ValidaVincularFichaVisitaEmUmApontamentoDenuncia(int id)
        {
            var ficha = _repository.Obter(x => x.FichaVisitaID == id);
            if (ficha == null)
            {
                AdicionarQuebraDeRegra("Ficha de Visita não encontrada!");
                return EhValido;
            }

            if (!new[] { ESituacaoFichaVisita.ARQUIVADO, ESituacaoFichaVisita.CONCLUÍDA }.Contains(ficha.SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"Ficha de visita não pode ser vinculada, pois a situação da ficha não é igual a {ESituacaoFichaVisita.ARQUIVADO.Descricao()} ou {ESituacaoFichaVisita.CONCLUÍDA.Descricao()}!");
                return EhValido;
            }

            return EhValido;
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        private bool PodeEditar()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Ficha de visita não encontrada!");
                return false;
            }

            if (!Entidade.FichaEstaPendente)
            {
                AdicionarQuebraDeRegra("Essa Ficha de Visita não pode ser editada, pois não está pendente!");
                return false;
            }

            return EhValido;
        }
        private void Inserir()
        {
            Entidade.AdicionarSituacao(Entidade.SituacaoValorID, UsuarioLogado.UsuarioID);
            if (!Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            if (_repository.Inserir(Entidade))
                AdicionarMensagemDeSucesso("Nova ficha de visita cadastrada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível cadastrar a ficha de visita!");
        }
    }
}