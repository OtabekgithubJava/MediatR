namespace Medium.Domain.Entities;

public class Foydalanuvchi
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Fish { get; set; }
    public string Foydalanuvchi_nomi { get; set; }
    public string? Yaratilgan_vaqt { get; set; }
    public string? Tahrirlangan_vaqt { get; set; }

    public List<Maqola> Maqolalari = new List<Maqola>();
}