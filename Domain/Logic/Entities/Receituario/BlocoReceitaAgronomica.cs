namespace Domain.Logic.Entities.Receituario
{
    using Architecture;
    using Art;
    using Autenticacao;
    using Cadastro.PF.Profissional;
    using ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class BlocoReceitaAgronomica : BaseEntity
    {
        public const int QuantidadeMaximaDeBlocosAtivosComArtAtiva = 4;

        public BlocoReceitaAgronomica() { }

        public BlocoReceitaAgronomica(int profissionalSistemaID, string numeroArt, ProfissionalSistema profissionalSistema, Art art, int usuarioID)
        {
            ProfissionalID = profissionalSistemaID;
            NumeroArt = numeroArt;

            ProfissionalSistema = profissionalSistema;
            CpfProfissional = profissionalSistema?.Cpf;
            NomeProfissional = profissionalSistema?.Nome;
            NumeroRegistroVisto = profissionalSistema?.NumeroRegistro ?? profissionalSistema?.NumeroVisto;

            Art = art;
            ArtID = art?.ArtID;

            PeriodoEmissao = Now;
            SituacaoValorID = ESituacaoBlocoReceitaAgronomica.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int BlocoReceitaAgronomicaID { get; set; }
        public int ProfissionalID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public DateTime PeriodoEmissao { get; set; }
        public ESituacaoBlocoReceitaAgronomica SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }


        public int MaiorQuantidadePorExercicio => 9999;

        public virtual ProfissionalSistema ProfissionalSistema { get; set; }
        public virtual Art Art { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<NumeroBlocoReceitaAgronomica> Numeros { get; set; } = new List<NumeroBlocoReceitaAgronomica>();

        public override bool EstadoValido()
        {
            if (ProfissionalSistema == null || ProfissionalID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o profissional!");
            else
            {
                ProfissionalSistema.VerificaSePossuiTitulosOuMandadoDeSegurancaValidosQueEmitemRA();
                if (!ProfissionalSistema.EhValido) AdicionarQuebrasDeRegra(ProfissionalSistema.ObterMensagens());
            }

            if (Art == null || string.IsNullOrWhiteSpace(NumeroArt))
                AdicionarQuebraDeRegra($"A art nº {NumeroArt} não localizada!");
            else
            {
                Art.VerificaSePodeSerVinculadaAoBlocoDeReceitasAgronomica(ProfissionalID);
                if (!Art.EhValido)
                    AdicionarQuebrasDeRegra(Art.ObterMensagens());
                else
                {
                    if (!Numeros.Any())
                        AdicionarQuebraDeRegra("Obrigatório informar os números da receita!");
                    else if (Numeros.Count != Art.SaldoRA)
                        AdicionarQuebraDeRegra($"O total de números da receita deve ser {Art.SaldoRA}!");
                    else if (Numeros.GroupBy(numero => numero.NumeroReceita).Any(numero => numero.Count() > 1))
                        AdicionarQuebraDeRegra("Existem números de receita duplicados!");
                }
            }

            if (PeriodoEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar o período de emissão!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            return EhValido;
        }

        internal void GerarNumerosDeReceitas(int totalNumerosJaGerados)
        {
            if (!(Art?.SaldoRA.HasValue ?? false)) return;

            while (Numeros.Count < Art.SaldoRA)
            {
                totalNumerosJaGerados++;

                var numero = new NumeroBlocoReceitaAgronomica(totalNumerosJaGerados, Today.Year, ProfissionalID);
                numero.EstadoValido();
                if (numero.EhValido)
                {
                    Numeros.Add(numero);
                    continue;
                }

                AdicionarQuebrasDeRegra(numero.ObterMensagens());
                break;
            }
        }
    }
}