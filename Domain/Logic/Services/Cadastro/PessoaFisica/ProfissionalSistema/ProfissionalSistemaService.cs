namespace Domain.Logic.Services.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Cadastro;
    using Entities.Autenticacao;
    using Entities.Cadastro.PF.Profissional;
    using Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Linq;

    public partial class ProfissionalSistemaService : BaseService<ProfissionalSistema>, IProfissionalSistemaService
    {
        private new readonly IProfissionalSistemaRepository _repository;

        public ProfissionalSistemaService(IProfissionalSistemaRepository repository) : base(repository)
        {
            _repository = repository;
        }

        public string ObterCpf(int profissionalSistemaID)
        {
            return _repository.ObterCpfPorID(profissionalSistemaID);
        }

        public ProfissionalSistema ObterPorID(int profissionalSistemaID)
        {
            return _repository.ObterPorID(profissionalSistemaID);
        }

        private ProfissionalSistema ObterPorIDValidando(int profissionalSistemaID)
        {
            var profissionalSistema = ObterPorID(profissionalSistemaID);
            if (profissionalSistema != null) return profissionalSistema;

            profissionalSistema = new ProfissionalSistema();
            profissionalSistema.AdicionarQuebraDeRegra("Não foi possível obter o profissional");
            return profissionalSistema;
        }

        public ProfissionalSistema InativarProfissionalPelaManutencao(int profissionalSistemaID, EMotivoSituacaoProfissionalSistema motivoSituacao, UsuarioLogado usuarioLogado)
        {
            var profissional = _repository.ObterPorID(profissionalSistemaID);

            if (profissional == null)
            {
                profissional = new ProfissionalSistema();
                profissional.AdicionarMensagem("Profissional não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                profissional.EhValido = false;
                return profissional;
            }

            if (!ValidarInativacaoPelaManutencao(ref profissional, motivoSituacao))
                return profissional;

            profissional.Inativar(motivoSituacao, usuarioLogado.UsuarioID);
            if (profissional.EhValido)
                profissional.EhValido = _repository.Atualizar(profissional);

            if (profissional.EhValido)
                profissional.AdicionarMensagem($"Profissional {profissional.Nome} inativado com sucesso!", ETipoMensagem.SUCESSO);
            else
                profissional.AdicionarMensagem($"Não foi possível inativar o Profissional {profissional.Nome}", ETipoMensagem.ERRO);

            return profissional;
        }

        public ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(EUF ufRegistro, string numeroRegistro)
        {
            var profissionalSistema = new ProfissionalSistema();
            if (string.IsNullOrWhiteSpace(numeroRegistro) || ufRegistro == 0)
            {
                profissionalSistema.CodigoMensagem = (int)EMensagemValidacao.Profissional_não_localizado_na_base_de_dados;
                profissionalSistema.AdicionarQuebraDeRegra($"{EMensagemValidacao.Profissional_não_localizado_na_base_de_dados.Descricao()}!");
                return profissionalSistema;
            }

            var profissionalSistemaBD = _repository.ObterPorNumeroRegistroUFRegistro(numeroRegistro, ufRegistro);
            profissionalSistema = VerificaSePodeEmitirReceitaAgronomicaUsuarioWbs(profissionalSistema, profissionalSistemaBD);

            return profissionalSistema;
        }

        public ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string cpf)
        {
            var profissionalSistema = new ProfissionalSistema();
            cpf = cpf.RemoveMascara();
            if (string.IsNullOrWhiteSpace(cpf) || !cpf.ValidarCPF())
            {
                profissionalSistema.CodigoMensagem = (int)EMensagemValidacao.Profissional_não_localizado_na_base_de_dados;
                profissionalSistema.AdicionarQuebraDeRegra($"{EMensagemValidacao.Profissional_não_localizado_na_base_de_dados.Descricao()}!");
                return profissionalSistema;
            }

            var profissionalSistemaBD = _repository.ObterPorCpf(cpf);
            profissionalSistema = VerificaSePodeEmitirReceitaAgronomicaUsuarioWbs(profissionalSistema, profissionalSistemaBD);

            return profissionalSistema;
        }

        public ProfissionalSistema ObterProfissionalValidoParaEmissaoDeReceitaPorID(int profissionalID)
        {
            var profissional = ObterPorIDValidando(profissionalID);

            if (!profissional.EhValido) return profissional;

            profissional.VerificaSePodeEmitirRA();

            return profissional;
        }

        public ProfissionalSistema ObterProfissionalValidoParaEmissaoDeCertidao(string cpf)
        {
            return ObterProfissionalValidoParaEmissaoDeCertidao(_repository.ObterPorCpf(cpf), 0);
        }

        public ProfissionalSistema ObterProfissionalValidoParaEmissaoDeCertidao(int profissionalSistemaID, ETipoCertidaoPF tipoCertidaoPF)
        {
            return ObterProfissionalValidoParaEmissaoDeCertidao(_repository.ObterPorID(profissionalSistemaID), tipoCertidaoPF);
        }

        public ProfissionalSistema ObterProfissionalValidoParaCadastroConselheiro(string cpf)
        {
            var profissional = _repository.ObterPorCpf(cpf);

            if (profissional != null)
                profissional.VerificaSePodeSerConselheiro();
            else
            {
                profissional = new ProfissionalSistema();
                profissional.AdicionarQuebraDeRegra("Profissional não encontrado!");
            }

            return profissional;
        }

        private bool ValidarInativacaoPelaManutencao(ref ProfissionalSistema profissional, EMotivoSituacaoProfissionalSistema motivoSituacao)
        {

            if (profissional.SituacaoProfissionalValorID == ESituacaoProfissionalSistema.INATIVO)
            {
                profissional.AdicionarMensagem($"O Profissional {profissional.Nome} já está inativo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                profissional.EhValido = false;
            }

            if (!new[]{
                EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO,
                EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_VISTO
            }.Contains(motivoSituacao))
            {
                profissional.AdicionarMensagem($"Motivo informado {motivoSituacao.Descricao()} não é permitido para Inativação pela Manutenção do Profissional!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                profissional.EhValido = false;
            }

            if (motivoSituacao == EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_VISTO &&
                profissional.UFRegistroID == EUF.MS)
            {
                profissional.AdicionarMensagem($"Motivo informado {motivoSituacao.Descricao()} não é permitido para profissional com Registro no MS!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                profissional.EhValido = false;
            }

            if (motivoSituacao == EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO_POR_FALTA_DE_PAGAMENTO && profissional.QuantidadeDeExerciciosEmAberto() < 2)
            {
                profissional.AdicionarMensagem($"Para este Motivo {motivoSituacao.Descricao()} o profissional deve possuir pelo menos duas anuidades em aberto!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                profissional.EhValido = false;
            }

            return profissional.EhValido;

        }
        private ProfissionalSistema VerificaSePodeEmitirReceitaAgronomicaUsuarioWbs(ProfissionalSistema profissionalSistema, ProfissionalSistema profissionalSistemaBD)
        {
            if (profissionalSistemaBD == null)
            {
                profissionalSistema.CodigoMensagem = (int)EMensagemValidacao.Profissional_não_localizado_na_base_de_dados;
                profissionalSistema.AdicionarQuebraDeRegra($"{EMensagemValidacao.Profissional_não_localizado_na_base_de_dados.Descricao()}!");
                return profissionalSistema;
            }

            profissionalSistemaBD.VerificaSePodeEmitirReceitaAgronomicaUsuarioWbs();
            if (!profissionalSistemaBD.EhValido)
            {
                profissionalSistema.EhValido = false;
                profissionalSistema.CodigoMensagem = profissionalSistemaBD.CodigoMensagem;
                profissionalSistema.AdicionarMensagens(profissionalSistemaBD.ObterMensagens());
                return profissionalSistema;
            }

            profissionalSistema = profissionalSistemaBD;
            profissionalSistema.HabilitadoEmissaoReceitaPorMandadoSeguranca = profissionalSistema.PossuiRestricaoAtiva(ETipoRestricao.Decisão_Judicial________Permite_emissão_RA);
            return profissionalSistema;
        }
        private ProfissionalSistema ObterProfissionalValidoParaEmissaoDeCertidao(ProfissionalSistema profissionalSistema, ETipoCertidaoPF tipoCertidaoPF)
        {
            if (profissionalSistema == null)
            {
                profissionalSistema = new ProfissionalSistema();
                profissionalSistema.AdicionarQuebraDeRegra("Profissional não encontrado!");
                return profissionalSistema;
            }

            //TFS 3243
            if (new[] { ETipoCertidaoPF.Registro_de_Pessoa_Física, ETipoCertidaoPF.Georreferenciamento }.Contains(tipoCertidaoPF))
            {
                profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTitulo();

                if (ETipoCertidaoPF.Georreferenciamento == tipoCertidaoPF)
                    profissionalSistema.VerificaSeProfissionalPodeEmitirCertidaoDeGeorreferenciamento();
            }
            else
                profissionalSistema.VerificaSePodeEmitirCertidaoValidandoEstadoValidoDoTituloSemValidarAnuidade();

            return profissionalSistema;
        }
    }
}