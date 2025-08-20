using System;
using NUnit.Framework;

namespace Test.Logic.Modules.Domain.Cadastro.Postagem
{
    public partial class ControlePostagemTest
    {
        [Test]
        public void Ao_Invocar_O_Estado_Valido_Sem_O_Numero_Do_AR_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.NumeroAR = null;

            Assert.False(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Sem_Endereco_Preenchido_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Cep = null;

            Assert.False(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Sem_O_Nome_Preenchido_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.Nome = null;

            Assert.False(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_O_UsuarioCadastroARID_Preenchido_Com_Zero_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.UsuarioCadastroARID = 0;

            Assert.False(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_O_DataCadastroAR_Preenchida_Com_Zero_Retornar_Quebra_De_Regra()
        {
            var controle = ControleTeste();
            controle.DataCadastroAR = DateTime.MinValue;

            Assert.False(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Valido_Com_Todos_Campos_Preenchidos_Que_Satisfação_As_Regras_De_Negócio_Retornar_Sucesso()
        {
            var controle = ControleTeste();

            Assert.True(controle.EstadoValido(), controle.ObterMensagensPorExtenso());
        }

    }
}
