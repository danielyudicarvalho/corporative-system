namespace Domain.Logic.Services.Processo.AutoInfracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Fiscalizacao.DefesaRecurso;
    using Entities.Processo.AutoInfracao;
    using System.Transactions;

    public partial class ProcessoAutoInfracaoService
    {
        public ProcessoAutoInfracao ObterParaApresentarRecurso(string numeroProtocolo, string cpfCnpj, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = _repository.ObterPorNumeroProtocoloCpfCnpjAutuado(numeroProtocolo, cpfCnpj);
            if (processoAutoInfracao == null)
            {
                processoAutoInfracao = new ProcessoAutoInfracao();
                processoAutoInfracao.AdicionarQuebraDeRegra($"O processo de Auto de Infração com o número {numeroProtocolo} para o CPF/CNPJ {cpfCnpj.FormatarIeCpfCnpj()} não foi localizado!");
                return processoAutoInfracao;
            }

            processoAutoInfracao.PodeApresentarRecurso(usuarioLogado);
            return processoAutoInfracao;
        }

        public ProcessoAutoInfracao ApresentarRecurso(int processoAutoInfracaoID, DefesaRecurso defesaRecurso, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao, UsuarioLogado usuarioLogado)
        {
            var processoAutoInfracao = ObterPorID(processoAutoInfracaoID);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            processoAutoInfracao.PodeApresentarRecurso(usuarioLogado);
            if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

            using (var transacao = new TransactionScope())
            {
                usuarioLogado = usuarioLogado ?? new UsuarioLogado { UsuarioID = BaseEntity.UsuarioSistemaID, Nome = "Sistema" };

                var recurso = _defesaRecursoService.ApresentarRecursoProcessoAI(processoAutoInfracao, defesaRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!recurso.EhValido)
                {
                    processoAutoInfracao.AdicionarMensagens(recurso.ObterMensagens());
                    processoAutoInfracao.EhValido = false;
                    return processoAutoInfracao;
                }

                processoAutoInfracao.ApresentarRecurso(recurso, usuarioLogado);
                if (!processoAutoInfracao.EhValido) return processoAutoInfracao;

                processoAutoInfracao.EhValido = _repository.Atualizar(processoAutoInfracao);
                if (processoAutoInfracao.EhValido)
                {
                    _enviarEmail.EnviarEmailNotificador(recurso.Email, ETipoMensagemPadrao.Defesa_Recepcionada_Fiscalização, new object[] { recurso.Protocolo.ProtocoloFormatado, $"{enderecoDaAplicacao}/ProcessoAutoInfracao/Visualizar/{processoAutoInfracao.ProcessoAutoInfracaoID}" });
                    processoAutoInfracao.AdicionarMensagem("Recurso apresentado com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                    processoAutoInfracao.AdicionarQuebraDeRegra("Não foi possível apresentar recurso!");
            }

            return processoAutoInfracao;
        }
    }
}