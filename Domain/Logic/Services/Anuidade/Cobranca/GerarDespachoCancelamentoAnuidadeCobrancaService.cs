namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Anuidade.Cobranca;
    using ConstantTypes.Cadastro;
    using Entities.Anuidade.Cobranca;
    using Entities.Anuidade.Poco.Cobranca;
    using Entities.Autenticacao;
    using Entities.Cadastro;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class AnuidadeCobrancaService
    {
        public GerarDocumentoAnuidadeCobrancaPoco ObterParaGerarDespachoCancelamento(int anuidadeCobrancaID, UsuarioLogado usuarioLogado)
        {
            var gerarDocumentoAnuidadeCobrancaPoco = new GerarDocumentoAnuidadeCobrancaPoco();
            var anuidadeCobranca = ObterPorIDVerificandoSePodeAcessarInformacao(anuidadeCobrancaID, usuarioLogado);
            if (!anuidadeCobranca.EhValido)
            {
                gerarDocumentoAnuidadeCobrancaPoco.EhValido = false;
                gerarDocumentoAnuidadeCobrancaPoco.AdicionarMensagens(anuidadeCobranca.ObterMensagens());
                return gerarDocumentoAnuidadeCobrancaPoco;
            }

            anuidadeCobranca.VerificaSePodeGerarDespachoCancelamento(usuarioLogado);
            if (!anuidadeCobranca.EhValido)
            {
                gerarDocumentoAnuidadeCobrancaPoco.EhValido = false;
                gerarDocumentoAnuidadeCobrancaPoco.AdicionarMensagens(anuidadeCobranca.ObterMensagens());
                return gerarDocumentoAnuidadeCobrancaPoco;
            }

            var mensagemPadrao = ObterMensagemPadraoDespachoCancelamento(anuidadeCobranca);
            if (!mensagemPadrao.EhValido)
            {
                gerarDocumentoAnuidadeCobrancaPoco.EhValido = false;
                gerarDocumentoAnuidadeCobrancaPoco.AdicionarMensagens(mensagemPadrao.ObterMensagens());
                return gerarDocumentoAnuidadeCobrancaPoco;
            }

            gerarDocumentoAnuidadeCobrancaPoco.AnuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            gerarDocumentoAnuidadeCobrancaPoco.TextoDocumento = mensagemPadrao.MensagemFormatada;
            return gerarDocumentoAnuidadeCobrancaPoco;
        }
        public AnuidadeCobranca GerarDespachoCancelamento(GerarDocumentoAnuidadeCobrancaPoco gerarDespachoCancelamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = ObterPorIDVerificandoSePodeAcessarInformacao(gerarDespachoCancelamentoAnuidadeCobrancaPoco.AnuidadeCobrancaID, usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            gerarDespachoCancelamentoAnuidadeCobrancaPoco.TipoDocumentoValorID = ETipoDocumentoAnuidadeCobranca.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade;
            gerarDespachoCancelamentoAnuidadeCobrancaPoco.EstadoValido();
            if (!gerarDespachoCancelamentoAnuidadeCobrancaPoco.EhValido)
            {
                anuidadeCobranca.EhValido = false;
                anuidadeCobranca.AdicionarMensagens(gerarDespachoCancelamentoAnuidadeCobrancaPoco.ObterMensagens());
                return anuidadeCobranca;
            }

            anuidadeCobranca.VerificaSePodeGerarDespachoCancelamento(usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            using (var transacao = new TransactionScope())
            {
                gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinatura = _usuarioRepository.ObterPorID(gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinaturaID);
                anuidadeCobranca = GerarProcessoAdmDocumentoDespachoCancelamentoComSolicitacaoDeAssinatura(anuidadeCobranca, gerarDespachoCancelamentoAnuidadeCobrancaPoco, usuarioLogado);
                if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

                anuidadeCobranca.GerarDespachoCancelamentoComHistorico(gerarDespachoCancelamentoAnuidadeCobrancaPoco, usuarioLogado);
                if (!anuidadeCobranca.EhValido)
                {
                    anuidadeCobranca.LimparMensagem(ETipoMensagem.SUCESSO);
                    return anuidadeCobranca;
                }

                anuidadeCobranca.EhValido = _repository.Atualizar(anuidadeCobranca);
                if (anuidadeCobranca.EhValido) transacao.Complete();
            }

            anuidadeCobranca.AdicionarMensagem(anuidadeCobranca.EhValido ? "Despacho de Cancelamento gerado com sucesso!" : "Não foi possível gerar o Despacho de Cancelamento!", anuidadeCobranca.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return anuidadeCobranca;
        }
        private MensagemPadrao ObterMensagemPadraoDespachoCancelamento(AnuidadeCobranca anuidadeCobranca)
        {
            var parametros = new object[]
            {
                anuidadeCobranca.NumeroRegistroProfissionalEmpresa,
                anuidadeCobranca.NomeProfissionalEmpresa,
                $"{string.Join(" e ", anuidadeCobranca.ExerciciosAtivos.Select(e => e.Exercicio).OrderBy(e => e))}",
                Today.ToShortDateString()
            };
            var mensagemPadrao = _mensagemPadraoService.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Despacho_de_Cancelamento_de_Cobrança_de_Anuidade, parametros);
            return mensagemPadrao;
        }
        private AnuidadeCobranca GerarProcessoAdmDocumentoDespachoCancelamentoComSolicitacaoDeAssinatura(AnuidadeCobranca anuidadeCobranca, GerarDocumentoAnuidadeCobrancaPoco gerarDespachoCancelamentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            var processoAdmDocumentoDespachoCancelamento = new ProcessoAdmDocumento(anuidadeCobranca.ProcessoAdministrativoID,
                 "Despacho de Cancelamento",
                 gerarDespachoCancelamentoAnuidadeCobrancaPoco.TextoDocumento.Replace("UsuarioAssinatura", gerarDespachoCancelamentoAnuidadeCobrancaPoco.UsuarioAssinatura?.Nome)
            );

            anuidadeCobranca = GerarProcessoAdmDocumentoComSolicitacaoDeAssinatura(anuidadeCobranca, processoAdmDocumentoDespachoCancelamento, gerarDespachoCancelamentoAnuidadeCobrancaPoco, usuarioLogado);
            return anuidadeCobranca;
        }
        private AnuidadeCobranca GerarProcessoAdmDocumentoComSolicitacaoDeAssinatura(AnuidadeCobranca anuidadeCobranca, ProcessoAdmDocumento processoAdmDocumento, GerarDocumentoAnuidadeCobrancaPoco gerarDocumentoAnuidadeCobrancaPoco, UsuarioLogado usuarioLogado)
        {
            processoAdmDocumento = _documentoProcessoAdministrativoService.NovoDocumento(processoAdmDocumento, usuarioLogado);
            if (!processoAdmDocumento.EhValido)
            {
                anuidadeCobranca.EhValido = false;
                anuidadeCobranca.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
                return anuidadeCobranca;
            }

            processoAdmDocumento = _documentoProcessoAdministrativoService.Finalizar(processoAdmDocumento, usuarioLogado);
            if (!processoAdmDocumento.EhValido)
            {
                anuidadeCobranca.EhValido = false;
                anuidadeCobranca.AdicionarMensagens(processoAdmDocumento.ObterMensagens());
                return anuidadeCobranca;
            }

            var processoAdmControleAssinatura = new ProcessoAdmControleAssinatura
            {
                TipoAssinaturaValorID = gerarDocumentoAnuidadeCobrancaPoco.TipoAssinaturaDocumentoValorID,
                UsuarioDeveAssinarID = gerarDocumentoAnuidadeCobrancaPoco.UsuarioAssinaturaID,
                ProcessoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID
            };
            anuidadeCobranca.ProcessoAdministrativo = _documentoProcessoAdministrativoService.SolicitarAssinaturaDocumento(anuidadeCobranca.ProcessoAdministrativoID, new List<int> { gerarDocumentoAnuidadeCobrancaPoco.UsuarioAssinaturaID }, processoAdmControleAssinatura, usuarioLogado);
            if (anuidadeCobranca.ProcessoAdministrativo.EhValido) return anuidadeCobranca;

            anuidadeCobranca.EhValido = false;
            anuidadeCobranca.AdicionarMensagens(anuidadeCobranca.ProcessoAdministrativo.ObterMensagens());
            return anuidadeCobranca;
        }
    }
}