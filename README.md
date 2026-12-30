# EventEase

A Blazor Interactive Server demo for planning small events and checking in guests. The sample events use fictional schedules in Colombo.

## Run locally

Install the .NET 8 SDK. From the folder containing EventEase.csproj run

```sh
dotnet run --no-launch-profile --urls http://localhost:5188
```

Open http://localhost:5188 and keep the server running. Run the dependency-free checks with `dotnet run --project Checks`.

## Review walkthrough

1. Search for “Design” on the Events page. Clear the search and choose New event. Try a blank name, then save a valid event.
2. Edit a card. The shared Editor binds the name, date and venue in both directions. Cancel discards the draft. Save updates the event.
3. Open /events/1 or /events/1/register. Try an invalid email, then register a fictional guest. Repeat the address with different capitalization to check duplicate prevention.
4. On /attendance, tick the guest, refresh and verify the count. Untick to reverse the check-in.
5. Visit /events/999 and /events/invalid. Both should offer a link back to Events.

## Design and limits

The scoped Planner service keeps each interactive circuit independent. ProtectedSessionStorage restores data after refresh within the same tab. If storage fails, the app displays a warning and keeps changes in memory. This is a session demo with no shared database or authentication. Use sample contact details. Closing the tab ends the session.

Cards use stable keys. Search runs in memory and does not write to storage. Only committed changes trigger persistence. The entire small event list is saved together, so this design is intended for a small roster. No performance benchmark is claimed.

## Development record

OpenAI Codex generated this implementation. Microsoft Copilot was unavailable during this build. No earlier Copilot transcript or source was available to verify its use. This record does not claim Copilot credit.

| Stage | Work performed by Codex |
| --- | --- |
| Event card | Created EventCard and Editor with typed fields, validation and two-way binding. |
| Routing | Added integer event routes, registration links, missing-event handling and a fallback page. |
| Optimization | Added keyed rendering, local filtering and validation before saving. |
| Advanced features | Added session restoration, registration and reversible attendance tracking. |
| Verification | Added executable checks using an in-memory substitute for browser storage. |

For the course's Copilot criteria, document actual Copilot contributions before submission. Record the prompt, suggestion, change accepted or rejected, and how the change was tested for each stage.
