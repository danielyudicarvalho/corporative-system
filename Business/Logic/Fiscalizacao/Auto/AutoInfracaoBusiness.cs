namespace Business.Logic.Fiscalizacao.Auto
{
    using Administracao.Notificacao;
    using Architecture;
    using Commons.Util;
    using Comunicado;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using Domain.Logic.Entities.Poco;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using Financeiro;
    using IFiscalizacao;
    using Logic.Cadastro;
    using Logic.Cadastro.PessoaSimplificada;
    using Repository.Logic.Modules.Fiscalizacao.Auto;
    using Repository.Logic.Modules.IFiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class AutoInfracaoBusiness : BaseBusiness<AutoInfracao>, IAutoInfracaoRelatorioBusiness
    {
        private readonly IAutoInfracaoRepository _repository;
        private readonly AnexoBusiness _anexoBusiness;
        private readonly ComunicadoFiscalizacaoBusiness _comunicadoFiscalizacaoBusiness;
        private readonly HistoricoAutoInfracaoBusiness _historicoBusiness;
        private readonly MensagemPadraoBusiness _mensagemPadraoBusiness;
        private readonly NotificacaoBusiness _notificacaoBusiness;
        private readonly ProtocoloBusiness _protocoloBussines;
        private readonly TituloPessoaFisicaBusiness _tituloPessoaFisicaBusiness;
        private readonly TituloPessoaJuridicaBusiness _tituloPessoaJuridicaBusiness;
        private readonly EnderecoFiscalizacaoBusiness _enderecoFiscalizacaoBusiness;
        private readonly RestricaoBusiness _restricaoBusiness;
        private readonly PessoaSimplificadaBusiness _pessoaSimplificadaBusiness;

        public AutoInfracaoRelatorio EntidadeRelatorio { get; set; }
        public string UrlRelatorio => "Fiscalizacao/Auto/AutoInfracao";

        public AutoInfracaoBusiness()
        {
            _pessoaSimplificadaBusiness = new PessoaSimplificadaBusiness();
            _repository = new AutoInfracaoRepository();
            _anexoBusiness = new AnexoBusiness();
            _comunicadoFiscalizacaoBusiness = new ComunicadoFiscalizacaoBusiness();
            _mensagemPadraoBusiness = new MensagemPadraoBusiness();
            _protocoloBussines = new ProtocoloBusiness();
            _notificacaoBusiness = new NotificacaoBusiness();
            _historicoBusiness = new HistoricoAutoInfracaoBusiness();
            _tituloPessoaFisicaBusiness = new TituloPessoaFisicaBusiness();
            _tituloPessoaJuridicaBusiness = new TituloPessoaJuridicaBusiness();
            _enderecoFiscalizacaoBusiness = new EnderecoFiscalizacaoBusiness();
            _restricaoBusiness = new RestricaoBusiness();
        }

        public AutoInfracao Obter(int id)
        {
            return _repository.Obter(x => x.AutoInfracaoID == id);
        }

        public AutoInfracao ObterPorNumero(string numero)
        {
            return _repository.Obter(x => x.Numero == new Guid(numero));
        }

        public void ObterAuto(int id)
        {
            Entidade = Obter(id);
            if (Entidade != null) return;

            AdicionarQuebraDeRegra("Auto de Infração não encontrado.");
        }

        public AutoInfracao ObterAutoInfracao(int id)
        {
            return Entidade = Obter(id);
        }

        public void ObterParaVisualizar(string id)
        {
            Entidade = ObterPorNumero(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Auto não encontrado!");
                return;
            }

            if (UsuarioLogado.EhFuncionarioDoCrea) return;

            if (Entidade.PessoaAutuadoID != UsuarioLogado.PessoaID &&
                !UsuarioLogado.PertenceAoGrupoAcessoDaEmpresa(Entidade.PessoaAutuadoID ?? 0))
            {
                AdicionarQuebraDeRegra("Acesso negado!");
                Entidade = null;
                return;
            }

            RegistrarLeitura();
        }

        public void ObterEValidarGeracaoAutoInfracaoApartirDeOutroAuto(int autoID)
        {
            ValidaUsuarioLogadoGeraAuto();
            ObterAuto(autoID);
            if (!EhValido || Entidade.PodeGerarAISubstituto) return;

            AdicionarQuebraDeRegra($"A situação do auto de infração é {Entidade.SituacaoValorID.Descricao()}, portanto não pode gerar outro auto.");
        }

        public void GerarAutoInfracaoApartirDeOutroAuto(int autoID, EGrauMulta grauMulta, string email)
        {
            ObterEValidarGeracaoAutoInfracaoApartirDeOutroAuto(autoID);
            if (!EhValido) return;

            var auto = Entidade;
            Entidade = Entidade.Clone();
            Entidade.SituacaoValorID = ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA;
            Entidade.SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            Entidade.DataCadastro = Now;
            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.Email = email;
            Entidade.EhGrauMaximo = Convert.ToBoolean(grauMulta);
            Entidade.Numero = Guid.NewGuid();
            if (!EstadoValido()) return;

            Entidade.CriterioCobrancaID = ObterCriterio(Entidade.CpfCnpj, auto.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizada.Penalidade, Entidade.EhGrauMaximo);

            using (var transacao = new TransactionScope())
            {
                Inserir();
                if (EhValido) AtualizarAutoSubstituido(auto, Entidade.AutoInfracaoID);

                if (EhValido)
                {
                    transacao.Complete();
                    Entidade.Protocolo = _protocoloBussines.Entidade;
                    AdicionarMensagemDeSucesso("Auto de Infração gerado com sucesso!");
                }
                else
                {
                    transacao.Dispose();
                    AdicionarQuebraDeRegra("Não foi possível gerar o Auto de Infração!");
                }
            }
        }

        public void GerarAutoInfracaoApartirDoComunicado(string numeroComunicado)
        {
            using (var transacao = new TransactionScope())
            {
                if (!ValidaGeracaoAutoInfracaoApartirDoComunicado(numeroComunicado)) return;

                var comunicado = _comunicadoFiscalizacaoBusiness.ObterPorNumero(numeroComunicado);
                Entidade = new AutoInfracao(comunicado, UsuarioLogado.UsuarioID);
                Entidade.CriterioCobrancaID = ObterCriterio(Entidade.CpfCnpj, comunicado.IrregularidadeAtividade.IrregularidadeFiscalizada.Penalidade, false);

                Inserir();
                if (EhValido)
                {
                    _comunicadoFiscalizacaoBusiness.UsuarioLogado = UsuarioLogado;
                    _comunicadoFiscalizacaoBusiness.RegistrarAutoInfracaoGerado(comunicado);
                    EhValido = _comunicadoFiscalizacaoBusiness.EhValido;
                    AdicionarMensagens(_comunicadoFiscalizacaoBusiness.ObterMensagens());
                }

                if (EhValido)
                {
                    transacao.Complete();
                    Entidade.Protocolo = _protocoloBussines.Entidade;
                    AdicionarMensagemDeSucesso("Auto de Infração gerado com sucesso!");
                }
                else
                {
                    transacao.Dispose();
                    AdicionarQuebraDeRegra("Não foi possível gerar o Auto de Infração!");
                }
            }
        }

        public bool ValidaGeracaoAutoInfracaoApartirDoComunicado(string numero)
        {
            ValidaUsuarioLogadoGeraAuto();
            if (ExisteAutoDeInfracaoParaComunicado(numero))
                AdicionarQuebraDeRegra("Já existe um Auto de Infração para o Comunicado informado!");

            if (!_comunicadoFiscalizacaoBusiness.ExisteComunicadoComSituacaoGerado(numero))
                AdicionarQuebraDeRegra("Não foi encontrado um Comunicado com a situação Gerado!");

            return EhValido;
        }

        public bool ExisteAutoDeInfracaoParaComunicado(string numero)
        {
            return _repository.Existe(x => x.ComunicadoFiscalizacao.Numero == new Guid(numero));
        }

        public int ObterCriterio(string cpfCnpj, Penalidade penalidade, bool ehGrauMaximo)
        {
            var criterioCobrancaBusiness = new CriterioCobrancaBusiness();
            var tipocriterio = cpfCnpj.ValidarCPF()
                ? (!ehGrauMaximo ? (int)penalidade.TipoCriterioCobrancaMinimoPessoaFisicaID : (int)penalidade.TipoCriterioCobrancaMaximoPessoaFisicaID)
                : (!ehGrauMaximo ? (int)penalidade.TipoCriterioCobrancaMinimoPessoaJuridicaID : (int)penalidade.TipoCriterioCobrancaMaximoPessoaJuridicaID);

            return criterioCobrancaBusiness.Obter((ETipoCriterioCobranca)tipocriterio, Now.Year).CriterioCobrancaID;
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
            if (!string.IsNullOrEmpty(Entidade.Email) && !Entidade.Email.ValidaEmail())
                AdicionarQuebraDeRegra("O Email informado não é válido!");

            return EhValido;
        }

        public void GerarBoleto(int id)
        {
            if (!PodeGerarBoleto(id)) return;

            MontarTituloGerarBoleto();
            if (!EhValido) return;

            Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.BOLETO_GERADO, UsuarioLogado.UsuarioID, Now, Entidade.SituacaoValorID, null, null));
            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso($"Boleto gerado com sucesso! Auto de Infração Nº {Entidade.Protocolo.ProtocoloFormatado}");
            else
                AdicionarQuebraDeRegra($"Erro ao gerar o boleto! Auto de Infração Nº {Entidade.Protocolo.ProtocoloFormatado}");
        }

        public bool PodeImprimirBoleto(int id)
        {
            ObterAutoInfracao(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Auto de Infração não encontrado!");
                return false;
            }

            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                EhValido = ValidaAutoPertenceAoUsuario(Entidade);
                if (!EhValido) return false;
            }

            if (!Entidade.TituloID.HasValue)
            {
                AdicionarQuebraDeRegra("Nenhum boleto foi gerado para esse Auto de Infração!");
                return false;
            }

            // rever isso
            if (!Entidade.TituloFinanceiro.GuiasAtivas.Any(g => g.Boleto.PermiteImpressaoBoleto()))
            {
                AdicionarQuebraDeRegra("Boletos vencidos, pagos, substituidos ou cancelados não podem ser reimpressos!");
                return false;
            }

            return EhValido;
        }

        public int ObterBoletoIdParaImpressao(int id)
        {
            if (!PodeImprimirBoleto(id)) return 0;

            return Entidade.ObterBoletoIDParaImpressao() ?? 0;
        }

        public bool ExisteRelatorio()
        {
            Entidade = Obter(EntidadeRelatorio.ID ?? 0);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Auto não encontrado!");
                return false;
            }

            if (UsuarioLogado == null)
            {
                AdicionarQuebraDeRegra("Informe o usuário logado!");
                return false;
            }

            if (!UsuarioLogado.EhFuncionarioDoCrea) return ValidaAutoPertenceAoUsuario(Entidade);

            return true;
        }

        public EmissorDeRelatorio EmitirRelatorio()
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("ID", EntidadeRelatorio.ID.ToString());
            if(EntidadeRelatorio.BloquearCPF)
                relatorio.AdicionarParametro("bloquearCPF", "1");
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        public void ObterEValidarAnexarAutoAssinado(int autoID)
        {
            ValidaUsuarioLogadoGeraAuto();
            ObterAuto(autoID);
            if (!EhValido) return;

            if (Entidade.PodeAnexarAIAssinado) return;

            AdicionarQuebraDeRegra($"A situação do auto de infração é {Entidade.SituacaoValorID.Descricao()}, portanto não é possível anexar o AI.");
        }

        public void AnexarAutoAssinado(int id, string enderecoAplicacao, string nomeBanco, List<Firma> firmas, Anexo anexo)
        {
            ObterEValidarAnexarAutoAssinado(id);
            if (EhValido)
            {
                Entidade.Anexo = anexo;
                Entidade.Anexo.NomeArquivo = $"AI{Entidade.Protocolo.NumeroProtocolo}.pdf";

                ValidarAnexoAssiando(firmas);
            }

            if (!EhValido) return;

            Entidade.SituacaoValorID = Entidade.SituacaoValorID == ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA ? ESituacaoAutoInfracao.GERADO : Entidade.SituacaoValorID;

            using (var transacao = new TransactionScope())
            {
                //Removida pela tarefa 42932
                //if (!string.IsNullOrEmpty(Entidade.Email))
                //{
                //    var link = MontarLinkVisualizarAuto(enderecoAplicacao, Entidade.Protocolo.NumeroProtocolo, Entidade.CpfCnpj);

                //    Entidade.EmailEnviado = EnviarEmail(Entidade.Email, ETipoMensagemPadrao.Email_Auto_de_Infração, mensagemPadraoBusiness, new object[] { Entidade.Protocolo.ProtocoloFormatado, link });
                //}

                Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.DOCUMENTO_ASSINADO, UsuarioLogado.UsuarioID, Now, Entidade.SituacaoValorID, null, null, null, Entidade.AutoInfracaoPaiID));
                GeraNotificacaoAutoInfracao(Entidade, enderecoAplicacao, Entidade.Protocolo.ProtocoloFormatado);
                EhValido = _repository.Atualizar(Entidade);

                if (Entidade.Anexo != null)
                {
                    var nomeTabela = new AutoInfracao().ToString();

                    _anexoBusiness.UsuarioLogado = UsuarioLogado;
                    if (_anexoBusiness.Existe(Entidade.AutoInfracaoID, nomeTabela)) _anexoBusiness.Cancelar(Entidade.AutoInfracaoID, nomeTabela);

                    Entidade.Anexo.NomeTabela = nomeTabela;
                    Entidade.Anexo.ChavePrimariaTabela = Entidade.AutoInfracaoID;
                    _anexoBusiness.Entidade = Entidade.Anexo;
                    _anexoBusiness.Inserir(nomeBanco);
                    EhValido = _anexoBusiness.EhValido;
                }

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso($"Auto de Infração {Entidade.Protocolo.ProtocoloFormatado} assinado foi salvo com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    AdicionarQuebraDeRegra($"Não foi possível salvar o Auto de Infração {Entidade.Protocolo.ProtocoloFormatado} assinado!");
                    transacao.Dispose();
                }
            }
        }

        public void ObterEValidarAlterarArea(int autoID, List<int> areas)
        {
            ValidaUsuarioLogadoGeraAuto();
            ObterAuto(autoID);
            if (!EhValido) return;

            if (!Entidade.PodeTrocarDeArea)
                AdicionarQuebraDeRegra($"A situação do auto de infração é {Entidade.SituacaoValorID.Descricao()}, portanto não é possível fazer a troca de Câmara!");

            if (areas == null && !Entidade.AreasModalidade.Any())
                AdicionarQuebraDeRegra("Informe ao menos uma Câmara!");
        }

        public void AlterarArea(int autoID, List<int> areas)
        {
            ObterEValidarAlterarArea(autoID, areas);
            if (!EhValido) return;

            var areasAnteriores = Entidade.AreasModalidade;
            Entidade.AreasModalidade = new List<Area>();

            //Grava no histórico o que foi removido
            foreach (var areaRemover in new List<Area>(areasAnteriores.Where(x => !areas.Contains(x.AreaID))))
                Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.CÂMARA_REMOVIDA, UsuarioLogado.UsuarioID, Now, null, null, areaRemover.AreaID));

            //Adiciona as áres novas
            foreach (var areaID in new List<int>(areas.Where(a => areasAnteriores.All(x => x.AreaID != a))))
                Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.CÂMARA_ADICIONADA, UsuarioLogado.UsuarioID, Now, null, null, areaID));

            if (_repository.AtualizarAuto(Entidade, areas))
                AdicionarMensagemDeSucesso("Câmara(s) adicionada(s) com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar a(s) Câmara(s)!");
        }

        public void AlterarSituacao(int autoID, ESituacaoAutoInfracao? situacaoAutoInfracao, int? motivo, string justificativa)
        {
            ObterEValidarAlterarSituacao(autoID);
            if (!EhValido) return;

            Entidade.SituacaoValorID = situacaoAutoInfracao ?? 0;
            Entidade.MotivoFiscalizacaoID = motivo;
            Entidade.JustificativaArquivamento = justificativa;
            if (!ValidarAlterarSituacao()) return;

            EAcaoAutoInfracao acao;
            switch ((ESituacaoAutoInfracaoAlterar)Entidade.SituacaoValorID)
            {
                case ESituacaoAutoInfracaoAlterar.ARQUIVADO:
                    acao = EAcaoAutoInfracao.ARQUIVADO;
                    break;
                case ESituacaoAutoInfracaoAlterar.REGULARIZADO:
                    acao = EAcaoAutoInfracao.REGULARIZADO;
                    break;
                case ESituacaoAutoInfracaoAlterar.GERAR_PROCESSO:
                    acao = EAcaoAutoInfracao.GERAR_PROCESSO;
                    break;
                default:
                    AdicionarQuebraDeRegra("Ação do auto não foi configurada corretamente!");
                    return;
            }

            Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(acao, UsuarioLogado.UsuarioID, Now, Entidade.SituacaoValorID, null, null));

            if (_repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Situação alterada com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível alterar a Situação!");
        }

        private void RegistrarLeitura()
        {
            if (Entidade.UsuarioLeituraECreaID.HasValue) return;

            Entidade.UsuarioLeituraECreaID = UsuarioLogado.UsuarioID;
            Entidade.DataLeituraECrea = Now;
            _repository.Atualizar(Entidade);
        }
        private void AtualizarAutoSubstituido(AutoInfracao autoInfracao, int autoSubstitutoID)
        {
            autoInfracao.SituacaoValorID = ESituacaoAutoInfracao.SUBSTITUÍDO;
            autoInfracao.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.SUBSTITUÍDO, UsuarioLogado.UsuarioID, Now, ESituacaoAutoInfracao.SUBSTITUÍDO, null, null, autoSubstitutoID, null));
            EhValido = _repository.Atualizar(autoInfracao);
        }
        private bool PodeGerarBoleto(int id)
        {
            ObterAuto(id);
            if (!EhValido) return false;

            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                EhValido = ValidaAutoPertenceAoUsuario(Entidade);
                if (!EhValido) return false;
            }

            if (Entidade.TituloID.HasValue)
            {
                AdicionarQuebraDeRegra($"Já existe boleto gerado para o Auto de Infração Nº {Entidade.Protocolo.ProtocoloFormatado}!");
                return false;
            }

            ValidaSituacaoEPrazoParaGerarBoleto();
            return EhValido;
        }
        private void InserirLeigo()
        {
            if (_pessoaSimplificadaBusiness.ExistePessoaCadastrada(Entidade.CpfCnpj))
                Entidade.PessoaAutuadoID = _pessoaSimplificadaBusiness.ObterPorCpfCnpj(Entidade.CpfCnpj)?.PessoaID;
            else
            {
                _pessoaSimplificadaBusiness.Entidade = new Pessoa { Nome = Entidade.NomeAutuado, CpfCnpj = Entidade.CpfCnpj };

                Endereco endereco;

                if (Entidade.EnderecoAutuadoFiscalizacaoID > 0 && Entidade.EnderecoAutuado == null)
                    endereco = new Endereco(_enderecoFiscalizacaoBusiness.Obter(Entidade.EnderecoAutuadoFiscalizacaoID));
                else
                    endereco = new Endereco(Entidade.EnderecoAutuado);

                _pessoaSimplificadaBusiness.Entidade.Enderecos.Add(endereco);
                _pessoaSimplificadaBusiness.UsuarioLogado = UsuarioLogado;
                _pessoaSimplificadaBusiness.AtualizarInserirPessoaSimplificada();

                if (_pessoaSimplificadaBusiness.EhValido)
                    Entidade.PessoaAutuadoID = _pessoaSimplificadaBusiness.Entidade.PessoaID;
                else
                {
                    AdicionarQuebrasDeRegra(_pessoaSimplificadaBusiness.ObterMensagens());
                    AdicionarQuebraDeRegra("Não foi possivel cadastrar a pessoa Autuada!");
                }
            }
        }
        private void Inserir()
        {
            _protocoloBussines.GerarProtocolo(ETipoProtocolo.Auto_de_Infração);
            if (!_protocoloBussines.EhValido)
            {
                AdicionarQuebrasDeRegra(_protocoloBussines.ObterMensagens());
                return;
            }

            if (!Entidade.PessoaAutuadoID.HasValue)
            {
                InserirLeigo();
                if (!EhValido) return;
            }

            Entidade.ProtocoloID = _protocoloBussines.Entidade.ProtocoloID;
            Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.GERADO, Entidade.UsuarioCadastroID, Entidade.DataCadastro, ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA, null, null, null, Entidade.AutoInfracaoPaiID));
            Entidade.Historicos.Add(_historicoBusiness.MontarHistorico(EAcaoAutoInfracao.AGUARDANDO_ASSINATURA, Entidade.UsuarioCadastroID, Now, ESituacaoAutoInfracao.AGUARDANDO_ASSINATURA, null, null, null, Entidade.AutoInfracaoPaiID));

            if (!_repository.InserirAuto(Entidade)) AdicionarQuebraDeRegra("Não foi possível gerar o Auto de Infração!");
        }
        private void ValidaUsuarioLogadoGeraAuto()
        {
            if (UsuarioLogado == null)
            {
                AdicionarQuebraDeRegra("Informe um usuário para gerar o Auto de Infração!");
                return;
            }

            if (!UsuarioLogado.EhFuncionarioDoCrea)
                AdicionarQuebraDeRegra("Somente funcionários do CREA-MS podem gerar o Auto de Infração!");
        }
        private bool ValidaAutoPertenceAoUsuario(AutoInfracao auto)
        {
            if ((UsuarioLogado.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA && UsuarioLogado.CNPJ != auto.CpfCnpj) || (UsuarioLogado.PerfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA && UsuarioLogado.CPF != auto.CpfCnpj) || (UsuarioLogado.PerfilID == (int)EPerfil.LEIGO && UsuarioLogado.CPF != auto.CpfCnpj))
            {
                AdicionarMensagem("Você não tem permissão para acessar esse Auto de Infração!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return false;
            }

            return true;
        }
        private void GeraNotificacaoAutoInfracao(AutoInfracao ai, string enderecoAplicacao, string protocoloFormatado)
        {
            if (!ai.PessoaAutuadoID.HasValue) return;

            var msg = _mensagemPadraoBusiness.ObterMensagemPadrao(ETipoMensagemPadrao.Notificação_Fiscalização_Auto_de_Infração_Gerado, new object[] { ai.DataCadastro.ToShortDateString(), enderecoAplicacao, ai.Numero.ToString(), protocoloFormatado });

            if (!_mensagemPadraoBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(_mensagemPadraoBusiness.ObterMensagens());
                return;
            }

            _notificacaoBusiness.UsuarioLogado = UsuarioLogado;
            _notificacaoBusiness.GeraNotificacao(ai.PessoaAutuadoID.Value, msg.Titulo, msg.MensagemFormatada);
        }
        private void MontarTituloGerarBoleto()
        {
            Titulo titulo;

            if (!Entidade.PessoaAutuada.PossuiEnderecoCorrespondenciaAtivo())
            {
                var enderecoAuto = new Endereco(_enderecoFiscalizacaoBusiness.Obter(Entidade.EnderecoAutuadoFiscalizacaoID));
                _pessoaSimplificadaBusiness.InserirEnderecoGeracaoBoletoAutoPessoaSimplificada((int)Entidade.PessoaAutuadoID, enderecoAuto);

                if (!_pessoaSimplificadaBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(_pessoaSimplificadaBusiness.ObterMensagens());
                    AdicionarQuebraDeRegra($"O pagador {Entidade.PessoaAutuada.Nome} não possui endereço de correspondência e não foi possível copiar o endereço cadastrado no Auto!");
                    return;
                }
            }


            var mensagemBoleto = $"{Entidade.CriterioCobranca.ETipoCriterioCobranca.Descricao()} - Auto de Infração Nº {Entidade.Protocolo.ProtocoloFormatado}";

            if (Entidade.PessoaAutuada is PessoaFisica)
            {
                _tituloPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                _tituloPessoaFisicaBusiness.MontarTitulo(Entidade.PessoaAutuada.PessoaID, Entidade.CriterioCobranca.TipoCriterioCobrancaID, Entidade.DataCadastro.Year, mensagemBoleto);

                if (!_tituloPessoaFisicaBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(_tituloPessoaFisicaBusiness.ObterMensagens());
                    return;
                }

                titulo = _tituloPessoaFisicaBusiness.Entidade;
            }
            else
            {
                _tituloPessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
                _tituloPessoaJuridicaBusiness.MontarTitulo(Entidade.PessoaAutuada.PessoaID, Entidade.CriterioCobranca.TipoCriterioCobrancaID, Entidade.DataCadastro.Year, mensagemBoleto);

                if (!_tituloPessoaJuridicaBusiness.EhValido)
                {
                    AdicionarQuebrasDeRegra(_tituloPessoaJuridicaBusiness.ObterMensagens());
                    return;
                }

                titulo = _tituloPessoaJuridicaBusiness.Entidade;
            }

            Entidade.TituloFinanceiro = titulo;
        }
        private void ValidarAnexoAssiando(List<Firma> firmas)
        {
            if (Entidade.Anexo == null)
            {
                AdicionarQuebraDeRegra("Informe o Auto de Infração assinado!");
                return;
            }

            if (ConfiguracaoSistema == null)
            {
                AdicionarQuebraDeRegra("Informe a configuração do sistema!");
                return;
            }

            if (ConfiguracaoSistema.TipoPublicacaoEnum == ETipoPublicacao.PRODUÇÃO)
            {
                if (firmas.Any(x => x.Cpf == Entidade.Fiscal.CpfCnpj)) return;

                AdicionarQuebraDeRegra($"Auto de nº {Entidade.Protocolo.NumeroProtocolo} deve conter a assinatura do fiscal {Entidade.Fiscal.Nome}!");
            }
        }
        private bool ValidarAlterarSituacao()
        {
            if (Entidade.SituacaoValorID == 0)
            {
                AdicionarQuebraDeRegra("Informe a Situação!");
                return false;
            }

            if (Entidade.SituacaoValorID == ESituacaoAutoInfracao.ARQUIVADO)
            {
                if (string.IsNullOrEmpty(Entidade.JustificativaArquivamento))
                    AdicionarQuebraDeRegra("Informe a Justificativa do Arquivamento!");

                if (!Entidade.MotivoFiscalizacaoID.HasValue)
                    AdicionarQuebraDeRegra("Informe o Motivo do Arquivamento!");
            }
            if (Entidade.SituacaoValorID == ESituacaoAutoInfracao.REGULARIZADO)
            {
                if (!Entidade.TituloID.HasValue || !Entidade.TituloFinanceiro.TituloEstaQuitado)
                    AdicionarQuebraDeRegra("O Auto de infração não foi quitado!");

                if (!Entidade.Defesas.Any())
                    AdicionarQuebraDeRegra("Não foi identificada a Defesa deste Auto de Infração!");
            }

            if (Entidade.SituacaoValorID == ESituacaoAutoInfracao.GERAR_PROCESSO && !Entidade.AutoJaFoiAssinado)
                AdicionarQuebraDeRegra("O Auto de infração ainda não foi assinado, portanto não é permitido GERAR PROCESSO!");

            return EhValido;
        }
        private void ObterEValidarAlterarSituacao(int autoID)
        {
            ValidaUsuarioLogadoGeraAuto();
            ObterAuto(autoID);
            if (!EhValido) return;

            if (!Entidade.PodeAlterarSituacao)
                AdicionarQuebraDeRegra($"A situação do auto de infração é {Entidade.SituacaoValorID.Descricao()}, portanto não é possível alterar a sua Situação!");
        }
        private void ValidaSituacaoEPrazoParaGerarBoleto()
        {
            Entidade.ValidaSituacaoEPrazoParaGerarBoleto(UsuarioLogado);
            if (Entidade.EhValido) return;

            AdicionarQuebrasDeRegra(Entidade.ObterMensagens());
        }
    }
}