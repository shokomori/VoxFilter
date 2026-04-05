# VoxFilter

VoxFilter is a two-app workspace:

- `voxfilter-frontend` (Angular): Upload, Processing, Result pages
- `VoxFilterApi` (ASP.NET Core): Upload + ffmpeg processing + result download

## Prerequisites

- Node.js 20+
- .NET SDK 8+
- ffmpeg available on PATH

## Frontend setup

```bash
cd voxfilter-frontend
npm install
npm start
```

Frontend runs on http://localhost:4200.

## Backend setup

```bash
cd VoxFilterApi
dotnet restore
dotnet run
```

API runs on http://localhost:5000.

## API endpoints

- POST /api/audio/upload
- POST /api/audio/process
- GET /api/audio/result/{jobId}

## Flow

1. Upload file from Angular app
2. API stores file in Uploads/
3. Angular calls process endpoint with jobId
4. API runs ffmpeg highpass/lowpass filter and writes Outputs/{jobId}_clean.mp3
5. Angular result page plays and downloads cleaned audio
