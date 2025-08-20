namespace Domain.Logic.Entities.Financeiro
{
    using Architecture;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class ContaBancaria : BaseEntity
    {
        public int ContaBancariaID { get; set; }
        public int PessoaID { get; set; }
        public EContaBancaria ContaBancariaValorID { get; set; }
        public int BancoID { get; set; }
        public string AgenciaNumero { get; set; }
        public string AgenciaDigito { get; set; }
        public string ContaNumero { get; set; }
        public string ContaDigito { get; set; }
        public int? CodigoOperacao { get; set; }
        public ECarteiraCobranca? CarteiraCobrancaValorID { get; set; }
        public ESituacaoContaBancaria SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual Banco Banco { get; set; }
        public virtual Pessoa Pessoa { get; set; }

        public virtual ICollection<ContaBancariaConvenio> Convenios { get; set; } = new List<ContaBancariaConvenio>();

        IEnumerable<ContaBancariaConvenio> ConveniosComSituacao(ESituacaoContaBancaria situacao) => Convenios.Where(x => x.SituacaoValorID == situacao);

        public ContaBancariaConvenio ObterConvenioPorGrupoParticionamentoID(int grupoParticionamentoID)
        {
            return ConveniosComSituacao(ESituacaoContaBancaria.ATIVA).FirstOrDefault(x => x.GrupoParticionamentoID == grupoParticionamentoID);
        }

        public override bool EstadoValido()
        {
            if (PessoaID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Pessoa!");

            if (BancoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Banco!");

            if (string.IsNullOrWhiteSpace(AgenciaNumero))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da Agência!");

            if (string.IsNullOrWhiteSpace(ContaNumero))
                AdicionarQuebraDeRegra("Obrigatório informar o Número da Conta!");

            if (ContaBancariaValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Tipo da Conta!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            if (SituacaoValorID == ESituacaoContaBancaria.CANCELADA) return;

            SituacaoValorID = ESituacaoContaBancaria.CANCELADA;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override string ToString()
        {
            return $"{Banco.Codigo} - {Banco.Nome}, Ag: {AgenciaNumero}-{AgenciaDigito} CC: {ContaNumero}-{ContaDigito},Tipo: {ContaBancariaValorID.Descricao()}.";
        }
    }
}