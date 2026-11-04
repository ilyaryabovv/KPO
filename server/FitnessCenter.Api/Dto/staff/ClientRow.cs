namespace FitnessCenter.Api.Dto.Staff;

public sealed class ClientRow
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";

    public ClientRow()
    {
    }

    public ClientRow(string id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }
}
