namespace ClinicHub.Domain.Entities;

public class Clinic
{
    public Clinic(string name, string address, string phoneNumber, string email)
    {
        Id = Guid.NewGuid();
        Name = name;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
    }

    private Clinic()
    {
    }

    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public void Update(string name, string address, string phoneNumber, string email)
    {
        Name = name;
        Address = address;
        PhoneNumber = phoneNumber;
        Email = email;
    }
    public void Deactivate()
    {
        IsActive = false;
    }
}
