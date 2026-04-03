import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useForm } from "react-hook-form";
import type { Grade, CreateGradeDto } from "../types/grade";
import type { Course } from "../types/course";
import type { Student } from "../types/student";
import {
  getGradesByCourse,
  addGrade,
  updateGrade,
} from "../services/gradeService";
import { getCourses } from "../services/courseService";
import { getStudents } from "../services/studentService";

const letterGradeColor = (grade: string) => {
  if (grade === "A") return "bg-green-100 text-green-700";
  if (grade === "B") return "bg-blue-100 text-blue-700";
  if (grade === "C") return "bg-yellow-100 text-yellow-700";
  if (grade === "D") return "bg-orange-100 text-orange-700";
  return "bg-red-100 text-red-700";
};

const GradePage: React.FC = () => {
  const [grades, setGrades] = useState<Grade[]>([]);
  const [courses, setCourses] = useState<Course[]>([]);
  const [students, setStudents] = useState<Student[]>([]);
  const [selectedCourse, setSelectedCourse] = useState<number | "">("");
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [editMark, setEditMark] = useState<number>(0);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateGradeDto>();

  const loadDropdowns = async () => {
    try {
      const [c, s] = await Promise.all([getCourses(), getStudents()]);
      setCourses(c);
      setStudents(s);
    } catch {
      toast.error("Failed to load data.");
    }
  };

  const loadGrades = async (courseId: number) => {
    try {
      setGrades(await getGradesByCourse(courseId));
    } catch {
      toast.error("Failed to load grades.");
    }
  };

  useEffect(() => {
    loadDropdowns();
  }, []);

  useEffect(() => {
    if (selectedCourse) loadGrades(Number(selectedCourse));
    else setGrades([]);
  }, [selectedCourse]);

  const onSubmit = async (data: CreateGradeDto) => {
    try {
      await addGrade({
        studentId: Number(data.studentId),
        courseId: Number(data.courseId),
        mark: Number(data.mark),
      });
      toast.success("Grade added.");
      reset();
      setShowForm(false);
      if (selectedCourse) loadGrades(Number(selectedCourse));
    } catch {
      toast.error("Grade already exists for this student. Use edit instead.");
    }
  };

  const handleUpdate = async (id: number) => {
    try {
      await updateGrade(id, editMark);
      toast.success("Grade updated.");
      setEditingId(null);
      if (selectedCourse) loadGrades(Number(selectedCourse));
    } catch {
      toast.error("Update failed.");
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-[#2d6a4f]">Grades</h1>
        <button
          onClick={() => {
            setShowForm(!showForm);
            reset();
          }}
          className="bg-[#2d6a4f] text-white px-4 py-2 rounded-lg hover:bg-[#1b4332]"
        >
          {showForm ? "Cancel" : "+ Add Grade"}
        </button>
      </div>

      {/* Add Grade Form */}
      {showForm && (
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="bg-gray-50 border rounded-xl p-6 mb-6 grid grid-cols-3 gap-4"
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
            <label className="text-sm font-medium">Mark (0 – 100)</label>
            <input
              {...register("mark", {
                required: true,
                valueAsNumber: true,
                min: 0,
                max: 100,
              })}
              type="number"
              step="0.1"
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="e.g. 85.5"
            />
            {errors.mark && (
              <p className="text-red-500 text-xs">Required (0–100)</p>
            )}
          </div>

          <div className="col-span-3">
            <button
              type="submit"
              className="bg-[#2d6a4f] text-white px-6 py-2 rounded-lg hover:bg-[#1b4332]"
            >
              Add Grade
            </button>
          </div>
        </form>
      )}

      {/* Filter */}
      <div className="flex items-center gap-3 mb-4">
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
          <option value="">-- Select Course --</option>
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
              {["ID", "Student", "Course", "Mark", "Grade", "Actions"].map(
                (h) => (
                  <th key={h} className="text-left px-4 py-3 font-medium">
                    {h}
                  </th>
                ),
              )}
            </tr>
          </thead>
          <tbody>
            {grades.map((g, i) => (
              <tr
                key={g.gradeId}
                className={i % 2 === 0 ? "bg-white" : "bg-gray-50"}
              >
                <td className="px-4 py-3">{g.gradeId}</td>
                <td className="px-4 py-3 font-medium">{g.studentName}</td>
                <td className="px-4 py-3">{g.courseName}</td>
                <td className="px-4 py-3">{g.mark}</td>
                <td className="px-4 py-3">
                  <span
                    className={`px-2 py-0.5 rounded-full text-xs font-bold ${letterGradeColor(g.letterGrade)}`}
                  >
                    {g.letterGrade}
                  </span>
                </td>
                <td className="px-4 py-3">
                  {editingId === g.gradeId ? (
                    <div className="flex items-center gap-2">
                      <input
                        type="number"
                        aria-label="number"
                        step="0.1"
                        min={0}
                        max={100}
                        defaultValue={g.mark}
                        onChange={(e) => setEditMark(Number(e.target.value))}
                        className="p-1 border rounded text-xs w-20"
                      />
                      <button
                        onClick={() => handleUpdate(g.gradeId)}
                        className="text-[#2d6a4f] text-xs font-medium hover:underline"
                      >
                        Save
                      </button>
                      <button
                        onClick={() => setEditingId(null)}
                        className="text-gray-400 text-xs hover:underline"
                      >
                        Cancel
                      </button>
                    </div>
                  ) : (
                    <button
                      onClick={() => {
                        setEditingId(g.gradeId);
                        setEditMark(g.mark);
                      }}
                      className="text-[#2d6a4f] hover:underline text-xs font-medium"
                    >
                      Edit Mark
                    </button>
                  )}
                </td>
              </tr>
            ))}
            {grades.length === 0 && (
              <tr>
                <td colSpan={6} className="text-center py-8 text-gray-400">
                  {selectedCourse
                    ? "No grades for this course."
                    : "Select a course to view grades."}
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default GradePage;
