namespace TCC_Grupo12_III.Models
{
    public class AdminVisaoGeralViewModel
    {
        public int TotalPendencias => DenunciasPendentes + CampanhasPendentes + JornalistasPendentes
            + EstudosPendentes + ComunidadesPendentes + FaqAbertos + AvistamentosPendentes;

        public int DenunciasPendentes { get; set; }
        public int CampanhasPendentes { get; set; }
        public int JornalistasPendentes { get; set; }
        public int EstudosPendentes { get; set; }
        public int ComunidadesPendentes { get; set; }
        public int FaqAbertos { get; set; }
        public int AvistamentosPendentes { get; set; }

        public int UsuariosSuspensos { get; set; }
        public int UsuariosBanidos { get; set; }
        public int TotalModeradores { get; set; }
        public int TotalContas { get; set; }

        public int TotalEspecies { get; set; }
        public int TotalAves { get; set; }
        public int TotalTerrestres { get; set; }
        public int TotalQuizPerguntas { get; set; }
        public int TotalDesafioPerguntas { get; set; }
        public int TotalNiveis { get; set; }
        public int NiveisAtivos { get; set; }
        public int TotalAvistamentos { get; set; }
        public int TotalCampanhas { get; set; }
        public int TotalComunidades { get; set; }
    }
}
