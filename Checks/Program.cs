using EventEase;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.JSInterop;
using System.ComponentModel.DataAnnotations;

var js = new MemoryStorage();
var keys = new EphemeralDataProtectionProvider();
Planner Create() => new(new ProtectedSessionStorage(js, keys));
var app = Create();
await app.Load();
var first = app.Events[0];
void Check(bool result, string name)
{
    if (!result) throw new Exception(name);
    Console.WriteLine($"PASS {name}");
}
Guest GuestFor(string email) => new() { Name = "Demo", Email = email };
var edit = first.Draft();
edit.Name = "  ";
Check(!Validator.TryValidateObject(edit, new(edit), null, true), "Invalid event rejected");
Check(first.Name != edit.Name, "Edit isolation");
Check(!app.Register(first, GuestFor("invalid")), "Malformed email");
Check(app.Register(first, GuestFor("guest@example.org")), "Registration");
Check(!app.Register(first, GuestFor("GUEST@example.org")), "Duplicate rejection");
Check(app.Register(app.Events[1], GuestFor("guest@example.org")), "Different event allowed");
first.Guests.Single().Here = true;
await app.Save();
var restored = Create();
await restored.Load();
Check(restored.Events[0].Guests.Single().Here, "Protected attendance round trip");
Check(!restored.Events[1].Guests.Single().Here, "Independent attendance");
js.Blocked = true;
var fallback = Create();
await fallback.Load();
Check(fallback.Ready && fallback.Temporary, "Unavailable session storage");

class MemoryStorage : IJSRuntime
{
    public bool Blocked;
    string? value;
    public ValueTask<T> InvokeAsync<T>(string id, object?[]? args)
        => InvokeAsync<T>(id, default, args);
    public ValueTask<T> InvokeAsync<T>(string id, CancellationToken token, object?[]? args)
    {
        if (Blocked) throw new JSException("Unavailable");
        if (id.EndsWith("setItem")) value = (string?)args![1];
        return ValueTask.FromResult(id.EndsWith("getItem") ? (T)(object)value! : default!);
    }
}
