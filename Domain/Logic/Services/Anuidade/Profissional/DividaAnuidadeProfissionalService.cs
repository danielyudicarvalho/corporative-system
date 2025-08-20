namespace Domain.Logic.Services.Anuidade.Profissional
{
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class AnuidadeProfissionalService
    {
        public Titulo MontarDivida(ProfissionalSistema profissionalSistema, int ano, UsuarioLogado usuarioLogado)
        {
            var tipoCriterioCobranca = (ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade;
            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, ano) ?? criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            var valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeIndividualSemMulta(new DateTime(ano, (int)EMes.MARÇO, 1), profissionalSistema, ano, criterioCobranca, configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);
            var titulo = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobranca, profissionalSistema.PessoaID, valorAnuidade, new DateTime(ano, (int)EMes.MARÇO, 1).LastDayOfMonth(), usuarioLogado.UsuarioID) { Pessoa = profissionalSistema };

            return MontarAnuidadeAutomaticaDivida(ano, ETipoAnuidade.Integral, titulo, new DateTime(ano, (int)EMes.MARÇO, 1).LastDayOfMonth(), null, usuarioLogado);
        }

        public Titulo MontarDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(ano, ETipoAnuidade.Integral, titulo, new DateTime(ano, (int)EMes.MARÇO, 1).LastDayOfMonth(), null, usuarioLogado);
        }

        public Titulo MontarDividaProporcional(ProfissionalSistema profissionalSistema, ETipoAnuidade tipoAnuidade, int ano, EMes mesSolicitacao, UsuarioLogado usuarioLogado)
        {
            var dataSolicitacao = new DateTime(ano, (int)mesSolicitacao, 1);
            var tipoCriterioCobranca = new[] { ETipoAnuidade.Primeira_Anuidade, ETipoAnuidade.Proporcional_de_Reabilitação }.Contains(tipoAnuidade) ? (ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidadeRegistro : (ETipoCriterioCobranca)profissionalSistema.TipoCriterioCobrancaAnuidade;
            var criterioCobranca = criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, ano) ?? criterioCobrancaRepository.ObterCriterioAtivoPorTipoEExercicio(tipoCriterioCobranca, Today.Year);
            decimal valorAnuidade = 0;

            switch (tipoAnuidade)
            {
                case ETipoAnuidade.Proporcional_de_Interrupção:
                    valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeInterrupcaoSemMulta(profissionalSistema, criterioCobranca, dataSolicitacao, mesSolicitacao, configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);
                    break;
                case ETipoAnuidade.Primeira_Anuidade:
                case ETipoAnuidade.Proporcional_de_Reabilitação:
                    valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeRegistro(profissionalSistema, criterioCobranca, dataSolicitacao, mesSolicitacao, configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);
                    break;
                case ETipoAnuidade.Complementar:
                    valorAnuidade = new AnuidadeProfissional().CalculaValorAnuidadeDuodecimo(profissionalSistema, criterioCobranca, dataSolicitacao, mesSolicitacao, configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro);
                    break;
            }

            var titulo = new Titulo(ETipoTitulo.À_Receber, tipoCriterioCobranca, profissionalSistema.PessoaID, valorAnuidade, dataSolicitacao.LastDayOfMonth(), usuarioLogado.UsuarioID) { Pessoa = profissionalSistema };
            return MontarAnuidadeAutomaticaDivida(ano, tipoAnuidade, titulo, new DateTime(ano, (int)mesSolicitacao, 1).LastDayOfMonth(), mesSolicitacao, usuarioLogado);
        }

        public Titulo MontarDividaProporcional(Titulo titulo, ETipoAnuidade tipoAnuidade, int ano, EMes mesSolicitacao, UsuarioLogado usuarioLogado)
        {
            return MontarAnuidadeAutomaticaDivida(ano, tipoAnuidade, titulo, new DateTime(ano, (int)mesSolicitacao, 1).LastDayOfMonth(), mesSolicitacao, usuarioLogado);
        }

        private Titulo MontarAnuidadeAutomaticaDivida(int ano, ETipoAnuidade tipoAnuidade, Titulo titulo, DateTime dataVencimentoAnuidade, EMes? mesSolicitacao, UsuarioLogado usuarioLogado)
        {
            var anuidadeProfissional = new AnuidadeProfissional(titulo.PessoaID, ano, TipoCriterioCobranca.ObterTipoCriterioCobrancaAnuidadePessoaFisica(titulo.EnumTipoCriterioCobrancaID), tipoAnuidade, ESituacaoEnvioRecebimento.Pendente, usuarioLogado.UsuarioID, new List<AnuidadeProfissionalParcela> { new AnuidadeProfissionalParcela(dataVencimentoAnuidade, 0, null) })
            {
                TipoDescontoValorID = (titulo.Pessoa as ProfissionalSistema).ObterTipoDescontoAnuidade(ano, configuracaoModuloRepository.ObterConfiguracaoAtivaPorTipo(ETipoConfiguracaoModulo.Exercício_Mínimo_Para_Desconto_Empresário_Individual)?.Inteiro),
                ProfissionalSistema = titulo.Pessoa as ProfissionalSistema,
                Titulo = titulo
            };

            anuidadeProfissional = VerificaSeExisteAnuidadeQueImpossibilitaGeracaoDeUmaNova(anuidadeProfissional);
            if (!anuidadeProfissional.EhValido)
            {
                titulo.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
                return titulo;
            }

            var dataSolicitacao = mesSolicitacao.HasValue ? new DateTime(ano, (int)mesSolicitacao, 1) : (DateTime?)null;
            if (dataSolicitacao.HasValue)
            {
                var quantidadeDuodecimos = tipoAnuidade == ETipoAnuidade.Proporcional_de_Interrupção ? (int)mesSolicitacao : anuidadeProfissional.DiferencaDeMesesParaCalculoAnuidadeRegistro(mesSolicitacao.Value);
                anuidadeProfissional.InformarQuantidadeDuodecimoEDataSolicitacao(quantidadeDuodecimos, dataSolicitacao ?? MinValue);
            }

            anuidadeProfissional.AtualizarCamposDependentesDasParcelas();
            if (anuidadeProfissional.EstadoValido())
            {
                titulo.AnuidadesProfissional.Add(anuidadeProfissional);
                return titulo;
            }

            titulo.AdicionarQuebrasDeRegra(anuidadeProfissional.ObterMensagens());
            return titulo;
        }
    }
}