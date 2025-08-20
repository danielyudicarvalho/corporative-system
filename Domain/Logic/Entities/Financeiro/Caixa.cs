namespace Domain.Logic.Entities.Financeiro
{
    using System.Linq;
    using ConstantTypes;
    using System;
    using Architecture;
    public class Caixa : BaseEntity
    {
        public Caixa() { }
        public Caixa(ContaBancaria contaBancaria, string descricao, bool geraBoleto, ESituacao situacaoValorID)
        {
            ContaBancariaID = contaBancaria.ContaBancariaID;
            ContaBancaria = contaBancaria;
            Descricao = descricao;
            GeraBoleto = geraBoleto;
            SituacaoValorID = situacaoValorID;
        }

        public int CaixaID { get; set; }
        public int? ContaBancariaID { get; set; }
        public string Descricao { get; set; }
        public bool GeraBoleto { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual ContaBancaria ContaBancaria { get; set; }

        public void ValidarCaixaBoleto()
        {
            if (ContaBancaria?.CarteiraCobrancaValorID == null)
                AdicionarQuebraDeRegra("Há um problema com a configuração do caixa para gerar boleto! Carteira não está configurada!");

            if (ContaBancaria == null)
            {
                AdicionarQuebraDeRegra("Para este caixa não foi configurada a conta bancária!");
                return;
            }

            if (!ContaBancaria.Convenios.Any(x => x.SituacaoValorID == ESituacaoContaBancaria.ATIVA))
                AdicionarQuebraDeRegra("Não foi encontrado convênio ativo para os grupos de particionamento!");
            
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
