namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class ObraServicoArt : BaseEntity
    {
        public int ContratanteArtID { get; set; }
        public DateTime DataCelebracaoContrato { get; set; }
        public string NumeroContrato { get; set; }
        public int? ConvenioID { get; set; }
        public decimal CustoObraValorContrato { get; set; }
        public ETipoAcaoInstitucional? TipoAcaoInstitucionalValorID { get; set; }
        public string NumeroConvenio { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime PrevisaoTermino { get; set; }
        public string Finalidade { get; set; }
        public int? CodigoObraPublica { get; set; }
        public string NomeProprietario { get; set; }
        public ETipoContratante TipoProprietarioID { get; set; }
        public string CpfCnpjProprietario { get; set; }
        public bool? AtividadeRealizadaEscritorioProfissional { get; set; }
        public bool EhAposteriori { get; set; }
        public bool EhPericiaJudicial { get; set; }
        public int? FinalidadeArtID { get; set; }

        public virtual ContratanteArt ContratanteArt { get; set; }
        public virtual Convenio Convenio { get; set; }
        public virtual FinalidadeArt FinalidadeArt { get; set; }

        public virtual ICollection<EnderecoArt> Enderecos { get; set; } = new List<EnderecoArt>();

        public ObraServicoArt Clone()
        {
            return new ObraServicoArt
            {
                AtividadeRealizadaEscritorioProfissional = AtividadeRealizadaEscritorioProfissional,
                CodigoObraPublica = CodigoObraPublica,
                CpfCnpjProprietario = CpfCnpjProprietario,
                CustoObraValorContrato = CustoObraValorContrato,
                DataCelebracaoContrato = DataCelebracaoContrato,
                DataInicio = DataInicio,
                Finalidade = Finalidade,
                TipoProprietarioID = TipoProprietarioID,
                NomeProprietario = NomeProprietario,
                NumeroContrato = NumeroContrato,
                NumeroConvenio = NumeroConvenio,
                ConvenioID = ConvenioID,
                Convenio = Convenio,
                PrevisaoTermino = PrevisaoTermino,
                TipoAcaoInstitucionalValorID = TipoAcaoInstitucionalValorID,
                EhPericiaJudicial = EhPericiaJudicial,
                Enderecos = Enderecos.Select(e => e.Clone()).ToList(),
                FinalidadeArtID = FinalidadeArtID
            };
        }

        public string CpfCnpjNomeProprietarioFormatado()
        {
            return $"{CpfCnpjProprietario.FormatarIeCpfCnpj()} - {NomeProprietario}";
        }

        public bool PossuiConvenioValido()
        {
            return Convenio != null && Convenio.PodeSerUtilizado();
        }

        public void ValidarConvenio()
        {
            if (!ConvenioID.HasValue || Convenio.VerificaSePodeUtilizarPorArt(ContratanteArt.Art)) return;

            AdicionarMensagens(Convenio.ObterMensagens());
            EhValido = false;
        }

        public override bool EstadoValido()
        {
            ValidarDatasObraServico();

            ContratanteArt.Art.ValidarDatasContrato(DataInicio, PrevisaoTermino);
            if (!ContratanteArt.Art.EhValido)
            {
                AdicionarQuebrasDeRegra(ContratanteArt.Art.ObterMensagens());
                ContratanteArt.Art.LimparMensagem();
            }

            if (CustoObraValorContrato <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o custo da obra/valor do contrato!");

            if (TipoAcaoInstitucionalValorID.HasValue)
            {
                if (string.IsNullOrWhiteSpace(NumeroConvenio))
                    AdicionarQuebraDeRegra("Obrigatório informar o número do convênio quando o tipo de ação institucional for informado!");
                else
                {
                    if (Convenio == null)
                        AdicionarQuebraDeRegra("Convênio não é válido!");
                    else
                    {
                        Convenio.VerificaSePodeUtilizarPorArt(ContratanteArt.Art);
                        if (!Convenio.EhValido) AdicionarQuebrasDeRegra(Convenio.ObterMensagens());
                    }
                }
            }

            if (TipoProprietarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do proprietário!");

            if (string.IsNullOrWhiteSpace(NomeProprietario))
                AdicionarQuebraDeRegra("Obrigatório informar o proprietário!");

            if (!new[] { ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA, ETipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA }.Contains(TipoProprietarioID) && string.IsNullOrWhiteSpace(CpfCnpjProprietario))
                AdicionarQuebraDeRegra("Obrigatório informar o CPF/CNPJ do proprietário!");

            if (!string.IsNullOrWhiteSpace(CpfCnpjProprietario) && !CpfCnpjProprietario.ValidaCpfCnpj())
                AdicionarQuebraDeRegra("CPF/CNPJ do proprietário inválido!");

            if (FinalidadeArtID.HasValue && FinalidadeArt == null)
                AdicionarQuebraDeRegra("Não foi possível obter a finalidade!");
            else if (FinalidadeArt != null)
            {
                FinalidadeArt.VerificaSeEstaComSituacao(ESituacaoFinalidadeArt.ATIVA);
                if (!FinalidadeArt.EhValido) AdicionarQuebrasDeRegra(FinalidadeArt.ObterMensagens());
            }

            if (!string.IsNullOrEmpty(Finalidade) && Finalidade.Length > 500)
                AdicionarQuebraDeRegra("O campo Finalidade não pode ser maior que 500 caracteres!");

            if (!Enderecos.Any(e => !e.DeveExcluir()))
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um endereço!");
                return false;
            }

            var enderecosDuplicados = Enderecos.Where(e => !e.DeveExcluir()).GroupBy(e => e.ToString()).Where(e => e.Count() > 1).ToList();
            if (enderecosDuplicados.Any())
            {
                AdicionarQuebraDeRegra($"Os endereços {string.Join(", ", enderecosDuplicados.Select(e => e.First().ToString()))} estão duplicados!");
                return false;
            }

            foreach (var endereco in Enderecos.Where(e => !e.DeveExcluir()))
            {
                if (endereco.EstadoValido()) continue;

                AdicionarQuebrasDeRegra(endereco.ObterMensagens());
                break;
            }

            return EhValido;
        }

        internal void ValidarDatasObraServico()
        {
            if (DataCelebracaoContrato == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de celebração do contrato!");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de início!");
            else if (DataInicio < DataCelebracaoContrato)
                AdicionarQuebraDeRegra("A data de início não pode ser menor que a data de celebração do contrato!");

            if (PrevisaoTermino == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a previsão de término!");
            else if (PrevisaoTermino < DataInicio)
                AdicionarQuebraDeRegra("A data de previsão de término não pode ser menor que a data de início!");
        }

        internal void CopiarDadosObraServicoTela(ObraServicoArt dadosObraServicoTela)
        {
            DataCelebracaoContrato = dadosObraServicoTela.DataCelebracaoContrato;
            DataInicio = dadosObraServicoTela.DataInicio;
            PrevisaoTermino = dadosObraServicoTela.PrevisaoTermino;
            ContratanteArt.Art.EhAposteriori = dadosObraServicoTela.EhAposteriori;
            EhAposteriori = dadosObraServicoTela.EhAposteriori;
            EhPericiaJudicial = dadosObraServicoTela.EhPericiaJudicial;
            NumeroContrato = dadosObraServicoTela.NumeroContrato;
            CustoObraValorContrato = dadosObraServicoTela.CustoObraValorContrato;
            CodigoObraPublica = dadosObraServicoTela.CodigoObraPublica;
            TipoAcaoInstitucionalValorID = dadosObraServicoTela.TipoAcaoInstitucionalValorID;
            NumeroConvenio = dadosObraServicoTela.NumeroConvenio;
            Convenio = dadosObraServicoTela.Convenio;
            ConvenioID = dadosObraServicoTela.Convenio?.ConvenioID;
            TipoProprietarioID = dadosObraServicoTela.TipoProprietarioID;
            CpfCnpjProprietario = dadosObraServicoTela.CpfCnpjProprietario;
            NomeProprietario = dadosObraServicoTela.NomeProprietario;
            FinalidadeArtID = dadosObraServicoTela.FinalidadeArtID;
            Finalidade = dadosObraServicoTela.Finalidade;
            FinalidadeArt = dadosObraServicoTela.FinalidadeArt;
            AtividadeRealizadaEscritorioProfissional = dadosObraServicoTela.AtividadeRealizadaEscritorioProfissional;

            Enderecos.ToList().ForEach(endereco => endereco.MarcarParaExcluir());
            dadosObraServicoTela.Enderecos.ToList().ForEach(endereco => Enderecos.Add(endereco));
        }

        internal void InformarDadosDaComplementacao(ObraServicoArt obraServicoComplementar)
        {
            Finalidade = null;
            FinalidadeArtID = null;
            FinalidadeArt = null;

            if (obraServicoComplementar == null) return;

            if (!string.IsNullOrWhiteSpace(obraServicoComplementar.NumeroContrato))
                NumeroContrato = obraServicoComplementar.NumeroContrato;

            if (obraServicoComplementar.CustoObraValorContrato >= 0)
                CustoObraValorContrato = obraServicoComplementar.CustoObraValorContrato;

            if (obraServicoComplementar.DataCelebracaoContrato != MinValue)
                DataCelebracaoContrato = obraServicoComplementar.DataCelebracaoContrato;

            if (obraServicoComplementar.DataInicio != MinValue)
                DataInicio = obraServicoComplementar.DataInicio;

            if (obraServicoComplementar.PrevisaoTermino != MinValue)
                PrevisaoTermino = obraServicoComplementar.PrevisaoTermino;
        }
    }
}