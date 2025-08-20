namespace Domain.Logic.Entities.Atendimento.Certidao.PJ.CAO
{

    using Domain.Architecture;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System;
    using System.Linq;
    using Domain.Logic.Entities.Art;
    using static System.DateTime;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Galera;
    using Domain.Logic.Entities.Galera;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;

    public class CertidaoAcervoOperacional : BaseEntity
    {

        public CertidaoAcervoOperacional() { }

        public CertidaoAcervoOperacional(Art art, string restricao = null)
        {
            if (art == null) return;

            Art = art;
            ArtID = art.ArtID;
            OrigemArtValorID = EOrigemArt.eCrea;
            Numero = art.Numero;
            Tipo = art.TipoArtValorID.Descricao();
            DataRegistro = art.DataConclusao ?? MinValue;
            FormaRegistro = art.ObterFormaDeRegistroDaART();
            DataBaixa = art.DataBaixa;
            ParticipacaoTecnica = art.TipoParticipacaoTecnicaValorID.Descricao();
            EmpresaContratadaID = art.EmpresaContratadaID;
            NomeEmpresaContratada = art.NomeEmpresaContratada ?? art.EmpresaContratada?.Nome;
            RazaoSocialEmpresaContratada = art.RazaoSocialEmpresaContratada ?? art.EmpresaContratada?.RazaoSocial;
            CnpjEmpresaContratada = art.CnpjEmpresaContratada ?? art.EmpresaContratada?.CpfCnpj;
            NumeroArtVinculada = art.NumeroArtVinculada;
            NumeroArtSubstituida = art.NumeroArtSubstituida;
            Observacao = art.Observacao;


            CpfProfissional = art.CpfProfissional;
            NomeProfissional = art.NomeProfissional;
            NumeroRegistroProfissional = art.NumeroRegistroProfissional;
            Titulo = string.Join(" - ", art.TitulosValidos.Select(x => x.ProfissionalTitulo?.DescricaoTitulo));
            ProfissionalPessoaID = art.ProfissionalID;
            RnpProfissional = art.RnpProfissional;


            InformarRestricao(restricao);

            if (art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                ConfigurarCamposArtObraServicoParaEmissao();

            foreach (var contratante in Art.Contratantes)
                AdicionarContratante(new CertidaoAcervoOperacionalContratante(contratante, this));
        }

        public CertidaoAcervoOperacional(ArtSistemaLegado artLegado, string restricao = null)
        {
            if (artLegado == null) return;

            OrigemArtValorID = EOrigemArt.Legado;
            Numero = artLegado.NumeroArt;
            Tipo = artLegado.TipoArtValorID.Descricao();

            DataRegistro = artLegado.DataART;

            if (artLegado.DataBaixa != MinValue)
                DataBaixa = artLegado.DataBaixa;

            FormaRegistro = artLegado.TipoRegistro.Descricao();
            ParticipacaoTecnica = artLegado.TipoParticipacao.Descricao();
            NomeEmpresaContratada = artLegado.EmpresaContratada?.NomeFantasia;
            RazaoSocialEmpresaContratada = artLegado.EmpresaContratada?.RazaoSocial;
            CnpjEmpresaContratada = artLegado.EmpresaContratada?.CNPJ;

            if (artLegado.TipoRegistro == ETipoRegistroArtSistemaLegado.SUBSTITUIÇÃO)
                NumeroArtSubstituida = artLegado.NumeroArtVinculada;
            else
                NumeroArtVinculada = artLegado.NumeroArtVinculada;

            FinalidadeObraServico = artLegado.ObjetoContrato;
            CpfCnpjProprietarioObraServico = artLegado.CpfCnpjProprietario;
            NomeProprietarioObraServico = artLegado.NomeProprietario;

            Observacao = artLegado.Observacao;

            InformarRestricao(restricao);

            EnderecoObra = artLegado.LogradouroObra;
            BairroObra = artLegado.BairroObra;
            CepObra = artLegado.CepObra;
            CidadeObra = artLegado.MunicipioEnderecoObra?.Cidade;
            UFObra = artLegado.MunicipioEnderecoObra?.Uf;

            CpfProfissional = artLegado.Profissional?.CPF;
            NomeProfissional = artLegado.Profissional?.Nome;
            NumeroRegistroProfissional = artLegado.Profissional?.NumeroRegistro;
            Titulo = artLegado.Titulo?.Descricao; 

            AdicionarContratante(new CertidaoAcervoOperacionalContratante(artLegado, this));
        }


        public int CertidaoPessoaJuridicaID { get; set; }
        public int CertidaoAcervoOperacionalID { get; set; }
        public int? ArtID { get; set; }
        public string Numero { get; set; }
        public string Tipo { get; set; }
        public DateTime DataRegistro { get; set; }
        public DateTime? DataBaixa { get; set; }
        public string FormaRegistro { get; set; }
        public string ParticipacaoTecnica { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public string NomeEmpresaContratada { get; set; }
        public string RazaoSocialEmpresaContratada { get; set; }
        public string CnpjEmpresaContratada { get; set; }

        public string NumeroArtVinculada { get; set; }
        public string NumeroArtSubstituida { get; set; }
        public DateTime? DataCelebracaoContratoObraServico { get; set; }
        public string FinalidadeObraServico { get; set; }
        public string NomeProprietarioObraServico { get; set; }
        public string CpfCnpjProprietarioObraServico { get; set; }
        public string Observacao { get; set; }
        public string InformacoesComplementares { get; set; }
        public EOrigemArt OrigemArtValorID { get; set; }

        public string EnderecoObra { get; set; }
        public string BairroObra { get; set; }
        public string CepObra { get; set; }
        public string CidadeObra { get; set; }
        public string UFObra { get; set; }


        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroProfissional { get; set; }
        public string Titulo { get; set; }
        public string RnpProfissional { get; set; }
        public int? ProfissionalPessoaID { get; set; }


        public virtual CertidaoPessoaJuridica CertidaoPessoaJuridica { get; set; }
        public virtual Art Art { get; set; }
        public virtual EmpresaSistema EmpresaContratada { get; set; }
        public virtual ProfissionalSistema ProfissionalSistema { get; set; }

        public ICollection<CertidaoAcervoOperacionalContratante> Contratantes { get; set; } = new List<CertidaoAcervoOperacionalContratante>();


        public void AdicionarContratante(CertidaoAcervoOperacionalContratante contratante)
        {
            if (contratante.EstadoValido())
                Contratantes.Add(contratante);
            else
                AdicionarQuebrasDeRegra(contratante.ObterMensagens());
        }

        internal void InformarRestricao(string restricao)
        {
            if (string.IsNullOrEmpty(restricao)) return;

            var palavrasReservadas = new[] { "RESTRIÇÃO", "RESTRIÇÕES", "Restrição", "Restrições" };

            InformacoesComplementares = palavrasReservadas.Contains(restricao) ? restricao : $"<b>Restrição:</b> {restricao}";
        }

        public override bool EstadoValido()
        {
            if (OrigemArtValorID <= 0)
                AdicionarQuebraDeRegra($"Informe a origem da ART {Numero}!");

            if (string.IsNullOrWhiteSpace(Numero))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da ART!");

            if (string.IsNullOrWhiteSpace(Tipo))
                AdicionarQuebraDeRegra($"Obrigatório informar o Tipo da ART {Numero}!");

            if (DataRegistro == MinValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a Data de Registro da ART {Numero}!");

            if (!DataBaixa.HasValue)
                AdicionarQuebraDeRegra($"Obrigatório informar a Data da Baixa da ART {Numero}!");

            if (string.IsNullOrWhiteSpace(FormaRegistro))
                AdicionarQuebraDeRegra($"Obrigatório informar a Forma de Registro da ART {Numero}!");

            if (OrigemArtValorID != EOrigemArt.eCrea) return EhValido;

            if (Art.EmpresaContratadaID.HasValue && !EmpresaContratadaID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Empresa Contratada da ART!");

            if (Art.EmpresaContratadaID.HasValue && string.IsNullOrWhiteSpace(NomeEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar o Nome da Empresa Contratada da ART!");

            if (Art.EmpresaContratadaID.HasValue && string.IsNullOrWhiteSpace(RazaoSocialEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar a Razão Social da Empresa Contratada da ART!");

            if (Art.EmpresaContratadaID.HasValue && string.IsNullOrWhiteSpace(CnpjEmpresaContratada))
                AdicionarQuebraDeRegra("Obrigatório informar o CNPJ da Empresa Contratada da ART!");

            if (!string.IsNullOrWhiteSpace(Art.NumeroArtSubstituida) &&
                string.IsNullOrWhiteSpace(NumeroArtSubstituida))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da ART Substituída!");

            if (!string.IsNullOrWhiteSpace(Art.NumeroArtVinculada) && string.IsNullOrWhiteSpace(NumeroArtVinculada))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da ART Vinculada!");

            if (Art.TipoParticipacaoTecnicaValorID.HasValue && string.IsNullOrWhiteSpace(ParticipacaoTecnica))
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Participação Técnica da ART!");

            EstadoValidoArtObraServico();

            return EhValido;
        }

        private void ConfigurarCamposArtObraServicoParaEmissao()
        {
            DataCelebracaoContratoObraServico = Art.Contratantes.First().ObraServicoArt.DataCelebracaoContrato;
            NomeProprietarioObraServico = Art.Contratantes.First().ObraServicoArt.NomeProprietario;
            CpfCnpjProprietarioObraServico = Art.Contratantes.First().ObraServicoArt.CpfCnpjProprietario;

            EnderecoObra = Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.ObterLogradouroNumero();
            BairroObra = Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Bairro;
            CepObra = Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Cep;
            CidadeObra = Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Municipio?.Descricao ?? Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Cidade;
            UFObra = Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Municipio?.UnidadeFederativa?.UF ??
                     $"{Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Estado}/{Art.Contratantes.First().ObraServicoArt.Enderecos?.FirstOrDefault()?.Pais.Sigla}";

            if (Art.Contratantes.First().ObraServicoArt.FinalidadeArtID == (int)EFinalidadeArt.Outro)
                FinalidadeObraServico = $"{Art.Contratantes.First().ObraServicoArt.FinalidadeArt.Descricao} - {Art.Contratantes.First().ObraServicoArt.Finalidade}";
            else
                FinalidadeObraServico = Art.Contratantes.First().ObraServicoArt.FinalidadeArt?.Descricao ?? Art.Contratantes.First().ObraServicoArt.Finalidade;
        }
        private void EstadoValidoArtObraServico()
        {
            if (Art.TipoArtValorID != ETipoArt.OBRA_SERVIÇO) return;

            if (!DataCelebracaoContratoObraServico.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data da Celebracao do Contrato da ART!");

            if ((Art.Contratantes.First().ObraServicoArt.FinalidadeArtID.HasValue || !string.IsNullOrWhiteSpace(Art.Contratantes.First().ObraServicoArt.Finalidade)) && string.IsNullOrWhiteSpace(FinalidadeObraServico))
                AdicionarQuebraDeRegra("Obrigatório informar o Finalidade da ART!");

            if (!string.IsNullOrWhiteSpace(Art.Contratantes.First().ObraServicoArt.NomeProprietario) && string.IsNullOrWhiteSpace(NomeProprietarioObraServico))
                AdicionarQuebraDeRegra("Obrigatório informar o Nome do Proprietário da ART!");

            if (!string.IsNullOrWhiteSpace(Art.Contratantes.First().ObraServicoArt.CpfCnpjProprietario) && string.IsNullOrWhiteSpace(CpfCnpjProprietarioObraServico))
                AdicionarQuebraDeRegra("Obrigatório informar o CPF/CNPJ do Proprietário da ART!");
        }
    }
}
