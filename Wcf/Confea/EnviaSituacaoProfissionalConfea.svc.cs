namespace Wcf.Confea
{
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Cadastro.ProfissionalSistema.Confea;
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using ConfeaRegistroProfissionalServices;
    using Domain.Logic.ConstantTypes;
    using Interface;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class EnviaSituacaoProfissionalConfea : ServicoBase, IEnviaSituacaoProfissionalConfea
    {
        private readonly IProfissionalSistemaSituacaoConfeaApplication profissionalSistemaSituacaoApp;

        private const string TagServico = "Confea";

        public EnviaSituacaoProfissionalConfea(IProfissionalSistemaSituacaoConfeaApplication profissionalSistemaSituacaoApp)
        {
            this.profissionalSistemaSituacaoApp = profissionalSistemaSituacaoApp;
        }

        public void Enviar(string sysKey)
        {
            if (!ValidarSysKey(TagServico, sysKey)) return;

            try
            {
                var service = new RegistroProfissionalService();
                var profissionais = profissionalSistemaSituacaoApp.ObterParaTransmissaoPorSituacaoEMotivo(ESituacaoProfissionalSistema.INATIVO, EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO);

                foreach (var viewModel in profissionais.Where(x => x.RegistroNacionalProfissional.Substring(0, 2).Equals("13") && x.DataUltimoMovimentoProfissional != null))
                {
                    Salvar(service, viewModel);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public void Receber(string sysKey)
        {
            if (!ValidarSysKey(TagServico, sysKey)) return;

            try
            {
                var service = new RegistroProfissionalService();
                var profissionais = profissionalSistemaSituacaoApp.ObterParaTransmissaoPorSituacaoEMotivo(ESituacaoProfissionalSistema.INATIVO, EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO);

                foreach (var viewModel in profissionais.Where(x => x.DataUltimoMovimentoProfissional != null))
                {
                    Receber(service, viewModel);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public void EnviarPorProfissionalSistema(string sysKey, int profissionalSistemaID)
        {
            if (!ValidarSysKey(TagServico, sysKey)) return;

            try
            {
                Salvar(new RegistroProfissionalService(), profissionalSistemaSituacaoApp.ObterPorID(profissionalSistemaID));
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public void ReceberPorProfissionalSistema(string sysKey, int profissionalSistemaID)
        {
            if (!ValidarSysKey(TagServico, sysKey)) return;

            try
            {
                Receber(new RegistroProfissionalService(), profissionalSistemaSituacaoApp.ObterPorID(profissionalSistemaID));
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        private void Receber(RegistroProfissionalService service, ProfissionalTransmissaoConfeaViewModel viewModel)
        {
            var retorno = service.Buscar(new RegistroProfissionalFilterEntity { Rnp = viewModel.RegistroNacionalProfissional });

            profissionalSistemaSituacaoApp.Inserir(viewModel.PessoaID, ConfigurarSituacoesConfea(retorno), _usuarioLogado);
        }
        private void Salvar(RegistroProfissionalService service, ProfissionalTransmissaoConfeaViewModel viewModel)
        {
            var retorno = service.Salvar(new[] { ConfigurarProfissionalEnvioConfea(viewModel) });

            profissionalSistemaSituacaoApp.InserirLogTransmissao(ConfigurarLogViewModel(viewModel, retorno), _usuarioLogado);
        }
        private List<ProfissionalSistemaSituacaoConfeaViewModel> ConfigurarSituacoesConfea(RegistroProfissionalEntity[] lista)
        {
            var situacoes = new List<ProfissionalSistemaSituacaoConfeaViewModel>();

            if (lista == null || !lista.Any()) return situacoes;

            situacoes.AddRange(lista.Select(item => new ProfissionalSistemaSituacaoConfeaViewModel { DataInicio = item.DataInicio, DataFinal = item.DataFinal, Usuario = item.UsuarioCREA, SituacaoProfissionalConfeaID = (ESituacaoProfissionalSistemaCONFEA)item.SituacaoRegistro }));
            return situacoes;
        }
        private SituacaoConfeaLogTransmissaoViewModel ConfigurarLogViewModel(ProfissionalTransmissaoConfeaViewModel viewModel, ActionReturn retorno)
        {
            return new SituacaoConfeaLogTransmissaoViewModel
            {
                MensagemRetorno = string.Join("|", retorno.Mensagens.Select(x => x.Description)),
                ProfissionalPessoaID = viewModel.PessoaID,
                Data = Now,
                SituacaoProfissionalConfeaID = viewModel.SituacaoProfissionalConfeaID
            };
        }
        private RegistroProfissionalEntity ConfigurarProfissionalEnvioConfea(ProfissionalTransmissaoConfeaViewModel viewModel)
        {
            return new RegistroProfissionalEntity
            {
                CodigoCrea = Convert.ToInt16(EConselhoRegional.CREA___MS).ToString(),
                UsuarioCREA = "MS_ELIENE",
                RNP = viewModel.RegistroNacionalProfissional,
                SituacaoRegistro = (int)viewModel.SituacaoProfissionalConfeaID,
                DataInicio = viewModel.DataUltimoMovimentoProfissional ?? Now,
                Observacao = viewModel.SituacaoProfissionalConfeaID.Descricao()
            };
        }
    }
}