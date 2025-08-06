namespace Medium.Application.DTOs;

public class PostDTO
{
    public string Sarlavha { get; set; }
    public string Matn { get; set; }
    public string? Yaratilgan_vaqt { get; set; }
    public string? Tahrirlangan_vaqt { get; set; }
    
    public Guid Muallif_id { get; set; }
}