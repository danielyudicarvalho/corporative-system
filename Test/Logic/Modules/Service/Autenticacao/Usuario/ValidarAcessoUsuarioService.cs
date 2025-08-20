namespace Test.Logic.Modules.Service.Autenticacao.Usuario
{
    using Moq;
    using NUnit.Framework;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using Test.Logic.Builders.Autenticacao;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using Test.Logic.Builders.GestaoPessoal.Colaborador;
    using global::Domain.Logic.Entities.Administracao;
    using Test.Logic.Builders.Administracao;    
    using System;
    using static System.DateTime;
    using System.Linq;
    using System.Collections.Generic;

    partial class UsuarioServiceTest
    {
        
        private int grupoAcessoPerfilID = 1;        

        [Test]
        public void Ao_Validar_O_Acesso_E_Nao_For_Posivel_Obter_O_Usuario_Retornar_Quebra_De_Regra() 
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }
        [Test]
        public void Ao_Validar_O_Acesso_E_Nao_For_Posivel_Obter_O_Grupo_Acesso_Perfil_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Afastamento_E_Colaborador_Possuir_Um_Afastamento_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(false,true));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Afastamento_E_Colaborador_Possuir_Um_Afastamento_Cancelado_Retornar_Sucesso()
        {
            var usuarioBD = ObterUsuarioAcesso();
            usuarioBD.PessoaFisica.ColaboradoresAtivos.First().Afastamentos.First().SituacaoValorID = ESituacaoAfastamentoColaborador.CANCELADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(false, true));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Afastamento_E_Colaborador_Possuir_Um_Afastamento_Finalizado_Retornar_Sucesso()
        {
            var usuarioBD = ObterUsuarioAcesso();
            usuarioBD.PessoaFisica.ColaboradoresAtivos.First().Afastamentos.First().SituacaoValorID = ESituacaoAfastamentoColaborador.FINALIZADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(false, true));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Nao_Valida_Afastamento_E_Colaborador_Possuir_Um_Afastamento_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(false, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_Nao_For_Possivel_Obeter_O_Expediente_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());            

            expedienteRepository.Setup(x => x.ObterValidos());

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Fora_Do_Expediente_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            var expediente = ObterExpedientesValidos();
            expediente.First().Inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            expediente.First().Fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expediente.AsQueryable());

            feriadoRepository.Setup(x=>x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Fora_Do_Expediente_Porem_Tiver_Permissao_Para_Acesso_Retornar_Sucesso()
        {

            var usuarioBD = ObterUsuarioAcesso();

            usuarioBD.PessoaFisica.ColaboradoresAtivos.First().AcessosForaExpediente.Add(
                ColaboradorAcessoForaExpedienteBuilder
                .CriarUmAcesso()
                .ComDataInicio(Now.AddHours(-1))
                .ComDataFinal(Now.AddHours(1))
                .ComSituacaoValorID(ESituacaoColaboradorAcesso.ATIVO)
                .Criar());


            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            var expediente = ObterExpedientesValidos();
            expediente.First().Inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            expediente.First().Fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expediente.AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Porem_For_Feriado_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(ObterExpedientesValidos().AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(false);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Porem_For_Feriado_E_Tiver_Permissao_Para_Acesso_Retornar_Sucesso()
        {
            var usuarioBD = ObterUsuarioAcesso();

            usuarioBD.PessoaFisica.ColaboradoresAtivos.First().AcessosForaExpediente.Add(
                ColaboradorAcessoForaExpedienteBuilder
                .CriarUmAcesso()
                .ComDataInicio(Now.AddHours(-1))
                .ComDataFinal(Now.AddHours(1))
                .ComSituacaoValorID(ESituacaoColaboradorAcesso.ATIVO)
                .Criar()
                );

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioBD);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(ObterExpedientesValidos().AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(false);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());         

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(ObterExpedientesValidos().AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Porem_Existir_Um_Expediente_Exclusivo_Para_O_Dia_De_Hoje_Estiver_Fora_Do_Horario_Retornar_Quebra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());

            var inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            var fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            var expFora = ExpedienteBuilder
                 .CriarUmNovoExpediente()
                 .ComSituacaoValorID(ESituacaoExpediente.ATIVO)
                 .ComInicio(inicio)
                 .ComFim(fim)
                 .ComExpedienteID(1)
                 .ComData(Today)
                 .Criar();

            var expedientes = ObterExpedientesValidos();
            expedientes.Add(expFora);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expedientes.AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_E_O_Expediente_Padrao_Exiver_Fora_Do_Horario_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());


            var inicio = new TimeSpan(Now.AddHours(-2).Hour, Now.Minute, 0);
            var fim = new TimeSpan(Now.AddHours(3).Hour, Now.Minute, 0);

            var expFora = ExpedienteBuilder
                 .CriarUmNovoExpediente()
                 .ComSituacaoValorID(ESituacaoExpediente.ATIVO)
                 .ComInicio(inicio)
                 .ComFim(fim)
                 .ComExpedienteID(1)
                 .ComData(Today)
                 .Criar();

            var expedientes = ObterExpedientesValidos();
            expedientes.First().Inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            expedientes.First().Fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            expedientes.Add(expFora);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expedientes.AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }






        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Porem_Existir_Um_Expediente_Exclusivo_Para_O_Perfil_E_Estiver_Fora_Do_Horario_Retornar_Quebra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());



            var inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            var fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            var expFora = ExpedienteBuilder
                 .CriarUmNovoExpediente()
                 .ComSituacaoValorID(ESituacaoExpediente.ATIVO)
                 .ComInicio(inicio)
                 .ComFim(fim)
                 .ComExpedienteID(1)
                 .ComPerfilID(ObterGrupoAcessoPerfil(true, false).PerfilID)
                 .Criar();

            var expedientes = ObterExpedientesValidos();
            expedientes.Add(expFora);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expedientes.AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.False(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Validar_O_Acesso_E_O_Perfil_Validar_Expediente_E_A_Data_Atual_Extiver_Dentro_Do_Expediente_Para_O_Perfil_E_O_Expediente_Padrao_Exiver_Fora_Do_Horario_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterUsuarioAcesso());


            var inicio = new TimeSpan(Now.AddHours(-2).Hour, Now.Minute, 0);
            var fim = new TimeSpan(Now.AddHours(3).Hour, Now.Minute, 0);

            var expFora = ExpedienteBuilder
                 .CriarUmNovoExpediente()
                 .ComSituacaoValorID(ESituacaoExpediente.ATIVO)
                 .ComInicio(inicio)
                 .ComFim(fim)
                 .ComExpedienteID(1)
                 .ComPerfilID(ObterGrupoAcessoPerfil(true, false).PerfilID)
                 .Criar();

            var expedientes = ObterExpedientesValidos();
           expedientes.First().Inicio = new TimeSpan(Now.AddHours(-7).Hour, Now.Minute, 0);
            expedientes.First().Fim = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);

            expedientes.Add(expFora);

            expedienteRepository.Setup(x => x.ObterValidos()).Returns(expedientes.AsQueryable());

            feriadoRepository.Setup(x => x.PossuiExpediente(It.IsAny<DateTime>())).Returns(true);

            _grupoAcessoPerfilRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterGrupoAcessoPerfil(true, false));

            var usuario = _service.ValidarAcesso(grupoAcessoPerfilID, _usuarioLogado);

            Assert.True(usuario.EhValido, usuario.ObterMensagensPorExtenso());
        }




        private List<Expediente> ObterExpedientesValidos() 
        {
            var inicio = new TimeSpan(Now.AddHours(-1).Hour, Now.Minute, 0);
            var fim = new TimeSpan(Now.AddHours(1).Hour, Now.Minute, 0);

            return new List<Expediente> {
                ExpedienteBuilder
                 .CriarUmNovoExpediente()
                 .ComSituacaoValorID(ESituacaoExpediente.ATIVO)
                 .ComInicio(inicio)
                 .ComFim(fim)
                 .ComExpedienteID(1)
                 .Criar() };

        }


        private GrupoAcessoPerfil ObterGrupoAcessoPerfil(bool validaHoraAcesso = false, bool validaAfastamento = false)
        {
            var perfil = PerfilBuilder
                    .CriarUmNovoPerfil()
                    .ComPerfilID(EPerfil.FINANCEIRO.ToInt32())
                    .ComNome(EPerfil.FINANCEIRO.Descricao())
                    .Criar();

            perfil.ValidaHorarioAcesso = validaHoraAcesso;
            perfil.ValidaAfastamento = validaAfastamento; 

            return GrupoAcessoPerfilBuilder
                .CriarUmNovoGrupoAcessoPerfil()
                .ComGrupoAcessoPerfilID(grupoAcessoPerfilID)
                    .ComPerfil(perfil)
                .Criar();

        }

        private Usuario ObterUsuarioAcesso() 
        {
            var pf = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()                                
                .AdicionarColaborador(ColaboradorBuilder
                    .CriarUmNovoColaborador()
                    .ComSituacao(ESituacaoColaborador.ATIVO)
                    .AdicionarAfastamento(ColaboradorAfastamentoBuilder
                        .CriarUmNovoAfastamento()
                        .ComSituacaoValorID(ESituacaoAfastamentoColaborador.ATIVO)
                        .ComDataInicio(Today)

                        .ComTipoAfastamento(TipoAfastamentoColaboradorBuilder
                            .CriarUmNovoTipo()
                            .ComTipoAfastamentoColaboradorID(2)
                            .ComDescricao("Férias")
                            .Criar())
                        .Criar())
                    .Criar())
                .Criar();


           return  UsuarioBuilder.CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)                
                .ComPessoaFisica(pf)
                .Criar();

        }

    }
}
