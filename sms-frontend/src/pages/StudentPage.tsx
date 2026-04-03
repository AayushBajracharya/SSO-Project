import { useEffect, useState } from "react";
import { toast } from "react-toastify";
import { useForm } from "react-hook-form";
import type { Student, CreateStudentDto } from "../types/student";
import {
  getStudents,
  addStudent,
  updateStudent,
  deleteStudent,
} from "../services/studentService";

const StudentPage: React.FC = () => {
  const [students, setStudents] = useState<Student[]>([]);
  const [editing, setEditing] = useState<Student | null>(null);
  const [showForm, setShowForm] = useState(false);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors },
  } = useForm<CreateStudentDto>();

  const load = async () => {
    try {
      setStudents(await getStudents());
    } catch {
      toast.error("Failed to load students.");
    }
  };

  useEffect(() => {
    load();
  }, []);

  const onSubmit = async (data: CreateStudentDto) => {
    try {
      if (editing) {
        await updateStudent(editing.studentId, data);
        toast.success("Student updated.");
      } else {
        await addStudent(data);
        toast.success("Student added.");
      }
      reset();
      setEditing(null);
      setShowForm(false);
      load();
    } catch {
      toast.error("Operation failed.");
    }
  };

  const handleEdit = (s: Student) => {
    setEditing(s);
    reset({
      fullName: s.fullName,
      email: s.email,
      phone: s.phone,
      address: s.address,
    });
    setShowForm(true);
  };

  const handleDelete = async (id: number) => {
    if (!confirm("Deactivate this student?")) return;
    try {
      await deleteStudent(id);
      toast.success("Student deactivated.");
      load();
    } catch {
      toast.error("Failed to deactivate.");
    }
  };

  return (
    <div className="p-8">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-2xl font-bold text-[#2d6a4f]">Students</h1>
        <button
          onClick={() => {
            setShowForm(!showForm);
            setEditing(null);
            reset();
          }}
          className="bg-[#2d6a4f] text-white px-4 py-2 rounded-lg hover:bg-[#1b4332]"
        >
          {showForm ? "Cancel" : "+ Add Student"}
        </button>
      </div>

      {showForm && (
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="bg-gray-50 border rounded-xl p-6 mb-6 grid grid-cols-2 gap-4"
        >
          <div>
            <label className="text-sm font-medium">Full Name</label>
            <input
              {...register("fullName", { required: true })}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="Full Name"
            />
            {errors.fullName && (
              <p className="text-red-500 text-xs">Required</p>
            )}
          </div>
          <div>
            <label className="text-sm font-medium">Email</label>
            <input
              {...register("email", { required: true })}
              type="email"
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="Email"
            />
            {errors.email && <p className="text-red-500 text-xs">Required</p>}
          </div>
          <div>
            <label className="text-sm font-medium">Phone</label>
            <input
              {...register("phone")}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="Phone"
            />
          </div>
          <div>
            <label className="text-sm font-medium">Address</label>
            <input
              {...register("address")}
              className="w-full mt-1 p-2 border rounded-lg"
              placeholder="Address"
            />
          </div>
          <div className="col-span-2">
            <button
              type="submit"
              className="bg-[#2d6a4f] text-white px-6 py-2 rounded-lg hover:bg-[#1b4332]"
            >
              {editing ? "Update Student" : "Add Student"}
            </button>
          </div>
        </form>
      )}

      <div className="bg-white rounded-xl border overflow-hidden">
        <table className="w-full text-sm">
          <thead className="bg-[#2d6a4f] text-white">
            <tr>
              {["ID", "Name", "Email", "Phone", "Enrolled At", "Actions"].map(
                (h) => (
                  <th key={h} className="text-left px-4 py-3 font-medium">
                    {h}
                  </th>
                ),
              )}
            </tr>
          </thead>
          <tbody>
            {students.map((s, i) => (
              <tr
                key={s.studentId}
                className={i % 2 === 0 ? "bg-white" : "bg-gray-50"}
              >
                <td className="px-4 py-3">{s.studentId}</td>
                <td className="px-4 py-3 font-medium">{s.fullName}</td>
                <td className="px-4 py-3">{s.email}</td>
                <td className="px-4 py-3">{s.phone ?? "—"}</td>
                <td className="px-4 py-3">
                  {new Date(s.enrolledAt).toLocaleDateString()}
                </td>
                <td className="px-4 py-3 flex gap-2">
                  <button
                    onClick={() => handleEdit(s)}
                    className="text-[#2d6a4f] hover:underline text-xs font-medium"
                  >
                    Edit
                  </button>
                  <button
                    onClick={() => handleDelete(s.studentId)}
                    className="text-red-500 hover:underline text-xs font-medium"
                  >
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {students.length === 0 && (
              <tr>
                <td colSpan={6} className="text-center py-8 text-gray-400">
                  No students found.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default StudentPage;
