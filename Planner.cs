using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace EventEase;

public class Meetup
{
    public int Id { get; set; }
    [Required, StringLength(70)] public string Name { get; set; } = "";
    [Required, StringLength(90)] public string Location { get; set; } = "";
    [Required] public DateTime? Date { get; set; }
    public string Category { get; set; } = "Community";
    public List<Guest> Guests { get; set; } = [];
    public Meetup Draft() => (Meetup)MemberwiseClone();
}

public class Guest
{
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
    public bool Here { get; set; }
}

public class Planner(ProtectedSessionStorage storage)
{
    public List<Meetup> Events { get; private set; } = [
        new() { Id=1, Name="Design after hours", Date=DateTime.Today.AddDays(7), Location="Park Street Mews, Colombo", Category="Design" },
        new() { Id=2, Name="Sound by the sea", Date=DateTime.Today.AddDays(14), Location="Galle Face Green, Colombo", Category="Music" },
        new() { Id=3, Name="Makers morning", Date=DateTime.Today.AddDays(21), Location="Trace Expert City, Colombo", Category="Technology" }
    ];
    public bool Ready { get; private set; }
    public bool Temporary { get; private set; }
    const string Key = "eventease.v1";

    public async Task Load()
    {
        try {
            var saved = await storage.GetAsync<List<Meetup>>(Key);
            if (saved.Success && saved.Value is { } data) Events = data;
        }
        catch (Exception) { Temporary = true; }
        Ready = true;
    }

    public bool Register(Meetup item, Guest guest)
    {
        if (!Validator.TryValidateObject(guest, new ValidationContext(guest), null, true))
            return false;
        guest.Email = guest.Email.Trim();
        if (item.Guests.Any(g => g.Email.Equals(guest.Email, StringComparison.OrdinalIgnoreCase)))
            return false;
        guest.Name = guest.Name.Trim();
        item.Guests.Add(guest);
        return true;
    }

    public async Task Save()
    {
        if (Temporary) return;
        try { await storage.SetAsync(Key, Events); }
        catch (Exception) { Temporary = true; }
    }
}
