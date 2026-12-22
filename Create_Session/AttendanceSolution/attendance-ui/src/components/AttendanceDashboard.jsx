import { useEffect, useState } from 'react'
import AttendanceFilters from './AttendanceFilters'
import AttendanceTable from './AttendanceTable'
import MarkAttendanceForm from './MarkAttendanceForm'
import Notice from './Notice'

const API_URL = (import.meta.env.VITE_API_URL || 'http://localhost:5000').replace(/\/$/, '')

async function readResponse(response) {
  const text = await response.text()
  if (!text) return null

  try {
    return JSON.parse(text)
  } catch {
    return text
  }
}

async function request(url, options) {
  const response = await fetch(url, options)
  const data = await readResponse(response)

  if (!response.ok) {
    const message = typeof data === 'string'
      ? data
      : data?.message || data?.title || 'The request could not be completed.'
    throw new Error(message)
  }

  return data
}

function AttendanceDashboard() {
  const [records, setRecords] = useState([])
  const [loading, setLoading] = useState(true)
  const [submitting, setSubmitting] = useState(false)
  const [filterDate, setFilterDate] = useState('')
  const [studentId, setStudentId] = useState('')
  const [notice, setNotice] = useState(null)

  async function loadRecords(url = `${API_URL}/api/attendance`) {
    setLoading(true)
    try {
      const data = await request(url)
      setRecords(Array.isArray(data) ? data : [])
    } catch (error) {
      setRecords([])
      setNotice({ type: 'error', text: error.message })
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    let cancelled = false

    async function loadInitialRecords() {
      try {
        const data = await request(`${API_URL}/api/attendance`)
        if (!cancelled) setRecords(Array.isArray(data) ? data : [])
      } catch (error) {
        if (!cancelled) {
          setRecords([])
          setNotice({ type: 'error', text: error.message })
        }
      } finally {
        if (!cancelled) setLoading(false)
      }
    }

    loadInitialRecords()

    return () => {
      cancelled = true
    }
  }, [])

  async function handleSubmit(form) {
    setSubmitting(true)
    setNotice(null)

    try {
      await request(`${API_URL}/api/attendance/mark`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          studentId: Number(form.studentId),
          attendanceDate: form.attendanceDate,
          status: form.status,
        }),
      })

      setNotice({ type: 'success', text: 'Attendance marked successfully.' })
      await loadRecords()
    } catch (error) {
      setNotice({ type: 'error', text: error.message })
    } finally {
      setSubmitting(false)
    }
  }

  function handleDateSubmit(event) {
    event.preventDefault()
    setNotice(null)
    const url = filterDate
      ? `${API_URL}/api/attendance?date=${encodeURIComponent(filterDate)}`
      : `${API_URL}/api/attendance`
    loadRecords(url)
  }

  function handleStudentSubmit(event) {
    event.preventDefault()
    setNotice(null)

    if (!studentId) {
      setNotice({ type: 'error', text: 'Enter a student ID.' })
      return
    }

    loadRecords(`${API_URL}/api/attendance/student/${encodeURIComponent(studentId)}`)
  }

  return (
    <main className="app-shell">
      <header className="topbar">
        <div>
          <p className="eyebrow">Student management</p>
          <h1>Attendance</h1>
        </div>
      </header>

      <section className="grid">
        <MarkAttendanceForm onSubmit={handleSubmit} loading={submitting} />

        <div className="card records-card">
          <div className="card-heading">
            <div>
              <p className="eyebrow">Daily records</p>
              <h2>Attendance list</h2>
            </div>
            <span className="count" aria-label={`${records.length} records`}>
              {records.length}
            </span>
          </div>

          <AttendanceFilters
            filterDate={filterDate}
            studentId={studentId}
            onFilterDateChange={setFilterDate}
            onStudentIdChange={setStudentId}
            onDateSubmit={handleDateSubmit}
            onStudentSubmit={handleStudentSubmit}
          />

          <Notice notice={notice} />
          <AttendanceTable records={records} loading={loading} />
        </div>
      </section>
    </main>
  )
}

export default AttendanceDashboard
