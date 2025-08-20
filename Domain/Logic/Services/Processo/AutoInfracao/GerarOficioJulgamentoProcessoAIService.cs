namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo;
    using ConstantTypes.Processo.AutoInfracao;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.Processo.AutoInfracao;
    using Entities.Processo.AutoInfracao.Julgamento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAIJulgamentoOficio CarregarTextoPadraoGerarOficioJulgamento(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAIJulgamentoOficio = new ProcessoAIJulgamentoOficio();
            var processoAutoInfracao = ObterParaGerarOficio(processoAutoInfracaoID, usuarioLogado);
            if (!processoAutoInfracao.EhValido)
            {
                processoAIJulgamentoOficio.EhValido = false;
                processoAIJulgamentoOficio.AdicionarMensagens(processoAutoInfracao.ObterMensagens());
                return processoAIJulgamentoOficio;
            }

            processoAIJulgamentoOficio = processoAutoInfracao.ProcessoAIJulgamentoValido.ObterUltimoOficioPorUsuarioCadastro(usuarioLogado.UsuarioID);
            if (processoAIJulgamentoOficio != null && processoAIJulgamentoOficio.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.PENDENTE) return processoAIJulgamentoOficio;

            if (processoAIJulgamentoOficio != null && processoAIJulgamentoOficio.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
            {
                processoAIJulgamentoOficio.AdicionarQuebraDeRegra("O ofício já foi finalizado!");
                return processoAIJulgamentoOficio;
            }

            processoAIJulgamentoOficio = new ProcessoAIJulgamentoOficio();
            var mensagemPadraoRelato = ObterOficioPadrao(processoAutoInfracao);
            if (!mensagemPadraoRelato.EhValido)
            {
                processoAIJulgamentoOficio.EhValido = false;
                processoAIJulgamentoOficio.AdicionarMensagens(mensagemPadraoRelato.ObterMensagens());
                return processoAIJulgamentoOficio;
            }

            processoAIJulgamentoOficio.ProcessoAdmDocumento = new ProcessoAdmDocumento { Texto = mensagemPadraoRelato.MensagemFormatada };
            return processoAIJulgamentoOficio;
        }

        public ProcessoAutoInfracao SalvarOficio(int processoAutoInfracaoID, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = EstadoValidoSalvarOuSalvarEmitindoOficio(processoAutoInfracaoID, processoAIJulgamentoOficio, usuarioLogado, false);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = DocumentoSalvarOficio(processoAutoInfracao, processoAIJulgamentoOficio, usuarioLogado);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem("Ofício salvo com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem("Não foi possível salvar o ofício!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao SalvarEmitindoOficio(int processoAutoInfracaoID, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = EstadoValidoSalvarOuSalvarEmitindoOficio(processoAutoInfracaoID, processoAIJulgamentoOficio, usuarioLogado, true);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                processoAutoInfracao = DocumentoSalvarEmitindoOficio(processoAutoInfracao, processoAIJulgamentoOficio, usuarioLogado);
                if (!processoAutoInfracao.EhValido)
                {
                    processoAutoInfracao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return processoAutoInfracao;
                }

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido) transacao.Complete();
            }

            if (processoAutoInfracao.EhValido)
                processoAutoInfracao.AdicionarMensagem("Ofício salvo e emitido com sucesso!", ETipoMensagem.SUCESSO);
            else
                processoAutoInfracao.AdicionarMensagem("Não foi possível salvar e emitir o ofício!", ETipoMensagem.ERRO);

            return processoAutoInfracao;
        }

        private ProcessoAutoInfracao ObterParaGerarOficio(int processoAutoInfracaoID, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.VerificaSePodeGerarOficio(usuarioLogado);
            return processoAutoInfracao;
        }
        private MensagemPadrao ObterOficioPadrao(ProcessoAutoInfracao processoAutoInfracao)
        {
            ETipoMensagemPadrao eTipoMensagemPadrao;
            var enderecoCorrespondencia = processoAutoInfracao.ObterAutuado().Pessoa.ObterEnderecoCorrespondencia();
            var parametros = new List<object>
            {
                $"{Today.Day} de {((EMes)Today.Month).Descricao()} de {Today.Year}",
                processoAutoInfracao.ObterAutuado().Nome
            };

            var enderecoStr = string.Empty;
            if (enderecoCorrespondencia.EhCaixaPostal)
            {
                enderecoStr += $"<li><strong>ENDERE&Ccedil;O</strong>: Caixa Postal {enderecoCorrespondencia.CaixaPostal}</strong> <strong>CEP</strong>: {enderecoCorrespondencia.Cep.FormatarCep()}</li>";
                enderecoStr += $"<li><strong>CIDADE/ESTADO</strong>: {enderecoCorrespondencia.Municipio.Nome}/{enderecoCorrespondencia.Municipio.UnidadeFederativa.UF}</li>";
            }
            else
            {
                enderecoStr += $"<li><strong>ENDERE&Ccedil;O</strong>: {enderecoCorrespondencia.Logradouro}, {enderecoCorrespondencia.Numero} <strong>COMPLEMENTO</strong>: {enderecoCorrespondencia.Complemento} <strong>CEP</strong>: {enderecoCorrespondencia.Cep.FormatarCep()}</li>";
                enderecoStr += $"<li><strong>BAIRRO</strong>: {enderecoCorrespondencia.Bairro} <strong>CIDADE/ESTADO</strong>: {enderecoCorrespondencia.Municipio.Nome}/{enderecoCorrespondencia.Municipio.UnidadeFederativa.UF}</li>";
            }

            parametros.Add(enderecoStr);
            parametros.Add(processoAutoInfracao.ProcessoAdministrativo.NumeroProtocoloFormatado);

            var comDefesa = processoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID == ENivelInstanciaProcesso.Primeira_Instância && processoAutoInfracao.TipoProcessoValorID == ETipoProcessoAutoInfracao.Com_Defesa
                            || processoAutoInfracao.ObterRecursoAtivosPorInstanciaJulgadora(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID).Any();

            if (processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID == ESituacaoPenalidade.Arquivamento)
            {
                parametros.Add($"{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? "à" : "ao")} {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? $" - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.SiglaArea}" : string.Empty)}");
                eTipoMensagemPadrao = ETipoMensagemPadrao.Ofício_Arquivamento;
            }
            else if (processoAutoInfracao.ProcessoAIJulgamentoValido.SituacaoPenalidadeValorID == ESituacaoPenalidade.Nulidade)
            {
                parametros.Add($"{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? "à" : "ao")} {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? $" - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.SiglaArea}" : string.Empty)}");
                eTipoMensagemPadrao = ETipoMensagemPadrao.Ofício_Nulidade;
            }
            else if (processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Plenário_do_CONFEA)
            {
                parametros.Add($"{processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor:C} ({processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor.EscreverValorMonetarioPorExtenso()})");
                eTipoMensagemPadrao = ETipoMensagemPadrao.Ofício_Confea;
            }
            else if (comDefesa)
            {
                parametros.Add($"{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? "à" : "ao")} {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? $" - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.SiglaArea}" : string.Empty)}");
                parametros.Add($"{processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor:C} ({processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor.EscreverValorMonetarioPorExtenso()})");
                parametros.Add($"ao {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.Descricao}{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? $" - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.SiglaArea}" : string.Empty)}");
                eTipoMensagemPadrao = ETipoMensagemPadrao.Ofício_Defesa;
            }
            else
            {
                parametros.Add($"{processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor:C} ({processoAutoInfracao.ProcessoAIJulgamentoValido.Titulo.Valor.EscreverValorMonetarioPorExtenso()})");
                parametros.Add($"ao {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.Descricao}{(processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.TipoInstanciaJulgadoraValorID == ETipoInstanciaJulgadora.Câmara ? $" - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.ProcessoAIProximaInstanciaJulgadora?.SiglaArea}" : string.Empty)}");
                eTipoMensagemPadrao = ETipoMensagemPadrao.Ofício_Revel;
            }

            var relatoPadraoRelato = _mensagemPadraoService.ObterMensagemPadraoAtiva(eTipoMensagemPadrao, parametros.ToArray());
            if (relatoPadraoRelato.EhValido) return relatoPadraoRelato;

            relatoPadraoRelato.AdicionarQuebraDeRegra("Não foi possível obter o texto padrão para o ofício!");
            return relatoPadraoRelato;
        }
        private ProcessoAutoInfracao EstadoValidoSalvarOuSalvarEmitindoOficio(int processoAutoInfracaoID, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado, bool emitindoOficio)
        {
            var processoAutoInfracao = ObterParaGerarOficio(processoAutoInfracaoID, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAIJulgamentoOficio.DataCadastro = Now;
            processoAIJulgamentoOficio.UsuarioCadastroID = usuarioLogado.UsuarioID;
            if (emitindoOficio)
                processoAIJulgamentoOficio.EstadoValidoSalvarEmitindo();
            else
                processoAIJulgamentoOficio.EstadoValido();

            if (processoAIJulgamentoOficio.EhValido) return processoAutoInfracao;

            processoAutoInfracao.EhValido = false;
            processoAutoInfracao.AdicionarMensagens(processoAIJulgamentoOficio.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao DocumentoSalvarOficio(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado)
        {
            var oficio = processoAutoInfracao.ProcessoAIJulgamentoValido.ObterUltimoOficioPorUsuarioCadastro(usuarioLogado.UsuarioID);
            processoAIJulgamentoOficio.ProcessoAdmDocumento = new ProcessoAdmDocumento
            (
                 processoAutoInfracao.ProcessoAdministrativoID,
                 $"Ofício Nº (NumeroOficio) - {processoAutoInfracao.ProcessoAIJulgamentoValido.NivelInstanciaValorID.Descricao()} - {processoAutoInfracao.ProcessoAIJulgamentoValido.ProcessoAIInstanciaJulgadora.Descricao}",
                 processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto
            );
            if (processoAIJulgamentoOficio.Protocolo != null)
            {
                processoAIJulgamentoOficio.ProcessoAdmDocumento.Titulo = processoAIJulgamentoOficio.ProcessoAdmDocumento.Titulo.Replace("(NumeroOficio)", processoAIJulgamentoOficio.Protocolo.ProtocoloFormatado);
                processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto = processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto.Replace("(NumeroOficio)", processoAIJulgamentoOficio.Protocolo.ProtocoloFormatado);
            }

            if (oficio == null || oficio.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.EXCLUÍDO)
            {
                processoAIJulgamentoOficio.ProcessoAdmDocumento = _documentoProcessoAdmService.NovoDocumento(processoAIJulgamentoOficio.ProcessoAdmDocumento, usuarioLogado);
                if (!processoAIJulgamentoOficio.ProcessoAdmDocumento.EhValido)
                {
                    processoAutoInfracao.EhValido = false;
                    processoAutoInfracao.AdicionarMensagens(processoAIJulgamentoOficio.ProcessoAdmDocumento.ObterMensagens());
                    return processoAutoInfracao;
                }
                processoAIJulgamentoOficio.ProcessoAdmDocumentoID = processoAIJulgamentoOficio.ProcessoAdmDocumento.ProcessoAdmDocumentoID;

                if (oficio == null)
                    processoAutoInfracao.ProcessoAIJulgamentoValido.Oficios.Add(processoAIJulgamentoOficio);
                else
                {
                    oficio.ProcessoAdmDocumento = processoAIJulgamentoOficio.ProcessoAdmDocumento;
                    oficio.ProcessoAdmDocumentoID = processoAIJulgamentoOficio.ProcessoAdmDocumentoID;
                }
            }
            else
            {
                if (oficio.ProcessoAdmDocumento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO)
                {
                    processoAutoInfracao.AdicionarQuebraDeRegra("O ofício não pode ser salvo, pois o documento foi finalizado no Processo Administrativo!");
                    return processoAutoInfracao;
                }

                oficio.ProcessoAdmDocumento.Texto = processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto;
                oficio.ProcessoAdmDocumento.Titulo = processoAIJulgamentoOficio.ProcessoAdmDocumento.Titulo;
                oficio.ProcessoAdmDocumento = _documentoProcessoAdmService.AlterarDocumento(oficio.ProcessoAdmDocumento, usuarioLogado);
                if (!oficio.ProcessoAdmDocumento.EhValido)
                {
                    processoAutoInfracao.EhValido = false;
                    processoAutoInfracao.AdicionarMensagens(processoAIJulgamentoOficio.ProcessoAdmDocumento.ObterMensagens());
                    return processoAutoInfracao;
                }
            }

            oficio?.Alterar(processoAIJulgamentoOficio, usuarioLogado.UsuarioID);
            return processoAutoInfracao;
        }
        private ProcessoAutoInfracao DocumentoSalvarEmitindoOficio(ProcessoAutoInfracao processoAutoInfracao, ProcessoAIJulgamentoOficio processoAIJulgamentoOficio, UsuarioLogado usuarioLogado)
        {
            var processoAdmControleAssinatura = new ProcessoAdmControleAssinatura
            {
                TipoAssinaturaValorID = processoAIJulgamentoOficio.TipoAssinaturaValorID ?? 0,
                UsuarioDeveAssinarID = processoAIJulgamentoOficio.UsuarioDeveAssinarID ?? 0,
                UsuarioAssinador = _usuarioRepository.ObterPorID(processoAIJulgamentoOficio.UsuarioDeveAssinarID ?? 0)
            };

            processoAIJulgamentoOficio = GerarProtocoloOficio(processoAIJulgamentoOficio);
            if (!processoAIJulgamentoOficio.EhValido)
            {
                processoAutoInfracao.EhValido = false;
                processoAutoInfracao.AdicionarMensagens(processoAIJulgamentoOficio.ObterMensagens());
                return processoAutoInfracao;
            }

            var usuarioAssinatura = processoAdmControleAssinatura.UsuarioAssinador.Nome;
            if (processoAdmControleAssinatura.UsuarioAssinador.PessoaFisica is ProfissionalSistema profissionalSistema)
                usuarioAssinatura = $"{string.Join(", ", profissionalSistema.TitulosValidos.Select(titulo => titulo.TituloProfissional.Abreviacao))} {processoAdmControleAssinatura.UsuarioAssinador.Nome}";

            processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto = processoAIJulgamentoOficio.ProcessoAdmDocumento.Texto.Replace("UsuarioAssinatura", usuarioAssinatura);
            processoAutoInfracao = DocumentoSalvarOficio(processoAutoInfracao, processoAIJulgamentoOficio, usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            var oficio = processoAutoInfracao.ProcessoAIJulgamentoValido.ObterUltimoOficioPorUsuarioCadastro(usuarioLogado.UsuarioID);
            oficio.ProcessoAdmDocumento = _documentoProcessoAdmService.Finalizar(oficio.ProcessoAdmDocumento, usuarioLogado);
            if (!oficio.ProcessoAdmDocumento.EhValido)
            {
                processoAutoInfracao.EhValido = false;
                processoAutoInfracao.AdicionarMensagens(oficio.ProcessoAdmDocumento.ObterMensagens());
                return processoAutoInfracao;
            }

            processoAdmControleAssinatura.ProcessoAdmDocumentoID = oficio.ProcessoAdmDocumentoID;
            processoAutoInfracao.ProcessoAdministrativo = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(processoAutoInfracao.ProcessoAdministrativoID, new List<int> { oficio.UsuarioDeveAssinarID ?? 0 }, processoAdmControleAssinatura, usuarioLogado);
            if (processoAutoInfracao.ProcessoAdministrativo.EhValido) return processoAutoInfracao;

            processoAutoInfracao.EhValido = false;
            processoAutoInfracao.AdicionarMensagens(processoAutoInfracao.ProcessoAdministrativo.ObterMensagens());
            return processoAutoInfracao;
        }
        private ProcessoAIJulgamentoOficio GerarProtocoloOficio(ProcessoAIJulgamentoOficio processoAIJulgamentoOficio)
        {
            processoAIJulgamentoOficio.Protocolo = _protocoloService.GerarProtocolo(ETipoProtocolo.Ofício);
            if (!processoAIJulgamentoOficio.Protocolo.EhValido)
            {
                processoAIJulgamentoOficio.EhValido = false;
                processoAIJulgamentoOficio.AdicionarMensagens(processoAIJulgamentoOficio.Protocolo.ObterMensagens());
                return processoAIJulgamentoOficio;
            }

            processoAIJulgamentoOficio.ProtocoloID = processoAIJulgamentoOficio.Protocolo.ProtocoloID;
            return processoAIJulgamentoOficio;
        }
    }
}