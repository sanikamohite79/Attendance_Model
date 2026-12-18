import { useState } from 'react'

const statuses = ['Present', 'Absent', 'Late', 'Excused']

function MarkAttendanceForm({ onSubmit, loading }) {
  const [form, setForm] = useState({studentId: '',attendanceDate: new Date().toISOString().slice(0, 10),status: 'Present',})

  function handleSubmit(event) {event.preventDefault()
     onSubmit(form) 
    }

  return (
    <div className="card mark-card">
      <h2>Mark attendance</h2>
      <form onSubmit={handleSubmit}>
        <label>
          Student ID
          <input type="number"  min="1" required value={form.studentId} onChange={(event) => setForm({ ...form, studentId: event.target.value })} placeholder="e.g. 101" />
        </label>

        <label>
          Date
          <input
            type="date" required  value={form.attendanceDate} onChange={(event) => setForm({ ...form, attendanceDate: event.target.value })}/>
        </label>

        <label>
          Status
          <select value={form.status} onChange={(event) => setForm({ ...form, status: event.target.value })}>
            {statuses.map((status) => (<option key={status} value={status}>{status}</option>))}
          </select>
        </label>

        <button className="button primary" type="submit" disabled={loading}>
          Mark attendance
        </button>
        
      </form>
    </div>
  )
}

export default MarkAttendanceForm
