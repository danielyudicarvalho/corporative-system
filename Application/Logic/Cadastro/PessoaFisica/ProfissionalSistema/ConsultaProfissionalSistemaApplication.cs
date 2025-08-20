namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::AutoMapper;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using LinqKit;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using ViewModel.Cadastro.ProfissionalSistema.Manutencao;
    using static System.DateTime;

    public class ConsultaProfissionalSistemaApplication : BasePaginacaoPredicadoApplication<ConsultaProfissionalSistemaViewModel, ProfissionalSistema>, IConsultaProfissionalSistemaApplication
    {
        private readonly IProfissionalSistemaRepository _repository;

        public ConsultaProfissionalSistemaApplication(IProfissionalSistemaRepository repository)
        {
            _repository = repository;
        }

        public new ConsultaProfissionalSistemaViewModel ConsultarPaginacao(ConsultaProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            return ConsultarPaginacao(viewModel, usuarioLogado, ELimite.MAXIMO_POR_PAGINA);
        }

        public ConsultaProfissionalSistemaViewModel ConsultarPaginacaoModal(ConsultaProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            return ConsultarPaginacao(viewModel, usuarioLogado, ELimite.MINIMO_POR_PAGINA);
        }

        protected override void PrepararParametrosDaConsulta(ConsultaProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            viewModel.Cpf = viewModel.Cpf.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.Cpf))
                Predicado = Predicado.And(p => p.CpfCnpj == viewModel.Cpf);

            if (!string.IsNullOrEmpty(viewModel.Nome))
                Predicado = Predicado.And(p => p.Nome.Contains(viewModel.Nome));

            if (!string.IsNullOrEmpty(viewModel.NumeroRegistroVisto))
                Predicado = Predicado.And(p => p.NumeroRegistro == viewModel.NumeroRegistroVisto || p.NumeroVisto == viewModel.NumeroRegistroVisto);

            if (!string.IsNullOrEmpty(viewModel.RegistroNacionalProfissional))
                Predicado = Predicado.And(p => p.RegistroNacionalProfissional == viewModel.RegistroNacionalProfissional);

            if (viewModel.SituacaoProfissionalValorID.HasValue)
                Predicado = Predicado.And(p => p.SituacaoProfissionalValorID == viewModel.SituacaoProfissionalValorID);

            if (viewModel.TituloProfissionalID.HasValue)
                Predicado = Predicado.And(p => p.Titulos.Any(t => t.TituloProfissionalID == viewModel.TituloProfissionalID && t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO));

            if (viewModel.TipoProfissional.HasValue)
                Predicado = viewModel.TipoProfissional == ETipoProfissional.Registro ? Predicado.And(p => p.NumeroVisto == null) : Predicado.And(p => p.NumeroVisto != null);

            if (viewModel.DataInicio.HasValue)
                Predicado = Predicado.And(p => DbFunctions.TruncateTime(p.DataRegistro).Value >= viewModel.DataInicio);

            if (viewModel.DataFinal.HasValue)
                Predicado = Predicado.And(p => DbFunctions.TruncateTime(p.DataRegistro).Value <= viewModel.DataFinal);

            if (viewModel.MotivoSituacaoValorID.HasValue)
                Predicado = Predicado.And(p => p.MotivoSituacaoValorID == viewModel.MotivoSituacaoValorID);

            if (viewModel.TipoSexoValorID.HasValue)
                Predicado = Predicado.And(p => p.TipoSexoID == viewModel.TipoSexoValorID);

            if (viewModel.TipoProfissionalProvisorioDefinitivoID.HasValue)
            {
                switch (viewModel.TipoProfissionalProvisorioDefinitivoID)
                {
                    case ETipoProfissionalProvisorioDefinitivo.Definitivo:
                        Predicado = Predicado.And(p => p.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && !t.DataFim.HasValue));
                        break;
                    case ETipoProfissionalProvisorioDefinitivo.Provisório_valido:
                        Predicado = Predicado.And(p => p.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO) && p.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO).All(t => t.DataFim.HasValue) && p.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && t.DataFim.HasValue).Count(t => DbFunctions.TruncateTime(t.DataFim).Value > Today) >= 1);
                        break;
                    case ETipoProfissionalProvisorioDefinitivo.Provisório_vencido:
                        Predicado = Predicado.And(p => p.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO) && p.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO).All(t => t.DataFim.HasValue) && p.Titulos.Where(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && t.DataFim.HasValue).All(t => DbFunctions.TruncateTime(t.DataFim).Value < Today));
                        break;
                }
            }

            if (viewModel.ModalidadeCursoValorID.HasValue)
                Predicado = Predicado.And(p => p.Titulos.Any(t => t.SituacaoValorID == ESituacaoProfissionalTitulo.ATIVO && t.TituloProfissional.ModalidadeCursoValorID == (int)viewModel.ModalidadeCursoValorID));

            if (viewModel.Uf.HasValue)
                Predicado = Predicado.And(p => p.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.Municipio.UnidadeFederativaID == (int)viewModel.Uf));

            if (viewModel.MunicipioID.HasValue)
                Predicado = Predicado.And(p => p.Enderecos.Any(e => e.SituacaoValorID == ESituacaoEndereco.ATIVO && e.MunicipioID == viewModel.MunicipioID));
        }

        private ConsultaProfissionalSistemaViewModel ConsultarPaginacao(ConsultaProfissionalSistemaViewModel viewModel, UsuarioLogado usuarioLogado, ELimite limitePorPagina)
        {
            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            QuantidadePorPagina = (int)limitePorPagina;
            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Profissionais = Mapper.Map<List<ResultadoConsultaProfissionalSistemaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.Nome, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }
    }
}