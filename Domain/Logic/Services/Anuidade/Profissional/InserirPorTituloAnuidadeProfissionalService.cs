namespace Domain.Logic.Services.Anuidade.Profissional
{
    using Commons.Util;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using System.Collections.Generic;
    using System.Linq;
    public partial class AnuidadeProfissionalService
    {
        public void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidades = MontarAnuidades(titulo, tipoAnuidade, usuarioLogado);
            if (!anuidades.Any())
            {
                titulo.EhValido = false;
                titulo.AdicionarMensagem($"Não foi possível obter a(s) anuidade(s) do Profissional {titulo.Pessoa?.Nome}!", ETipoMensagem.INFORMATIVO);
                return;
            }

            titulo.AnuidadesProfissional = titulo.AnuidadesProfissional.Union(anuidades).ToList();
            titulo.EhValido = tituloFinanceiroRepository.Atualizar(titulo);

            var plural = anuidades.Count > 1 ? "s" : string.Empty;
            var anuidadesString = string.Join(",", anuidades.Select(a => a.Ano));

            if (titulo.EhValido)
                titulo.AdicionarMensagemDeSucesso($"Anuidade{plural} de {anuidadesString} do profissional {titulo.Pessoa?.Nome} gerada{plural} com sucesso!");
            else
                titulo.AdicionarQuebraDeRegra($"Não foi possível gerar a{plural} anuidade{plural} de {anuidadesString} do profissional {titulo.Pessoa?.Nome}!");
        }

        public List<AnuidadeProfissional> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidades = new List<AnuidadeProfissional>();

            //Título de renegociação
            if (titulo.TitulosOrigem.Any())
                anuidades.AddRange(titulo.TitulosOrigem.Select(to => MontarAnuidade(titulo, to.AnuidadesProfissional?.LastOrDefault()?.Ano ?? to.ObterExercicioDaDataDeVencimentoDoTitulo(), to.AnuidadesProfissional?.LastOrDefault()?.TipoAnuidadeValorID ?? tipoAnuidade, usuarioLogado)));
            else
                anuidades = new List<AnuidadeProfissional> { MontarAnuidade(titulo, titulo.Guias.First().CriterioCobranca.AnoReferencia, tipoAnuidade, usuarioLogado) };

            anuidades = anuidades.Where(a => a.EhValido).ToList();

            return anuidades;
        }

        private AnuidadeProfissional MontarAnuidade(Titulo titulo, int ano, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado)
        {
            var anuidadeProfissional = new AnuidadeProfissional(ano, TipoCriterioCobranca.ObterTipoCriterioCobrancaAnuidadePessoaFisica(titulo.EnumTipoCriterioCobrancaID), tipoAnuidade, titulo, usuarioLogado.UsuarioID)
            {
                ProfissionalSistema = titulo.Pessoa as ProfissionalSistema
            };

            if (titulo.RecuperacoesCreditos.Any())
            {
                anuidadeProfissional.AdicionarQuebraDeRegra("Não é permitido montar anuidade de título de recuperação de crédito!");
                return anuidadeProfissional;
            }

            anuidadeProfissional = VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(anuidadeProfissional);
            if (!anuidadeProfissional.EhValido) return anuidadeProfissional;

            anuidadeProfissional.AtualizarCamposDependentesDasParcelas();
            anuidadeProfissional.EstadoValido();
            return anuidadeProfissional;
        }
    }
}