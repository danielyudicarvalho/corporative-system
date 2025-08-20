namespace Domain.Logic.Services.Administracao.Area
{
    using Commons.Util;
    using Entities.Administracao;
    using Entities.Autenticacao;

    public partial class AreaService
    {
        public Area Inserir(Area area, UsuarioLogado usuarioLogado)
        {
            area = ObterAreaPaiEMunicipio(area);
            area.ConfigurarCamposInsercao(usuarioLogado.UsuarioID);
            area.EstadoValidoInserir();
            if (!area.EhValido) return area;

            area = VerificaSeRamaisJaEstaoEmUsoNasLotacoesDosColaboradores(area);
            if (!area.EhValido) return area;

            area.EhValido = _repository.Inserir(area);
            area.AdicionarMensagem(area.EhValido ? $"Área {area.Descricao} inserida com sucesso!" : $"Não foi possível inserir a área {area.Descricao}!", area.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return area;
        }

        public Area ObterParaEditar(int areaID)
        {
            var area = ObterPorID(areaID);
            if (!area.EhValido) return area;

            area.VerificaSePodeEditar();
            return area;
        }

        public Area Editar(Area areaTela, UsuarioLogado usuarioLogado)
        {
            var area = ObterPorID(areaTela.AreaID);
            if (!area.EhValido) return area;

            var antigaDescricao = area.Descricao;

            areaTela = ObterAreaPaiEMunicipio(areaTela);
            area.CopiarDadosTelaEdicao(usuarioLogado.UsuarioID, areaTela);
            if (!area.EhValido) return area;

            area = VerificaSeRamaisJaEstaoEmUsoNasLotacoesDosColaboradores(area);
            if (!area.EhValido) return area;

            area.EhValido = _repository.Atualizar(area);
            area.AdicionarMensagem(area.EhValido ? $"Área {antigaDescricao} editada com sucesso!" : $"Não foi possível editar a área {antigaDescricao}!", area.EhValido ? ETipoMensagem.SUCESSO : ETipoMensagem.ERRO);
            return area;
        }

        private Area VerificaSeRamaisJaEstaoEmUsoNasLotacoesDosColaboradores(Area area)
        {
            foreach (var ramal in area.RamaisAtivos)
            {
                if (!colaboradorRepository.ExisteColaboradorAtivoComLotacaoAtivaComRamalAtivo(ramal.Ramal)) continue;

                area.AdicionarQuebraDeRegra($"O ramal {ramal.Ramal} já está sendo usado por colaborador!");
            }

            return area;
        }
    }
}