namespace Medium.Domain.Entities;

public class Maqola
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Sarlavha { get; set; }
    public string Matn { get; set; }
    public string Yaratilgan_vaqt { get; set; } = DateTime.UtcNow.ToString("o");
    public string? Tahrirlangan_vaqt { get; set; }
    public Guid Muallif_id { get; set; }
    public Foydalanuvchi Muallif { get; set; }
}