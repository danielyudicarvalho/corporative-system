namespace Domain.Logic.Entities.Receituario.Externa
{
    using System.Collections.Generic;
    using Architecture;
    using ConstantTypes.Cadastro;

    public class ReceitaAgroExternaRecomendacaoTecnica : BaseEntity
    {
        public ReceitaAgroExternaRecomendacaoTecnica()
        {
            Mensagens = new List<ReceitaAgroExternaSituacaoMensagem>();
        }

        public int ReceitaAgroExternaRecomendacaoTecnicaID { get; set; }
        public int ReceitaAgroExternaID { get; set; }
        public int DiagnosticoIDIAGRO { get; set; }
        public bool DiagnosticoValidarIagro { get; set; }

        public string NomePopularDiagnostico { get; set; }
        public int ProdutoIDIAGRO { get; set; }
        public bool ProdutoValidarIagro { get; set; }

        public decimal AreaTratar { get; set; }
        public decimal Dose { get; set; }

        public int UnidadeMedidaDoseID { get; set; }
        public short IntervaloSeguranca { get; set; }
        public decimal QuantidadeTotal { get; set; }
        public int UnidadeMedidaTotalID { get; set; }
        public decimal VolumeCalda { get; set; }
        public int UnidadeMedidaVolumeCaldaID { get; set; }

        public int ModalidadeIDIAGRO { get; set; }
        public bool ModalidadeValidarIagro { get; set; }

        public short NumeroAplicacao { get; set; }
        public string EpocaAplicacao { get; set; }
        public string Observacao { get; set; }

        public int ClasseAgronomicaIDIAGRO { get; set; }
        public bool ClasseAgronomicaValidarIagro { get; set; }
        public string InstrucoesAplicacaoAerea { get; set; }
        public bool ValidarNoWebServiceDaIAGRO => DiagnosticoValidarIagro || ProdutoValidarIagro || ModalidadeValidarIagro || ClasseAgronomicaValidarIagro;


        //Propriedades não mapedas
        public string DiagnosticoDescricao { get; set; }
        public string ProdutoDescricao { get; set; }
        public string ClasseAgronomicaDescricao { get; set; }
        public string ClasseToxicologicaDescricao { get; set; }
        public int? ClasseToxicologicaIDIAGRO { get; set; }
        public string ModalidadeDescricao { get; set; }


        public virtual ReceitaAgroExterna ReceitaAgroExterna { get; set; }
        
        public virtual ICollection<ReceitaAgroExternaSituacaoMensagem> Mensagens { get; set; }


        public override bool EstadoValido()
        {
            if (DiagnosticoIDIAGRO <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Diagnóstico_IAGRO_não_informado);

            if (string.IsNullOrWhiteSpace(NomePopularDiagnostico))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Nome_Popular_Diagnóstico_não_informado);
            else if (NomePopularDiagnostico.Length > 100)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Nome_Popular_Diagnóstico_aceita_no_máximo_100_caracteres);

            if (ProdutoIDIAGRO <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Produto_IAGRO_não_informado);

            if (AreaTratar <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Área_Tratar_não_informada);

            if (Dose <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Dose_não_informada);

            if (UnidadeMedidaDoseID <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_da_Dose_não_informada);

            if (IntervaloSeguranca <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Intervalo_de_Segurança_não_informado);

            if (QuantidadeTotal <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Quantidade_Total_não_informada);

            if (UnidadeMedidaTotalID <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_da_Quantidade_Total_não_informada);

            if (VolumeCalda <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Volume_de_Calda_não_informado);

            if (UnidadeMedidaVolumeCaldaID <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Unidade_de_Medida_do_Volume_de_Calda_não_informada);

            if (ModalidadeIDIAGRO <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Modalidade_IAGRO_não_informada);

            if (NumeroAplicacao <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Número_Aplicação_não_informado);

            if (string.IsNullOrWhiteSpace(EpocaAplicacao))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Época_Aplicação_não_informada);
            else if (EpocaAplicacao.Length > 100)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Época_Aplicação_aceita_no_máximo_100_caracteres);

            if (string.IsNullOrWhiteSpace(Observacao))
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Observação_não_informada);
            else if (Observacao.Length > 200)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Observação_aceita_no_máximo_200_caracteres);

            if (ClasseAgronomicaIDIAGRO <= 0)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Classe_Agronômica_IAGRO_não_informada);

            if (!string.IsNullOrWhiteSpace(InstrucoesAplicacaoAerea) && InstrucoesAplicacaoAerea.Length > 256)
                AdicionarQuebraDeRegra(EMensagemValidacaoReceitaAgroExternaRecomendacaoTecnica.Instruções_Aplicação_Aérea_aceita_no_máximo_256_caracteres);

            return EhValido;
        }
    }
}