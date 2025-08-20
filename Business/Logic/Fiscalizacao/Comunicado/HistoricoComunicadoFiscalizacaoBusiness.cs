namespace Business.Logic.Fiscalizacao.Comunicado
{
    using System;
    using System.Collections.Generic;
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using static System.DateTime;
    using Domain.Logic.ConstantTypes.Fiscalizacao;

    public class HistoricoComunicadoFiscalizacaoBusiness : BaseBusiness<HistoricoComunicadoFiscalizacao>
    {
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

        public HistoricoComunicadoFiscalizacao CriarHistorico(int usuarioCadastroID, DateTime dataHistorico, EAcaoHistoricoComunicado acaoHistoricoValorID, ESituacaoComunicado? situacaoComunicado = null)
        {
            return new HistoricoComunicadoFiscalizacao
            {
                UsuarioCadastroID = usuarioCadastroID,
                DataHistorico = dataHistorico,
                AcaoHistoricoValorID = acaoHistoricoValorID,
                SituacaoValorID = situacaoComunicado
            };
        }

        public List<HistoricoComunicadoFiscalizacao> MontarHistoricosApresentarDefesa(ComunicadoFiscalizacao comunicado, DefesaComunicadoFiscalizacao defesa, int usuarioID)
        {
            List<HistoricoComunicadoFiscalizacao> historicos = new List<HistoricoComunicadoFiscalizacao>();

            if (!string.IsNullOrWhiteSpace(defesa.DefesaRecurso.Email) && comunicado.Email != defesa.DefesaRecurso.Email)
            {

                var historicoEmail = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.E___MAIL_ALTERADO);
                historicoEmail.Email = defesa.DefesaRecurso.Email;
                historicos.Add(historicoEmail);
            }

            var historicoDefese = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.DEFESA_APRESENTADA, comunicado.SituacaoValorID);
            historicoDefese.DefesaComunicadoFiscalizacao = defesa;
            historicoDefese.DiasPrazoDefesa = comunicado.DiasPrazoDefesa;
            historicos.Add(historicoDefese);

            return historicos;
        }

        public HistoricoComunicadoFiscalizacao MontarNovoEnvioDeComunicadoPorEmail(DateTime dataHistorico, int usuarioID, string email)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.ENVIADO_POR_E___MAIL);
            historico.Email = email;
            historico.SituacaoEnvioValorID = ESituacaoEnvioComunicado.ENVIADO_POR_E___MAIL;
            return historico;
        }

        public HistoricoComunicadoFiscalizacao MontarLidoNoECrea(DateTime dataHistorico, int usuarioID, int? diasPrazoDefesa)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.LIDO_NO_ECREA);
            historico.DiasPrazoDefesa = diasPrazoDefesa;
            historico.SituacaoEnvioValorID = ESituacaoEnvioComunicado.LIDO_NO_ECREA;
            return historico;
        }

        public HistoricoComunicadoFiscalizacao MontarLidoPorEmail(DateTime dataHistorico, int usuarioID, int? diasPrazoDefesa)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.LIDO_POR_E___MAIL);
            historico.DiasPrazoDefesa = diasPrazoDefesa;
            historico.SituacaoEnvioValorID = ESituacaoEnvioComunicado.LIDO_POR_E___MAIL;
            return historico;
        }

        public HistoricoComunicadoFiscalizacao MontarArquivado(DateTime dataHistorico, int usuarioID, ESituacaoComunicado situacaoComunicado, string justificativa, int motivoFiscalizacaoArquivamentoID)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.ARQUIVADO, situacaoComunicado);
            historico.ObservacaoJustificativaArquivamento = justificativa;
            historico.MotivoFiscalizacaoArquivamentoID = motivoFiscalizacaoArquivamentoID;
            return historico;
        }

        public List<HistoricoComunicadoFiscalizacao> MontarAnaliseDefesaDeferir(DateTime dataHistorico, int usuarioID, ESituacaoComunicado situacaoComunicado, int defesaComunicadoFiscalizacaoID)
        {
            var historicos = new List<HistoricoComunicadoFiscalizacao>();

            // HISTORICO ANALISE
            var hAnalise = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.DEFESA_JULGADA);
            hAnalise.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            historicos.Add(hAnalise);

            // HISTORICO ARQUIVADO

            var hArquivado = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.ARQUIVADO, situacaoComunicado);
            hArquivado.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            historicos.Add(hArquivado);

            return historicos;
        }

        public HistoricoComunicadoFiscalizacao MontarAnaliseDefesaIndeferir(DateTime dataHistorico, int usuarioID, ESituacaoComunicado situacaoComunicado, int defesaComunicadoFiscalizacaoID)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.DEFESA_JULGADA, situacaoComunicado);
            historico.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            return historico;
        }

        public HistoricoComunicadoFiscalizacao MontarAnaliseDefesaProrrogar(DateTime dataHistorico, int usuarioID, ESituacaoComunicado situacaoComunicado, int diasPrazoDefesa, int defesaComunicadoFiscalizacaoID)
        {
            var historico = CriarHistorico(usuarioID, dataHistorico, EAcaoHistoricoComunicado.DEFESA_JULGADA, situacaoComunicado);
            historico.DiasPrazoDefesa = diasPrazoDefesa;
            historico.DefesaComunicadoFiscalizacaoID = defesaComunicadoFiscalizacaoID;
            return historico;
        }

        public List<HistoricoComunicadoFiscalizacao> MontarHistoricosInformarDataEnvioPostagem(ComunicadoFiscalizacao comunicado, InformarDataEnvioPostagemPoco model, int usuarioID, int? enderecoFiscalizacaoIDAntigo = null)
        {
            List<HistoricoComunicadoFiscalizacao> historicos = new List<HistoricoComunicadoFiscalizacao>();

            if (model.InformarEnderecoDiferenteDoComunicado)
            {
                var historicoEmdereco = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.ENDEREÇO_ALTERADO);
                historicoEmdereco.EnderecoFiscalizacaoID = enderecoFiscalizacaoIDAntigo;
                historicos.Add(historicoEmdereco);
            }

            var historico = CriarHistorico(usuarioID, Now, EAcaoHistoricoComunicado.POSTADO_NOS_CORREIOS);
            historico.EnderecoFiscalizacaoID = comunicado.EnderecoFiscalizacaoID;
            historico.SituacaoEnvioValorID = ESituacaoEnvioComunicado.POSTADO;
            historicos.Add(historico);

            return historicos;
        }

        public List<HistoricoComunicadoFiscalizacao> MontarHistoricosGerarComunicado(ComunicadoFiscalizacao comunicado, bool enviouEmail)
        {
            var historicos = new List<HistoricoComunicadoFiscalizacao>();

            var historico = CriarHistorico(comunicado.UsuarioCadastroID, comunicado.DataCadastro, EAcaoHistoricoComunicado.GERADO, comunicado.SituacaoValorID);
            historico.EnderecoFiscalizacaoID = comunicado.EnderecoFiscalizacaoID;
            historicos.Add(historico);

            if (enviouEmail)
                historicos.Add(MontarNovoEnvioDeComunicadoPorEmail(comunicado.DataCadastro, comunicado.UsuarioCadastroID, comunicado.Email));

            return historicos;
        }
    }
}
