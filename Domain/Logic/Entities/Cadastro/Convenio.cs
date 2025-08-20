namespace Domain.Logic.Entities.Cadastro
{
    using Architecture;
    using Arquivo;
    using Art;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using PJ.Empresa;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class Convenio : Auditor
    {
        public int ConvenioID { get; set; }
        public int PessoaID { get; set; }
        public string Numero { get; set; }
        public ETipoAcaoInstitucional TipoAcaoInstitucionalValorID { get; set; }
        public int? EmpresaContratadaID { get; set; }
        public decimal? ValorReferenciaContrato { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public string Observacao { get; set; }

        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        

        //não mapeado
        public Anexo Anexo { get; set; }
        public virtual EmpresaSistema EmpresaContratada { get; set; }
        public virtual Pessoa Pessoa { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<ObraServicoArt> ArtsObraServico { get; set; }
        public virtual ICollection<ObraServicoArtMultiplaMensal> ArtsMultiplaMensais { get; set; }

        public string ObterNomeCompleto()
        {
            return typeof(Convenio).FullName;
        }

        public void VerificaSePodeEditar()
        {
            VerificaSeEstaComSituacao(ESituacao.ATIVO);

            if(ArtsObraServico.Any() || ArtsMultiplaMensais.Any())
                AdicionarQuebraDeRegra($"Convenio {ToString()} já foi utilizado por ART!");
        }

        public void VerificaSeEstaComSituacao(ESituacao situacao)
        {
            if(SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"Convênio {ToString()} não está {situacao.Descricao()}!");

        }

        public bool PodeSerUtilizado()
        {
            return SituacaoValorID == ESituacao.ATIVO && DataInicio <= Today && DataFinal == null;
        }

        public void Cancelar(int usuarioID)
        {
            SituacaoValorID = ESituacao.CANCELADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void Finalizar(DateTime dataFinal, int usuarioID)
        {
            DataFinal = dataFinal;
            SituacaoValorID = ESituacao.FINALIZADO;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        public void InformarSituacaoUsuarioDataCadastro(int usuarioID)
        {
            if(ConvenioID > 0) return;

            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public bool ValidarFinalizar()
        {
            if (DataInicio > DataFinal)
            {
                AdicionarQuebraDeRegra("A data final não pode ser menor que a data de início.");
                return false;
            }

            if (DataFinal > Today)
                AdicionarQuebraDeRegra("A data final não pode ser maior que a data atual.");

            return EhValido;
        }

        public bool VerificaSePodeUtilizarPorArt(Art art)
        {
            if (art == null)
            {
                AdicionarQuebraDeRegra("ART não foi informada!");
                return false;
            }

            if (!art.EhSubstituicao && !PodeSerUtilizado())
                AdicionarQuebraDeRegra($"O convênio {Numero} não está ativo!");

            if (EmpresaContratadaID.HasValue && art.EmpresaContratadaID != EmpresaContratadaID)
                AdicionarQuebraDeRegra($"Este convênio só pode ser utilizado para empresa contratada {EmpresaContratada?.Nome}!");

            if(EmpresaContratadaID.HasValue && art.EhAposteriori)
                AdicionarQuebraDeRegra($"Não é permitido informar convênio {ToString()} para ART a posteriori!");

            return EhValido;
        }

        public override bool EstadoValido()
        {
            if (TipoAcaoInstitucionalValorID == 0)
                AdicionarQuebraDeRegra("Informe o Tipo da ação institucional.");

            if (PessoaID == 0)
                AdicionarQuebraDeRegra("Informe a Pessoa Física/Jurídica.");

            if (string.IsNullOrEmpty(Numero))
                AdicionarQuebraDeRegra("Informe o Número do convênio.");

            if (DataInicio == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de início.");

            if (Observacao?.Length > 500)
                AdicionarQuebraDeRegra("A Observação aceita no máximo 500 caractéres.");

            if (ConvenioID == 0 && Anexo == null)
                AdicionarQuebraDeRegra("Informe o anexo para comprovar o convênio.");

            if(ValorReferenciaContrato.HasValue && !EmpresaContratadaID.HasValue)
                AdicionarQuebraDeRegra("Quando o Valor Referência de Contrato for informado a Empresa Contratada deve ser informada!");

            if (!ValorReferenciaContrato.HasValue && EmpresaContratadaID.HasValue)
                AdicionarQuebraDeRegra("Quando a  Empresa Contratada for informada o Valor Referência de Contrato  deve ser informado!");


            return EhValido;
        }

        public override string ToString()
        {
            return $"{Numero} - {TipoAcaoInstitucionalValorID.Descricao()}";
        }

    }
}
