function dateOnly(value) 
{ 
  if (!value) 
    return ''
  return String(value).slice(0, 10)
}

function recordValue(record, camel, pascal) {
  return record[camel] ?? record[pascal]
}

function AttendanceTable({ records, loading }) {
  if (loading) {
    return <p className="empty">Loading records...</p>
  }

  if (records.length === 0) {
    return <p className="empty">No attendance records found.</p>
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Student</th>
            <th>Date</th>
            <th>Status</th>
            <th>Marked at</th>
          </tr>
        </thead>
        <tbody>
          {
            records.map((record, index) => {
            const id = recordValue(record, 'id', 'Id') ?? index
            const status = recordValue(record, 'status', 'Status')
            
            return (
              <tr key={id}>
                <td><strong>#{recordValue(record, 'studentId', 'StudentId')}</strong></td>
                <td>{dateOnly(recordValue(record, 'attendanceDate', 'AttendanceDate'))}</td>
                <td><span className={`status ${status.toLowerCase()}`}>{status}</span></td>
                <td>{recordValue(record, 'markedAt', 'MarkedAt')?.replace('T', ' ').slice(0, 16) || '-'}</td>
              </tr>
            )
          })}

        </tbody>
      </table>
    </div>
  )
}

export default AttendanceTable
