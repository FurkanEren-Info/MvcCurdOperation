namespace MvcCurdOperation.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;

        public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
    }
}
