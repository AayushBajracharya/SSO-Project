import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useForm } from "react-hook-form";
import type { Attendance, CreateAttendanceDto } from "../types/attendance";
import type { Course } from "../types/course";
import type { Student } from "../types/student";
import {
  getAttendanceByCourse,
  markAttendance,
  updateAttendance,
} from "../services/attendanceService";
import { getCourses } from "../services/courseService";
import { getStudents } from "../services/studentService";

const STATUSES = ["Present", "Absent", "Late"] as const;

const statusColor = (status: string) => {
  if (status === "Present") return "bg-green-100 text-green-700";
  if (status === "Absent") return "bg-red-100 text-red-700";
  return "bg-yellow-100 text-yellow-700";
};

const AttendancePage: React.FC = () => {
  const [records, setRecords] = useState<Attendance[]>([]);
  const [courses, setCourses] = useState<Course[]>([]);
  const [students, setStudents] = useState<Student[]>([]);
  const [selectedCourse, setSelectedCourse] = useState<number | "">("");
  const [selectedDate, setSelectedDate] = useState(
    new Date().toISOString().split("T")[0],
  );
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateAttendanceDto>();

  const loadDropdowns = async () => {
    try {
      const [c, s] = await Promise.all([getCourses(), getStudents()]);
      setCourses(c);
      setStudents(s);
    } catch {
      toast.error("Failed to load data.");
    }
  };

  const loadAttendance = async () => {
    if (!selectedCourse || !selectedDate) return;
    try {
      setRecords(
        await getAttendanceByCourse(Number(selectedCourse), selectedDate),
      );
    } catch {
      toast.error("Failed to load attendance.");
    }
  };

  useEffect(() => {
    loadDropdowns();
  }, []);
  useEffect(() => {
    loadAttendance();
  }, [selectedCourse, selectedDate]);

  const onSubmit = async (data: CreateAttendanceDto) => {
    try {
      await markAttendance({
        studentId: Number(data.studentId),
        courseId: Number(data.courseId),
        date: data.date,
        status: data.status,
      });
      toast.success("Attendance marked.");
      reset();
      setShowForm(false);
      loadAttendance();
    } catch {
      toast.error("Failed. Attendance may already be marked for this date.");
    }
  };

  const handleStatusChange = async (id: number, status: string) => {
    try {
      await updateAttendance(id, status);
      toast.success("Attendance updated.");
      loadAttendance();
    } catch {
      toast.error("Update failed.");
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-[#2d6a4f]">Attendance</h1>
        <button
          onClick={() => {
            setShowForm(!showForm);
            reset();
          }}
          className="bg-[#2d6a4f] text-white px-4 py-2 rounded-lg hover:bg-[#1b4332]"
        >
          {showForm ? "Cancel" : "+ Mark Attendance"}
        </button>
      </div>

      {/* Mark Form */}
      {showForm && (
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="bg-gray-50 border rounded-xl p-6 mb-6 grid grid-cols-2 gap-4"
        >
          <div>
            <label className="text-sm font-medium">Student</label>
            <select
              {...register("studentId", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg bg-white"
            >
              <option value="">-- Select Student --</option>
              {students.map((s) => (
                <option key={s.studentId} value={s.studentId}>
                  {s.fullName}
                </option>
              ))}
            </select>
            {errors.studentId && (
              <p className="text-red-500 text-xs">Required</p>
            )}
          </div>

          <div>
            <label className="text-sm font-medium">Course</label>
            <select
              {...register("courseId", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg bg-white"
            >
              <option value="">-- Select Course --</option>
              {courses.map((c) => (
                <option key={c.courseId} value={c.courseId}>
                  {c.courseName} ({c.courseCode})
                </option>
              ))}
            </select>
            {errors.courseId && (
              <p className="text-red-500 text-xs">Required</p>
            )}
          </div>

          <div>
            <label className="text-sm font-medium">Date</label>
            <input
              {...register("date", { required: true })}
              type="date"
              className="w-full mt-1 p-2 border rounded-lg"
            />
            {errors.date && <p className="text-red-500 text-xs">Required</p>}
          </div>

          <div>
            <label className="text-sm font-medium">Status</label>
            <select
              {...register("status", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg bg-white"
            >
              <option value="">-- Select Status --</option>
              {STATUSES.map((s) => (
                <option key={s} value={s}>
                  {s}
                </option>
              ))}
            </select>
            {errors.status && <p className="text-red-500 text-xs">Required</p>}
          </div>

          <div className="col-span-2">
            <button
              type="submit"
              className="bg-[#2d6a4f] text-white px-6 py-2 rounded-lg hover:bg-[#1b4332]"
            >
              Mark Attendance
            </button>
          </div>
        </form>
      )}

      {/* Filters */}
      <div className="flex items-center gap-4 mb-4 flex-wrap">
        <div className="flex items-center gap-2">
          <label className="text-sm font-medium text-gray-600">Course:</label>
          <select
            value={selectedCourse}
            onChange={(e) =>
              setSelectedCourse(e.target.value ? Number(e.target.value) : "")
            }
            aria-label="Filter by course"
            className="p-2 border rounded-lg bg-white text-sm min-w-[220px]"
          >
            <option value="">-- Select Course --</option>
            {courses.map((c) => (
              <option key={c.courseId} value={c.courseId}>
                {c.courseName} ({c.courseCode})
              </option>
            ))}
          </select>
        </div>

        <div className="flex items-center gap-2">
          <label className="text-sm font-medium text-gray-600">Date:</label>
          <input
            type="date"
            value={selectedDate}
            onChange={(e) => setSelectedDate(e.target.value)}
            aria-label="Filter by date"
            className="p-2 border rounded-lg text-sm"
          />
        </div>
      </div>

      <div className="bg-white rounded-xl border overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-[#2d6a4f] text-white">
            <tr>
              {["ID", "Student", "Course", "Date", "Status", "Actions"].map(
                (h) => (
                  <th key={h} className="text-left px-4 py-3 font-medium">
                    {h}
                  </th>
                ),
              )}
            </tr>
          </thead>
          <tbody>
            {records.map((r, i) => (
              <tr
                key={r.attendanceId}
                className={i % 2 === 0 ? "bg-white" : "bg-gray-50"}
              >
                <td className="px-4 py-3">{r.attendanceId}</td>
                <td className="px-4 py-3 font-medium">{r.studentName}</td>
                <td className="px-4 py-3">{r.courseName}</td>
                <td className="px-4 py-3">
                  {new Date(r.date).toLocaleDateString()}
                </td>
                <td className="px-4 py-3">
                  <span
                    className={`px-2 py-0.5 rounded-full text-xs font-medium ${statusColor(r.status)}`}
                  >
                    {r.status}
                  </span>
                </td>
                <td className="px-4 py-3">
                  {editingId === r.attendanceId ? (
                    <div className="flex items-center gap-2">
                      <select
                        defaultValue={r.status}
                        aria-label={`Change attendance status for ${r.studentName}`}
                        onChange={(e) => {
                          handleStatusChange(r.attendanceId, e.target.value);
                          setEditingId(null);
                        }}
                        className="p-1 border rounded text-xs bg-white"
                      >
                        {STATUSES.map((s) => (
                          <option key={s} value={s}>
                            {s}
                          </option>
                        ))}
                      </select>
                      <button
                        onClick={() => setEditingId(null)}
                        className="text-gray-400 text-xs"
                      >
                        Cancel
                      </button>
                    </div>
                  ) : (
                    <button
                      onClick={() => setEditingId(r.attendanceId)}
                      className="text-[#2d6a4f] hover:underline text-xs font-medium"
                    >
                      Change Status
                    </button>
                  )}
                </td>
              </tr>
            ))}
            {records.length === 0 && (
              <tr>
                <td colSpan={6} className="text-center py-8 text-gray-400">
                  {selectedCourse
                    ? "No attendance records for this date."
                    : "Select a course and date to view attendance."}
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default AttendancePage;
