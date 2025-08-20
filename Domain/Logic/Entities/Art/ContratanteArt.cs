namespace Domain.Logic.Entities.Art
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class ContratanteArt : BaseEntity
    {
        private bool _excluir;

        public int ContratanteArtID { get; set; }
        public int ArtID { get; set; }
        public string NomeContratante { get; set; }
        public string CpfCnpjContratante { get; set; }
        public ETipoContratante TipoContratanteValorID { get; set; }
        public int EnderecoArtID { get; set; }
        public int? Ordem { get; set; }
        public int? ContratanteSubstituidoID { get; set; }

        public virtual Art Art { get; set; }
        public virtual ObraServicoArt ObraServicoArt { get; set; }
        public virtual ObraServicoArtMultiplaMensal ObraServicoArtMultiplaMensal { get; set; }
        public virtual VinculoContratual VinculoContratual { get; set; }
        public virtual EnderecoArt EnderecoArt { get; set; }
        public virtual ContratanteArt ContratanteSubstituido { get; set; }

        public virtual ICollection<ArtQuantidadeAtividadeContratante> QuantidadeAtividades { get; set; } = new List<ArtQuantidadeAtividadeContratante>();

        public ContratanteArt Clone()
        {
            return new ContratanteArt
            {
                ContratanteSubstituidoID = ContratanteArtID,
                NomeContratante = NomeContratante,
                TipoContratanteValorID = TipoContratanteValorID,
                CpfCnpjContratante = CpfCnpjContratante,
                EnderecoArt = EnderecoArt?.Clone(),
                ObraServicoArt = ObraServicoArt?.Clone(),
                ObraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal?.Clone(),
                VinculoContratual = VinculoContratual?.Clone()
            };
        }

        public bool PossuiConvenio()
        {
            return ObraServicoArt?.ConvenioID != null || ObraServicoArtMultiplaMensal?.ConvenioID != null;
        }

        internal bool PossuiConvenioValido()
        {
            return ObraServicoArt != null && ObraServicoArt.PossuiConvenioValido() || ObraServicoArtMultiplaMensal != null && ObraServicoArtMultiplaMensal.PossuiConvenioValido();
        }

        public bool PossuiConvenioParaEmpresaContratada()
        {
            return ObraServicoArt?.Convenio?.EmpresaContratadaID != null || ObraServicoArtMultiplaMensal?.Convenio?.EmpresaContratadaID != null;
        }

        public decimal? ObterValorReferenciaContratoConvenio()
        {
            if (!PossuiConvenio()) return null;

            if (ObraServicoArt != null) return ObraServicoArt.Convenio.ValorReferenciaContrato;

            return ObraServicoArtMultiplaMensal.Convenio.ValorReferenciaContrato;
        }

        public bool GetHashcode(Object obj)
        {
            if (!(obj is ContratanteArt contratanteArt)) return false;

            return NomeContratante == contratanteArt.NomeContratante
                   && CpfCnpjContratante == contratanteArt.CpfCnpjContratante
                   && TipoContratanteValorID == contratanteArt.TipoContratanteValorID
                   && EnderecoArt.GetHashcode(contratanteArt.EnderecoArt);
        }

        public bool TrocouNomeOuEndereco(ContratanteArt contratanteArt)
        {
            return contratanteArt.NomeContratante != NomeContratante || contratanteArt.CpfCnpjContratante != CpfCnpjContratante || !contratanteArt.EnderecoArt.GetHashcode(EnderecoArt);
        }

        internal bool ValidarParaFinalizar()
        {
            if (!EstadoValido()) return EhValido;

            if (Art.TipoArtValorID == ETipoArt.OBRA_SERVIÇO)
                ValidarObraServicoParaFinalizar();
            else if (Art.TipoArtValorID == ETipoArt.MULTIPLA_MENSAL)
                ValidarMultiplaMensalParaFinalizar();

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (TipoContratanteValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo do contratante!");

            if (string.IsNullOrWhiteSpace(NomeContratante))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do contratante!");

            if (!new[] { ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA, ETipoContratante.PESSOA_JURÍDICA_ESTRANGEIRA }.Contains(TipoContratanteValorID) && string.IsNullOrWhiteSpace(CpfCnpjContratante))
                AdicionarQuebraDeRegra("Informe o CPF/CNPJ do contratante!");

            if (!string.IsNullOrWhiteSpace(CpfCnpjContratante) && !CpfCnpjContratante.ValidarCpfCnpj())
                AdicionarQuebraDeRegra("O CPF/CNPJ do contratante não é válido!");

            if (EnderecoArt == null)
                AdicionarQuebraDeRegra("Obrigatório informar o endereço!");
            else if (!EnderecoArt.EstadoValido())
                AdicionarQuebrasDeRegra(EnderecoArt.ObterMensagens());

            if (ObraServicoArt != null)
            {
                ObraServicoArt.ContratanteArt = this;
                ObraServicoArt.EstadoValido();
                if (!ObraServicoArt.EhValido) AdicionarQuebrasDeRegra(ObraServicoArt.ObterMensagens());
            }

            if (ObraServicoArtMultiplaMensal != null)
            {
                ObraServicoArtMultiplaMensal.ContratanteArt = this;
                ObraServicoArtMultiplaMensal.EstadoValido();
                if (!ObraServicoArtMultiplaMensal.EhValido) AdicionarQuebrasDeRegra(ObraServicoArtMultiplaMensal.ObterMensagens());
            }

            if (VinculoContratual != null)
            {
                VinculoContratual.ContratanteArt = this;
                VinculoContratual.EstadoValido();
                if (!VinculoContratual.EhValido) AdicionarQuebrasDeRegra(VinculoContratual.ObterMensagens());
            }

            return EhValido;
        }

        internal void CopiarDadosContratanteTela(ContratanteArt contratanteTela)
        {
            NomeContratante = contratanteTela.NomeContratante;
            CpfCnpjContratante = contratanteTela.CpfCnpjContratante;
            TipoContratanteValorID = contratanteTela.TipoContratanteValorID;

            EnderecoArt?.CopiarDadosTela(contratanteTela.EnderecoArt);
        }

        internal void CopiarDadosContratanteMultiplaMensalTela(ContratanteArt contratanteTela)
        {
            CopiarDadosContratanteTela(contratanteTela);

            ObraServicoArtMultiplaMensal = ObraServicoArtMultiplaMensal ?? new ObraServicoArtMultiplaMensal();
            ObraServicoArtMultiplaMensal.CopiarDadosTela(contratanteTela.ObraServicoArtMultiplaMensal);
        }

        internal void EstadoValidoContratanteMultiplaMensal()
        {
            if (ObraServicoArtMultiplaMensal == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar os dados do contrato!");
                return;
            }

            EstadoValido();
        }

        internal void MarcarParaExcluir()
        {
            _excluir = true;
        }

        public bool DeveExcluir()
        {
            return _excluir;
        }

        internal void AdicionarQuantidadeAtividade(ContratanteArt contratanteTela)
        {
            QuantidadeAtividades.ToList().ForEach(qtd => qtd.MarcarParaExcluir());

            var quantidadesValidas = contratanteTela.QuantidadeAtividades.Where(x => x.Quantidade > 0 && x.AtividadeTecnicaArtID > 0).ToList();
            if (!quantidadesValidas.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma quantidade!");
                return;
            }

            quantidadesValidas.ForEach(AdicionarQuantidade);
        }

        private void AdicionarQuantidade(ArtQuantidadeAtividadeContratante quantidade)
        {
            quantidade.EstadoValido();
            if (quantidade.EhValido)
            {
                QuantidadeAtividades.Add(quantidade);
                return;
            }

            AdicionarQuebrasDeRegra(quantidade.ObterMensagens());
        }
        private void ValidarMultiplaMensalParaFinalizar()
        {
            if (ObraServicoArtMultiplaMensal == null)
            {
                AdicionarQuebraDeRegra("Informe os dados do contrato!");
                return;
            }

            ObraServicoArtMultiplaMensal.ValidarConvenio();
            ObraServicoArtMultiplaMensal.EstadoValido();

            if (!ObraServicoArtMultiplaMensal.EhValido)
                AdicionarQuebrasDeRegra(ObraServicoArtMultiplaMensal.ObterMensagens());

            if (!QuantidadeAtividades.Any())
                AdicionarQuebraDeRegra($"Quantidade  não foi informada para o Contratante {NomeContratante}!");
        }
        private void ValidarObraServicoParaFinalizar()
        {
            if (ObraServicoArt == null)
            {
                AdicionarQuebraDeRegra("Informe os dados do contrato!");
                return;
            }

            ObraServicoArt.ValidarConvenio();
            ObraServicoArt.EstadoValido();

            if (!ObraServicoArt.EhValido)
                AdicionarQuebrasDeRegra(ObraServicoArt.ObterMensagens());
        }

        public override string ToString()
        {
            return $"{CpfCnpjContratante.FormatarIeCpfCnpj()} - {NomeContratante}";
        }
    }
}