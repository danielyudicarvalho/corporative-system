namespace Business.Logic.Administracao
{
    using Application.ViewModel.Administracao;
    using Architecture;
    using AutoMapper;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Administracao;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.IAdministracao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class AreaBusiness : BaseBusiness<Area>
    {
        private readonly IAreaRepository repository;

        public AreaBusiness()
        {
            repository = new AreaRepository();
        }

        public IQueryable<Area> ObterAreasPessoa(int pessoaID)
        {
            return repository.ObterSomente(x => x.PessoasAreas.Any(y => y.PessoaID == pessoaID)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasPessoaAtiva(int pessoaID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.PessoasAreas.Any(y => y.PessoaID == pessoaID && !y.DataFinal.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterAreasQuePessoaNaoEstaVinculada(int pessoaID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && !x.PessoasAreas.Any(y => y.PessoaID == pessoaID && !y.DataFinal.HasValue)).OrderBy(a => a.Descricao);
        }

        public IQueryable<Area> ObterTodasAtivas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA).OrderBy(x => x.Descricao);
        }

        public IQueryable<Area> ObterAreasFilhas(int areaID)
        {
            return repository.ObterSomente(x => x.AreaPaiID == areaID && x.SituacaoValorID == ESituacaoArea.ATIVA).OrderBy(_ => _.Descricao);
        }

        public List<AreaViewModel> ObterCamarasAtivas()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterCamarasAtivas());
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.AreaID == id);
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public IQueryable<Area> ObterAreaPorModalidade(int modalidadeCursoValorID)
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoArea.ATIVA && x.ModalidadesCursoValor.Any(m => m.ValorID == modalidadeCursoValorID)).OrderBy(a => a.Descricao);
        }

        public IQueryable<PessoaArea> ObterRelatoresAtivos(int areaID, ECargo[] cargos)
        {
            Obter(areaID);
            return Entidade.PessoasAreas.Where(x => x.DataFinal == null && cargos.Contains((ECargo)x.CargoID)).AsQueryable();
        }

        public bool CoordenaArea(int areaID, int pessoaID)
        {
            Obter(areaID);
            return Entidade.PessoasAreas.Any(x => x.PessoaID == pessoaID
                && !x.DataFinal.HasValue
                && (x.CargoID == (int)ECargo.COORDENADOR || x.CargoID == (int)ECargo.COORDENADOR_ADJUNTO || x.CargoID == (int)ECargo.COORDENADOR_POR_DELEGAÇÃO));
        }

        public bool ModalidadeCursoEhDaArea(int modalidadeCursoID, int areaID)
        {
            return repository.Existe(x => x.AreaID == areaID && x.ModalidadesCursoValor.Any(m=>m.ValorID == modalidadeCursoID));
        }

        public List<AreaViewModel> ObterAreasAtivas()
        {
            return Mapper.Map<List<AreaViewModel>>(repository.ObterAreasAtivas());
        }

        public void ValidarInstanciaAtiva(int areaID)
        {
            Obter(areaID);
            EhValido = true;

            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Não foi possível obter a Câmara", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.VerificaSeEstaComSituacao(ESituacaoArea.ATIVA);
            if (Entidade.EhValido) return;

            EhValido = false;
            AdicionarMensagens(Entidade.ObterMensagens());
        }
    }
}