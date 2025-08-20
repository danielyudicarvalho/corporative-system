namespace Application.ViewModel.Diaria.AlcadaAprovacao.EditarInserir
{
    public class EditarInserirDiariaAlcadaAprovacaoAprovadorViewModel
    {
        public int AreaID { get; set; }
        public string Area { get; set; }
        public int CargoID { get; set; }
        public string Cargo { get; set; }
        public int Ordem { get; set; }

        public override string ToString()
        {
            return $"{Area} - {Cargo} - {Ordem}";
        }
    }
}