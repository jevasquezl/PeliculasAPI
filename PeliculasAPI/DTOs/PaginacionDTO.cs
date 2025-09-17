namespace PeliculasAPI.DTOs
{
    public class PaginacionDTO
    {

        public int Pagina { get; set; } = 1;
        private int _recordsPorPagina = 10;
        private const int maxRecordsPorPagina = 50;
        public int RecordsPorPagina
        {
            get
            {
                return _recordsPorPagina;
            }
            set
            {
                _recordsPorPagina = (value > maxRecordsPorPagina) ? maxRecordsPorPagina : value;
            }
        }
    }
}
