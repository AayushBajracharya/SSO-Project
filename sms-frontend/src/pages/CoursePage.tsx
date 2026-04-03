import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useForm } from "react-hook-form";
import type { Course, CreateCourseDto } from "../types/course";
import {
  getCourses,
  addCourse,
  updateCourse,
  deleteCourse,
} from "../services/courseService";

const CoursePage: React.FC = () => {
  const [courses, setCourses] = useState<Course[]>([]);
  const [editing, setEditing] = useState<Course | null>(null);
  const [showForm, setShowForm] = useState(false);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateCourseDto>();

  const load = async () => {
    try {
      setCourses(await getCourses());
    } catch {
      toast.error("Failed to load courses.");
    }
  };

  useEffect(() => {
    load();
  }, []);

  const onSubmit = async (data: CreateCourseDto) => {
    try {
      if (editing) {
        await updateCourse(editing.courseId, data);
        toast.success("Course updated.");
      } else {
        await addCourse(data);
        toast.success("Course added.");
      }
      reset();
      setEditing(null);
      setShowForm(false);
      load();
    } catch {
      toast.error("Operation failed.");
    }
  };

  const handleEdit = (c: Course) => {
    setEditing(c);
    reset({
      courseName: c.courseName,
      courseCode: c.courseCode,
      credits: c.credits,
      description: c.description,
    });
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm("Delete this course?")) return;
    try {
      await deleteCourse(id);
      toast.success("Course deleted.");
      load();
    } catch {
      toast.error("Failed to delete.");
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-[#2d6a4f]">Courses</h1>
        <button
          onClick={() => {
            setShowForm(!showForm);
            setEditing(null);
            reset();
          }}
          className="bg-[#2d6a4f] text-white px-4 py-2 rounded-lg hover:bg-[#1b4332]"
        >
          {showForm ? "Cancel" : "+ Add Course"}
        </button>
      </div>

      {showForm && (
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="bg-gray-50 border rounded-xl p-6 mb-6 grid grid-cols-2 gap-4"
        >
          <div>
            <label className="text-sm font-medium">Course Name</label>
            <input
              {...register("courseName", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="e.g. Introduction to Programming"
            />
            {errors.courseName && (
              <p className="text-red-500 text-xs">Required</p>
            )}
          </div>

          <div>
            <label className="text-sm font-medium">Course Code</label>
            <input
              {...register("courseCode", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="e.g. CS101"
            />
            {errors.courseCode && (
              <p className="text-red-500 text-xs">Required</p>
            )}
          </div>

          <div>
            <label className="text-sm font-medium">Credits</label>
            <input
              {...register("credits", {
                required: true,
                valueAsNumber: true,
                min: 1,
              })}
              type="number"
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="e.g. 3"
            />
            {errors.credits && (
              <p className="text-red-500 text-xs">Required (min 1)</p>
            )}
          </div>

          <div>
            <label className="text-sm font-medium">Description</label>
            <input
              {...register("description")}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="Optional description"
            />
          </div>

          <div className="col-span-2">
            <button
              type="submit"
              className="bg-[#2d6a4f] text-white px-6 py-2 rounded-lg hover:bg-[#1b4332]"
            >
              {editing ? "Update Course" : "Add Course"}
            </button>
          </div>
        </form>
      )}

      <div className="bg-white rounded-xl border overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-[#2d6a4f] text-white">
            <tr>
              {[
                "ID",
                "Course Name",
                "Code",
                "Credits",
                "Enrolled",
                "Description",
                "Actions",
              ].map((h) => (
                <th key={h} className="text-left px-4 py-3 font-medium">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {courses.map((c, i) => (
              <tr
                key={c.courseId}
                className={i % 2 === 0 ? "bg-white" : "bg-gray-50"}
              >
                <td className="px-4 py-3">{c.courseId}</td>
                <td className="px-4 py-3 font-medium">{c.courseName}</td>
                <td className="px-4 py-3">
                  <span className="bg-green-100 text-green-800 px-2 py-0.5 rounded text-xs font-mono">
                    {c.courseCode}
                  </span>
                </td>
                <td className="px-4 py-3">{c.credits}</td>
                <td className="px-4 py-3">{c.totalEnrolled}</td>
                <td className="px-4 py-3 text-gray-500">
                  {c.description ?? "—"}
                </td>
                <td className="px-4 py-3 flex gap-2">
                  <button
                    onClick={() => handleEdit(c)}
                    className="text-[#2d6a4f] hover:underline text-xs font-medium"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => handleDelete(c.courseId)}
                    className="text-red-500 hover:underline text-xs font-medium"
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {courses.length === 0 && (
              <tr>
                <td colSpan={7} className="text-center py-8 text-gray-400">
                  No courses found.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default CoursePage;
