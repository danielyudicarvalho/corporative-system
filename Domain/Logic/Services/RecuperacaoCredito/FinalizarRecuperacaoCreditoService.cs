namespace Domain.Logic.Services.RecuperacaoCredito
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro.Arquivo;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Processo.Administrativo;
    using Entities.Processo.Administrativo.Documento;
    using Entities.RecuperacaoCredito;
    using System.Collections.Generic;
    using System.Transactions;

    public partial class RecuperacaoCreditoService
    {
        public RecuperacaoCredito SalvarPasso5(int recuperacaoCreditoID, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var recuperacaoCredito = ObterPorIDValidandoPasso(recuperacaoCreditoID, EPassoRecuperacaoCredito.Passo_5________Finalizar);
            if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

            using (var ts = new TransactionScope())
            {
                var processoAdministrativo = AnexarTermo(ref recuperacaoCredito, anexo, nomeBanco, usuarioLogado);
                if (!recuperacaoCredito.EhValido) return recuperacaoCredito;

                SolicitarAssinatura(ref recuperacaoCredito, ref processoAdministrativo, usuarioLogado);
                if (!processoAdministrativo.EhValido) return recuperacaoCredito;

                recuperacaoCredito.SalvarDadosPasso5(processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID, usuarioLogado.UsuarioID);
                if (!recuperacaoCredito.EstadoValido()) return recuperacaoCredito;

                if (_repository.Atualizar(recuperacaoCredito))
                {
                    recuperacaoCredito.AdicionarMensagem("Passo 5 salvo com sucesso, o Termo de Confissão está aguardando assinatura!", ETipoMensagem.SUCESSO);
                    ts.Complete();
                }
                else
                    recuperacaoCredito.AdicionarQuebraDeRegra("Não foi possível salvar o passo 5!");
            }

            return recuperacaoCredito;
        }

        private ProcessoAdministrativo AnexarTermo(ref RecuperacaoCredito recuperacaoCredito, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var documento = _documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(recuperacaoCredito.ProcessoAdministrativo.ServicoID, ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                recuperacaoCredito.AdicionarMensagens(documento.ObterMensagens());
                recuperacaoCredito.EhValido = false;
                return null;
            }

            var processoAdministrativo = _documentoProcessoAdmService.AnexarDocumento(new ProcessoAdmDocumento(recuperacaoCredito.ProcessoAdministrativoID.Value, "Termo de Confissão", documento.DocumentoID, anexo), nomeBanco, usuarioLogado);
            if (processoAdministrativo.EhValido) return processoAdministrativo;

            recuperacaoCredito.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            recuperacaoCredito.EhValido = false;
            return processoAdministrativo;
        }
        private void SolicitarAssinatura(ref RecuperacaoCredito recuperacaoCredito, ref ProcessoAdministrativo processoAdministrativo, UsuarioLogado usuarioLogado)
        {
            var controleAssinaturas = new ProcessoAdmControleAssinatura(ETipoAssinaturaDocumento.LOGIN__SENHA, processoAdministrativo.ObterUltimoDocumentoAtivo().ProcessoAdmDocumentoID);
            var assinadoresID = new List<int>
            {
                recuperacaoCredito.UsuarioColaboradorCREAID.Value,
                recuperacaoCredito.UsuarioPrimeiraTestemunhaID.Value,
                recuperacaoCredito.UsuarioSegundaTestemunhaID.Value
            };

            if (recuperacaoCredito.UsuarioDevedorID.HasValue)
                assinadoresID.Add(recuperacaoCredito.UsuarioDevedorID.Value);

            if (recuperacaoCredito.UsuarioRepresentanteLegalID.HasValue)
                assinadoresID.Add(recuperacaoCredito.UsuarioRepresentanteLegalID.Value);

            processoAdministrativo = _documentoProcessoAdmService.SolicitarAssinaturaDocumento(recuperacaoCredito.ProcessoAdministrativoID.Value, assinadoresID, controleAssinaturas, usuarioLogado);
            if (processoAdministrativo.EhValido) return;

            recuperacaoCredito.AdicionarMensagens(processoAdministrativo.ObterMensagens());
            recuperacaoCredito.EhValido = false;
        }
    }
}