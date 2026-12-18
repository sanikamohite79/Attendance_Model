
import React, { useEffect, useState } from "react";
import "./App.css";

const API_URL = "http://localhost:5000/api/attendance-sessions";

function App() {
  const [sessions, setSessions] = useState([]);
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState("");

  const [formData, setFormData] = useState({
    batchId: "",
    sessionName: "",
    sessionDate: "",
    startHour: "09",
    startMinute: "00",
    startPeriod: "AM",
    endHour: "10",
    endMinute: "00",
    endPeriod: "AM",
    status: "Scheduled"
  });

  // Get all sessions
  const getSessions = async () => {
    try {
      setLoading(true);

      const response = await fetch(API_URL);

      if (!response.ok) {
        throw new Error("Unable to fetch sessions");
      }

      const data = await response.json();
      setSessions(data);
    } catch (error) {
      setMessage("Unable to connect to the backend API.");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    getSessions();
  }, []);

  // Handle input changes
  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  // Convert 12-hour time to 24-hour time
  const convertTo24Hour = (hour, minute, period) => {
    let h = Number(hour);

    if (period === "AM" && h === 12) {
      h = 0;
    } else if (period === "PM" && h !== 12) {
      h += 12;
    }

    return `${String(h).padStart(2, "0")}:${minute}:00`;
  };

  // Create session
  const handleSubmit = async (e) => {
    e.preventDefault();

    try {
      const sessionData = {
        batchId: Number(formData.batchId),
        sessionName: formData.sessionName,
        sessionDate: formData.sessionDate,
        startTime: convertTo24Hour(
          formData.startHour,
          formData.startMinute,
          formData.startPeriod
        ),
        endTime: convertTo24Hour(
          formData.endHour,
          formData.endMinute,
          formData.endPeriod
        ),
        status: formData.status
      };

      const response = await fetch(API_URL, {
        method: "POST",
        headers: {
          "Content-Type": "application/json"
        },
        body: JSON.stringify(sessionData)
      });

      if (!response.ok) {
        throw new Error("Session creation failed");
      }

      setMessage("Attendance session created successfully!");

      setFormData({
        batchId: "",
        sessionName: "",
        sessionDate: "",
        startHour: "09",
        startMinute: "00",
        startPeriod: "AM",
        endHour: "10",
        endMinute: "00",
        endPeriod: "AM",
        status: "Scheduled"
      });

      getSessions();
    } catch (error) {
      setMessage("Failed to create session. Please try again.");
    }
  };

  // Dashboard calculations
  const totalSessions = sessions.length;

  const completedSessions = sessions.filter(
    (s) => String(s.status).toLowerCase() === "completed"
  ).length;

  const scheduledSessions = sessions.filter(
    (s) => String(s.status).toLowerCase() === "scheduled"
  ).length;

  const cancelledSessions = sessions.filter(
    (s) => String(s.status).toLowerCase() === "cancelled"
  ).length;

  const totalBatches = new Set(
    sessions.map((s) => s.batchId)
  ).size;

  // Format time
  const formatTime = (time) => {
    if (!time) return "-";

    const [hour, minute] = time.split(":");
    const date = new Date();

    date.setHours(Number(hour), Number(minute));

    return date.toLocaleTimeString("en-US", {
      hour: "2-digit",
      minute: "2-digit",
      hour12: true
    });
  };

  return (
    <div className="container">

      {/* Header */}
      <header className="header">
        <div>
          <h1>Attendance Management</h1>
          <p>Manage your attendance sessions efficiently</p>
        </div>

        <div className="admin-label">
          <span>●</span> Admin
        </div>
      </header>

      {/* Dashboard */}
      <section className="dashboard">
        <div className="dashboard-card">
          <div className="card-icon orange-icon">▣</div>
          <h3>Total Sessions</h3>
          <h2>{totalSessions}</h2>
          <p>All attendance sessions</p>
        </div>

        <div className="dashboard-card">
          <div className="card-icon green-icon">✓</div>
          <h3>Completed Sessions</h3>
          <h2>{completedSessions}</h2>
          <p>Successfully completed</p>
        </div>

        <div className="dashboard-card">
          <div className="card-icon blue-icon">◷</div>
          <h3>Scheduled Sessions</h3>
          <h2>{scheduledSessions}</h2>
          <p>Upcoming sessions</p>
        </div>

        <div className="dashboard-card">
          <div className="card-icon purple-icon">▤</div>
          <h3>Total Batches</h3>
          <h2>{totalBatches}</h2>
          <p>Unique batches</p>
        </div>
      </section>

      {/* Create Session Form */}
      <section className="form-container">
        <div className="section-heading">
          <div>
            <h2>Create Attendance Session</h2>
            <p>Add a new attendance session to the system</p>
          </div>
        </div>

        <form onSubmit={handleSubmit}>

          <div className="form-group">
            <label>Batch ID</label>
            <input
              type="number"
              name="batchId"
              placeholder="Enter batch ID"
              value={formData.batchId}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Session Name</label>
            <input
              type="text"
              name="sessionName"
              placeholder="Enter session name"
              value={formData.sessionName}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Session Date</label>
            <input
              type="date"
              name="sessionDate"
              value={formData.sessionDate}
              onChange={handleChange}
              required
            />
          </div>

          <div className="form-group">
            <label>Start Time</label>

            <div className="time-picker">
              <select name="startHour" value={formData.startHour} onChange={handleChange}>
                {Array.from({ length: 12 }, (_, i) => (
                  <option key={i} value={String(i + 1).padStart(2, "0")}>
                    {String(i + 1).padStart(2, "0")}
                  </option>
                ))}
              </select>

              <span>:</span>

              <select name="startMinute" value={formData.startMinute} onChange={handleChange}>
                {["00", "15", "30", "45"].map((m) => (
                  <option key={m} value={m}>{m}</option>
                ))}
              </select>

              <select name="startPeriod" value={formData.startPeriod} onChange={handleChange}>
                <option>AM</option>
                <option>PM</option>
              </select>
            </div>
          </div>

          <div className="form-group">
            <label>End Time</label>

            <div className="time-picker">
              <select name="endHour" value={formData.endHour} onChange={handleChange}>
                {Array.from({ length: 12 }, (_, i) => (
                  <option key={i} value={String(i + 1).padStart(2, "0")}>
                    {String(i + 1).padStart(2, "0")}
                  </option>
                ))}
              </select>

              <span>:</span>

              <select name="endMinute" value={formData.endMinute} onChange={handleChange}>
                {["00", "15", "30", "45"].map((m) => (
                  <option key={m} value={m}>{m}</option>
                ))}
              </select>

              <select name="endPeriod" value={formData.endPeriod} onChange={handleChange}>
                <option>AM</option>
                <option>PM</option>
              </select>
            </div>
          </div>

          <div className="form-group">
            <label>Status</label>
            <select
              name="status"
              value={formData.status}
              onChange={handleChange}
            >
              <option value="Scheduled">Scheduled</option>
              <option value="Completed">Completed</option>
              <option value="Cancelled">Cancelled</option>
            </select>
          </div>

          <div className="form-button">
            <button type="submit">+ Create Session</button>
          </div>

        </form>

        {message && <p className="message">{message}</p>}
      </section>

      {/* Attendance Table */}
      <section className="table-container">
        <div className="section-heading">
          <div>
            <h2>Attendance Sessions</h2>
            <p>View and manage all created sessions</p>
          </div>

          <button className="refresh-button" onClick={getSessions}>
            ↻ Refresh
          </button>
        </div>

        <div className="table-wrapper">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Batch ID</th>
                <th>Session Name</th>
                <th>Date</th>
                <th>Start Time</th>
                <th>End Time</th>
                <th>Status</th>
              </tr>
            </thead>

            <tbody>
              {loading ? (
                <tr>
                  <td colSpan="7" className="empty">Loading sessions...</td>
                </tr>
              ) : sessions.length === 0 ? (
                <tr>
                  <td colSpan="7" className="empty">No attendance sessions found.</td>
                </tr>
              ) : (
                sessions.map((session) => (
                  <tr key={session.id}>
                    <td>{session.id}</td>
                    <td>{session.batchId}</td>
                    <td>{session.sessionName}</td>
                    <td>{String(session.sessionDate).split("T")[0]}</td>
                    <td>{formatTime(session.startTime)}</td>
                    <td>{formatTime(session.endTime)}</td>
                    <td>
                      <span className={`status ${String(session.status).toLowerCase()}`}>
                        {session.status}
                      </span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </section>

      {/* Footer */}
      <footer className="footer">
        Attendance Management System © 2026
      </footer>

    </div>
  );
}

export default App;
