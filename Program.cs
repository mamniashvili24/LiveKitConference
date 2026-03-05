using LiveKitConference.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<LiveKitTokenService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

// ── Token API ──────────────────────────────────────────────────────────────
app.MapPost("/api/token", (TokenRequest req, LiveKitTokenService svc) =>
{
    if (string.IsNullOrWhiteSpace(req.RoomName) || string.IsNullOrWhiteSpace(req.ParticipantName))
        return Results.BadRequest(new { error = "RoomName and ParticipantName are required." });

    var token      = svc.GenerateToken(req.RoomName, req.ParticipantName);
    var livekitUrl = svc.GetServerUrl();

    return Results.Ok(new { token, livekitUrl });
});

app.Run();

record TokenRequest(string RoomName, string ParticipantName);
