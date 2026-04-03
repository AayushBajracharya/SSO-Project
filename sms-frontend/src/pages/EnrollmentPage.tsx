import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useForm } from "react-hook-form";
import type { Enrollment, CreateEnrollmentDto } from "../types/enrollment";
import type { Course } from "../types/course";
import type { Student } from "../types/student";
import {
  getEnrollmentsByCourse,
  enroll,
  unenroll,
} from "../services/enrollmentService";
import { getCourses } from "../services/courseService";
import { getStudents } from "../services/studentService";

const EnrollmentPage: React.FC = () => {
  const [enrollments, setEnrollments] = useState<Enrollment[]>([]);
  const [courses, setCourses] = useState<Course[]>([]);
  const [students, setStudents] = useState<Student[]>([]);
  const [selectedCourse, setSelectedCourse] = useState<number | "">("");
  const [showForm, setShowForm] = useState(false);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateEnrollmentDto>();

  const loadDropdowns = async () => {
    try {
      const [c, s] = await Promise.all([getCourses(), getStudents()]);
      setCourses(c);
      setStudents(s);
    } catch {
      toast.error("Failed to load data.");
    }
  };

  const loadEnrollments = async (courseId: number) => {
    try {
      setEnrollments(await getEnrollmentsByCourse(courseId));
    } catch {
      toast.error("Failed to load enrollments.");
    }
  };

  useEffect(() => {
    loadDropdowns();
  }, []);

  useEffect(() => {
    if (selectedCourse) loadEnrollments(Number(selectedCourse));
    else setEnrollments([]);
  }, [selectedCourse]);

  const onSubmit = async (data: CreateEnrollmentDto) => {
    try {
      await enroll({
        studentId: Number(data.studentId),
        courseId: Number(data.courseId),
      });
      toast.success("Student enrolled successfully.");
      reset();
      setShowForm(false);
      if (selectedCourse) loadEnrollments(Number(selectedCourse));
    } catch {
      toast.error("Enrollment failed. Student may already be enrolled.");
    }
  };

  const handleUnenroll = async (id: number) => {
    if (!confirm("Unenroll this student?")) return;
    try {
      await unenroll(id);
      toast.success("Student unenrolled.");
      if (selectedCourse) loadEnrollments(Number(selectedCourse));
    } catch {
      toast.error("Failed to unenroll.");
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-[#2d6a4f]">Enrollment</h1>
        <button
          onClick={() => {
            setShowForm(!showForm);
            reset();
          }}
          className="bg-[#2d6a4f] text-white px-4 py-2 rounded-lg hover:bg-[#1b4332]"
        >
          {showForm ? "Cancel" : "+ Enroll Student"}
        </button>
      </div>

      {/* Enroll Form */}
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
                  {s.fullName} ({s.email})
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

          <div className="col-span-2">
            <button
              type="submit"
              className="bg-[#2d6a4f] text-white px-6 py-2 rounded-lg hover:bg-[#1b4332]"
            >
              Enroll
            </button>
          </div>
        </form>
      )}

      {/* Filter by course */}
      <div className="mb-4 flex items-center gap-4">
        <label className="text-sm font-medium text-gray-600">
          Filter by Course:
        </label>
        <select
          value={selectedCourse}
          aria-label="Filter by course"
          onChange={(e) =>
            setSelectedCourse(e.target.value ? Number(e.target.value) : "")
          }
          className="p-2 border rounded-lg bg-white text-sm min-w-[250px]"
        >
          <option value="">-- Select a course --</option>
          {courses.map((c) => (
            <option key={c.courseId} value={c.courseId}>
              {c.courseName} ({c.courseCode})
            </option>
          ))}
        </select>
      </div>

      <div className="bg-white rounded-xl border overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-[#2d6a4f] text-white">
            <tr>
              {["ID", "Student", "Course", "Enrolled At", "Actions"].map(
                (h) => (
                  <th key={h} className="text-left px-4 py-3 font-medium">
                    {h}
                  </th>
                ),
              )}
            </tr>
          </thead>
          <tbody>
            {enrollments.map((e, i) => (
              <tr
                key={e.enrollmentId}
                className={i % 2 === 0 ? "bg-white" : "bg-gray-50"}
              >
                <td className="px-4 py-3">{e.enrollmentId}</td>
                <td className="px-4 py-3 font-medium">{e.studentName}</td>
                <td className="px-4 py-3">{e.courseName}</td>
                <td className="px-4 py-3">
                  {new Date(e.enrolledAt).toLocaleDateString()}
                </td>
                <td className="px-4 py-3">
                  <button
                    onClick={() => handleUnenroll(e.enrollmentId)}
                    className="text-red-500 hover:underline text-xs font-medium"
                  >
                    Unenroll
                  </button>
                </td>
              </tr>
            ))}
            {enrollments.length === 0 && (
              <tr>
                <td colSpan={5} className="text-center py-8 text-gray-400">
                  {selectedCourse
                    ? "No enrollments for this course."
                    : "Select a course to view enrollments."}
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default EnrollmentPage;
