import { useForm } from "react-hook-form";
import { useNavigate } from "react-router-dom";
import { toast } from "react-toastify";
import { useAppDispatch } from "../hooks/useAppDispatch";
import { useAppSelector } from "../hooks/useAppSelector";
import { loginAsync } from "../store/slices/authSlice";
import type { LoginDTO } from "../types/model";

const LoginPage: React.FC = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { loading, error } = useAppSelector((s) => s.auth);
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginDTO>();

  const onSubmit = async (data: LoginDTO) => {
    try {
      await dispatch(loginAsync(data)).unwrap();
      toast.success("Welcome back!");
      navigate("/dashboard", { replace: true });
    } catch {
      // error shown from Redux state
    }
  };

  return (
    <div className="flex h-screen">
      {/* Left — form */}
      <div className="flex flex-col justify-center items-center w-1/2 bg-white">
        <form
          onSubmit={handleSubmit(onSubmit)}
          className="w-full max-w-md text-center px-8"
        >
          <div className="w-16 h-16 bg-[#2d6a4f] rounded-full flex items-center justify-center mx-auto mb-6">
            <span className="text-white text-2xl font-bold">S</span>
          </div>
          <h2 className="text-2xl font-bold mb-1">Student Management System</h2>
          <p className="text-gray-500 mb-8 text-sm">Sign in to your account</p>

          <div className="mb-4 text-left">
            <input
              type="email"
              {...register("email", { required: "Email is required" })}
              placeholder="Email"
              className="w-full p-3 border border-gray-300 rounded-lg text-gray-700"
            />
            {errors.email && (
              <p className="text-red-500 text-xs mt-1">
                {errors.email.message}
              </p>
            )}
          </div>

          <div className="mb-6 text-left">
            <input
              type="password"
              {...register("password", { required: "Password is required" })}
              placeholder="Password"
              className="w-full p-3 border border-gray-300 rounded-lg text-gray-700"
            />
            {errors.password && (
              <p className="text-red-500 text-xs mt-1">
                {errors.password.message}
              </p>
            )}
          </div>

          {error && <p className="text-red-500 text-sm mb-4">{error}</p>}

          <button
            type="submit"
            disabled={loading}
            className="w-full bg-[#2d6a4f] hover:bg-[#1b4332] text-white py-3 rounded-lg font-semibold transition-colors disabled:bg-gray-400"
          >
            {loading ? "Signing in..." : "Sign In"}
          </button>
        </form>
      </div>

      {/* Right — branding */}
      <div className="flex flex-col justify-center items-center w-1/2 bg-[#2d6a4f] text-white rounded-l-3xl">
        <div className="w-24 h-24 bg-white/20 rounded-full flex items-center justify-center mb-6">
          <span className="text-5xl">🎓</span>
        </div>
        <h1 className="text-4xl font-bold mb-2">SMS</h1>
        <p className="text-lg text-green-200">Student Management System</p>
        <p className="mt-4 text-sm text-green-300 text-center max-w-xs">
          Manage students, courses, attendance and grades — all in one place.
        </p>
      </div>
    </div>
  );
};

export default LoginPage;
