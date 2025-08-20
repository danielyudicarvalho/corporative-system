namespace Domain.Logic.Services.Receiturario.Bloco
{
    using System;
    using Entities.Autenticacao;
    using Entities.Receituario;
    public partial class BlocoReceitaAgronomicaService
    {
        public BlocoReceitaAgronomica Gerar(BlocoReceitaAgronomica blocoReceitaAgronomicaTela, UsuarioLogado usuarioLogado)
        {
            blocoReceitaAgronomicaTela.ProfissionalID = usuarioLogado.EhFuncionarioDoCrea ? blocoReceitaAgronomicaTela.ProfissionalID : usuarioLogado.PessoaID;

            blocoReceitaAgronomicaTela = VerificaSeProfissionalPossuirNoMaximoQuatroBlocosDeReceitaComArtAtivas(blocoReceitaAgronomicaTela);
            if (!blocoReceitaAgronomicaTela.EhValido) return blocoReceitaAgronomicaTela;

            var profissionalSistema = _profissionalSistemaRepository.ObterPorID(blocoReceitaAgronomicaTela.ProfissionalID);
            var art = _artRepository.ObterPorNumero(blocoReceitaAgronomicaTela.NumeroArt);
            var totalNumerosJaGerados = 0;

            var maiorNumeroGerado = _numeroBlocoReceitaAgronomicaRepository.ObterMaiorNumeroGeradoNoExercicioPorProfissional(blocoReceitaAgronomicaTela.ProfissionalID);
            if (!string.IsNullOrEmpty(maiorNumeroGerado))
            {
                totalNumerosJaGerados = Convert.ToInt32(maiorNumeroGerado.Substring(0, 4));

                //Remover em 2023
                if ((totalNumerosJaGerados + art.SaldoRA ?? 0) > blocoReceitaAgronomicaTela.MaiorQuantidadePorExercicio)
                {
                    var menorNumeroGerado = _numeroBlocoReceitaAgronomicaRepository.ObterMenorNumeroGeradoNoExercicioPorProfissional(blocoReceitaAgronomicaTela.ProfissionalID);

                    totalNumerosJaGerados = Convert.ToInt32(menorNumeroGerado.Substring(0, 4)) - (art.SaldoRA.Value + 1);

                    if (totalNumerosJaGerados < 0)
                    {
                        blocoReceitaAgronomicaTela.AdicionarQuebraDeRegra($"Não é permitido gerar mais que {blocoReceitaAgronomicaTela.MaiorQuantidadePorExercicio} números de receita por ano!");
                        return blocoReceitaAgronomicaTela;
                    }
                }
            }
            //_numeroBlocoReceitaAgronomicaRepository.ObterTotalDeNumerosJaGeradosPorBlocoAtivoPorProfissional(blocoReceitaAgronomicaTela.ProfissionalID);

            var blocoReceitaAgronomica = new BlocoReceitaAgronomica(blocoReceitaAgronomicaTela.ProfissionalID, blocoReceitaAgronomicaTela.NumeroArt, profissionalSistema, art, usuarioLogado.UsuarioID);
            blocoReceitaAgronomica.GerarNumerosDeReceitas(totalNumerosJaGerados);
            blocoReceitaAgronomica.EstadoValido();
            if (!blocoReceitaAgronomica.EhValido) return blocoReceitaAgronomica;

            art.BaixarPorGeracaoBlocoReceita(usuarioLogado.UsuarioID);
            if (!art.EhValido)
            {
                blocoReceitaAgronomica.AdicionarQuebrasDeRegra(art.ObterMensagens());
                return blocoReceitaAgronomica;
            }

            if (_repository.Inserir(blocoReceitaAgronomica))
                blocoReceitaAgronomica.AdicionarMensagemDeSucesso("Bloco de receita gerado com sucesso!");
            else
                blocoReceitaAgronomica.AdicionarQuebraDeRegra("Não foi possível gerar o bloco de receita!");

            return blocoReceitaAgronomica;
        }

        private BlocoReceitaAgronomica VerificaSeProfissionalPossuirNoMaximoQuatroBlocosDeReceitaComArtAtivas(BlocoReceitaAgronomica blocoReceitaAgronomicaTela)
        {
            if (_repository.TotalDeBlocosAtivosComArtAtivaPorProfissional(blocoReceitaAgronomicaTela.ProfissionalID) < BlocoReceitaAgronomica.QuantidadeMaximaDeBlocosAtivosComArtAtiva) return blocoReceitaAgronomicaTela;

            blocoReceitaAgronomicaTela.AdicionarQuebraDeRegra($"Profissional deve possuir no máximo {BlocoReceitaAgronomica.QuantidadeMaximaDeBlocosAtivosComArtAtiva} blocos de receita com art's ativas!");
            return blocoReceitaAgronomicaTela;
        }
    }
}