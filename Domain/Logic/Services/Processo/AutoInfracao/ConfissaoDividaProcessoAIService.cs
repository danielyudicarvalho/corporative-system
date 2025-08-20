namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Financeiro.Boleto;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Confissao;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaInformarConfissaoDivida(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeInformarNovaConfissaoDivida();

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao ObterParaSolicitarAssinaturaConfissaoDivida(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeSolicitarAssinaturaConfissaoDivida();
            VerificaSeExisteUsuarioParaAssinarAConfissao(processoAutoInfracao);
            return processoAutoInfracao;
        }

        public Boleto ObterBoletoAutuadoPorNossoNumeroParaVincularAConfissaoDivida(int numeroParcela, string nossoNumero, ProcessoAutoInfracao processoAutoInfracao)
        {
            var boleto = _boletoRepository.ObterPorNossoNumero(nossoNumero);
            if (boleto != null)
            {
                boleto.VerificaSePodeSerVinculadoAConfissaoDivida(processoAutoInfracao, numeroParcela);
                return boleto;
            }

            boleto = new Boleto();
            var boletoGalera = _boletoSistemaLegadoRepository.ObterPorNossoNumero(nossoNumero);
            if (boletoGalera == null)
            {
                boleto.AdicionarQuebraDeRegra($"Não foi encontrado boleto para o nosso número {nossoNumero} da parcela {numeroParcela}!");
                return boleto;
            }

            if (boletoGalera.Cpf == processoAutoInfracao.ObterAutuado().CpfCnpj.RemoveMascara())
            {
                boleto.NossoNumero = nossoNumero;
                boleto.DataVencimento = boletoGalera.Vencimento ?? MinValue;
                boleto.Valor = boletoGalera.Valor;
                return boleto;
            }

            boleto.AdicionarQuebraDeRegra($"O nosso número {nossoNumero} da parcela {numeroParcela} não pertence ao autuado com o CPF/CNPJ {processoAutoInfracao.ObterAutuado().CpfCnpj.RemoveMascara().FormatarIeCpfCnpj()}!");
            return boleto;
        }

        public ProcessoAutoInfracao NovaConfissao(ProcessoAIConfissaoDivida confissaoDivida, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaInformarConfissaoDivida(confissaoDivida.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (confissaoDivida.Anexo == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra($"Obrigatório informar o Anexo do {ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração.Descricao()} !");
                return processoAutoInfracao;
            }

            ConfigurarParcelasNossoNumero(confissaoDivida, processoAutoInfracao);

            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao = SalvarOuAtualizarConfissao(processoAutoInfracao, confissaoDivida, nomeBanco, usuarioLogado, false, null);

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem("Termo de confissão da dívida gerado com sucesso!", ETipoMensagem.SUCESSO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao GerarTermoConfissao(ProcessoAIConfissaoDivida confissaoDivida, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaInformarConfissaoDivida(confissaoDivida.ProcessoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var confissaoCalculo = CalcularParcelamentoConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, confissaoDivida.QuantidadeParcela, usuarioLogado);
            if (!confissaoDivida.EhValido)
            {
                processoAutoInfracao.AdicionarMensagens(confissaoCalculo.ObterMensagens());
                processoAutoInfracao.EhValido = false;
                return processoAutoInfracao;
            }

            processoAutoInfracao.GerarTermoConfissao(confissaoCalculo, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (processoAutoInfracao.EhValido && _repository.Atualizar(processoAutoInfracao))
                processoAutoInfracao.AdicionarMensagem("Termo de confissão da dívida gerado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível gerar o termo de confissão da dívida");
                processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
            }

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao SolicitarAssinaturaConfissao(int processoAutoInfracaoID, int usuarioRepresentanteCreaID, int? usuarioRepresentanteAutuadoID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaSolicitarAssinaturaConfissaoDivida(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            if (anexo == null)
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Erro ao processar o relatório do termo de confissão de dívida!");
                return processoAutoInfracao;
            }

            if (!ValidarAutuado(processoAutoInfracao, usuarioRepresentanteAutuadoID)) return processoAutoInfracao;

            var usuariosAssinadores = ObterEValidarUsuariosAssinadores(processoAutoInfracao, usuarioRepresentanteCreaID, usuarioRepresentanteAutuadoID);
            if (usuariosAssinadores == null) return processoAutoInfracao;

            var confissao = processoAutoInfracao.ObterUltimaConfissaoDeDividaAtiva();
            confissao.Anexo = anexo;

            processoAutoInfracao = SalvarOuAtualizarConfissao(processoAutoInfracao, confissao, nomeBanco, usuarioLogado, true, usuariosAssinadores);
            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem("O termo de confissão da dívida já está disponível para assinatura do autuado ou seu representante legal.<br/>Para assinar basta acessar o menu: Processo > Assinador de Documentos.<br/> <a href=\"/ProcessoAdministrativo/Assinar/\"> Ou clique aqui </a>", ETipoMensagem.INFORMATIVO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao AlterarNossoNumeroParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            VerificaSeExisteParcelaAtivaComNossoNumeroEConfigurarParcela(processoAIConfissaoDividaParcelaTela, processoAutoInfracao);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeAlterarNossoNumeroParcelaConfissaoDivida(processoAIConfissaoDividaParcelaTela);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeAlterarNossoNumeroEAlterarNossoNumeroParcelaConfissaoDivida(processoAIConfissaoDividaParcelaTela, usuarioLogado.UsuarioID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem($"O novo nosso número {processoAIConfissaoDividaParcelaTela.NossoNumero} da parcela {processoAIConfissaoDividaParcelaTela.Numero} foi alterado com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem($"Não foi possível alterar o nosso número da parcela {processoAIConfissaoDividaParcelaTela.Numero}!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao InformarQuitacaoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var retornoBoletoSistemaLegado = !string.IsNullOrWhiteSpace(processoAIConfissaoDividaParcela.NossoNumero) ?
                _boletoRetornoSistemaLegadoRepository.ObterPorNossoNumero(processoAIConfissaoDividaParcela.NossoNumero) : null;
            processoAutoInfracao.InformarQuitacaoParcelaConfissaoDivida(processoAIConfissaoDividaParcela.Numero, usuarioLogado.UsuarioID, retornoBoletoSistemaLegado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem($"Parcela {processoAIConfissaoDividaParcela.Numero} baixada com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem($"Não foi possível baixar a parcela {processoAIConfissaoDividaParcela.Numero}!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao GerarSegundaViaBoletoParcelaConfissaoDivida(int processoAutoInfracaoID, ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeGerarSegundaViaBoletoParcelaConfissaoDivida(processoAIConfissaoDividaParcelaTela.Numero);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                var parcela = processoAutoInfracao.ObterParcelaAtivaPorNumero(processoAIConfissaoDividaParcelaTela.Numero);
                if (parcela.BoletoID.HasValue)
                {
                    var novoBoleto = processoAIConfissaoDividaParcelaTela.DataVencimento != MinValue ?
                        _boletoService.GerarSegundaVia(processoAIConfissaoDividaParcelaTela.DataVencimento, parcela.BoletoID.Value, usuarioLogado) :
                        _boletoService.GerarSegundaVia(parcela.BoletoID.Value, usuarioLogado);

                    if (!novoBoleto.EhValido)
                    {
                        processoAutoInfracao.EhValido = false;
                        processoAutoInfracao.AdicionarMensagens(novoBoleto.ObterMensagens());
                        return processoAutoInfracao;
                    }

                    parcela.SubstituirParcelaAposGerarSegundaViaBoleto(novoBoleto, usuarioLogado.UsuarioID);
                }
                else
                {
                    processoAutoInfracao.AdicionarMensagem("Para boleto do Sistema Legado à 2ª via não será gerada, um novo boleto manual deve ser emitido!", ETipoMensagem.INFORMATIVO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem($"2ª via de boleto da parcela {processoAIConfissaoDividaParcelaTela.Numero} gerada com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem($"Não foi possível a 2ª via do boleto da parcela {processoAIConfissaoDividaParcelaTela.Numero}!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao CancelarConfissao(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterParaCancelarConfissaoDivida(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var confissaoDivida = processoAutoInfracao.ObterUltimaConfissaoDeDividaAtiva();
            confissaoDivida.Cancelar(usuarioLogado.UsuarioID);
            if (!confissaoDivida.EhValido)
            {
                processoAutoInfracao.EhValido = false;
                processoAutoInfracao.AdicionarMensagens(confissaoDivida.ObterMensagens());
                return processoAutoInfracao;
            }
            processoAutoInfracao.AtribuirSituacao(ESituacaoProcessoAutoInfracao.JULGADO, usuarioLogado.UsuarioID);
            processoAutoInfracao = ExcluirDocumentoTermoEAtualizarProcesso(processoAutoInfracao, confissaoDivida, usuarioLogado);

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem("Termo de Confissão de Dívida cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                processoAutoInfracao.AdicionarMensagem("Não foi possível cancelar o Termo de Confissão de Dívida!", ETipoMensagem.ERRO);
                processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
            }

            return processoAutoInfracao;
        }

        public ProcessoAIConfissaoDivida CalcularParcelamentoConfissaoDivida(int processoAutoInfracaoID, int quantidadeDeParcelas, UsuarioLogado usuarioLogado)
        {
            var confissao = new ProcessoAIConfissaoDivida();
            var processo = ObterParaInformarConfissaoDivida(processoAutoInfracaoID);
            if (!processo.EhValido)
            {
                confissao.AdicionarMensagens(processo.ObterMensagens());
                confissao.EhValido = false;
                return confissao;
            }

            var titulo = _geraTituloProcessoAIService.GerarParcelamento(processo, quantidadeDeParcelas, usuarioLogado);
            if (titulo.EhValido)
                confissao = new ProcessoAIConfissaoDivida(titulo, usuarioLogado.UsuarioID);
            else
            {
                confissao.AdicionarMensagens(titulo.ObterMensagens());
                confissao.EhValido = false;
            }
            return confissao;
        }

        public decimal ObterValorTituloFinanceiroJulgamentoProcessoAI(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processo = ObterParaInformarConfissaoDivida(processoAutoInfracaoID);
            if (!processo.EhValido) return 0;


            return processo.ProcessoAIJulgamentoValido.TituloID.HasValue ? processo.ProcessoAIJulgamentoValido.Titulo.Valor : _geraTituloProcessoAIService.Gerar(processo, usuarioLogado).Valor;
        }
        private ProcessoAutoInfracao SalvarOuAtualizarConfissao(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIConfissaoDivida confissaoDivida, string nomeBanco, UsuarioLogado usuarioLogado, bool ehAssinatura, List<int> usuariosAssinadores)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(processoAutoInfracao.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_de_Auto_de_Infração);
            if (!documento.EhValido)
            {
                processoAutoInfracao.AdicionarMensagens(documento.ObterMensagens());
                processoAutoInfracao.EhValido = false;
                return processoAutoInfracao;
            }

            var processoAdmDocumento = new ProcessoAdmDocumento(
            
                processoAutoInfracao.ProcessoAdministrativoID,
                "Termo de Confissão de Dívida",
                 documento.DocumentoID,
                 confissaoDivida.Anexo
            );

            using (var ts = new TransactionScope())
            {
                var processoAdministrativo =
                    _documentoProcessoAdmService.AnexarDocumento(processoAdmDocumento, nomeBanco, usuarioLogado);
                if (!processoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagens(processoAdministrativo.ObterMensagens());
                    processoAutoInfracao.EhValido = false;
                    ts.Dispose();

                    return processoAutoInfracao;
                }

                confissaoDivida.ProcessoAdmDocumento = processoAdministrativo.ObterUltimoDocumentoAtivo();
                if (confissaoDivida.ProcessoAdmDocumento != null)
                    confissaoDivida.ProcessoAdmDocumentoID = confissaoDivida.ProcessoAdmDocumento.ProcessoAdmDocumentoID;

                if (ehAssinatura)
                {
                    var controleAssinatura = new ProcessoAdmControleAssinatura
                    {
                        ProcessoAdmDocumentoID = confissaoDivida.ProcessoAdmDocumento?.ProcessoAdmDocumentoID ?? 0,
                        TipoAssinaturaValorID = ETipoAssinaturaDocumento.LOGIN__SENHA
                    };

                    var processoAdm = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(
                        processoAutoInfracao.ProcessoAdministrativoID, usuariosAssinadores, controleAssinatura, usuarioLogado);

                    if (!processoAdm.EhValido)
                    {
                        processoAutoInfracao.AdicionarMensagens(processoAdm.ObterMensagens());
                        processoAutoInfracao.EhValido = false;
                        processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                        return processoAutoInfracao;
                    }

                    processoAutoInfracao.SolicitarAssinatura(confissaoDivida.ProcessoAdmDocumentoID ?? 0, usuarioLogado.UsuarioID);
                }
                else
                    processoAutoInfracao.NovaConfissao(confissaoDivida, usuarioLogado.UsuarioID);

                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido)
                    ts.Complete();
                else
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    ts.Dispose();
                }
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ExcluirDocumentoTermoEAtualizarProcesso(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIConfissaoDivida confissaoDivida, UsuarioLogado usuarioLogado)
        {
            using (var transacao = new TransactionScope())
            {
                if (confissaoDivida.ProcessoAdmDocumentoID.HasValue)
                    confissaoDivida.ProcessoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.ExcluirDocumento(confissaoDivida.ProcessoAdmDocumento, usuarioLogado);
                if (!confissaoDivida.ProcessoAutoInfracao.ProcessoAdministrativo.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagens(confissaoDivida.ProcessoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
                    processoAutoInfracao.EhValido = false;
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao ObterParaCancelarConfissaoDivida(int processoAutoInfracaoID)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeCancelarConfissaoDivida();
            return processoAutoInfracao;
        }
        private void ConfigurarParcelasNossoNumero(ProcessoAIConfissaoDivida confissaoDivida, ProcessoAutoInfracao processoAutoInfracao)
        {
            if (!confissaoDivida.Parcelas.Any())
            {
                processoAutoInfracao.AdicionarQuebraDeRegra("Informe ao menos uma parcela!");
                return;
            }

            foreach (var parcela in confissaoDivida.Parcelas.Where(p => !p.ParcelaEstaPaga))
            {
                if (_processoAIConfissaoDividaParcelaRepository.ExisteParcelaAtivaComNossoNumero(parcela.NossoNumero))
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra($"O nosso número {parcela.NossoNumero} já foi utilizado!");
                    return;
                }

                VerificaSeExisteParcelaAtivaComNossoNumeroEConfigurarParcela(parcela, processoAutoInfracao);
            }
        }
        private void VerificaSeExisteParcelaAtivaComNossoNumeroEConfigurarParcela(ProcessoAIConfissaoDividaParcela parcela, ProcessoAutoInfracao processoAutoInfracao)
        {
            if (_processoAIConfissaoDividaParcelaRepository.ExisteParcelaAtivaComNossoNumero(parcela.NossoNumero))
            {
                processoAutoInfracao.AdicionarQuebraDeRegra($"O nosso número {parcela.NossoNumero} já foi utilizado!");
                return;
            }

            var boleto = ObterBoletoAutuadoPorNossoNumeroParaVincularAConfissaoDivida(parcela.Numero, parcela.NossoNumero, processoAutoInfracao);
            if (boleto.EhValido)
            {
                parcela.BoletoID = boleto.BoletoID != 0 ? boleto.BoletoID : (int?)null;
                return;
            }

            processoAutoInfracao.EhValido = false;
            processoAutoInfracao.AdicionarMensagens(boleto.ObterMensagens());
        }
        private bool ValidarAutuado(ProcessoAutoInfracao processoAutoInfracao, int? usuarioRepresentanteAutuadoID)
        {
            var autuado = processoAutoInfracao.ObterAutuado();

            if (!autuado.ValidarInteressadoEhPessoaEPossuiEnderecoCorrespondencia())
            {
                processoAutoInfracao.AdicionarMensagens(autuado.ObterMensagens());
                processoAutoInfracao.EhValido = false;
            }

            if (autuado.CpfCnpj.ValidarCnpj() && (!usuarioRepresentanteAutuadoID.HasValue || usuarioRepresentanteAutuadoID <= 0))
                processoAutoInfracao.AdicionarQuebraDeRegra("É necessário informar o usuário representante legal da empresa para assinar o termo!");

            return processoAutoInfracao.EhValido;
        }
        private List<int> ObterEValidarUsuariosAssinadores(ProcessoAutoInfracao processoAutoInfracao, int usuarioRepresentanteCreaID, int? usuarioRepresentanteAutuadoID)
        {
            var autuado = processoAutoInfracao.ObterAutuado();

            var usuarioAssinador = autuado.TipoPessoa == ETipoPessoa.FÍSICA ? _usuarioRepository.ObterUsuarioPorPessoaID(autuado.PessoaID ?? 0) : _usuarioRepository.ObterPorID(usuarioRepresentanteAutuadoID ?? 0);

            if (usuarioAssinador == null)
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o usuário do Autuado ou seu representante para solicitar assinatura do termo!");
            else if (!usuarioAssinador.PessoaFisica.PossuiEnderecoCorrespondenciaAtivo())
                processoAutoInfracao.AdicionarQuebraDeRegra($"O usuário {usuarioAssinador.Nome} não possui endereço de correspondência!");

            var usuarioCrea = _usuarioRepository.ObterPorID(usuarioRepresentanteCreaID);

            if (usuarioCrea == null)
                processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível obter o usuário representante do CREA!");
            else if (!usuarioCrea.PessoaFisica.EhFuncionarioDoCrea)
                processoAutoInfracao.AdicionarQuebraDeRegra("O usuário representante do CREA deve pertencer alguma Área!");

            if (!processoAutoInfracao.EhValido) return null;

            var usuariosAssinadores = new List<int> { usuarioCrea?.UsuarioID ?? 0, usuarioAssinador?.UsuarioID ?? 0 };

            return usuariosAssinadores;
        }
        private void VerificaSeExisteUsuarioParaAssinarAConfissao(ProcessoAutoInfracao processoAutoInfracao)
        {
            var autuado = processoAutoInfracao.ObterAutuado();

            switch (autuado.TipoPessoa)
            {
                case ETipoPessoa.FÍSICA when !_usuarioRepository.ExisteUsuarioPorPessoaID(autuado.PessoaID ?? 0):
                    processoAutoInfracao.AdicionarQuebraDeRegra($"O autuado {autuado.CpfCnpj.FormatarIeCpfCnpj()} - {autuado.Nome} não possui usuário no sistema e-Crea para assinar o termo!");
                    break;
                case ETipoPessoa.JURÍDICA when !_usuarioRepository.ExisteUsuarioNoGrupoAcesso(autuado.PessoaID ?? 0):
                    processoAutoInfracao.AdicionarQuebraDeRegra($"O autuado {autuado.Nome} não possui usuário (representante legal) no sistema e-Crea para assinar o termo!");
                    break;
            }
        }
    }
}