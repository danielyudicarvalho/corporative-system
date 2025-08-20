using Commons.Util;

namespace Domain.Logic.Entities.Cadastro.PJ
{
    using Architecture;
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System;
    using static System.DateTime;

    public class PessoaJuridicaMovimento : BaseEntity
    {
        public PessoaJuridicaMovimento() { }

        public PessoaJuridicaMovimento(EOrigemCadastroPJ origem, PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela, int usuarioID)
        {
            OrigemValorID = origem;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            ConfigurarMovimento(pessoaJuridicaBD, pessoaJuridicaTela);
        }

        public int PessoaJuridicaMovimentoID { get; set; }
        public EOrigemCadastroPJ OrigemValorID { get; set; }
        public int PessoaJuridicaID { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public ESituacaoPessoa? SituacaoValorID { get; set; }
        public string RazaoSocial { get; set; }
        public string InscricaoEstadual { get; set; }
        public string InscricaoMunicipal { get; set; }
        public int? NaturezaJuridicaID { get; set; }
        public bool? EhMatriz { get; set; }
        public EUF? UnidadeFederativaCartorioJuntaID { get; set; }
        public string ObjetoSocial { get; set; }
        public bool? CapitalSocialInformadoNaMatriz { get; set; }
        public decimal? CapitalSocial { get; set; }
        public bool? PossuiEngenhariaOuAgronomiaNaRazaoSocial { get; set; }
        public long? QuantidadeCotas { get; set; }
        public int? TipoEmpresaValorID { get; set; }
        public DateTime? DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }

        public virtual PessoaJuridica PessoaJuridica { get; set; }
        public virtual NaturezaJuridica NaturezaJuridica { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }

        public override bool EstadoValido()
        {
            if (OrigemValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Origem do Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            return EhValido;
        }

        private void ConfigurarMovimento(PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela)
        {
            if (pessoaJuridicaBD == null)
            {
                Nome = pessoaJuridicaTela.Nome;
                Email = pessoaJuridicaTela.Email;
                SituacaoValorID = pessoaJuridicaTela.SituacaoValorID;
                RazaoSocial = pessoaJuridicaTela.RazaoSocial;
                InscricaoEstadual = pessoaJuridicaTela.InscricaoEstadual;
                InscricaoMunicipal = pessoaJuridicaTela.InscricaoMunicipal;
                NaturezaJuridicaID = pessoaJuridicaTela.NaturezaJuridicaID;
                EhMatriz = pessoaJuridicaTela.EhMatriz;
                UnidadeFederativaCartorioJuntaID = pessoaJuridicaTela.UnidadeFederativaCartorioJuntaID;
                ObjetoSocial = pessoaJuridicaTela.ObjetoSocial;
                CapitalSocialInformadoNaMatriz = pessoaJuridicaTela.CapitalSocialInformadoNaMatriz;
                CapitalSocial = pessoaJuridicaTela.CapitalSocial;
                PossuiEngenhariaOuAgronomiaNaRazaoSocial = pessoaJuridicaTela.PossuiEngenhariaOuAgronomiaNaRazaoSocial;
                QuantidadeCotas = pessoaJuridicaTela.QuantidadeCotas;
                TipoEmpresaValorID = (int?)pessoaJuridicaTela.TipoEmpresaValorID;
                DataAbertura = pessoaJuridicaTela.DataAbertura;
                DataFechamento = pessoaJuridicaTela.DataFechamento;
                return;
            }

            switch (OrigemValorID)
            {
                case EOrigemCadastroPJ.Passo_1:
                    ConfigurarMovimentoPasso1(pessoaJuridicaBD, pessoaJuridicaTela);
                    break;
                case EOrigemCadastroPJ.Passo_2:
                    ConfigurarMovimentoPasso2(pessoaJuridicaBD, pessoaJuridicaTela);
                    break;
                case EOrigemCadastroPJ.Instituição:
                case EOrigemCadastroPJ.Simplificada:
                    ConfigurarMovimentoSimplificada(pessoaJuridicaBD,pessoaJuridicaTela);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ConfiguraMovimentoSituacao(PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela)
        {
            if (pessoaJuridicaTela.SituacaoValorID != pessoaJuridicaBD.SituacaoValorID)
                SituacaoValorID = pessoaJuridicaTela.SituacaoValorID;
        }

        private void ConfigurarMovimentoPasso1(PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela)
        {
            ConfigurarMovimentoSimplificada(pessoaJuridicaBD,pessoaJuridicaTela);

            if (pessoaJuridicaTela.InscricaoEstadual != pessoaJuridicaBD.InscricaoEstadual)
                InscricaoEstadual = pessoaJuridicaTela.InscricaoEstadual;

            if (pessoaJuridicaTela.InscricaoMunicipal != pessoaJuridicaBD.InscricaoMunicipal)
                InscricaoMunicipal = pessoaJuridicaTela.InscricaoMunicipal;

            if (pessoaJuridicaTela.CapitalSocialInformadoNaMatriz != pessoaJuridicaBD.CapitalSocialInformadoNaMatriz)
                CapitalSocialInformadoNaMatriz = pessoaJuridicaTela.CapitalSocialInformadoNaMatriz;

            if (pessoaJuridicaTela.CapitalSocial != pessoaJuridicaBD.CapitalSocial)
                CapitalSocial = pessoaJuridicaTela.CapitalSocial;

            if (pessoaJuridicaTela.PossuiEngenhariaOuAgronomiaNaRazaoSocial !=
                pessoaJuridicaBD.PossuiEngenhariaOuAgronomiaNaRazaoSocial)
                PossuiEngenhariaOuAgronomiaNaRazaoSocial = pessoaJuridicaTela.PossuiEngenhariaOuAgronomiaNaRazaoSocial;

            if (pessoaJuridicaTela.TipoEmpresaValorID != pessoaJuridicaBD.TipoEmpresaValorID)
                TipoEmpresaValorID = pessoaJuridicaTela.TipoEmpresaValorID.ToInt32();

            if (pessoaJuridicaTela.DataAbertura != pessoaJuridicaBD.DataAbertura)
                DataAbertura = pessoaJuridicaTela.DataAbertura;

            if (pessoaJuridicaTela.DataFechamento != pessoaJuridicaBD.DataFechamento)
                DataFechamento = pessoaJuridicaTela.DataFechamento;

            ConfiguraMovimentoSituacao(pessoaJuridicaBD, pessoaJuridicaTela);
        }

        private void ConfigurarMovimentoPasso2(PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela)
        {
            if (pessoaJuridicaTela.NaturezaJuridicaID != pessoaJuridicaBD.NaturezaJuridicaID)
                NaturezaJuridicaID = pessoaJuridicaTela.NaturezaJuridicaID;

            if (pessoaJuridicaTela.UnidadeFederativaCartorioJuntaID != pessoaJuridicaBD.UnidadeFederativaCartorioJuntaID)
                UnidadeFederativaCartorioJuntaID = pessoaJuridicaTela.UnidadeFederativaCartorioJuntaID;

            if (pessoaJuridicaTela.ObjetoSocial != pessoaJuridicaBD.ObjetoSocial)
                ObjetoSocial = pessoaJuridicaTela.ObjetoSocial;

            if (pessoaJuridicaTela.QuantidadeCotas != pessoaJuridicaBD.QuantidadeCotas)
                QuantidadeCotas = pessoaJuridicaTela.QuantidadeCotas;

            ConfiguraMovimentoSituacao(pessoaJuridicaBD, pessoaJuridicaTela);
        }

        private void ConfigurarMovimentoSimplificada(PessoaJuridica pessoaJuridicaBD, PessoaJuridica pessoaJuridicaTela)
        {
            if (pessoaJuridicaTela.Nome != pessoaJuridicaBD.Nome)
                Nome = pessoaJuridicaTela.Nome;

            if (pessoaJuridicaTela.RazaoSocial != pessoaJuridicaBD.RazaoSocial)
                RazaoSocial = pessoaJuridicaTela.RazaoSocial;

            if (pessoaJuridicaTela.Email != pessoaJuridicaBD.Email)
                Email = pessoaJuridicaTela.Email;
        }
    }
}