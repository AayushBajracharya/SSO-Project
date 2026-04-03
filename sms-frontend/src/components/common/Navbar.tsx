import { NavLink, useNavigate } from "react-router-dom";
import { useAppDispatch } from "../../hooks/useAppDispatch";
import { useAppSelector } from "../../hooks/useAppSelector";
import { logout } from "../../store/slices/authSlice";

const links = [
  { to: "/dashboard", label: "Dashboard" },
  { to: "/students", label: "Students" },
  { to: "/courses", label: "Courses" },
  { to: "/enrollment", label: "Enrollment" },
  { to: "/attendance", label: "Attendance" },
  { to: "/grades", label: "Grades" },
];

const Navbar: React.FC = () => {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const { username, role } = useAppSelector((s) => s.auth);

  const handleLogout = () => {
    dispatch(logout());
    navigate("/login", { replace: true });
  };

  return (
    <nav className="bg-[#2d6a4f] text-white px-6 py-3 flex items-center justify-between shadow-md">
      <span className="text-xl font-bold tracking-wide">SMS</span>

      <div className="flex gap-6">
        {links.map((l) => (
          <NavLink
            key={l.to}
            to={l.to}
            className={({ isActive }) =>
              `text-sm font-medium hover:text-green-200 transition-colors ${
                isActive ? "text-green-200 border-b-2 border-green-200" : ""
              }`
            }
          >
            {l.label}
          </NavLink>
        ))}
      </div>

      <div className="flex items-center gap-4">
        <span className="text-sm">
          {username}{" "}
          <span className="bg-[#1b4332] px-2 py-0.5 rounded-full text-xs ml-1">
            {role}
          </span>
        </span>
        <button
          onClick={handleLogout}
          className="bg-[#1b4332] hover:bg-[#0f2b20] px-4 py-1.5 rounded-full text-sm transition-colors"
        >
          Logout
        </button>
      </div>
    </nav>
  );
};

export default Navbar;
