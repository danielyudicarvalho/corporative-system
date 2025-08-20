namespace Business.Logic.Fiscalizacao.Comunicado
{
    using System;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Repository.Logic.Modules.Fiscalizacao.Comunicado;
    using Repository.Logic.Modules.IFiscalizacao.Comunicado;
    using System.Linq;
    using System.Transactions;
    using Logic.Cadastro;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using static System.DateTime;
    using Administracao.Notificacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Administracao;
    using System.Collections.Generic;
    using Commons.Log;
    using FichaVisita;
    using Domain.Architecture;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public class ComunicadoFiscalizacaoBusiness : BaseBusiness<ComunicadoFiscalizacao>
    {
        private readonly IComunicadoFiscalizacaoRepository repository;
        private readonly ProtocoloBusiness protocoloBussines;
        private readonly NotificacaoBusiness notificacaoBusiness;
        private readonly HistoricoComunicadoFiscalizacaoBusiness historicoComunicadoFiscalizacaoBusiness;
        private readonly AcaoComunicadoFiscalizacaoBusiness AcaoComunicadoFiscalizacaoBussines;
        private readonly MensagemPadraoBusiness mensagemPadraoBusiness;
        private readonly RestricaoBusiness restricaoBusiness;

        public readonly EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj[] IrregularidadesQueNaoPodemDuplicarPorCpfCnpj =
        {
            EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj.AUSÊNCIA_DE_VISTO,
            EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__PROFISSIONAL_SEM_REGISTRO_NO_CREA,
            EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__EMPRESA_SEM_REGISTRO_NO_CREA
        };
        public readonly EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpjNoExercicio[] IrregularidadesQueNaoPodemDuplicarPorCpfCnpjNoExercicio =
        {
            EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpjNoExercicio.ANUIDADES_EM_ATRASO
        };

        public ComunicadoFiscalizacaoRelatorio EntidadeRelatorio { get; set; }
        public string Numero { get; set; }

        public ComunicadoFiscalizacaoBusiness()
        {
            repository = new ComunicadoFiscalizacaoRepository();
            protocoloBussines = new ProtocoloBusiness();
            notificacaoBusiness = new NotificacaoBusiness();
            historicoComunicadoFiscalizacaoBusiness = new HistoricoComunicadoFiscalizacaoBusiness();
            AcaoComunicadoFiscalizacaoBussines = new AcaoComunicadoFiscalizacaoBusiness();
            mensagemPadraoBusiness = new MensagemPadraoBusiness();
            restricaoBusiness = new RestricaoBusiness();
        }

        public string UrlRelatorio => "Fiscalizacao/Comunicado/Comunicado";

        public EmissorDeRelatorio EmitirRelatorio(string linkComunicado, string linkInformarComunicado)
        {
            var relatorio = new EmissorDeRelatorio();
            relatorio.AdicionarParametro("ComunicadoID", EntidadeRelatorio.ID.ToString());
            relatorio.AdicionarParametro("LinkComunicado", linkComunicado);
            relatorio.AdicionarParametro("LinkInformarComunicado", linkInformarComunicado);
            relatorio.Formato = EntidadeRelatorio.Formato;
            relatorio.Arquivo = UrlRelatorio;
            return relatorio;
        }

        public bool ExisteRelatorio()
        {
            Entidade = Obter(EntidadeRelatorio.ID ?? 0);

            if (Entidade == null)
            {
                AdicionarMensagem("Comunicado não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return false;
            }

            // numero é passado quando é acessado pelo link do email. o usuário nao precisa estar logado
            if (string.IsNullOrEmpty(Numero))
            {
                if (UsuarioLogado == null)
                {
                    AdicionarMensagem("Informe o usuário logado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }

                if (UsuarioLogado.GrupoAcessoID != (int)EGrupoAcesso.CREA)
                {
                    if ((UsuarioLogado.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA &&
                         UsuarioLogado.CNPJ != Entidade.CpfCnpj)
                         ||
                        (UsuarioLogado.PerfilID != (int)EPerfil.EMPRESA_DO_SISTEMA &&
                        UsuarioLogado.CPF != Entidade.CpfCnpj))
                    {
                        AdicionarMensagem("Você não tem permissão para acessar esse comunicado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return false;
                    }
                }
            }
            else
            {
                if (Entidade.Numero.ToString() != Numero.ToLower())
                {
                    AdicionarMensagem("Você não tem permissão para acessar esse comunicado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return false;
                }
            }

            return true;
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
            if (Entidade.IrregularidadeAtividadeID <= 0)
            {
                AdicionarMensagem("Informe a Ficha de visita.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.EnderecoFiscalizacaoID == null || Entidade.EnderecoFiscalizacaoID <= 0)
            {
                AdicionarMensagem("Informe ao menos um endereço.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Entidade.Email) && !Entidade.Email.ValidaEmail())
            {
                AdicionarMensagem("O Email informado não é válido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public void Gerar(IrregularidadeAtividadeResponsavelFichaVisita irregularidade, EnderecoFiscalizacao endereco, bool enviarPorEmail, string enderecoAplicacao)
        {
            if (!PodeGerarComunicado(irregularidade, irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj))
            {
                var irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness() { UsuarioLogado = UsuarioLogado };
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.NaoDeveGerarComunicadoOuAuto(irregularidade);
                EhValido = irregularidadeAtividadeResponsavelFichaVisitaBusiness.EhValido;
                AdicionarMensagens(irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (irregularidade.AutosDeInfracao.Any())
            {
                AdicionarMensagem("Esta irregularidade já possui auto de infração!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            try
            {
                Entidade = new ComunicadoFiscalizacao
                {
                    IrregularidadeAtividadeID = irregularidade.IrregularidadeAtividadeID,
                    EnderecoComunicado = endereco,
                    SituacaoValorID = ESituacaoComunicado.GERADO,
                    Email = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Email,
                    CpfCnpj = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj,
                    Nome = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome,
                    PessoaID = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.PessoaID,
                    EhDoSistema = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.EhDoSistema,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    Numero = Guid.NewGuid(),
                    FichaVisitaID = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisitaID
                };

                List<EnderecoFiscalizacao> enderecosObra = null;

                if (enviarPorEmail)
                    enderecosObra = irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico.Where(x => x.Municipio?.UnidadeFederativa != null).ToList();

                foreach (var area in irregularidade.AtividadeResponsavelFichaVisita.AreasModalidade)
                    Entidade.AreasModalidade.Add(new Area { AreaID = area.AreaID });

                using (var transacao = new TransactionScope())
                {
                    protocoloBussines.GerarProtocolo(ETipoProtocolo.Comunicado);
                    if (!protocoloBussines.EhValido)
                    {
                        AdicionarMensagens(protocoloBussines.ObterMensagens());
                        EhValido = false;
                        transacao.Dispose();
                        return;
                    }

                    Entidade.ProtocoloID = protocoloBussines.Entidade.ProtocoloID;
                    EhValido = repository.InserirComunidado(Entidade);

                    if (EhValido)
                    {
                        var enviouEmail = false;
                        if (enviarPorEmail)
                        {
                            enviouEmail = EnviarEmailComunicado(Entidade.Numero.ToString(), enderecosObra, Entidade.Email, enderecoAplicacao);

                            if (enviouEmail)
                            {
                                Entidade.DataEnvioEmail = Now;
                                Entidade.SituacaoEnvioValorID = ESituacaoEnvioComunicado.ENVIADO_POR_E___MAIL;
                            }
                        }

                        Entidade.HistoricoComunicados = historicoComunicadoFiscalizacaoBusiness.MontarHistoricosGerarComunicado(Entidade, enviouEmail).ToList();

                        if (Entidade.PessoaID.HasValue)
                            GeraNotificacaoComunicado(Entidade.Numero.ToString(), Entidade.PessoaID.Value, protocoloBussines.Entidade.ProtocoloFormatado, enderecoAplicacao);

                        EhValido = repository.Atualizar(Entidade);
                    }

                    if (EhValido)
                    {
                        transacao.Complete();
                        Entidade.Protocolo = protocoloBussines.Entidade;
                    }
                }

                if (EhValido)
                    AdicionarMensagem("Comunicado gerado com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Não foi possível gerar o comunicado!", ETipoMensagem.ERRO);
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível gerar o comunicado!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        private void GeraNotificacaoComunicado(string numero, int pessoaComunicadaID, string numeroProtocolo, string enderecoAplicacao)
        {
            var titulo = "Comunicado da fiscalização";

            var mensagem = $"<p>Para visualizar o comunicado da fiscalização &nbsp;<a href=\"{enderecoAplicacao}/ComunicadoFiscalizacao/VisualizarResponsavel/{numero}\" target=\"_blank\"> clique aqui!</a></p>" +
                           $"<p>Protocolo nº: {numeroProtocolo}</p>";

            notificacaoBusiness.UsuarioLogado = UsuarioLogado;
            notificacaoBusiness.GeraNotificacao(pessoaComunicadaID, titulo, mensagem);
        }

        public bool PodeGerarComunicado(IrregularidadeAtividadeResponsavelFichaVisita irregularidade, string cpfCnpj)
        {
            // Restrição
            if (restricaoBusiness.TemRestricao(ETipoRestricao.Decisão_Judicial________Impede_Fiscalização, cpfCnpj))
            {
                AdicionarMensagem($"Existe um Mandado de Segurança Ativo no sistema para o CPF/CNPJ de nº: {cpfCnpj.FormatarIeCpfCnpj()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (restricaoBusiness.TemRestricao(ETipoRestricao.Decisão_de_Câmara________Impede_Fiscalização, cpfCnpj))
            {
                AdicionarMensagem($"Existe uma Decisão de Câmara - Impede Fiscalização Ativa no sistema para o CPF/CNPJ de nº: {cpfCnpj.FormatarIeCpfCnpj()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }


            //Não pode duplicar por cpf/cnpj
            if (IrregularidadesQueNaoPodemDuplicarPorCpfCnpj.Contains((EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpj)irregularidade.IrregularidadeFiscalizadaID))
                EhValido = !ExisteComunicadoGeradoQueNaoPodeDuplicar(cpfCnpj, irregularidade);

            //Não pode duplicar por cpf/cnpj no exercício
            if (EhValido && IrregularidadesQueNaoPodemDuplicarPorCpfCnpjNoExercicio.Contains((EIrregularidadeFiscalizadaQueNaoPodeDuplicarPorCpfCnpjNoExercicio)irregularidade.IrregularidadeFiscalizadaID))
                EhValido = !ExisteComunicadoGeradoNoExercicio(cpfCnpj, (EIrregularidadeFiscalizada)irregularidade.IrregularidadeFiscalizadaID);

            //Não pode duplicar por endereço
            if (EhValido) EhValido = !ExisteComunicadoGeradoPorEndereco(cpfCnpj, irregularidade);

            if (!EhValido)
                AdicionarMensagem($"Já existe comunicado gerado para o Responsável {irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.CpfCnpj.FormatarIeCpfCnpj()} - {irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.Nome} com a irregularidade {((EIrregularidadeFiscalizada)irregularidade.IrregularidadeFiscalizadaID).Descricao()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

            if (EhValido && irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.PessoaID.HasValue
                && irregularidade.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)
                ValidarAnuidadeParaIrregularidadeAnuidadeEmAtraso(irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita);

            return EhValido;
        }

        public void ValidarAnuidadeParaIrregularidadeAnuidadeEmAtraso(ResponsavelFichaVisita responsavelFichaVisita)
        {
            if (!responsavelFichaVisita.PessoaID.HasValue || responsavelFichaVisita.Pessoa == null) return;

            if (responsavelFichaVisita.Pessoa is ProfissionalSistema)
            {
                ((ProfissionalSistema)responsavelFichaVisita.Pessoa).EstaEmDiaComAnuidade();
                EhValido = !responsavelFichaVisita.Pessoa.EhValido;
            }
            else if (responsavelFichaVisita.Pessoa is EmpresaSistema empresa)
            {
                empresa.EstaEmDiaComAnuidade();
                EhValido = !empresa.EhValido;
            }
        }

        public void ValidarGeracaoComunicado(GerarComunicadoAutoPoco model, EnderecoFiscalizacaoBusiness enderecoFiscalizacaoBusiness)
        {

            if (model.FichaVisitaID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a ficha de visita!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!model.EnderecosComunicado.Any() || model.EnderecosComunicado.All(e => e.EnderecoComunicado == null))
            {
                EhValido = false;
                AdicionarMensagem("Informe ao menos um endereço para o(s) Responsável(eis)!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!model.Irregularidades.Any())
            {
                EhValido = false;
                AdicionarMensagem("A ficha de visita não possui irregularidades para a geração de comunicado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            foreach (var endereco in model.EnderecosComunicado.Where(e => e.EnderecoComunicado != null))
            {
                enderecoFiscalizacaoBusiness.EhValido = true;
                enderecoFiscalizacaoBusiness.Entidade = endereco.EnderecoComunicado;
                enderecoFiscalizacaoBusiness.Validar();

                if (!enderecoFiscalizacaoBusiness.EhValido)
                    AdicionarMensagens(enderecoFiscalizacaoBusiness.ObterMensagens());

                EhValido = EhValido ? enderecoFiscalizacaoBusiness.EhValido : EhValido;
            }
        }

        public bool ExisteComunicadoGeradoNoExercicio(string cpfCnpj, EIrregularidadeFiscalizada irregularidade)
        {
            return repository.Existe(x => irregularidade == (EIrregularidadeFiscalizada)x.IrregularidadeAtividade.IrregularidadeFiscalizadaID
                && x.CpfCnpj == cpfCnpj
                && x.DataCadastro.Year == Today.Year
                && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO_AUTOMATICAMENTE);
        }

        public bool ExisteComunicadoGeradoNoExercicioPorEndereco(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            var existe = false;
            foreach (var endereco in irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico)
            {
                existe = repository.Existe(x => x.IrregularidadeAtividade.IrregularidadeFiscalizadaID == irregularidade.IrregularidadeFiscalizadaID
                    && x.CpfCnpj == cpfCnpj
                    && x.DataCadastro.Year == Today.Year
                    && x.FichaVisita.EnderecosObraServico.Any(eos => eos.Cep == endereco.Cep && eos.Logradouro == endereco.Logradouro
                        && eos.Numero == endereco.Numero && eos.Bairro == endereco.Bairro && eos.MunicipioID == endereco.MunicipioID));

                if (existe)
                    break;
            }
            return existe;
        }

        public bool ExisteComunicadoGeradoPorEndereco(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidade)
        {
            var existe = false;
            foreach (var endereco in irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.FichaVisita.EnderecosObraServico)
            {
                existe = repository.Existe(x =>
                     x.IrregularidadeAtividade.IrregularidadeFiscalizadaID == irregularidade.IrregularidadeFiscalizadaID
                        && x.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID == irregularidade.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID
                         && x.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID == irregularidade.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID
                              && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO_AUTOMATICAMENTE
                              && x.CpfCnpj == cpfCnpj
                              && x.FichaVisita.EnderecosObraServico.Any(eos => eos.Cep == endereco.Cep && eos.Logradouro == endereco.Logradouro
                                && eos.Numero == endereco.Numero && eos.Bairro == endereco.Bairro && eos.MunicipioID == endereco.MunicipioID));

                if (existe)
                    break;
            }
            return existe;
        }

        //TODO: Adicionar no futuro a situação do processo!
        public bool ExisteComunicadoGeradoQueNaoPodeDuplicar(string cpfCnpj, IrregularidadeAtividadeResponsavelFichaVisita irregularidadeAtividadeResponsavelFichaVisita)
        {
            return repository.Existe(x => x.IrregularidadeAtividade.IrregularidadeFiscalizadaID == irregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID
                && x.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID == irregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.AtividadeFiscalizadaID
                && x.IrregularidadeAtividade.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID == irregularidadeAtividadeResponsavelFichaVisita.AtividadeResponsavelFichaVisita.FaseExecucaoFiscalizacaoID
                && x.CpfCnpj == cpfCnpj
                && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO && x.SituacaoValorID != ESituacaoComunicado.ARQUIVADO_AUTOMATICAMENTE);
        }

        public bool ExisteComunicadoComSituacaoGerado(string numero)
        {
            return repository.Existe(x => x.SituacaoValorID == ESituacaoComunicado.GERADO && x.Numero == new Guid(numero));
        }

        public ComunicadoFiscalizacao Obter(int id)
        {
            return repository.Obter(x => x.ComunicadoFiscalizacaoID == id);
        }

        public ComunicadoFiscalizacao ObterPorNumero(string numero)
        {
            return repository.Obter(x => x.Numero == new Guid(numero));
        }

        public void ObterInformarNumeroDeProtocoloComunicado(string numero, string valorGerado, string valorRecebido)
        {
            ValidarCaptcha(valorGerado, valorRecebido);

            if (!EhValido) return;

            numero = numero.RemoveMascara();
            Entidade = repository.Obter(x => x.Protocolo.NumeroProtocolo == numero || (x.Defesas.Any() && x.Defesas.Any(d => d.DefesaRecurso.Protocolo.NumeroProtocolo == numero)));

            if (Entidade == null)
            {
                AdicionarMensagem($"Comunicado com o número {numero.FormatarProtocolo()} não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        public void InformarDataEnvioPostagem(InformarDataEnvioPostagemPoco model, EnderecoFiscalizacaoBusiness enderecoFiscalizacaoBusiness)
        {
            var comunicado = Obter(model.ComunicadoFiscalizacaoID);
            if (!EstadoValidoInformarDataEnvioPostagem(model, enderecoFiscalizacaoBusiness, comunicado))
                return;

            using (var ts = new TransactionScope())
            {
                comunicado.DataAtualizacao = Now;
                comunicado.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                comunicado.DataEnvioCorreio = comunicado.DataAtualizacao;

                int? enderecoFiscalizacaoIDAntigo = null;
                //Remove o endereço antigo
                if (model.InformarEnderecoDiferenteDoComunicado)
                {
                    enderecoFiscalizacaoIDAntigo = comunicado.EnderecoFiscalizacaoID;
                    comunicado.EnderecoFiscalizacaoID = null;
                    comunicado.EnderecoComunicado = null;
                    EhValido = repository.Atualizar(comunicado);
                }

                //Salva o novo endereço
                if (EhValido)
                {
                    comunicado.EnderecoComunicado = model.EnderecoComunicado;
                    comunicado.SituacaoEnvioValorID = ESituacaoEnvioComunicado.POSTADO;
                    EhValido = repository.Atualizar(comunicado);
                }

                if (EhValido)
                {
                    comunicado.HistoricoComunicados = comunicado.HistoricoComunicados.Union(historicoComunicadoFiscalizacaoBusiness.MontarHistoricosInformarDataEnvioPostagem(comunicado, model,
                        UsuarioLogado.UsuarioID, enderecoFiscalizacaoIDAntigo)).ToList();
                    EhValido = repository.Atualizar(comunicado);
                }

                if (EhValido)
                    ts.Complete();
                else
                    ts.Dispose();
            }

            if (EhValido)
                AdicionarMensagem("Data de Envio/Postagem informada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível informar a Data de Envio/Postagem!", ETipoMensagem.ERRO);
        }

        public bool PodeEnviarNovoComunicadoPorEmail(int id, string email)
        {
            Entidade = Obter(id);

            if (Entidade.SituacaoValorID != ESituacaoComunicado.GERADO)
            {
                AdicionarMensagem("Situação do comunicado está diferente de GERADO!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(email))
            {
                AdicionarMensagem("Informe o Email!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!email.ValidaEmail())
            {
                AdicionarMensagem("Email inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }


        private string MontarLinkVisualizarComunicadoPorLink(string enderecoDaAplicacao, string numero)
        {
            return $"{enderecoDaAplicacao}/ComunicadoFiscalizacao/VisualizarPorLink/{numero}";
        }

        private bool EnviarEmailComunicado(string numero, List<EnderecoFiscalizacao> enderecosObraServico, string email, string enderecoDaAplicacao)
        {
            var link = MontarLinkVisualizarComunicadoPorLink(enderecoDaAplicacao, numero);

            var endereco = string.Join(", ", enderecosObraServico.Select(x => x.ToString()));

            return EnviarEmail(email, ETipoMensagemPadrao.Email_Comunicado, mensagemPadraoBusiness, new object[] { endereco, link });
        }

        public void RegistarNovoEnvioDeComunicadoPorEmail(int id, string email, string enderecoDaAplicacao)
        {
            Entidade = Obter(id);

            using (var ts = new TransactionScope())
            {
                Entidade.Email = email.ToLower();
                Entidade.DataAtualizacao = Now;
                Entidade.DataEnvioEmail = Now;
                Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                Entidade.SituacaoEnvioValorID = ESituacaoEnvioComunicado.ENVIADO_POR_E___MAIL;

                var historico = historicoComunicadoFiscalizacaoBusiness.MontarNovoEnvioDeComunicadoPorEmail(Entidade.DataEnvioEmail.Value, UsuarioLogado.UsuarioID, email);
                Entidade.HistoricoComunicados.Add(historico);

                EhValido = repository.Atualizar(Entidade);

                if (EhValido)
                    EhValido = EnviarEmailComunicado(Entidade.Numero.ToString(), Entidade.FichaVisita.EnderecosObraServico.ToList(), Entidade.Email, enderecoDaAplicacao);

                if (EhValido)
                    ts.Complete();
            }

            if (EhValido)
                AdicionarMensagem("Histórico gerado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível alterar os dados do comunicado e não foi gerado o histórico!", ETipoMensagem.ERRO);
        }

        public void RegistrarLeitura(string numero, bool porEmail = false)
        {
            if (UsuarioLogado != null && UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.CREA)
                return;

            if (porEmail)
                RegistarLeituraPorEmail(numero);
            else
                RegistarLeituraNoECREA(numero);
        }

        public void RegistrarAutoInfracaoGerado(ComunicadoFiscalizacao comunicado)
        {
            //Obter(id);
            Entidade = comunicado;
            if (Entidade.SituacaoValorID != ESituacaoComunicado.GERADO)
            {
                AdicionarMensagem($"Este Comunicado não pode gerar Auto de Infração pois sua situação é {Entidade.SituacaoValorID.Descricao()} !", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.SituacaoValorID = ESituacaoComunicado.AUTO_DE_INFRAÇÃO_GERADO;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            var historico = historicoComunicadoFiscalizacaoBusiness.CriarHistorico(UsuarioLogado.UsuarioID,
                Entidade.DataAtualizacao.Value, EAcaoHistoricoComunicado.AUTO_DE_INFRAÇÃO_GERADO,
                Entidade.SituacaoValorID);
            Entidade.HistoricoComunicados.Add(historico);

            EhValido = Atualizar(Entidade);
            if (EhValido)
                AdicionarMensagem("Situação do Comunicado alterada com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível alterar a  Situação do Comunicado!", ETipoMensagem.ERRO);

        }

        public void PodeApresentarDefesaExterna(string numero = null)
        {
            if (UsuarioLogado != null && UsuarioLogado.UsuarioID != 0)
            {
                EhValido = false;
                AdicionarMensagem("Usuário não pode estar logado quando for apresentar uma defesa externa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!string.IsNullOrWhiteSpace(numero))
                PodeApresentarDefesa(numero);
        }

        public void PodeApresentarDefesa(string numero)
        {
            Entidade = ObterPorNumero(numero);

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Comunicado não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!Entidade.PodeApresentarDefesa)
            {
                EhValido = false;
                AdicionarMensagem($"Não é permitido apresentar defesa para este comunicado, pois a sua situação está como '{Entidade.SituacaoValorID.Descricao()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
        }

        public ComunicadoFiscalizacao ComputarPrazoDefesa(ComunicadoFiscalizacao comunicado, EAcaoComunicadoFiscalizacao acao)
        {
            // só preenche prazo se nao estiver computando
            if (comunicado.DiasPrazoDefesa == null)
            {
                var acaoLido = AcaoComunicadoFiscalizacaoBussines.Obter(acao);
                comunicado.DiasPrazoDefesa = acaoLido.PrazoNovaAcao;
                comunicado.DataControleDefesa = comunicado.DataAtualizacao;
            }

            return comunicado;
        }

        public bool PodeArquivar(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Comunicado não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.SituacaoValorID != ESituacaoComunicado.GERADO)
            {
                AdicionarMensagem($"Comunicado não pode ser arquivado, pois situação está diferente de {ESituacaoComunicado.GERADO.Descricao()}!",
                                  ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        private bool ValidarArquivar(int id, string justificativa, int? motivoFiscalizacaoArquivamentoID)
        {
            if (!PodeArquivar(id))
                return EhValido;

            if (!motivoFiscalizacaoArquivamentoID.HasValue)
            {
                AdicionarMensagem("Informe o motivo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(justificativa))
            {
                AdicionarMensagem("Informe uma justificativa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido = EhValido;
        }

        public void Arquivar(int id, string justificativa, int? motivoFiscalizacaoArquivamentoID, string enderecoDaAplicacao)
        {
            if (!ValidarArquivar(id, justificativa, motivoFiscalizacaoArquivamentoID))
                return;

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;
            Entidade.SituacaoValorID = ESituacaoComunicado.ARQUIVADO;
            Entidade.JustificativaArquivamento = justificativa;
            Entidade.MotivoFiscalizacaoArquivamentoID = motivoFiscalizacaoArquivamentoID;

            var historico = historicoComunicadoFiscalizacaoBusiness.MontarArquivado(Entidade.DataAtualizacao.Value,
                                                                            UsuarioLogado.UsuarioID,
                                                                            Entidade.SituacaoValorID,
                                                                            Entidade.JustificativaArquivamento,
                                                                            Entidade.MotivoFiscalizacaoArquivamentoID.Value);
            Entidade.HistoricoComunicados.Add(historico);

            EhValido = Atualizar(Entidade);

            if (EhValido)
            {
                AdicionarMensagem("Comunicado arquivado com sucesso!", ETipoMensagem.SUCESSO);

                if (string.IsNullOrEmpty(Entidade.Email)) return;

                var link = MontarLinkVisualizarComunicadoPorLink(enderecoDaAplicacao, Entidade.Numero.ToString());
                var protocolo = Entidade.Protocolo.ProtocoloFormatado;

                EnviarEmail(Entidade.Email, ETipoMensagemPadrao.Email_Comunicado_Aviso_Arquivado, mensagemPadraoBusiness, new object[] { protocolo, link });

            }
            else
                AdicionarMensagem("Não foi possível arquivar o comunicado!", ETipoMensagem.ERRO);
        }

        public bool Atualizar(ComunicadoFiscalizacao comunicado)
        {
            return repository.Atualizar(comunicado);
        }

        private void RegistarLeituraNoECREA(string numero)
        {
            if (UsuarioLogado == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o usuário logado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            var comunicado = ObterPorNumero(numero);

            if ((UsuarioLogado.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA && UsuarioLogado.CNPJ != comunicado.CpfCnpj) ||
                (UsuarioLogado.PerfilID != (int)EPerfil.EMPRESA_DO_SISTEMA && UsuarioLogado.CPF != comunicado.CpfCnpj))
            {
                EhValido = false;
                AdicionarMensagem("Você não tem permissão para visualizar esse comunicado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            // se já leu, nao registra novamente
            if (comunicado.DataLeituraECrea.HasValue)
                return;

            comunicado.DataLeituraECrea = Now;
            comunicado.SituacaoEnvioValorID = ESituacaoEnvioComunicado.LIDO_NO_ECREA;

            comunicado.DataAtualizacao = comunicado.DataLeituraECrea;
            comunicado.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            comunicado = ComputarPrazoDefesa(comunicado, EAcaoComunicadoFiscalizacao.Lido_no_sistema_ou_lido_por_e___mail);
            var computarPrazoDefesa = comunicado.DiasPrazoDefesa.HasValue;

            var h = historicoComunicadoFiscalizacaoBusiness.MontarLidoNoECrea(comunicado.DataLeituraECrea.Value, comunicado.UsuarioAtualizacaoID.Value, computarPrazoDefesa ? comunicado.DiasPrazoDefesa : null);
            comunicado.HistoricoComunicados.Add(h);

            EhValido = repository.Atualizar(comunicado);

            if (!EhValido)
            {
                EhValido = false;
                AdicionarMensagem("Erro ao registrar leitura!", ETipoMensagem.ERRO);
            }
        }

        private void RegistarLeituraPorEmail(string numero)
        {
            var comunicado = ObterPorNumero(numero);

            if (comunicado == null)
            {
                AdicionarMensagem("Comunicado não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            // se já leu, nao registra novamente // o usuario pode acessar pelo link ainda
            if (comunicado.DataLeituraEmail.HasValue)
                return;

            comunicado.DataLeituraEmail = Now;
            comunicado.SituacaoEnvioValorID = ESituacaoEnvioComunicado.LIDO_POR_E___MAIL;

            comunicado.DataAtualizacao = comunicado.DataLeituraEmail;
            comunicado.UsuarioAtualizacaoID = UsuarioSistemaID;

            comunicado = ComputarPrazoDefesa(comunicado, EAcaoComunicadoFiscalizacao.Lido_no_sistema_ou_lido_por_e___mail);
            var computarPrazoDefesa = comunicado.DiasPrazoDefesa.HasValue;

            var h = historicoComunicadoFiscalizacaoBusiness.MontarLidoPorEmail(comunicado.DataLeituraEmail.Value, comunicado.UsuarioAtualizacaoID.Value, computarPrazoDefesa ? comunicado.DiasPrazoDefesa : null);
            comunicado.HistoricoComunicados.Add(h);

            EhValido = repository.Atualizar(comunicado);

            if (!EhValido)
            {
                EhValido = false;
                AdicionarMensagem("Erro ao registrar leitura!", ETipoMensagem.ERRO);
            }
        }

        private bool EstadoValidoInformarDataEnvioPostagem(InformarDataEnvioPostagemPoco model, EnderecoFiscalizacaoBusiness enderecoFiscalizacaoBusiness, ComunicadoFiscalizacao comunicado)
        {
            if (model.ComunicadoFiscalizacaoID == 0 || comunicado == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o comunicado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            if (!model.DataEnvioPostagem.HasValue || model.DataEnvioPostagem.Value == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data de Envio/Postagem!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (model.DataEnvioPostagem.Value.Date > Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data de Envio/Postagem não pode ser maior que o dia de hoje!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (model.DataEnvioPostagem.Value.Date < comunicado.DataCadastro.Date)
            {
                EhValido = false;
                AdicionarMensagem($"A Data de Envio/Postagem não pode ser menor que a da geração do comunicado do dia {comunicado.DataCadastro.ToShortDateString()}!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (model.InformarEnderecoDiferenteDoComunicado)
            {
                if (model.EnderecoComunicado == null)
                {
                    EhValido = false;
                    AdicionarMensagem("Informe o endereço para o envio do comunicado!"
                        + "<br />Para salvar uma Caixa Postal, é necessário clicar no botão 'Cadastrar Caixa Postal' antes de clicar em 'Salvar'."
                        , ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
                else
                {
                    enderecoFiscalizacaoBusiness.EhValido = true;
                    enderecoFiscalizacaoBusiness.Entidade = model.EnderecoComunicado;
                    enderecoFiscalizacaoBusiness.Validar();

                    if (!enderecoFiscalizacaoBusiness.EhValido)
                        AdicionarMensagens(enderecoFiscalizacaoBusiness.ObterMensagens());

                    EhValido = EhValido ? enderecoFiscalizacaoBusiness.EhValido : EhValido;
                }
            }

            return EhValido;
        }

        private bool PodeApontar(int id, string observacao)
        {
            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                AdicionarMensagem("Somente funcionários do CREA-MS podem fazer apontamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;

            }
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Apontamento não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (!Entidade.PodeApontarNoHistorico)
            {
                AdicionarMensagem($"A situação {Entidade.SituacaoValorID.Descricao() } do comunicado não permite apontamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (string.IsNullOrEmpty(observacao))
            {
                AdicionarMensagem("Informe a observação!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public void Apontar(int id, string observacao)
        {
            if (!PodeApontar(id, observacao)) return;

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = Now;
            var historico = historicoComunicadoFiscalizacaoBusiness.CriarHistorico(UsuarioLogado.UsuarioID, Now,
                EAcaoHistoricoComunicado.ANDAMENTO_DO_COMUNICADO);
            historico.ObservacaoJustificativaArquivamento = observacao;
            Entidade.HistoricoComunicados.Add(historico);
            EhValido = Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Apontamento realizado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível Apontar no comunicado!", ETipoMensagem.ERRO);

        }
    }
}
