namespace Beat_Legend.Modeles;

// Corps de la requête POST /gifts
public class CadeauDto
{
    public Guid CopyId { get; set; }
    public string RecipientUsername { get; set; } = string.Empty;
}