namespace Business.Logic.Administracao
{
    using Architecture;
    using Cadastro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.IAdministracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class PessoaAreaBusiness : BaseBusiness<PessoaArea>
    {
        protected readonly IPessoaAreaRepository repository;

        public PessoaAreaBusiness()
        {
            repository = new PessoaAreaRepository();
        }

        public IQueryable<PessoaArea> ObterPorPessoa(int pessoaID)
        {
            return repository.ObterSomente(x => x.Pessoa.SituacaoValorID == ESituacaoPessoa.ATIVO && x.PessoaID == pessoaID && x.DataInicio <= Today && x.DataFinal == null);
        }

        public IQueryable<PessoaArea> ObterAgentesFiscaisAtivos()
        {
            return repository.ObterSomente(x => x.Pessoa.SituacaoValorID == ESituacaoPessoa.ATIVO && x.CargoID == (int)ECargo.AGENTE_FISCAL && x.Cargo.SituacaoValorID == ESituacaoCargo.ATIVO && x.DataInicio <= Today && x.DataFinal == null).OrderBy(x => x.Pessoa.Nome);
        }

        public PessoaArea Obter(int areaID, ECargo cargoID)
        {
            var areaBusiness = new AreaBusiness();
            areaBusiness.Obter(areaID);
            return areaBusiness.Entidade == null ? null : repository.Obter(x => (x.AreaID == areaBusiness.Entidade.AreaID || x.AreaID == areaBusiness.Entidade.AreaPaiID)
                && x.CargoID == (int)cargoID && x.DataFinal == null);
        }

        public bool PessoaEhGerenteSuperintendentePresidente(int pessoaID)
        {
            return repository.Existe(x => x.PessoaID == pessoaID && new[] { ECargo.GERENTE, ECargo.SUPERINTENDENTE, ECargo.PRESIDENTE }.Contains((ECargo)x.CargoID) && x.Cargo.SituacaoValorID == ESituacaoCargo.ATIVO && x.DataFinal == null);
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.PessoaAreaID == id);
        }

        public PessoaFisica ObterPessoa(int id)
        {
            return (PessoaFisica) new PessoaFisicaBusiness().Obter(id);
        }

        public PessoaFisica PesquisarPessoa(string cpfCnpj)
        {
            var pessoa = new PessoaFisicaBusiness().Obter(cpfCnpj);

            if (pessoa == null)
            {
                AdicionarMensagem("Pessoa não encontrada.", ETipoMensagem.ERRO);
                return null;
            }
            //Pessoa id 1 é o usuário do sistema
            if (pessoa.SituacaoValorID != ESituacaoPessoa.ATIVO || pessoa.PessoaID == 1)
            {
                AdicionarMensagem("Pessoa não está com a situação ativa no sistema!", ETipoMensagem.ERRO);
                return null;
            }

            return pessoa;

        }

        public bool PessoaEstaLotadaNoCREA(int pessoaID)
        {
            return repository.Existe(x => x.PessoaID == pessoaID && x.DataFinal == null && x.CargoID != null);
        }

        public IQueryable<Area> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID)
        {
            return new AreaBusiness().ObterAreasQuePessoaNaoEstaVinculada(pessoaID);
        }

        public IQueryable<Cargo> ObterCargos(int areaID)
        {
            return new CargoBusiness().ObterTodosAtivosPorArea(areaID);
        }

        public IQueryable<PessoaArea> ObterRelatoresAtivos(int areaID)
        {
            return repository.ObterSomente(x => x.AreaID == areaID
            && !x.DataFinal.HasValue
            && x.CargoID.HasValue && new[]
            {
                ECargo.ASSESSOR_TÉCNICO,
                ECargo.CONSELHEIRO,
                ECargo.COORDENADOR,
                ECargo.COORDENADOR_ADJUNTO,
                ECargo.COORDENADOR_POR_DELEGAÇÃO
            }.Contains((ECargo)x.CargoID)).AsQueryable();
        }

        public IQueryable<Pessoa> ObterParticipantesProcesso(string nomeCpf)
        {
            nomeCpf = nomeCpf.RemoveMascara();
            var participantes = new[] {
                (int)ECargo.ASSESSOR_TÉCNICO,
                (int)ECargo.CONSELHEIRO,
                (int)ECargo.COORDENADOR,
                (int)ECargo.COORDENADOR_ADJUNTO,
                (int)ECargo.COORDENADOR_POR_DELEGAÇÃO
            };

            return repository.ObterSomente(pa => pa.CargoID.HasValue 
                && participantes.Contains(pa.CargoID.Value)
                && (string.IsNullOrEmpty(nomeCpf) || pa.Pessoa.CpfCnpj.Contains(nomeCpf) || pa.Pessoa.Nome.Contains(nomeCpf))).Select(pa => pa.Pessoa).Distinct();
        }

        public void InsereOuEdita()
        {
            if (Entidade.PessoaAreaID == 0)
                Inserir();
            else
                Editar();
        }

        private void Inserir()
        {
            var pessoID = Entidade.PessoaID;
            Entidade =  new PessoaArea(Entidade,UsuarioLogado.UsuarioID);
            Entidade.PessoaID = pessoID;
            if(!EstadoValido()) return;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Pessoa associada a área com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível associar a Pessoa a área!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        private void Editar()
        {
            var pessoaAreaBd = repository.Obter(x => x.PessoaAreaID == Entidade.PessoaAreaID);
            if (pessoaAreaBd == null)
            {
                AdicionarMensagem("Pessoa a área não encontrada!", ETipoMensagem.ERRO);
                EhValido = false;
                return;
            }

            pessoaAreaBd.Editar(Entidade,UsuarioLogado.UsuarioID);

            Entidade = pessoaAreaBd;

            if (!EstadoValido()) return;

            if (repository.Atualizar(pessoaAreaBd))
                AdicionarMensagem("Pessoa área atualizada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível atualizar a Pessoa a área!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (!Entidade.EstadoValido())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
            }

            return EhValido;
        }

        public bool FazParteDaOuvidoria(int pessoaID)
        {
            try
            {
                return repository.Existe(x => x.PessoaID == pessoaID &&
                                              x.AreaID == (int)EArea.OUVIDORIA &&
                                              x.DataFinal == null);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public IEnumerable<Select2> Select2QueryPessoaAreaParesAvaliacao(Select2Query param)
        {
            IEnumerable<Select2> retorno = Enumerable.Empty<Select2>();
            param.q = param.q.RemoveMascara();
            if (!string.IsNullOrWhiteSpace(param.q))
                retorno = repository.ObterSomente(pa => pa.Pessoa is PessoaFisica && ((PessoaFisica)pa.Pessoa).Usuarios.Any()
                    && (pa.Pessoa.Nome.ToLower().Contains(param.q.ToLower()) || pa.Pessoa.CpfCnpj.StartsWith(param.q) || pa.Pessoa.Email.ToLower().Contains(param.q.ToLower())))
                    .AsEnumerable().Select(pa => new Select2 { id = pa.PessoaID, text = $"{pa.Pessoa.CpfCnpj.FormatarIeCpfCnpj()} - {pa.Pessoa.Nome} / E-mail: {pa.Pessoa.Email}" });

            return retorno;
        }
    }
}