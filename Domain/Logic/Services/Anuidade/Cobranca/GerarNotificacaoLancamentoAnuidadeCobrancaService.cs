namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Anuidade.Cobranca;
    using ConstantTypes.Cadastro;
    using Entities.Anuidade.Cobranca;
    using Entities.Anuidade.Poco.Cobranca;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class AnuidadeCobrancaService
    {
        public GerarDocumentoAnuidadeCobrancaPoco ObterParaGerarNotificacaoLancamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var gerarNotificacaoLancamentoAnuidadeCobrancaPoco = new GerarDocumentoAnuidadeCobrancaPoco();
            var anuidadeCobranca = ObterPorIDVerificandoSePodeAcessarInformacao(anuidadeCobrancaID, usuarioLogado);
            if (!anuidadeCobranca.EhValido)
            {
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.EhValido = false;
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AdicionarMensagens(anuidadeCobranca.ObterMensagens());
                return gerarNotificacaoLancamentoAnuidadeCobrancaPoco;
            }

            anuidadeCobranca.VerificaSePodeGerarNotificacaoLancamento(usuarioLogado);
            if (!anuidadeCobranca.EhValido)
            {
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.EhValido = false;
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AdicionarMensagens(anuidadeCobranca.ObterMensagens());
                return gerarNotificacaoLancamentoAnuidadeCobrancaPoco;
            }

            var mensagemPadrao = ObterMensagemPadraoNotificacaoLancamento(anuidadeCobranca);
            if (!mensagemPadrao.EhValido)
            {
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.EhValido = false;
                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AdicionarMensagens(mensagemPadrao.ObterMensagens());
                return gerarNotificacaoLancamentoAnuidadeCobrancaPoco;
            }

            gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AnuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            gerarNotificacaoLancamentoAnuidadeCobrancaPoco.TextoDocumento = mensagemPadrao.MensagemFormatada;
            return gerarNotificacaoLancamentoAnuidadeCobrancaPoco;
        }

        public AnuidadeCobranca GerarNotificacaoLancamento(GerarDocumentoAnuidadeCobrancaPoco gerarNotificacaoLancamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterPorIDVerificandoSePodeAcessarInformacao(gerarNotificacaoLancamentoAnuidadeCobrancaPoco.AnuidadeCobrancaID, usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            gerarNotificacaoLancamentoAnuidadeCobrancaPoco.TipoDocumentoValorID = ETipoDocumentoAnuidadeCobranca.Notificação_de_Lançamento_de_Cobrança_de_Anuidade;
            gerarNotificacaoLancamentoAnuidadeCobrancaPoco.EstadoValido();
            if (!gerarNotificacaoLancamentoAnuidadeCobrancaPoco.EhValido)
            {
                anuidadeCobranca.EhValido = false;
                anuidadeCobranca.AdicionarMensagens(gerarNotificacaoLancamentoAnuidadeCobrancaPoco.ObterMensagens());
                return anuidadeCobranca;
            }

            anuidadeCobranca.VerificaSePodeGerarNotificacaoLancamento(usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            using (var transacao = new TransactionScope())
            {
                var protocoloOficio = _protocoloService.GerarProtocolo(ETipoProtocolo.Ofício);
                if (!protocoloOficio.EhValido)
                {
                    anuidadeCobranca.EhValido = false;
                    anuidadeCobranca.AdicionarMensagens(protocoloOficio.ObterMensagens());
                    return anuidadeCobranca;
                }

                gerarNotificacaoLancamentoAnuidadeCobrancaPoco.UsuarioAssinatura = _usuarioRepository.ObterPorID(gerarNotificacaoLancamentoAnuidadeCobrancaPoco.UsuarioAssinaturaID);
                anuidadeCobranca = GerarProcessoAdmDocumentoNotificacaoLancamentoComSolicitacaoDeAssinatura(protocoloOficio, anuidadeCobranca, gerarNotificacaoLancamentoAnuidadeCobrancaPoco, usuarioLogado);
                if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

                anuidadeCobranca.GerarNotificacaoLancamentoComHistorico(protocoloOficio, gerarNotificacaoLancamentoAnuidadeCobrancaPoco, usuarioLogado);
                if (!anuidadeCobranca.EhValido)
                {
                    anuidadeCobranca.LimparMensagem(ETipoMensagem.SUCESSO);
                    return anuidadeCobranca;
                }

                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                if (anuidadeCobranca.EhValido) transacao.Complete();
            }

            anuidadeCobranca.AdicionarMensagem(anuidadeCobranca.EhValido ? $"Notificação de Lançamento Nº {anuidadeCobranca.UltimaAnuidadeCobrancaNotificacao.Protocolo.ProtocoloFormatado} gerada com sucesso!" : "Não foi possível gerar a Notificação de Lançamento!", anuidadeCobranca.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return anuidadeCobranca;
        }

        private MensagemPadrao ObterMensagemPadraoNotificacaoLancamento(AnuidadeCobranca anuidadeCobranca)
        {
            var enderecoCorrespondencia = anuidadeCobranca.EnderecoCorrespondencia;
            var parametros = new List<object>
            {
                anuidadeCobranca.NomeProfissionalEmpresa,
                anuidadeCobranca.CpfCnpjProfissionalEmpresa.FormatarIeCpfCnpj()
            };

            var enderecoStr = string.Empty;
            if (enderecoCorrespondencia?.EhCaixaPostal ?? false)
            {
                enderecoStr += $"<li><strong>ENDERE&Ccedil;O</strong>: Caixa Postal {enderecoCorrespondencia.CaixaPostal}</strong> <strong>CEP</strong>: {enderecoCorrespondencia.Cep.FormatarCep()}</li>";
                enderecoStr += $"<li><strong>CIDADE/ESTADO</strong>: {enderecoCorrespondencia.Municipio.Nome}/{enderecoCorrespondencia.Municipio.UnidadeFederativa.UF}</li>";
            }
            else
            {
                enderecoStr += $"<li><strong>ENDERE&Ccedil;O</strong>: {enderecoCorrespondencia?.Logradouro}, {enderecoCorrespondencia?.Numero} <strong>COMPLEMENTO</strong>: {enderecoCorrespondencia?.Complemento} <strong>CEP</strong>: {enderecoCorrespondencia?.Cep.FormatarCep()}</li>";
                enderecoStr += $"<li><strong>BAIRRO</strong>: {enderecoCorrespondencia?.Bairro} <strong>CIDADE/ESTADO</strong>: {enderecoCorrespondencia?.Municipio?.Nome}/{enderecoCorrespondencia?.Municipio?.UnidadeFederativa?.UF}</li>";
            }

            parametros.Add(enderecoStr);
            parametros.Add($"{string.Join(" e ", anuidadeCobranca.ExerciciosAtivos.Select(e => e.Exercicio).OrderBy(e => e))}");
            parametros.Add(Today.ToShortDateString());

            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Notificação_de_Lançamento_de_Cobrança_de_Anuidade, parametros.ToArray());
            return mensagemPadrao;
        }
        private AnuidadeCobranca GerarProcessoAdmDocumentoNotificacaoLancamentoComSolicitacaoDeAssinatura(Protocolo protocoloOficio, AnuidadeCobranca anuidadeCobranca, GerarDocumentoAnuidadeCobrancaPoco gerarDespachoCancelamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumentoNotificacaoLancamento = new ProcessoAdmDocumento(anuidadeCobranca.ProcessoAdministrativoID,
             $"Notificação de Lançamento Nº {protocoloOficio.ProtocoloFormatado}",
                 gerarDespachoCancelamentoAnuidadeCobrancaPoco.TextoDocumento.Replace("NumeroOficio", protocoloOficio.ProtocoloFormatado).Replace("UsuarioAssinatura", gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinatura?.Nome)
                
            );
            anuidadeCobranca = GerarProcessoAdmDocumentoComSolicitacaoDeAssinatura(anuidadeCobranca, processoAdmDocumentoNotificacaoLancamento, gerarDespachoCancelamentoAnuidadeCobrancaPoco, usuarioLogado);
            return anuidadeCobranca;
        }
    }
}