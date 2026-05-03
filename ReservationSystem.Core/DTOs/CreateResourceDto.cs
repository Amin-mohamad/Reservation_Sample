public class CreateResourceDto
{
    public string Name { get; set; }
    public int ResourceTypeId { get; set; }
    public int MaxConcurrentUsage { get; set; }
}
