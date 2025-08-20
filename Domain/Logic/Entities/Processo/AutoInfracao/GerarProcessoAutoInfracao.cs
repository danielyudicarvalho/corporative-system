namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using Administrativo.Documento;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Fiscalizacao;
    using ConstantTypes.Processo.AutoInfracao;
    using static System.DateTime;

    public partial class ProcessoAutoInfracao
    {
        public string EmailAutuadoGeracaoProcessoAI { get; set; }

        public void AdicionarDocumento(ProcessoAdmDocumento processoAdmDocumento, int usuarioID)
        {
            var documento = new ProcessoAIProcessoAdmDocumento(processoAdmDocumento, usuarioID);
            if (documento.EstadoValido())
            {
                Documentos.Add(documento);
                return;
            }

            AdicionarQuebrasDeRegra(documento.ObterMensagens());
        }

        public void EstadoValidoGerarApartirDoAI()
        {
            if (TipoProcessoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Informe o Tipo do Processo!");
                return;
            }

            if (!string.IsNullOrWhiteSpace(EmailAutuadoGeracaoProcessoAI) && !EmailAutuadoGeracaoProcessoAI.ValidaEmail())
            {
                AdicionarQuebraDeRegra("O E-mail está inválido!");
                return;
            }
        }

        public void GerarProcessoAI(UsuarioLogado usuarioLogado)
        {
            AutoInfracao.AtribuirSituacaoAdicionandoHistorico(ESituacaoAutoInfracao.PROCESSO_GERADO, EAcaoAutoInfracao.PROCESSO_GERADO, usuarioLogado.UsuarioID);
            if (!AutoInfracao.EhValido)
            {
                AdicionarQuebrasDeRegra(AutoInfracao.ObterMensagens());
                return;
            }

            Endereco = AutoInfracao.EnderecoAutuado.Clone();
            DataAutuacao = AutoInfracao.DataCadastro;
            FiscalAutuacaoID = AutoInfracao.FiscalPessoaID;
            IrregularidadeFiscalizadaID = AutoInfracao.IrregularidadeAtividadeResponsavelFichaVisita.IrregularidadeFiscalizadaID;
            ModalidadeValorID = AutoInfracao.ModalidadeValorID;

            DataRecebimentoProcesso = Now;
            ConfigurarCamposParaNovoProcesso(usuarioLogado.UsuarioID);
        }

        internal void ValidarNovoProcesso(UsuarioLogado usuarioLogado)
        {
            if (ProcessoAdministrativo == null)
            {
                AdicionarQuebraDeRegra("Processo Administrativo não encontrado!");
                return;
            }

            ProcessoAdministrativo.VerificaSePodeVincularAUmProcessoDeAutoInfracao(usuarioLogado);
            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            EstadoValido();
        }

        private void ConfigurarCamposParaNovoProcesso(int usuarioID)
        {
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoProcessoAutoInfracao.GERADO;
            AdicionarHistoricoAtualizarUltimaAcaoNoProcesso(EAcaoProcessoAutoInfracao.Novo, usuarioID);
        }
    }
}