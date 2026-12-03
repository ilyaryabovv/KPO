namespace FitnessCenter.Api.Dto.Staff;

public sealed class NameInput
{
    public string Name { get; set; } = "";

    public NameInput()
    {
    }

    public NameInput(string name)
    {
        Name = name;
    }
}
