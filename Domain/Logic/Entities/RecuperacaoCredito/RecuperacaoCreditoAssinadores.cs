namespace Domain.Logic.Entities.RecuperacaoCredito
{
    using Cadastro.PF;
    using Cadastro.PJ;
    using ConstantTypes;
    using System.Linq;

    public partial class RecuperacaoCredito
    {
        public bool ValidarPasso4()
        {
            ValidarAssinadores();

            if (!ProcessoAdministrativoID.HasValue || ProcessoAdministrativoID <= 0)
                AdicionarQuebraDeRegra("O Processo Administrativo não foi gerado!");

            return EhValido;
        }

        internal bool ValidarAssinadores()
        {
            if (!UsuarioColaboradorCREAID.HasValue || UsuarioColaboradorCREAID <= 0)
                AdicionarQuebraDeRegra("Colaborador representante do CREA-MS não foi informado!");

            if (Pessoa is PessoaJuridica juridica)
            {
                if (UsuarioDevedorID.HasValue)
                    AdicionarQuebraDeRegra("O usuário devedor não pode ser informado!");

                if (!UsuarioRepresentanteLegalID.HasValue || UsuarioRepresentanteLegalID <= 0)
                    AdicionarQuebraDeRegra("O usuário representante legal não foi informado!");
                else
                {
                    juridica.VerificaSeUsuarioEstaVinculadoAEmpresa(UsuarioRepresentanteLegalID.Value);
                    if (!juridica.EhValido)
                    {
                        AdicionarMensagens(juridica.ObterMensagens());
                        EhValido = false;
                    }
                }
            }
            else
            {
                if (!UsuarioDevedorID.HasValue || UsuarioDevedorID <= 0)
                    AdicionarQuebraDeRegra("Informe o usuário devedor não foi informado!");
                else
                {
                    var pessoaFisica = (PessoaFisica)Pessoa;

                    if (pessoaFisica.Usuarios.All(u => u.UsuarioID != UsuarioDevedorID))
                        AdicionarQuebraDeRegra($"O Usuário devedor deve ser {Nome}!");
                }
            }

            if (!UsuarioPrimeiraTestemunhaID.HasValue || UsuarioPrimeiraTestemunhaID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário da Primeira Testemunha não foi informado!");

            if (!UsuarioSegundaTestemunhaID.HasValue || UsuarioSegundaTestemunhaID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário da Segunda Testemunha não foi informado!");

            if (UsuarioPrimeiraTestemunhaID.HasValue && UsuarioSegundaTestemunhaID.HasValue && UsuarioPrimeiraTestemunhaID == UsuarioSegundaTestemunhaID)
                AdicionarQuebraDeRegra("As testemunhas 1 e 2 devem ser pessoas distintas!");

            if (UsuarioColaboradorCREAID.HasValue)
            {
                if (UsuarioEhTestemunha(UsuarioColaboradorCREAID.Value))
                    AdicionarQuebraDeRegra("Usuário colaborador representante do CREA-MS não pode ser testemunha!");

                if (UsuarioColaboradorCREAID == UsuarioDevedorID)
                    AdicionarQuebraDeRegra("Usuário colaborador representante do CREA-MS não pode ser devedor!");
            }

            if (UsuarioDevedorID.HasValue)
            {
                if (UsuarioEhTestemunha(UsuarioDevedorID.Value))
                    AdicionarQuebraDeRegra("Usuário devedor não pode ser testemunha!");

                if (UsuarioDevedorID == UsuarioRepresentanteLegalID)
                    AdicionarQuebraDeRegra("Usuário devedor não poder ser representante legal!");
            }

            if (!UsuarioRepresentanteLegalID.HasValue) return EhValido;

            if (UsuarioEhTestemunha(UsuarioRepresentanteLegalID.Value))
                AdicionarQuebraDeRegra("Usuário representante legal não pode ser testemunha!");

            if (UsuarioColaboradorCREAID == UsuarioRepresentanteLegalID)
                AdicionarQuebraDeRegra("Usuário representante legal não pode ser colaborador!");

            return EhValido;
        }

        internal void InformarAssinadores(RecuperacaoCredito recuperacaoCreditoTela)
        {
            UsuarioDevedorID = Pessoa is PessoaFisica pessoaFisica ? pessoaFisica.Usuarios.Last().UsuarioID : recuperacaoCreditoTela.UsuarioDevedorID;
            UsuarioColaboradorCREAID = recuperacaoCreditoTela.UsuarioColaboradorCREAID;
            UsuarioRepresentanteLegalID = recuperacaoCreditoTela.UsuarioRepresentanteLegalID;
            IdentificacaoRepresentanteLegal = recuperacaoCreditoTela.IdentificacaoRepresentanteLegal;
            UsuarioPrimeiraTestemunhaID = recuperacaoCreditoTela.UsuarioPrimeiraTestemunhaID;
            UsuarioSegundaTestemunhaID = recuperacaoCreditoTela.UsuarioSegundaTestemunhaID;
        }

        public void SalvarDadosPasso4(int processoAdministrativoID, int usuarioID)
        {
            ProcessoAdministrativoID = processoAdministrativoID;
            AtribuirProximoPasso(EPassoRecuperacaoCredito.Passo_5________Finalizar, usuarioID);
        }

        private bool UsuarioEhTestemunha(int usuarioID)
        {
            return UsuarioPrimeiraTestemunhaID.HasValue && UsuarioPrimeiraTestemunhaID == usuarioID || UsuarioSegundaTestemunhaID.HasValue && UsuarioSegundaTestemunhaID == usuarioID;
        }
    }
}