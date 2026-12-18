# StudentAttendance – ASP.NET Core Web API

A beginner-friendly REST API that marks daily student attendance and stores records in `Data/attendance.json`.

## Requirements

- .NET 10 SDK
- Visual Studio or Visual Studio Code
- Postman (optional, for testing)

## Run the API

Open PowerShell in this project folder and run:

```powershell
dotnet restore
dotnet run --urls http://localhost:5000
```

Base URL: `http://localhost:5000`

## Endpoints

### 1. Mark attendance

`POST /api/attendance/mark`

Request body:

```json
{
  "studentId": 101,
  "attendanceDate": "2026-12-18",
  "status": "Present"
}
```

Allowed statuses: `Present`, `Absent`, `Late`, `Excused`.

The API prevents a second attendance record for the same student on the same date.

### 2. Get all attendance

`GET /api/attendance`

### 3. Get attendance for a date

`GET /api/attendance?date=2026-12-18`

### 4. Get one student's attendance history

`GET /api/attendance/student/101`

## Project structure

```text
StudentAttendance/
├── Connectors/
│   └── JsonAttendanceStorage.cs
├── DTOs/
│   └── AttendanceRequestDto.cs
├── Models/
│   └── Attendance.cs
├── Data/
│   └── attendance.json
├── Program.cs
└── StudentAttendance.csproj
```

## Note

This sample is intended for learning and local testing. JSON file storage is not designed for multiple simultaneous writes or production-scale use. Add authentication and stronger concurrency handling before deploying it.

## React client

The React client is in `../attendance-ui`.

Start the API on port 5000, then run:

```powershell
cd ../attendance-ui
npm install
npm run dev
```

Open `http://localhost:5173`. To use another API address, copy `.env.example` to `.env` and set `VITE_API_URL`.
