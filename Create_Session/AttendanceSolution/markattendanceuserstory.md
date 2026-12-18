## **User Story: Daily Student Attendance Management API**

**User Story ID:** US-01

**Title:** Mark and Manage Daily Student Attendance

**As a** Mentor / Attendance Administrator,\
**I want to** mark daily attendance for students and store attendance records in a JSON file,\
**So that** I can maintain and view students' daily attendance records easily.

### **1. Functional Requirements**

1. The mentor can mark attendance for a student.
2. The mentor can select an attendance date.
3. The mentor can select attendance status:
   - Present
   - Absent
   - Late
   - Excused
4. The system automatically generates a unique attendance ID.
5. The system stores attendance records in `attendance.json`.
6. The system prevents duplicate attendance for the same student on the same date.
7. The mentor can view all attendance records.
8. The mentor can filter attendance by date.
9. The mentor can view individual student attendance history.

### **2. Acceptance Criteria**

| ID    | Acceptance Criteria                                           |
| ----- | ------------------------------------------------------------- |
| AC-01 | Student ID must be valid.                                     |
| AC-02 | Attendance date is required.                                  |
| AC-03 | Only four valid attendance statuses are allowed.              |
| AC-04 | Attendance ID is automatically generated.                     |
| AC-05 | Attendance data is saved in JSON format.                      |
| AC-06 | Duplicate daily attendance is rejected.                       |
| AC-07 | All attendance records can be retrieved.                      |
| AC-08 | Attendance can be filtered by date.                           |
| AC-09 | Student attendance history can be retrieved using Student ID. |

### **3. API Endpoints**

| Method | Endpoint                          | Purpose                        |
| ------ | --------------------------------- | ------------------------------ |
| POST   | `/api/attendance/mark`            | Mark attendance                |
| GET    | `/api/attendance`                 | Get all attendance             |
| GET    | `/api/attendance?date=2026-12-18` | Get attendance by date         |
| GET    | `/api/attendance/student/101`     | Get student attendance history |

### **4. Technology Used**

- **Backend:** ASP.NET Core Web API
- **Language:** C#
- **Storage:** JSON file
- **Model:** Attendance
- **DTO:** AttendanceRequestDto
- **Connector:** JsonAttendanceStorage

### **5. Definition of Done**

- ASP.NET Core Web API project is created.
- Attendance model and DTO are implemented.
- JSON read and write functionality works.
- All three API operations are implemented.
- Duplicate attendance validation works.
- APIs are tested successfully using Postman.

**Expected Result:** The mentor can mark and manage students' daily attendance through REST APIs, and all attendance records are stored in `attendance.json`.