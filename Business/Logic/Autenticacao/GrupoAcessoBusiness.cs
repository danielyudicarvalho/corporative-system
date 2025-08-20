using System.Linq.Expressions;
using Domain.Logic.ConstantTypes.Administracao;
using LinqKit;

namespace Business.Logic.Autenticacao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.ConstantTypes;
    using Repository.Logic.Modules.Autenticacao;
    using Repository.Logic.Modules.IAutenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class GrupoAcessoBusiness : BaseBusiness<GrupoAcesso>
    {
        private readonly IGrupoAcessoRepository repository;

        private Expression<Func<GrupoAcesso, bool>> predicado;
        public IQueryable<GrupoAcesso> GruposAcessos { get; set; }

        public GrupoAcessoBusiness()
        {
            repository = new GrupoAcessoRepository();
        }

        public GrupoAcesso Obter(int id)
        {
            return repository.Obter(x => x.GrupoAcessoID == id);
        }

        public void ObterPorPessoaJuridicaID(int id)
        {
            Entidade = repository.Obter(x => x.PessoaJuridicaID == id);
        }

        public void VincularUsuariosEmpresa(List<int> usuarios)
        {
            DateTime now = DateTime.Now;

            foreach (var usuarioid in usuarios)
            {
                if (Entidade.GrupoAcessoPerfils.Any(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA && gap.UsuarioGrupoAcessoPerfils.Any(ugap => ugap.UsuarioID == usuarioid)))
                {
                    Usuario usuario = new UsuarioBusiness().Obter(usuarioid);
                    if (Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.First(ugap => ugap.UsuarioID == usuarioid).SituacaoID == ESituacao.INATIVO)
                    {
                        AdicionarMensagem(string.Format("O usuário {0} já foi vinculado a empresa e está INATIVO!", string.Format("{0} - {1} / E-mail: {2}", usuario.PessoaFisica.CpfCnpj.FormatarIeCpfCnpj(), usuario.PessoaFisica.Nome, usuario.Email)), ETipoMensagem.AVISO);
                    }
                    else
                        AdicionarMensagem(string.Format("O usuário {0} já foi vinculado a empresa!", string.Format("{0} - {1} / E-mail: {2}", usuario.PessoaFisica.CpfCnpj.FormatarIeCpfCnpj(), usuario.PessoaFisica.Nome, usuario.Email)), ETipoMensagem.AVISO);
                }
                else
                    Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.Add(new UsuarioGrupoAcessoPerfil
                    {
                        UsuarioID = usuarioid,
                        SituacaoID = ESituacao.ATIVO,
                        DataCadastro = now,
                        UsuarioCadastroID = UsuarioLogado.UsuarioID
                    });
            }

            EhValido = Entidade.GrupoAcessoID == 0 ? repository.Inserir(Entidade) : repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Usuário(s) vinculado(s) com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível incluir o(s) usuário(s)!", ETipoMensagem.ERRO);
        }

        public void AssociarPerfil(List<int> perfisPermitidos)
        {
            var grupoAcesso = repository.Obter(x => x.GrupoAcessoID == Entidade.GrupoAcessoID);

            if (grupoAcesso == null)
            {
                AdicionarMensagem("Grupo Acesso não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (perfisPermitidos == null || !perfisPermitidos.Any())
            {
                foreach (var grupoAcessoPerfil in grupoAcesso.GrupoAcessoPerfils.Where(x => x.SituacaoValorID != ESituacao.CANCELADO))
                {
                    grupoAcessoPerfil.SituacaoValorID = ESituacao.CANCELADO;
                    grupoAcessoPerfil.UsuarioLogado = UsuarioLogado;
                }
            }
            else
            {
                foreach (var perfilID in perfisPermitidos)
                {
                    var grupoAcessoPerfil = grupoAcesso.GrupoAcessoPerfils.FirstOrDefault(x => x.PerfilID == perfilID);

                    if (grupoAcessoPerfil == null)
                    {
                        var novoGrupoAcessoPerfil = new GrupoAcessoPerfil
                        {
                            GrupoAcessoID = Entidade.GrupoAcessoID,
                            PerfilID = perfilID,
                            SituacaoValorID = ESituacao.ATIVO
                        };
                        grupoAcesso.GrupoAcessoPerfils.Add(novoGrupoAcessoPerfil);
                    }
                    else if (grupoAcessoPerfil.SituacaoValorID == ESituacao.CANCELADO)
                    {
                        grupoAcessoPerfil.SituacaoValorID = ESituacao.ATIVO;
                        grupoAcessoPerfil.UsuarioLogado = UsuarioLogado;
                    }
                }

                foreach (var grupo in grupoAcesso.GrupoAcessoPerfils.Where(x => !perfisPermitidos.Contains(x.PerfilID)))
                {
                    grupo.SituacaoValorID = ESituacao.CANCELADO;
                    grupo.UsuarioLogado = UsuarioLogado;

                    foreach (var usu in grupo.UsuarioGrupoAcessoPerfils)
                    {
                        usu.SituacaoID = ESituacao.CANCELADO;
                        usu.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                        usu.DataAtualizacao = DateTime.Now;
                    }

                }
            }
            grupoAcesso.DataAtualizacao = DateTime.Now;
            grupoAcesso.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;


            if (!repository.Atualizar(grupoAcesso))
            {
                AdicionarMensagem("Não foi possível atualizar o Grupo Acesso!", ETipoMensagem.ERRO);
                EhValido = false;
            }
            else
                AdicionarMensagem("Grupo Acesso atualizado com sucesso.", ETipoMensagem.SUCESSO);
        }

        public void InativarUsuarioEmpresa(int usuarioID)
        {
            AtivarInativarUsuario(usuarioID, ESituacao.INATIVO);
        }

        public void AtivarUsuarioEmpresa(int usuarioID)
        {
            AtivarInativarUsuario(usuarioID, ESituacao.ATIVO);
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                GruposAcessos = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Nome, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<GrupoAcesso>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Nome))
                predicado = predicado.And(e => e.Nome.Contains(Entidade.Nome));

            if (Entidade.SituacaoID != 0)
                predicado = predicado.And(e => e.SituacaoID == Entidade.SituacaoID);

        }

        private void AtivarInativarUsuario(int usuarioID, ESituacao situacao)
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Grupo de Acesso!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!Entidade.GrupoAcessoPerfils.Any(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA))
            {
                EhValido = false;
                AdicionarMensagem(string.Format("Não existe nenhum Grupo de Acesso do Tipo Empresa do Sistema para empresa {0} - {1}!", Entidade.PessoaJuridica.CpfCnpj.FormatarIeCpfCnpj(), Entidade.PessoaJuridica.Nome), ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.Any(ugap => ugap.UsuarioID == usuarioID))
            {
                EhValido = false;
                AdicionarMensagem("Usuário não encontrado", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.First(ugap => ugap.UsuarioID == usuarioID).SituacaoID = situacao;
            Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.First(ugap => ugap.UsuarioID == usuarioID).DataAtualizacao = DateTime.Now;
            Entidade.GrupoAcessoPerfils.First(gap => gap.PerfilID == (int)EPerfil.EMPRESA_DO_SISTEMA).UsuarioGrupoAcessoPerfils.First(ugap => ugap.UsuarioID == usuarioID).UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem(string.Format("Usuário {0} com sucesso!", situacao == ESituacao.ATIVO ? "ativado" : "inativado"), ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem(string.Format("Não foi possível {0} o usuário!", situacao == ESituacao.ATIVO ? "ativar" : "inativar"), ETipoMensagem.ERRO);
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }
    }
}
