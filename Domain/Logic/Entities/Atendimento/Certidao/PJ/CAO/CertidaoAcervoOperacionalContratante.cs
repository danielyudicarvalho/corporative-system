namespace Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO
{
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Galera;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class CertidaoAcervoOperacionalContratante : BaseEntity
    {

        public CertidaoAcervoOperacionalContratante() { }
        public CertidaoAcervoOperacionalContratante(ArtSistemaLegado artLegado, CertidaoAcervoOperacional certidaoAcervoOperacional)
        {
            CertidaoAcervoOperacional = certidaoAcervoOperacional;

            NomeContratante = artLegado.Contratante;
            CpfCnpjContratante = artLegado.CpfCnpjContratante;
            TipoContratante = artLegado.ObterTipoContratante();
            CustoObraValorContrato = artLegado.ValorContrato;

            Endereco = artLegado.EnderecoContratante;
            Bairro = artLegado.BairroContratante;
            Cep = artLegado.CepContratante;
            Cidade = artLegado.MunicipioContratante?.Cidade;
            UF = artLegado.MunicipioContratante?.Uf;

            foreach (var atividade in artLegado.Atividades)
                AdicionarAtividade(new CertidaoAcervoOperacionalContratanteAtividade(atividade, artLegado.Atividades.ToList().IndexOf(atividade) + 1));
        }

        public CertidaoAcervoOperacionalContratante(ContratanteArt contratanteArt, CertidaoAcervoOperacional certidaoAcervoOperacional)
        {
            CertidaoAcervoOperacional = certidaoAcervoOperacional;
            ContratanteArt = contratanteArt;
            ContratanteArtID = contratanteArt.ContratanteArtID;
            NomeContratante = contratanteArt.NomeContratante;
            CpfCnpjContratante = contratanteArt.CpfCnpjContratante;
            TipoContratante = contratanteArt.TipoContratanteValorID.Descricao();

            Endereco = contratanteArt.EnderecoArt?.ObterLogradouroNumero();
            Bairro = contratanteArt.EnderecoArt?.Bairro;
            Cep = contratanteArt.EnderecoArt?.Cep;
            Cidade = contratanteArt.EnderecoArt?.Municipio?.Descricao ?? contratanteArt.EnderecoArt?.Cidade;
            UF = contratanteArt.EnderecoArt?.Municipio?.UnidadeFederativa?.UF ??
                 $"{contratanteArt.EnderecoArt?.Estado}/{contratanteArt.EnderecoArt?.Pais.Sigla}";

            switch (contratanteArt.Art.TipoArtValorID)
            {
                case ETipoArt.MULTIPLA_MENSAL:
                    ConfigurarCamposEAtividadesMultiplaMensal();
                    break;
                case ETipoArt.CARGO__FUNÇÃO:
                    ConfigurarCamposEAtividadesCargoFuncao();
                    break;
                case ETipoArt.OBRA_SERVIÇO:
                    ConfigurarCamposEAtividadesObraServico();
                    break;
            }
        }


        public int CertidaoAcervoOperacionalContratanteID { get; set; }
        public int CertidaoAcervoOperacionalID { get; set; }
        public int? ContratanteArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public string TipoContratante { get; set; }
        public string NumeroContrato { get; set; }
        public decimal? CustoObraValorContrato { get; set; }
        public DateTime? DataInicio { get; set; }
        public string AcaoInstitucional { get; set; }
        public DateTime? PrevisaoTermino { get; set; }

        //campos novos
        public string Endereco { get; set; }
        public string Bairro { get; set; }
        public string Cep { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }

        public virtual CertidaoAcervoOperacional CertidaoAcervoOperacional { get; set; }
        public virtual ContratanteArt ContratanteArt { get; set; }

        public virtual ICollection<CertidaoAcervoOperacionalContratanteAtividade> Atividades { get; set; } = new List<CertidaoAcervoOperacionalContratanteAtividade>();


        internal CertidaoAcervoOperacionalContratante Clone()
        {
            return new CertidaoAcervoOperacionalContratante
            {
                ContratanteArtID = ContratanteArtID,
                NomeContratante = NomeContratante,
                CpfCnpjContratante = CpfCnpjContratante,
                TipoContratante = TipoContratante,
                NumeroContrato = NumeroContrato,
                CustoObraValorContrato = CustoObraValorContrato,
                DataInicio = DataInicio,
                AcaoInstitucional = AcaoInstitucional,
                PrevisaoTermino = PrevisaoTermino,
                Endereco = Endereco,
                Bairro = Bairro,
                Cep = Cep,
                Cidade = Cidade,
                UF = UF,
                Atividades = Atividades.Select(x => x.Clone()).ToList(),
            };
        }



        internal void AdicionarAtividade(CertidaoAcervoOperacionalContratanteAtividade atividade)
        {

            atividade.CertidaoAcervoOperacionalContratante = this;

            if (atividade.EstadoValido())
                Atividades.Add(atividade);
            else
                AdicionarQuebrasDeRegra(atividade.ObterMensagens());
        }

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(NomeContratante))
                AdicionarQuebraDeRegra($"Obrigatório informar o Nome do Contratante da ART n º {CertidaoAcervoOperacional?.Numero}!");

            if (CertidaoAcervoOperacional.OrigemArtValorID == EOrigemArt.Legado) return EhValido;

            if (!DataInicio.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Início!");

            if (ContratanteArtID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Contratante!");

            if (string.IsNullOrWhiteSpace(TipoContratante))
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo do Contratante!");

            if (ContratanteArt.Art.TipoArtValorID == ETipoArt.CARGO__FUNÇÃO)
                EstadoValidoCargoFuncao();
            else
                EstadoValidoObraServicoOuMultiplaMensal();

            return EhValido;
        }

        private void ConfigurarCamposEAtividadesMultiplaMensal()
        {
            NumeroContrato = ContratanteArt.ObraServicoArtMultiplaMensal.NumeroDocumento;
            CustoObraValorContrato = ContratanteArt.ObraServicoArtMultiplaMensal.ValorContrato;
            DataInicio = ContratanteArt.ObraServicoArtMultiplaMensal.DataInicio;
            AcaoInstitucional = ContratanteArt.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID.Descricao();
            PrevisaoTermino = ContratanteArt.ObraServicoArtMultiplaMensal.PrevisaoTermino;
            ConfigurarAtividadesMultiplaMensal();
        }
        private void ConfigurarCamposEAtividadesObraServico()
        {
            NumeroContrato = ContratanteArt.Art.Contratantes.First().ObraServicoArt.NumeroContrato;
            CustoObraValorContrato = ContratanteArt.Art.Contratantes.First().ObraServicoArt.CustoObraValorContrato;
            DataInicio = ContratanteArt.Art.Contratantes.First().ObraServicoArt.DataInicio;
            AcaoInstitucional = ContratanteArt.Art.Contratantes.First().ObraServicoArt.TipoAcaoInstitucionalValorID.Descricao();
            PrevisaoTermino = ContratanteArt.Art.Contratantes.First().ObraServicoArt.PrevisaoTermino;
            ConfigurarAtividadesObraServicoOuCargoFuncao();
        }
        private void ConfigurarCamposEAtividadesCargoFuncao()
        {
            DataInicio = ContratanteArt.Art.Contratantes.First().VinculoContratual.DataInicio;
            PrevisaoTermino = ContratanteArt.Art.Contratantes.First().VinculoContratual.PrevisaoTermino;
            ConfigurarAtividadesObraServicoOuCargoFuncao();
        }
        private void ConfigurarAtividadesMultiplaMensal()
        {
            var atividades = ContratanteArt.Art.AtividadesTecnicas.Where(a => ContratanteArt.QuantidadeAtividades.Any(qtd => qtd.AtividadeTecnicaArtID == a.AtividadeTecnicaArtID)).ToList();
            foreach (var atividadeTecnica in atividades)
            {
                var quantidade = ContratanteArt.QuantidadeAtividades.FirstOrDefault(qtd => qtd.AtividadeTecnicaArtID == atividadeTecnica.AtividadeTecnicaArtID)?.Quantidade ?? 0;
                var numero = ObterNumeroAtividade(atividades.ToList(), atividadeTecnica.AtividadeTecnicaArtID);

                AdicionarAtividade(new CertidaoAcervoOperacionalContratanteAtividade(atividadeTecnica, numero, quantidade));
            }
        }
        private void ConfigurarAtividadesObraServicoOuCargoFuncao()
        {
            foreach (var atividadeTecnica in ContratanteArt.Art.AtividadesTecnicas)
            {
                var numero = ObterNumeroAtividade(ContratanteArt.Art.AtividadesTecnicas.ToList(), atividadeTecnica.AtividadeTecnicaArtID);

                AdicionarAtividade(new CertidaoAcervoOperacionalContratanteAtividade(atividadeTecnica, numero));
            }
        }
        private int ObterNumeroAtividade(List<AtividadeTecnicaArt> atividades, int atividadeTecnicaArtID)
        {
            return atividades.ToList().FindIndex(x => x.AtividadeTecnicaArtID == atividadeTecnicaArtID) + 1;
        }
        private void EstadoValidoCargoFuncao()
        {
            if (ContratanteArt.VinculoContratual.PrevisaoTermino.HasValue && !PrevisaoTermino.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Previsão de Término!");
        }
        private void EstadoValidoObraServicoOuMultiplaMensal()
        {
            if (!CustoObraValorContrato.HasValue || CustoObraValorContrato <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Valor do Contrato!");

            if (!PrevisaoTermino.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Previsão de Término!");

            if (ContratanteArt.Art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
            {
                if (!string.IsNullOrWhiteSpace(ContratanteArt.ObraServicoArt.NumeroContrato) && string.IsNullOrWhiteSpace(NumeroContrato))
                    AdicionarQuebraDeRegra("Obrigatório informar o Número do Contrato!");

                if (ContratanteArt.ObraServicoArt.TipoAcaoInstitucionalValorID.HasValue && string.IsNullOrWhiteSpace(AcaoInstitucional))
                    AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Ação Institucional!");
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(ContratanteArt.ObraServicoArtMultiplaMensal.NumeroDocumento) && string.IsNullOrWhiteSpace(NumeroContrato))
                    AdicionarQuebraDeRegra("Obrigatório informar o Número do Contrato!");

                if (ContratanteArt.ObraServicoArtMultiplaMensal.TipoAcaoInstitucionalValorID.HasValue && string.IsNullOrWhiteSpace(AcaoInstitucional))
                    AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Ação Institucional!");
            }
        }
    }
}
