namespace Domain.Logic.Entities.GestaoDocumento
{
    using Administracao;
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class GeDocHistorico : BaseEntity
    {
        public GeDocHistorico() { }

        public GeDocHistorico(EAcaoGeDoc acao, GeDoc geDoc, GeDoc geDocEdicao, int usuarioID)
        {
            Documento = geDoc;
            AcaoValorID = acao;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            CriarHistoricoAcao(geDocEdicao);
        }

        public int GeDocHistoricoID { get; set; }
        public int GeDocID { get; set; }
        public EAcaoGeDoc AcaoValorID { get; set; }
        public int? AreaID { get; set; }
        public int? ServicoID { get; set; }
        public string Descricao { get; set; }
        public bool? PermiteConsultaExterna { get; set; }
        public bool? ExibirNoAcessoRapido { get; set; }
        public int? SumarioAnexoOriginalID { get; set; }
        public int? SumarioAnexoVisualizacaoID { get; set; }
        public ESituacaoGeDoc? SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual GeDoc Documento { get; set; }
        public virtual Area Area { get; set; }
        public virtual Servico Servico { get; set; }
        public virtual SumarioAnexo DocumentoOriginal { get; set; }
        public virtual SumarioAnexo DocumentoVisualizacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (AcaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            switch (AcaoValorID)
            {
                case EAcaoGeDoc.Passo_1________Dados_Documento:
                    EstadoValidoDadosDocumento();
                    break;
                case EAcaoGeDoc.Passo_2________Nível_Acesso:
                    EstadoValidoNivelAcesso();
                    break;
                case EAcaoGeDoc.Passo_3________Palavra_Chave:
                case EAcaoGeDoc.Revisar_Documento:
                    EstadoValidoAtualizarDocumentoOuRevisarDocumentoOuPalavraChave();
                    break;
                case EAcaoGeDoc.Atualizar_Documento:
                    EstadoValidoAtualizarDocumento();
                    break;
                case EAcaoGeDoc.Alteração_Nível_Acesso:
                case EAcaoGeDoc.Alteração_Palavra_Chave:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }

            return EhValido;
        }

        public bool HistoricoPodeSerDetalhado()
        {
            return new[]
            {
                EAcaoGeDoc.Passo_1________Dados_Documento,
                EAcaoGeDoc.Atualizar_Documento
            }.Contains(AcaoValorID) || AcaoValorID == EAcaoGeDoc.Revisar_Documento && (AreaID.HasValue || ServicoID.HasValue || SumarioAnexoOriginalID.HasValue || SumarioAnexoVisualizacaoID.HasValue);
        }

        private void CriarHistoricoAcao(GeDoc geDocEdicao)
        {
            switch (AcaoValorID)
            {
                case EAcaoGeDoc.Passo_1________Dados_Documento:
                    CriarHistoricoDadosDocumento(geDocEdicao);
                    break;
                case EAcaoGeDoc.Passo_2________Nível_Acesso:
                    CriarHistoricoInformarNivelAcesso(geDocEdicao);
                    break;
                case EAcaoGeDoc.Passo_3________Palavra_Chave:
                    CriarHistoricoPalavraChave();
                    break;
                case EAcaoGeDoc.Revisar_Documento:
                    CriarHistoricoRevisarDocumento(geDocEdicao);
                    break;
                case EAcaoGeDoc.Atualizar_Documento:
                    CriarHistoricoAtualizarDocumento();
                    break;
                case EAcaoGeDoc.Alteração_Nível_Acesso:
                    CriarHistoricoAlteracaoNivelAcessoOuInformarNivelAcesso(geDocEdicao);
                    break;
                case EAcaoGeDoc.Alteração_Palavra_Chave:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(AcaoValorID), AcaoValorID, null);
            }
        }

        private void CriarHistoricoAtualizarDocumento()
        {
            SituacaoValorID = Documento.SituacaoValorID;

            if (Documento.DocumentoSubstituto != null) return;

            PermiteConsultaExterna = Documento.PermiteConsultaExterna;
            ExibirNoAcessoRapido = Documento.ExibirNoAcessoRapido;
            Area = Documento.Area;
            Servico = Documento.Servico;
            Descricao = Documento.Descricao;
            DocumentoOriginal = Documento.DocumentoOriginal;
            DocumentoVisualizacao = Documento.DocumentoVisualizacao;
            SituacaoValorID = Documento.SituacaoValorID;
        }
        private void CriarHistoricoDadosDocumento(GeDoc geDocEdicao)
        {
            if (geDocEdicao == null)
            {
                Area = Documento.Area;
                Servico = Documento.Servico;
                Descricao = Documento.Descricao;
                DocumentoOriginal = Documento.DocumentoOriginal;
                DocumentoVisualizacao = Documento.DocumentoVisualizacao;
                SituacaoValorID = Documento.SituacaoValorID;
                return;
            }

            CriarHistoricoRevisarDocumentoOuAlteracaoDadosDocumento(geDocEdicao);
        }
        private void CriarHistoricoRevisarDocumento(GeDoc geDocEdicao)
        {
            SituacaoValorID = Documento.SituacaoValorID;
            if (geDocEdicao == null) return;

            CriarHistoricoRevisarDocumentoOuAlteracaoDadosDocumento(geDocEdicao);
        }
        private void CriarHistoricoRevisarDocumentoOuAlteracaoDadosDocumento(GeDoc geDocEdicao)
        {
            if (Documento.AreaID != geDocEdicao.AreaID)
                Area = geDocEdicao.Area;

            if (Documento.ServicoID != geDocEdicao.ServicoID)
                Servico = geDocEdicao.Servico;

            if (Documento.Descricao != geDocEdicao.Descricao)
                Descricao = geDocEdicao.Descricao;

            if (Documento.SumarioAnexoOriginalID != geDocEdicao.SumarioAnexoOriginalID)
                DocumentoOriginal = geDocEdicao.DocumentoOriginal;

            if (Documento.SumarioAnexoVisualizacaoID != geDocEdicao.SumarioAnexoVisualizacaoID)
                DocumentoVisualizacao = geDocEdicao.DocumentoVisualizacao;
        }
        private void CriarHistoricoInformarNivelAcesso(GeDoc geDocEdicao)
        {
            if (Documento.Historicos.All(h => h.AcaoValorID != EAcaoGeDoc.Passo_2________Nível_Acesso))
            {
                PermiteConsultaExterna = geDocEdicao.PermiteConsultaExterna;
                ExibirNoAcessoRapido = geDocEdicao.ExibirNoAcessoRapido;
                return;
            }

            CriarHistoricoAlteracaoNivelAcessoOuInformarNivelAcesso(geDocEdicao);
        }
        private void CriarHistoricoPalavraChave()
        {
            SituacaoValorID = Documento.SituacaoValorID;
        }
        private void CriarHistoricoAlteracaoNivelAcessoOuInformarNivelAcesso(GeDoc geDocEdicao)
        {
            if (Documento.PermiteConsultaExterna != geDocEdicao.PermiteConsultaExterna)
                PermiteConsultaExterna = geDocEdicao.PermiteConsultaExterna;

            if (Documento.ExibirNoAcessoRapido != geDocEdicao.ExibirNoAcessoRapido)
                ExibirNoAcessoRapido = geDocEdicao.ExibirNoAcessoRapido;
        }
        private void EstadoValidoDadosDocumento()
        {
            if (Documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_1________Dados_Documento)) return;

            if (Area == null)
                AdicionarQuebraDeRegra("Obrigatório informar a área!");

            if (Servico == null)
                AdicionarQuebraDeRegra("Obrigatório informar o serviço!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (DocumentoOriginal == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento original!");

            if (DocumentoVisualizacao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento para visualização!");

            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
        }
        private void EstadoValidoNivelAcesso()
        {
            if (Documento.Historicos.Any(h => h.AcaoValorID == EAcaoGeDoc.Passo_2________Nível_Acesso)) return;

            EstadoValidoAtualizarDocumentoOuNivelAcesso();
        }
        private void EstadoValidoAtualizarDocumento()
        {
            EstadoValidoAtualizarDocumentoOuRevisarDocumentoOuPalavraChave();
            if (Documento.DocumentoSubstituto != null) return;

            EstadoValidoAtualizarDocumentoOuNivelAcesso();

            if (Area == null)
                AdicionarQuebraDeRegra("Obrigatório informar a área!");

            if (Servico == null)
                AdicionarQuebraDeRegra("Obrigatório informar o serviço!");

            if (string.IsNullOrWhiteSpace(Descricao))
                AdicionarQuebraDeRegra("Obrigatório informar a descrição!");

            if (DocumentoOriginal == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento original!");

            if (DocumentoVisualizacao == null)
                AdicionarQuebraDeRegra("Obrigatório informar o documento para visualização!");
        }
        private void EstadoValidoAtualizarDocumentoOuNivelAcesso()
        {
            if (!PermiteConsultaExterna.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar se permite consulta externa!");

            if (!ExibirNoAcessoRapido.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar se será exibido no acesso rápido!");
        }
        private void EstadoValidoAtualizarDocumentoOuRevisarDocumentoOuPalavraChave()
        {
            if (!SituacaoValorID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");
        }
    }
}