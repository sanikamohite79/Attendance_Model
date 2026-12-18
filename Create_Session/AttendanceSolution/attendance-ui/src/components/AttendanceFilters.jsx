function AttendanceFilters({filterDate,studentId,onFilterDateChange,onStudentIdChange,onDateSubmit, onStudentSubmit,}) {
  return (
    <div className="filters">
      <form onSubmit={onDateSubmit}>
        <label htmlFor="filter-date">Filter by date</label>
        <div className="inline-filter">
          <input id="filter-date" type="date" value={filterDate} onChange={(event) => onFilterDateChange(event.target.value)} />
          <button className="button secondary" type="submit">Apply</button>
        </div>
      </form>
      <form onSubmit={onStudentSubmit}>
        <label htmlFor="student-search">Student history</label>
        <div className="inline-filter">
          <input id="student-search" type="number" min="1" value={studentId} onChange={(event) => onStudentIdChange(event.target.value)}
            placeholder="Student ID" />
          <button className="button secondary" type="submit">Search</button>
        </div>
      </form>
    </div>
  )
}

export default AttendanceFilters
