namespace Application.ViewModel.GestaoDocumento.Manutencao
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaGeDocViewModel
    {
        public int GeDocID { get; set; }
        public Guid Id { get; set; }
        public int? GeDocSubstitutoID { get; set; }
        public int? GeDocSubstituidoID { get; set; }
        public int AreaID { get; set; }
        public int ServicoID { get; set; }
        public string Descricao { get; set; }
        public bool PermiteConsultaExterna { get; set; }
        public bool ExibirNoAcessoRapido { get; set; }
        public int SumarioAnexoOriginalID { get; set; }
        public int SumarioAnexoVisualizacaoID { get; set; }
        public DateTime? DataProximaRevisao { get; set; }
        public int? Versao { get; set; }
        public ESituacaoGeDoc SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public EAcaoGeDoc UltimaAcaoValorID { get; set; }
        public Guid SumarioAnexoVisualizacaoArquivoID { get; set; }
        public bool SumarioAnexoVisualizacaoEhPdf { get; set; }
        //public  string DocumentoSubstituto { get; set; }
        //public  string DocumentoSubstituido { get; set; }
        public string Area { get; set; }
        public string Servico { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public bool PodeSerAlterado { get; protected set; }

        public List<string> Palavras { get; set; } = new List<string>();
        public List<int> UsuariosAcessosRapidosAtivos { get; set; } = new List<int>();
        public List<int> UsuariosAcessosRapidosCancelados { get; set; } = new List<int>();

        public string ObterUltimoPassoAction()
        {
            switch (UltimaAcaoValorID)
            {
                case EAcaoGeDoc.Passo_1________Dados_Documento:
                    return "Passo2";
                case EAcaoGeDoc.Passo_2________Nível_Acesso:
                    return "Passo3";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool PodeMarcarComoAcessoRapido(int usuarioID)
        {
            throw new NotImplementedException();
        }
    }
}