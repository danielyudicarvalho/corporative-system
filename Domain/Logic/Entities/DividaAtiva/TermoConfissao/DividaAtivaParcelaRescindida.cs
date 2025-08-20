namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Anuidade;
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using RecuperacaoCredito;
    using System;
    using static System.DateTime;

    public class DividaAtivaParcelaRescindida : BaseEntity
    {
        public DividaAtivaParcelaRescindida() { }

        public DividaAtivaParcelaRescindida(RecuperacaoCreditoParcela parcela, int usuarioID)
        {
            RecuperacaoCreditoParcela = parcela;
            RecuperacaoCreditoParcelaID = parcela.RecuperacaoCreditoParcelaID;
            NumeroParcela = parcela.NumeroParcela;
            DataVencimento = parcela.DataVencimento;
            Valor = parcela.Valor;
            ConfiguarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public DividaAtivaParcelaRescindida(DividaAtivaTermoConfissaoParcela parcela, int usuarioID)
        {
            TermoConfissaoParcela = parcela;
            DividaAtivaTermoConfissaoParcelaID = parcela.DividaAtivaTermoConfissaoParcelaID;
            NumeroParcela = parcela.Numero;
            DataVencimento = parcela.DataVencimento;
            Valor = parcela.Valor;
            ConfiguarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public DividaAtivaParcelaRescindida(AnuidadeProfissionalParcela parcela, decimal valor, int usuarioID)
        {
            AnuidadeProfissionalParcela = parcela;
            AnuidadeProfissionalParcelaID = parcela.AnuidadeProfissionalParcelaID;
            NumeroParcela = parcela.NumeroParcela;
            DataVencimento = parcela.DataVencimento;
            Valor = valor;
            ConfiguarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public DividaAtivaParcelaRescindida(AnuidadeEmpresaParcela parcela, decimal valor, int usuarioID)
        {
            AnuidadeEmpresaParcela = parcela;
            AnuidadeEmpresaParcelaID = parcela.AnuidadeEmpresaParcelaID;
            NumeroParcela = parcela.NumeroParcela;
            DataVencimento = parcela.DataVencimento;
            Valor = valor;
            ConfiguarSituacaoDataUsuarioCadastro(usuarioID);
        }

        public int DividaAtivaParcelaRescindidaID { get; set; }
        public int? RecuperacaoCreditoParcelaID { get; set; }
        public int? AnuidadeProfissionalParcelaID { get; set; }
        public int? AnuidadeEmpresaParcelaID { get; set; }
        public int? DividaAtivaTermoConfissaoParcelaID { get; set; }
        public decimal Valor { get; set; }
        public int NumeroParcela { get; set; }
        public DateTime DataVencimento { get; set; }
        public ESituacaoDividaAtivaParcelaRescindida SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public virtual DividaAtivaTermoConfissaoParcela TermoConfissaoParcela { get; set; }
        public virtual RecuperacaoCreditoParcela RecuperacaoCreditoParcela { get; set; }
        public virtual AnuidadeProfissionalParcela AnuidadeProfissionalParcela { get; set; }
        public virtual AnuidadeEmpresaParcela AnuidadeEmpresaParcela { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        // campo não mapeado
        public decimal ValorCorrigido { get; set; }

        public override bool EstadoValido()
        {
            if (Valor <= 0)
                AdicionarQuebraDeRegra("Informe o Valor da Parcela!");

            if (NumeroParcela <= 0)
                AdicionarQuebraDeRegra("Informe o Número da Parcela!");

            if (DataVencimento == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Vencimento da Parcela");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro da Parcela");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            return EhValido;
        }

        public void EstadoValidoAnuidadeCobranca()
        {
            EstadoValido();

            if (!AnuidadeProfissionalParcelaID.HasValue && !AnuidadeEmpresaParcelaID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a parcela da anuidade empresa ou profissional!");
            else if (AnuidadeProfissionalParcelaID.HasValue && AnuidadeEmpresaParcelaID.HasValue)
                AdicionarQuebraDeRegra("Não é permitido informar parcelas de anuidade empresa e profissional!");
        }

        internal string ObterDescricaoParaMemoriaCalculo(int totalParcelas)
        {
            return $" Parcela {NumeroParcela}/{totalParcelas}, valor devido = {Valor:C}, data de vencimento = {DataVencimento.ToShortDateString()}.";
        }

        private void ConfiguarSituacaoDataUsuarioCadastro(int usuarioID)
        {
            SituacaoValorID = ESituacaoDividaAtivaParcelaRescindida.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
        }
    }
}