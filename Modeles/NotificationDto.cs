public class NotificationDto
{
    public Guid Id { get; set; }              // était "int"
    public string Title { get; set; }
    public string Message { get; set; }
    public bool IsRead { get; set; }
    public string Type { get; set; }
    public DateTime CreatedAt { get; set; }
}