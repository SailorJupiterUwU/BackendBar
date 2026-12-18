namespace BarWeb.Models
{
    public class TareaItem
    {
        public int Id { get; set; }
        public string TareaTitulo { get; set; } = string.Empty;
        public bool TareaCompletada { get; set; } = false;
    }
}
