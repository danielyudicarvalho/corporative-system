namespace Domain.Logic.Services.Anuidade.Cobranca
{
    using Commons.Util;
    using ConstantTypes.Administracao;
    using Entities.Anuidade.Cobranca;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public partial class AnuidadeCobrancaService
    {
        public ProfissionalSistema GerarCobrancaIndividualProfissional(string cpf, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = ObterProfissionalValidandoParaGerarCobrancaIndividual(cpf, usuarioLogado);
            if (!profissionalSistema.EhValido) return profissionalSistema;

            var cobrancas = new List<AnuidadeCobranca>();

            foreach (var ano in profissionalSistema.AnuidadesProfissionalValidasParaGerarCobranca.Select(a => a.Ano).Distinct().ToList())
            {
                var cobranca = new AnuidadeCobranca(usuarioLogado.UsuarioID, profissionalSistema);
                cobranca.AdicionarExercicio(ano, usuarioLogado.UsuarioID);
                cobranca.EstadoValido();

                if (cobranca.EhValido)
                {
                    cobrancas.Add(cobranca);
                    continue;
                }

                profissionalSistema.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
            }

            if (!profissionalSistema.EhValido) return profissionalSistema;

            GerarCobrancaProfissionalOuEmpresa(cobrancas, profissionalSistema, null, usuarioLogado);

            return profissionalSistema;
        }

        public EmpresaSistema GerarCobrancaIndividualEmpresa(string cnpj, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = ObterEmpresaValidandoParaGerarCobrancaIndividual(cnpj, usuarioLogado);
            if (!empresaSistema.EhValido) return empresaSistema;

            var cobrancas = new List<AnuidadeCobranca>();

            foreach (var ano in empresaSistema.AnuidadesEmpresaValidasParaGerarCobranca.Select(a => a.Ano).Distinct().ToList())
            {
                var cobranca = new AnuidadeCobranca(usuarioLogado.UsuarioID, empresaSistema);
                cobranca.AdicionarExercicio(ano, usuarioLogado.UsuarioID);
                cobranca.EstadoValido();

                if (cobranca.EhValido)
                {
                    cobrancas.Add(cobranca);
                    continue;
                }

                empresaSistema.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
            }

            if (!empresaSistema.EhValido) return empresaSistema;

            GerarCobrancaProfissionalOuEmpresa(cobrancas, null, empresaSistema, usuarioLogado);

            return empresaSistema;
        }

        private void GerarCobrancaProfissionalOuEmpresa(List<AnuidadeCobranca> cobrancas, ProfissionalSistema profissionalSistema, EmpresaSistema empresaSistema, UsuarioLogado usuarioLogado)
        {
            if (!cobrancas.Any())
            {
                profissionalSistema?.AdicionarQuebraDeRegra("Nenhuma cobrança foi gerada!");
                empresaSistema?.AdicionarQuebraDeRegra("Nenhuma cobrança foi gerada!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                foreach (var cobranca in cobrancas)
                {
                    InserirProcessoAdmDeCobranca(cobranca, usuarioLogado);

                    if (!cobranca.EhValido)
                    {
                        profissionalSistema?.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                        empresaSistema?.AdicionarQuebrasDeRegra(cobranca.ObterMensagens());
                        return;
                    }
                }

                if (_repository.Inserir(cobrancas))
                {

                    foreach (var cobranca in cobrancas)
                    {
                        var cob = EncaminharParaDivida(cobranca.AnuidadeCobrancaID, usuarioLogado);
                        if (cob.EhValido) continue;

                        profissionalSistema?.AdicionarQuebrasDeRegra(cob.ObterMensagens());
                        empresaSistema?.AdicionarQuebrasDeRegra(cob.ObterMensagens());
                        return;
                    }

                    var mensagemSucesso = $"\n {string.Join("\n", cobrancas.Select(c => $"{c.ObterExercicios()} N° Protocolo {c.ProcessoAdministrativo.NumeroProtocoloFormatado}"))}";

                    if (profissionalSistema != null)
                    {
                        cobrancas.ForEach(cobranca => profissionalSistema.AnuidadeCobrancas.Add(cobranca));
                        profissionalSistema.AdicionarMensagemDeSucesso($"Cobrança de anuidade gerada com sucesso para o profissional {profissionalSistema.Nome}{mensagemSucesso}");
                    }
                    else
                    {
                        cobrancas.ForEach(cobranca => empresaSistema.AnuidadeCobrancas.Add(cobranca));
                        empresaSistema.AdicionarMensagemDeSucesso($"Cobrança de anuidade gerada com sucesso para a empresa {empresaSistema.RazaoSocial ?? empresaSistema.Nome}{mensagemSucesso}");
                    }

                    transacao.Complete();
                }
                else
                {
                    profissionalSistema?.AdicionarQuebraDeRegra($"Não foi possível gerar a cobrança de anudiade para o profissional {profissionalSistema.Nome}");
                    empresaSistema?.AdicionarQuebraDeRegra($"Não foi possível gerar a cobrança de anudiade para a empresa {empresaSistema.RazaoSocial ?? empresaSistema.Nome}");
                }
            }
        }
        private ProfissionalSistema ObterProfissionalValidandoParaGerarCobrancaIndividual(string cpf, UsuarioLogado usuarioLogado)
        {
            var profissionalSistema = new ProfissionalSistema();

            if (!usuarioLogado.PertenceAhArea(EArea.ÁREA_DE_REGISTRO_E_CADASTRO))
            {
                profissionalSistema.AdicionarQuebraDeRegra($"{usuarioLogado.Nome} não pertence a área {EArea.ÁREA_DE_REGISTRO_E_CADASTRO.Descricao()}");
                return profissionalSistema;
            }

            cpf = cpf.RemoveMascara();
            if (string.IsNullOrEmpty(cpf))
            {
                profissionalSistema.AdicionarQuebraDeRegra("Obrigatório informar o CPF");
                return profissionalSistema;
            }

            if (!cpf.ValidarCPF())
            {
                profissionalSistema.AdicionarQuebraDeRegra("CPF inválido");
                return profissionalSistema;
            }

            profissionalSistema = _profissionalSistemaRepository.ObterPorCpf(cpf);
            if (profissionalSistema == null)
            {
                profissionalSistema = new ProfissionalSistema();
                profissionalSistema.AdicionarQuebraDeRegra($"Não existe profissional com o CPF {cpf.FormatarCPF()}");
                return profissionalSistema;
            }

            profissionalSistema.VerificaSePodeGerarCobrancaDeAnuidade();
            return profissionalSistema;
        }
        private EmpresaSistema ObterEmpresaValidandoParaGerarCobrancaIndividual(string cnpj, UsuarioLogado usuarioLogado)
        {
            var empresaSistema = new EmpresaSistema();

            if (!usuarioLogado.PertenceAhArea(EArea.ÁREA_DE_REGISTRO_E_CADASTRO))
            {
                empresaSistema.AdicionarQuebraDeRegra($"{usuarioLogado.Nome} não pertence a área {EArea.ÁREA_DE_REGISTRO_E_CADASTRO.Descricao()}");
                return empresaSistema;
            }

            cnpj = cnpj.RemoveMascara();
            if (string.IsNullOrEmpty(cnpj))
            {
                empresaSistema.AdicionarQuebraDeRegra("Obrigatório informar o CNPJ");
                return empresaSistema;
            }

            if (!cnpj.ValidarCnpj())
            {
                empresaSistema.AdicionarQuebraDeRegra("CNPJ inválido");
                return empresaSistema;
            }

            empresaSistema = _empresaSistemaRepository.ObterPorCnpj(cnpj);
            if (empresaSistema == null)
            {
                empresaSistema = new EmpresaSistema();
                empresaSistema.AdicionarQuebraDeRegra($"Não existe empresa com o CNPJ {cnpj.FormatarCNPJ()}");
                return empresaSistema;
            }

            empresaSistema.VerificaSePodeGerarCobrancaDeAnuidade();
            return empresaSistema;
        }
    }
}