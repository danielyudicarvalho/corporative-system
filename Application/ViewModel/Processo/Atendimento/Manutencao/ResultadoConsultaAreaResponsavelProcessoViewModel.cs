namespace Application.ViewModel.Processo.Atendimento.Manutencao
{
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using System.Linq;

    public class ResultadoConsultaAreaResponsavelProcessoViewModel
    {
        public int AreaResponsavelProcessoID { get; set; }
        public EAreaInstancia AreaID { get; set; }
        public string SiglaArea { get; set; }
        public int? TituloProfissionalID { get; set; }
        public string TituloProfissionalDescricao { get; set; }
        public ResultadoConsultaHistoricoRelatoViewModel UltimoHistorico { get; set; }
        public bool PodeAprovarAdReferendum { get; internal set; }
        public bool PodeRelatar { get; internal set; }
        public bool PodeResponderRelatoCamara { get; internal set; }
        public bool PodeTramitarArea { get; internal set; }

        public string ObterDescricaoArea()
        {
            return $"{SiglaArea} - {AreaID.Descricao()}{(TituloProfissionalID.HasValue ? $" - {TituloProfissionalDescricao}" : string.Empty)}";
        }

        public bool EhCoordenadorDaCamara(UsuarioLogado usuarioLogado)
        {
            return usuarioLogado.PessoaAreas.Any(pessoaArea => pessoaArea.AreaID == (int)AreaID && new[] { ECargo.COORDENADOR, ECargo.COORDENADOR_ADJUNTO }.Contains((ECargo)(pessoaArea.CargoID ?? 0)));
        }

        public bool PodeAprovarAdReferendumPorUsuarioLogado(UsuarioLogado usuarioLogado)
        {
            return PodeAprovarAdReferendum && usuarioLogado.PessoaAreas.Any(pessoaArea => pessoaArea.AreaID == (int)AreaID && new[] { ECargo.COORDENADOR, ECargo.COORDENADOR_ADJUNTO, ECargo.COORDENADOR_POR_DELEGAÇÃO }.Contains((ECargo)(pessoaArea.CargoID ?? 0)));
        }
    }
}