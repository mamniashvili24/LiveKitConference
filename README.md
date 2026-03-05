# LiveMeet — LiveKit Video Conferencing with ASP.NET Core 8

A production-ready multi-user video conferencing app built with **ASP.NET Core 8 Razor Pages** and **LiveKit**.

---

## Features

- Multi-participant HD video rooms
- Microphone mute / unmute
- Camera on / off
- Screen sharing
- Active speaker highlight (green border)
- Participant join & leave toasts
- Avatar fallback when camera is off
- Live participant count & call duration timer
- Responsive video grid (auto-adjusts columns 1–4)

---

## Project Structure

```
LiveKitConference/
├── LiveKitConference.csproj       NuGet dependencies
├── Program.cs                     App startup + POST /api/token
├── appsettings.json               Configuration (fill in your keys)
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json        Dev server ports
├── Services/
│   └── LiveKitTokenService.cs     JWT token generation
├── Pages/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Index.cshtml / .cs         Lobby (join screen)
│   ├── Room.cshtml  / .cs         Conference room
│   ├── Error.cshtml / .cs
│   └── Shared/
│       └── _Layout.cshtml         HTML shell + Google Fonts
└── wwwroot/
    └── css/
        └── site.css               Global CSS variables & reset
```

---

## ⚡ Quick Setup (3 Steps)

### Step 1 — Get LiveKit Cloud credentials

1. Go to **https://cloud.livekit.io** and sign in (free tier available)
2. Create a project, then go to **Settings → Keys**
3. Note your:
   - **WebSocket URL** → `wss://your-project.livekit.cloud`
   - **API Key**       → `APIxxxxxxxxxxxxxxx`
   - **API Secret**    → long random string

### Step 2 — Add credentials to `appsettings.json`

```json
"LiveKit": {
  "ServerUrl": "wss://YOUR-PROJECT.livekit.cloud",
  "ApiKey":    "YOUR_API_KEY",
  "ApiSecret": "YOUR_API_SECRET"
}
```

> **For development** you can also use User Secrets (keeps keys out of source control):
> ```bash
> dotnet user-secrets init
> dotnet user-secrets set "LiveKit:ServerUrl" "wss://your-project.livekit.cloud"
> dotnet user-secrets set "LiveKit:ApiKey"    "YOUR_API_KEY"
> dotnet user-secrets set "LiveKit:ApiSecret" "YOUR_API_SECRET"
> ```

### Step 3 — Restore packages and run

```bash
cd LiveKitConference
dotnet restore
dotnet run
```

Open **https://localhost:7001** (or http://localhost:5001).

---

## How it Works

```
Browser                     ASP.NET Core                LiveKit Cloud
  │                               │                           │
  │  POST /api/token              │                           │
  │  { roomName, name }  ──────►  │                           │
  │                               │  Signs JWT with           │
  │                               │  ApiKey + ApiSecret       │
  │  ◄──── { token, url }  ◄────  │                           │
  │                               │                           │
  │  WebRTC connect  ─────────────┼──────────────────────────►│
  │  (LiveKit JS SDK)             │                           │
  │  ◄── video/audio streams ─────┼──────────────────────────►│
```

1. **Lobby** — user picks a room name and display name
2. **`/api/token`** — ASP.NET Core signs a JWT granting access to that room
3. **Room page** — the LiveKit JavaScript SDK connects via WebRTC directly to LiveKit Cloud
4. All media (camera, mic, screen share) is handled by the JS SDK in the browser

---

## NuGet Package Used

| Package | Purpose |
|---|---|
| `LiveKit.Server.Sdk.Dotnet` | Server-side JWT access token generation |

The LiveKit JavaScript client SDK is loaded from CDN:
```
https://cdn.jsdelivr.net/npm/livekit-client/dist/livekit-client.umd.min.js
```

---

## Production Checklist

- [ ] Store secrets in environment variables / Azure Key Vault (not appsettings.json)
- [ ] Add authentication before issuing tokens (ASP.NET Core Identity / OAuth)
- [ ] Validate & sanitize room names
- [ ] Enable HTTPS in production
- [ ] Add rate limiting to `/api/token`
- [ ] Review token TTL (currently 4 hours)
