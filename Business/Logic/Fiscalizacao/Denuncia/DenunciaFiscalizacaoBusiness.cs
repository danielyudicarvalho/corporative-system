namespace Business.Logic.Fiscalizacao.Denuncia
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Fiscalizacao.Denuncia;
    using FichaVisita;
    using Logic.Cadastro;
    using Repository.Logic.Modules.Fiscalizacao.Denuncia;
    using Repository.Logic.Modules.IFiscalizacao.Denuncia;
    using System;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public class DenunciaFiscalizacaoBusiness : BaseBusiness<DenunciaFiscalizacao>
    {
        private readonly IDenunciaFiscalizacaoRepository repository;
        private readonly HistoricoDenunciaFiscalizacaoBusiness historicoDenunciaFiscalizacaoBusiness;
        private readonly ProtocoloBusiness protocoloBussines;
        private readonly MensagemPadraoBusiness mensagemPadraoBusiness;
        private readonly ApontamentoDenunciaFiscalizacaoBusiness apontamentoDenunciaFiscalizacaoBusiness;
        private readonly FichaVisitaBusiness fichaVisitaBusiness;

        public ApontarDenunciaFiscalizacao ApontarDenunciaFiscalizacao { get; set; }

        public DenunciaFiscalizacaoBusiness()
        {
            repository = new DenunciaFiscalizacaoRepository();
            historicoDenunciaFiscalizacaoBusiness = new HistoricoDenunciaFiscalizacaoBusiness();
            protocoloBussines = new ProtocoloBusiness();
            mensagemPadraoBusiness = new MensagemPadraoBusiness();
            apontamentoDenunciaFiscalizacaoBusiness = new ApontamentoDenunciaFiscalizacaoBusiness();
            fichaVisitaBusiness = new FichaVisitaBusiness();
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

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.DenunciaFiscalizacaoID == id);
        }

        public void ObterVisualizar(int id)
        {
            Entidade =
                repository.Obter(
                    x =>
                        x.DenunciaFiscalizacaoID == id &&
                        (UsuarioLogado.EhFuncionarioDoCrea || x.UsuarioCadastroID == UsuarioLogado.UsuarioID));

        }


        public bool PodeAnalisarDenuncia(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Denúncia não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.SituacaoValorID != ESituacaoDenuncia.AGUARDANDO_APROVAÇÃO)
            {
                AdicionarMensagem($"Denúncia não pode ser analisada, pois a situação não é igual a {ESituacaoDenuncia.AGUARDANDO_APROVAÇÃO.Descricao()}!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        private bool ValidaAnalisarDenuncia(DenunciaFiscalizacao denuncia)
        {
            if (denuncia == null)
            {
                AdicionarMensagem("Informe a análise!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!denuncia.ValidaAnalisarDenuncia())
                AdicionarQuebrasDeRegra(denuncia.ObterMensagens());

            return EhValido;
        }

        public void AnalisarDenuncia(string enderecoDaAplicacao)
        {
            var objTela = Entidade;

            if (!PodeAnalisarDenuncia(objTela.DenunciaFiscalizacaoID))
                return;

            if (!ValidaAnalisarDenuncia(objTela))
                return;

            Entidade.Deferiu = objTela.Deferiu.Value;
            Entidade.SituacaoValorID = ESituacaoDenuncia.AGUARDANDO_DISTRIBUIÇÃO;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            if (!Entidade.Deferiu.Value)
            {
                Entidade.DataDeferimentoIndeferimento = Entidade.DataAtualizacao;
                Entidade.JustificativaIndeferimento = objTela.JustificativaIndeferimento;
                Entidade.MotivoFiscalizacaoIndeferimentoID = objTela.MotivoFiscalizacaoIndeferimentoID;
                Entidade.SituacaoValorID = ESituacaoDenuncia.ARQUIVADO;
            }

            var historico = historicoDenunciaFiscalizacaoBusiness.MontarAnaliseDenuncia(Entidade);
            Entidade.Historico.Add(historico);

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
            {
                AdicionarMensagem("Denúncia analisada com sucesso!", ETipoMensagem.SUCESSO);

                if (!string.IsNullOrEmpty(Entidade.EmailDenunciante))
                {
                    var link = $"{enderecoDaAplicacao}/ConsultaPublica/DenunciaFiscalizacaoDetalhada";

                    EnviarEmail(Entidade.EmailDenunciante, ETipoMensagemPadrao.Email_Denúncia_AnalisarDenúncia, mensagemPadraoBusiness, new object[] { Entidade.Protocolo.ProtocoloFormatado, link });
                }
            }
            else
                AdicionarMensagem("Não foi possível analisar denúncia!", ETipoMensagem.ERRO);
        }

        public void Inserir(string nomeBanco, AnexoBusiness anexoBusiness, string ip)
        {

            Entidade.CPFDenunciante = Entidade.CPFDenunciante.RemoveMascara();

            if (!Entidade.EstadoValido())
            {
                AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
                return;
            }

            using (TransactionScope ts = new TransactionScope())
            {
                protocoloBussines.GerarProtocolo(ETipoProtocolo.Denûncia);
                if (!protocoloBussines.EhValido)
                {
                    AdicionarQuebrasDeRegra(protocoloBussines.ObterMensagens());
                    ts.Dispose();
                    return;
                }

                //Atribui usuário do sistema, quando o mesmo for externo
                if (UsuarioLogado == null || UsuarioLogado.UsuarioID == 0)
                {
                    UsuarioLogado = new UsuarioLogado
                    {
                        Nome = "CREA-MS",
                        UsuarioID = UsuarioSistemaID
                    };
                }
                //Somente atribuir caso usuário logado seja um profissional do sistema
                else if (UsuarioLogado.EhProfissionalSistema)
                {
                    Entidade.NomeDenunciante = UsuarioLogado.Nome;
                    Entidade.CPFDenunciante = UsuarioLogado.CPF;
                    Entidade.EmailDenunciante = UsuarioLogado.Email;
                }

                Entidade.Nova(ip,protocoloBussines.Entidade.ProtocoloID, UsuarioLogado.UsuarioID);

                if(Entidade.EhValido)
                    EhValido = repository.Inserir(Entidade);
                else
                    AdicionarQuebrasDeRegra(Entidade.ObterMensagens());

                if (EhValido)
                {
                    anexoBusiness.UsuarioLogado = UsuarioLogado;
                    anexoBusiness.Inserir(Entidade.Anexos, nomeBanco, typeof(DenunciaFiscalizacao).FullName, Entidade.DenunciaFiscalizacaoID);

                    if (!anexoBusiness.EhValido)
                        AdicionarQuebrasDeRegra(anexoBusiness.ObterMensagens());
                }

                if (EhValido && !string.IsNullOrWhiteSpace(Entidade.EmailDenunciante))
                    EnviarEmail(Entidade.EmailDenunciante, ETipoMensagemPadrao.Email_Denúncia_Fiscalização, mensagemPadraoBusiness, new object[] { protocoloBussines.Entidade.ProtocoloFormatado });

                if (EhValido)
                {
                    ts.Complete();
                    Entidade.Protocolo = protocoloBussines.Entidade;
                }
            }

            if (EhValido)
                AdicionarMensagem($"Denúncia cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível cadastrar a denúncia!", ETipoMensagem.ERRO);
        }

        public bool PodeDistribuir(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Denúncia não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!new[] { ESituacaoDenuncia.AGUARDANDO_DISTRIBUIÇÃO, ESituacaoDenuncia.EM_ANDAMENTO }.Contains(Entidade.SituacaoValorID))
            {
                AdicionarMensagem($"Denúncia não pode ser distribuída, pois a situação não é igual a {ESituacaoDenuncia.AGUARDANDO_APROVAÇÃO.Descricao()} e {ESituacaoDenuncia.EM_ANDAMENTO.Descricao()}!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void Distribuir()
        {
            DenunciaFiscalizacao denuncia = Entidade;

            if (!PodeDistribuir(Entidade.DenunciaFiscalizacaoID))
                return;

            if (!ValidarDistribuir(denuncia))
                return;

            if (Entidade.FiscalPessoaID == denuncia.FiscalPessoaID)
            {
                AdicionarMensagem("Não é possível realizar a distribuição, pois o fiscal informado é o fiscal atual da denúncia!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var historico = historicoDenunciaFiscalizacaoBusiness.MontarHistoricoDistribuirDenuncia(Entidade, denuncia.FiscalPessoaID.Value, UsuarioLogado.UsuarioID);
            Entidade.Historico.Add(historico);
            Entidade.FiscalPessoaID = denuncia.FiscalPessoaID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;

            if (Entidade.SituacaoValorID == ESituacaoDenuncia.AGUARDANDO_DISTRIBUIÇÃO)
                Entidade.SituacaoValorID = ESituacaoDenuncia.EM_ANDAMENTO;

            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Distribuição realizada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível realizar a distribuição!", ETipoMensagem.ERRO);
        }

        private bool ValidarDistribuir(DenunciaFiscalizacao denuncia)
        {
            if (denuncia == null)
            {
                AdicionarMensagem("Informe a denúncia!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!denuncia.FiscalPessoaID.HasValue)
            {
                AdicionarMensagem("Informe o Fiscal!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (denuncia.Fiscal != null && !denuncia.Fiscal.EhAgenteFiscalDaFiscalizacao)
            {
                AdicionarMensagem($"O funcionário {denuncia.Fiscal.Nome} não pode ser selecionado, pois não é um {ECargo.AGENTE_FISCAL.Descricao()}!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public bool PodeApontar(int id)
        {
            Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Denúncia não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.SituacaoValorID != ESituacaoDenuncia.EM_ANDAMENTO)
            {
                AdicionarMensagem($"Denúncia({Entidade.Protocolo.ProtocoloFormatado}) não pode ser apontada, pois a situação não é igual a {ESituacaoDenuncia.EM_ANDAMENTO.Descricao()}!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (UsuarioLogado == null)
            {
                AdicionarMensagem("Informe o usuário logado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.FiscalPessoaID != UsuarioLogado.PessoaID)
            {
                AdicionarMensagem($"Você não tem permissão para apontar essa denúncia ({Entidade.Protocolo.ProtocoloFormatado}), pois não foi distribuído para você!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        private bool ValidarApontar()
        {
            if (ApontarDenunciaFiscalizacao == null)
            {
                AdicionarMensagem("Informe o apontamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!PodeApontar(ApontarDenunciaFiscalizacao.DenunciaFiscalizacaoID))
                return EhValido;

            if (ApontarDenunciaFiscalizacao.DataOcorrencia == null || ApontarDenunciaFiscalizacao.DataOcorrencia == new DateTime())
            {
                AdicionarMensagem("Informe a data da ocorrência!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ApontarDenunciaFiscalizacao.DataOcorrencia.Value > Today)
            {
                AdicionarMensagem("Data da ocorrência não pode ser uma data futura!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ApontarDenunciaFiscalizacao.DataOcorrencia.Value < Entidade.DataCadastro.Date)
            {
                AdicionarMensagem($"Data da ocorrência não pode ser anterior a data de cadastro {Entidade.DataCadastro.ToShortDateString()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ApontarDenunciaFiscalizacao.SituacaoValorID == null)
            {
                AdicionarMensagem("Informe a situação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (ApontarDenunciaFiscalizacao.SituacaoValorID == ESituacaoApontarDenunciaFiscalizacao.FINALIZADO)
            {
                if (ApontarDenunciaFiscalizacao.RealizouFiscalizacao == null)
                {
                    AdicionarMensagem("Informe se realizou fiscalização no local!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                if (ApontarDenunciaFiscalizacao.RealizouFiscalizacao == EBoleano.SIM)
                {
                    if (ApontarDenunciaFiscalizacao.FichaVisitaID == null || ApontarDenunciaFiscalizacao.FichaVisitaID == 0)
                    {
                        AdicionarMensagem("Informe o Nº da ficha de visita!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return EhValido = false;
                    }

                    // TODO: usar um metodo comum com o da ficha... da funcionalidade criar ficha copiando de outra fv
                    if (!fichaVisitaBusiness.ValidaVincularFichaVisitaEmUmApontamentoDenuncia(ApontarDenunciaFiscalizacao.FichaVisitaID.Value))
                    {
                        AdicionarMensagens(fichaVisitaBusiness.ObterMensagens());
                        return EhValido = false;
                    }
                }
            }

            if (string.IsNullOrEmpty(ApontarDenunciaFiscalizacao.Descricao))
            {
                AdicionarMensagem("Informe o descritivo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void Apontar()
        {
            if (!ValidarApontar())
                return;

            Entidade.SituacaoValorID = (ESituacaoDenuncia)ApontarDenunciaFiscalizacao.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;

            var historico = historicoDenunciaFiscalizacaoBusiness.MontarApontar(ApontarDenunciaFiscalizacao,
                                                                                Entidade.DataAtualizacao.Value,
                                                                                Entidade.UsuarioAtualizacaoID.Value,
                                                                                UsuarioLogado.PessoaID);
            Entidade.Historico.Add(historico);

            var apontamento = apontamentoDenunciaFiscalizacaoBusiness.Montar(ApontarDenunciaFiscalizacao,
                                                                             Entidade.DataAtualizacao.Value,
                                                                             Entidade.UsuarioAtualizacaoID.Value);
            Entidade.Apontamentos.Add(apontamento);

            EhValido = repository.Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Apontamento realizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível realizar o apontamento!", ETipoMensagem.ERRO);
        }
    }
}