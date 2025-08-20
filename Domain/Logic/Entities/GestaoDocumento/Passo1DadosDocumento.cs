namespace Domain.Logic.Entities.GestaoDocumento
{
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public partial class GeDoc
    {
        internal void ConfigurarCamposParaInserirDadosDocumento(int usuarioID)
        {
            Id = Guid.NewGuid();
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            UltimaAcaoValorID = EAcaoGeDoc.Passo_1________Dados_Documento;
            SituacaoValorID = ESituacaoGeDoc.PENDENTE;
        }

        public void EstadoValidoDadosDocumento()
        {
            if (Area == null)
                AdicionarQuebraDeRegra("Obrigatório informar a área!");
            else
            {
                Area.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
                if (!Area.EhValido) AdicionarQuebrasDeRegra(Area.ObterMensagens());
            }

            if (Servico == null)
                AdicionarQuebraDeRegra("Obrigatório informar o serviço!");
            else
            {
                Servico.VerificaSeEstaComSituacao(ESituacao.ATIVO);
                if (!Servico.EhValido) AdicionarQuebrasDeRegra(Servico.ObterMensagens());

                if (Area != null && Servico.AreaID != AreaID)
                    AdicionarQuebraDeRegra($"O serviço não pertence a área {Area}!");
            }

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (AnexoOriginal?.Arquivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento original!");

            if (AnexoVisualizacao?.Arquivo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento para visualização!");

            if (Id == Guid.Empty)
                AdicionarQuebraDeRegra("Obrigatório informar o UID!");

            if (UltimaAcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o último passo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");
        }

        public void CopiarDadosDocumentoTela(GeDoc dadosDocumento, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDoc.PENDENTE);
            if (!EhValido) return;

            AdicionarHistorico(EAcaoGeDoc.Passo_1________Dados_Documento, dadosDocumento, usuarioID);
            if (!EhValido) return;

            Area = dadosDocumento.Area;
            AreaID = dadosDocumento.AreaID;
            Servico = dadosDocumento.Servico;
            Descricao = dadosDocumento.Descricao;
            AnexoOriginal = dadosDocumento.AnexoOriginal;
            DocumentoOriginal = dadosDocumento.DocumentoOriginal;
            AnexoVisualizacao = dadosDocumento.AnexoVisualizacao;
            DocumentoVisualizacao = dadosDocumento.DocumentoVisualizacao;

            EstadoValidoAlterarDadosDocumento();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoGeDoc.Passo_1________Dados_Documento, usuarioID);
        }

        private void EstadoValidoAlterarDadosDocumento()
        {
            EstadoValidoDadosDocumento();
            if (!EhValido) return;

            if (DocumentoOriginal == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento original!");

            if (DocumentoVisualizacao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento para visualização!");
        }
    }
}