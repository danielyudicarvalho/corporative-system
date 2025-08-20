namespace Application.ViewModel.Art.ObraServico
{
    using System.ComponentModel.DataAnnotations;

    public class ArtObraServicoDeclaracaoSubempreitadaViewModel : BaseArtViewModel
    {
        [Display(Name = @"Conforme artigo 30 da Resolução 1.025/09 do CONFEA, a ocorrência de subcontratação ou subempreitada de parte ou totalidade da obra obriga o registro da ART de forma diferenciada:
            Art. 30.A subcontratação ou a subempreitada de parte ou da totalidade da obra ou do serviço obriga ao registro de ART, da seguinte forma:
            I - o profissional da pessoa jurídica inicialmente contratada deve registrar ART de gestão, direção, supervisão ou coordenação do serviço subcontratado, conforme o caso; e
            II - o profissional da pessoa jurídica subcontratada deve registrar ART de obra ou serviço relativa à atividade que lhe foi subcontratada, vinculada à ART de gestão, supervisão, direção ou coordenação do contratante.
            Parágrafo único.No caso em que a ART tenha sido registrada indicando atividades que posteriormente foram subcontratadas, compete ao profissional substituí - la para adequação ao disposto no inciso I deste artigo.
            Desta forma, deve ser preenchida a declaração abaixo, que será mantida apenas em registro interno, não sendo impressa na ART, para fins de análise da ART quando for concluída a obra ou serviço ao qual se refere:
            <br />
            Declaro que a Obra/Serviço descrito nesta ART POSSUI contrato(s) de SUBEMPREITADA."),
            Required(ErrorMessage = "Campo Obrigatório!")]
        public bool PossuiContratosSubEmpreitada { get; set; }
    }
}