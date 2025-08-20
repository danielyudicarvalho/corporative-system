namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Administracao;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Processo.Administrativo;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using Entities.Processo.Administrativo;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class AnuidadeCobrancaService
    {
        public AnuidadeCobranca GerarCobrancas(ETipoPessoa tipoPessoa, List<int> pessoaIDs, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = new AnuidadeCobranca();
            ValidarGerarCobrancas(anuidadeCobranca, tipoPessoa, pessoaIDs, usuarioLogado);
            if (!anuidadeCobranca.EhValido) return anuidadeCobranca;

            if (tipoPessoa == ETipoPessoa.FÍSICA)
                GerarCobrancasProfissional(anuidadeCobranca, pessoaIDs, usuarioLogado);
            else
                GerarCobrancasEmpresa(anuidadeCobranca, pessoaIDs, usuarioLogado);

            return anuidadeCobranca;
        }


        public AnuidadeCobranca GerarCobrancas(ETipoPessoa tipoPessoa, List<string> cpfCnpjs, UsuarioLogado usuarioLogado)
        {
            var anuidadeCobranca = new AnuidadeCobranca();

            if (cpfCnpjs == null || !cpfCnpjs.Any())
            {
                anuidadeCobranca.AdicionarQuebraDeRegra("Selecione ao menos uma anuidade para gerar a cobrança!");
                return anuidadeCobranca;
            }

            foreach (var cpfCnpj in cpfCnpjs)
            {
                anuidadeCobranca.AdicionarMensagens(tipoPessoa == ETipoPessoa.FÍSICA
                    ? GerarCobrancaIndividualProfissional(cpfCnpj, usuarioLogado).ObterMensagens()
                    : GerarCobrancaIndividualEmpresa(cpfCnpj, usuarioLogado).ObterMensagens());
            }

            return anuidadeCobranca;
        }

        private void ValidarGerarCobrancas(AnuidadeCobranca anuidadeCobranca, ETipoPessoa tipoPessoa, List<int> pessoaIDs, UsuarioLogado usuarioLogado)
        {
            if (!usuarioLogado.PertenceAhArea(EArea.ÁREA_DE_REGISTRO_E_CADASTRO))
                anuidadeCobranca.AdicionarQuebraDeRegra($"{usuarioLogado.Nome} não pertence a área {EArea.ÁREA_DE_REGISTRO_E_CADASTRO.Descricao()}");

            if (pessoaIDs == null || !pessoaIDs.Any())
                anuidadeCobranca.AdicionarQuebraDeRegra("Informe ao menos um profissional ou empresa!");

            if (tipoPessoa <= 0)
                anuidadeCobranca.AdicionarQuebraDeRegra("Informe o tipo de pessoa!");
        }
        private void InserirProcessoAdmDeCobranca(AnuidadeCobranca anuidadeCobranca, UsuarioLogado usuarioLogado)
        {
            anuidadeCobranca.ProcessoAdministrativo = _novoProcessoAdministrativoService.Novo(ConfigurarProcessoAdministrativo(anuidadeCobranca, usuarioLogado), usuarioLogado);
            if (anuidadeCobranca.ProcessoAdministrativo.EhValido) return;

            anuidadeCobranca.AdicionarQuebrasDeRegra(anuidadeCobranca.ProcessoAdministrativo.ObterMensagens());
        }
        private void GerarCobrancasProfissional(AnuidadeCobranca anuidadeCobranca, List<int> idsPessoa, UsuarioLogado usuarioLogado)
        {
            var profissionais = _profissionalSistemaRepository.ObterPorIds(idsPessoa);
            if (!profissionais.Any())
            {
                anuidadeCobranca.AdicionarQuebraDeRegra("Profissionais não encontrados!");
                return;
            }

            var total = 0;
            var finalizar = true;

            using (var transacao = new TransactionScope())
            {
                foreach (var profissional in profissionais)
                {
                    profissional.VerificaSePodeGerarCobrancaDeAnuidade();
                    if (!profissional.EhValido)
                    {
                        anuidadeCobranca.AdicionarMensagens(profissional.ObterMensagens());
                        anuidadeCobranca.EhValido = false;
                        continue;
                    }

                    var cobranca = new AnuidadeCobranca(usuarioLogado.UsuarioID, profissional);
                    foreach (var anuidade in profissional.AnuidadesProfissionalValidas.Where(x => x.VerificaSePodeGerarCobranca()).OrderBy(x => x.Ano))
                    {
                        if (cobranca.Exercicios.Count < 2)
                            cobranca.AdicionarExercicio(anuidade.Ano, usuarioLogado.UsuarioID);
                    }

                    if (cobranca.EstadoValido())
                        InserirProcessoAdmDeCobranca(cobranca, usuarioLogado);

                    if (!cobranca.EhValido)
                    {
                        anuidadeCobranca.AdicionarMensagens(cobranca.ObterMensagens());
                        anuidadeCobranca.EhValido = false;
                        finalizar = false;
                        break;
                    }

                    total++;
                }

                if (!finalizar) return;

                anuidadeCobranca.AdicionarMensagem($"De um total de {profissionais.Count()} profissionais, {total} cobranças foram cadastradas com sucesso!", ETipoMensagem.INFORMATIVO);
                transacao.Complete();
            }
        }
        private void GerarCobrancasEmpresa(AnuidadeCobranca anuidadeCobranca, List<int> idsPessoa, UsuarioLogado usuarioLogado)
        {
            var empresas = _empresaSistemaRepository.ObterPorIds(idsPessoa);
            if (!empresas.Any())
            {
                anuidadeCobranca.AdicionarQuebraDeRegra("Empresas não encontradas!");
                return;
            }

            var total = 0;
            var finalizar = true;

            using (var transacao = new TransactionScope())
            {
                foreach (var empresa in empresas)
                {
                    empresa.VerificaSePodeGerarCobrancaDeAnuidade();
                    if (!empresa.EhValido)
                    {
                        anuidadeCobranca.AdicionarMensagens(empresa.ObterMensagens());
                        anuidadeCobranca.EhValido = false;
                        continue;
                    }

                    var cobranca = new AnuidadeCobranca(usuarioLogado.UsuarioID, empresa);
                    foreach (var anuidade in empresa.AnuidadesEmpresaValidas.Where(x => x.VerificaSePodeGerarCobranca()).OrderBy(x => x.Ano))
                    {
                        if (cobranca.Exercicios.Count < 2)
                            cobranca.AdicionarExercicio(anuidade.Ano, usuarioLogado.UsuarioID);
                    }

                    if (cobranca.EstadoValido())
                        InserirProcessoAdmDeCobranca(cobranca, usuarioLogado);

                    if (!cobranca.EhValido)
                    {
                        anuidadeCobranca.AdicionarMensagens(cobranca.ObterMensagens());
                        anuidadeCobranca.EhValido = false;
                        finalizar = false;
                        break;
                    }

                    total++;
                }

                if (!finalizar) return;

                anuidadeCobranca.AdicionarMensagem($"De um total de {empresas.Count()} empresas, {total} cobranças foram cadastradas com sucesso!", ETipoMensagem.INFORMATIVO);
                transacao.Complete();
            }
        }
        private ProcessoAdministrativo ConfigurarProcessoAdministrativo(AnuidadeCobranca anuidadeCobranca, UsuarioLogado usuarioLogado)
        {
            return new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = $"Anuidade: {anuidadeCobranca.ObterExercicios()}",
                AreaAtualID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO,
                AreaInteressadaID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO,
                AreaOrigemID = (int)EArea.ÁREA_DE_REGISTRO_E_CADASTRO,
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                ServicoID = (int)EServico.Processo_de_Cobrança_de_Anuidade,
                UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID,
                Interessados = new List<ProcessoAdmInteressado> { new ProcessoAdmInteressado(anuidadeCobranca.ObterInteressado()) }
            };
        }
    }
}