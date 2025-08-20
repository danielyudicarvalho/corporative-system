namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Cadastro;
    using Cadastro.PF;
    using Cadastro.PF.Profissional;
    using Cadastro.PJ;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Cadastro;
    using System.Linq;
    using static System.DateTime;

    public partial class RecuperacaoCredito
    {
        public bool ValidarPasso1()
        {
            if (string.IsNullOrEmpty(CpfCnpj))
                AdicionarQuebraDeRegra("CPF/CNPJ não informado!");

            if (string.IsNullOrEmpty(Nome))
                AdicionarQuebraDeRegra("Nome não informado!");

            if (PessoaID <= 0 || Pessoa == null)
            {
                AdicionarQuebraDeRegra("Devedor não informado!");
                return false;
            }

            Pessoa.VerificaSePossuiRecuperacaoCreditoComParcelaVencidaSemPagamento();
            if (!Pessoa.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(Pessoa.ObterMensagens());
                Pessoa.LimparMensagem();
                return EhValido;
            }

            if (Pessoa is PessoaJuridica && string.IsNullOrEmpty(RazaoSocial))
                AdicionarQuebraDeRegra("Razão social não informada!");

            VerificaSeDevedorPossuiEnderecoDeCorrespondenciaEUsuarioAtivo();

            if (Calendario == null || !Calendario.EstadoValido())
            {
                AdicionarQuebraDeRegra("Calendário da Recuperação de Crédito não informado!");
                return false;
            }

            if (TipoDividaRecuperacaoCreditoValorID <= 0)
            {
                AdicionarQuebraDeRegra("Tipo da dívida não informada!");
                return false;
            }

            if (TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade)
                ValidarAnuidade();

            if (PassoValorID <= 0)
                AdicionarQuebraDeRegra("O passo não foi informado!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuário de Cadastro não informado!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data do Cadastro não informada!");

            return EhValido;
        }

        private void ValidarAnuidade()
        {
            if (!Pessoa.EhEmpresaOuProfissionalDoSistemaConfeaCrea())
            {
                AdicionarQuebraDeRegra($"O tipo de Recuperação de Crédito {TipoDividaRecuperacaoCreditoValorID.Descricao()} só pode ser informado para Profissional/Empresa do sistema CONFEA/CREA!");
                return;
            }

            if (!AnuidadesAtivas.Any())
            {
                AdicionarQuebraDeRegra($"Informe ao menos uma anuidade para {Nome}!");
                return;
            }

            foreach (var anuidade in AnuidadesAtivas)
            {
                anuidade.RecuperacaoCredito = this;
                anuidade.VerificaSePodeSerUtilizadaNaRecuperacaoDeCredito();
                if (anuidade.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(anuidade.ObterMensagens());
            }
        }

        private void InformarAnuidadesEmpresa(int anuidadeEmpresaID, int usuarioID)
        {
            if (!(Pessoa is EmpresaSistema empresa)) return;

            var exercicio = empresa.AnuidadesEmpresaValidas.First(x => x.AnuidadeEmpresaID == anuidadeEmpresaID)?.Ano ?? 0;
            foreach (var anuidade in empresa.ObterAnuidadesEmAbertoApartirDoExercicio(exercicio))
                AdicionarAnuidade(new RecuperacaoCreditoAnuidade(anuidade, usuarioID));
        }

        private void InformarAnuidadesProfissional(int anuidadeProfissionalID, int usuarioID)
        {
            if (!(Pessoa is ProfissionalSistema profissional)) return;

            var exercicio = profissional.AnuidadesProfissional.First(x => x.AnuidadeProfissionalID == anuidadeProfissionalID)?.Ano ?? 0;
            foreach (var anuidade in profissional.ObterAnuidadesEmAbertoApartirDoExercicio(exercicio))
                AdicionarAnuidade(new RecuperacaoCreditoAnuidade(anuidade, usuarioID));
        }

        private void AdicionarAnuidade(RecuperacaoCreditoAnuidade anuidade)
        {
            if (anuidade.EstadoValido())
                Anuidades.Add(anuidade);
            else
            {
                AdicionarMensagens(anuidade.ObterMensagens());
                EhValido = false;
            }
        }

        internal void InformarDevedor(Pessoa pessoa)
        {
            PessoaID = pessoa.PessoaID;
            Nome = pessoa.Nome;
            CpfCnpj = pessoa.CpfCnpj;
            if (pessoa is PessoaJuridica pessoaJuridica)
                RazaoSocial = pessoaJuridica.RazaoSocial;

            Pessoa = pessoa;
        }

        internal void InformarPasso1(ETipoDividaRecuperacaoCredito tipoRecuperacaoCredito, int? anuidadeID, RecuperacaoCreditoCalendario calendario, int usuarioID)
        {
            InformarTipoDividaSituacaoUsuarioCadastro(tipoRecuperacaoCredito, usuarioID);
            Calendario = calendario;

            if (TipoDividaRecuperacaoCreditoValorID == ETipoDividaRecuperacaoCredito.Anuidade && anuidadeID.HasValue)
            {
                if (Pessoa.ObterTipoPessoa() == ETipoPessoa.FÍSICA)
                    InformarAnuidadesProfissional(anuidadeID.Value, usuarioID);
                else if (Pessoa.ObterTipoPessoa() == ETipoPessoa.JURÍDICA)
                    InformarAnuidadesEmpresa(anuidadeID.Value, usuarioID);
            }
            AtribuirProximoPasso(EPassoRecuperacaoCredito.Passo_2________Dívida);
        }

        internal void VerificaSeDevedorPossuiEnderecoDeCorrespondenciaEUsuarioAtivo()
        {
            Pessoa.VerificaSePossuiEnderecoDeCorrespondencia();

            switch (Pessoa)
            {
                case PessoaFisica pessoaFisica:
                    pessoaFisica.VerificaSePossuiUsuarioAtivo();
                    break;
                case PessoaJuridica pessoaJuridica:
                    pessoaJuridica.VerificaSePossuiUsuarioVinculadoAEmpresa();
                    break;
            }

            if (Pessoa.EhValido) return;

            AdicionarMensagens(Pessoa.ObterMensagens());
            EhValido = false;
        }
    }
}