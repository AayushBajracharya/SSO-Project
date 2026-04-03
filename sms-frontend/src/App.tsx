import {
  BrowserRouter as Router,
  Routes,
  Route,
  Navigate,
  Outlet,
  useLocation,
} from "react-router-dom";
import { useEffect, useState } from "react";
import { Provider } from "react-redux";
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";
import { store } from "./store";
import { validateTokens } from "./store/slices/authSlice";
import { useAppDispatch } from "./hooks/useAppDispatch";
import { useAppSelector } from "./hooks/useAppSelector";
import Navbar from "./components/common/Navbar";
import LoginPage from "./pages/LoginPage";
import DashboardPage from "./pages/DashboardPage";
import StudentPage from "./pages/StudentPage";
import CoursePage from "./pages/CoursePage";
import EnrollmentPage from "./pages/EnrollmentPage";
import AttendancePage from "./pages/AttendancePage";
import GradePage from "./pages/GradePage";

const AuthRoute: React.FC<{ type: "public" | "protected" }> = ({ type }) => {
  const dispatch = useAppDispatch();
  const { tokens } = useAppSelector((s) => s.auth);
  const [checking, setChecking] = useState(true);
  const location = useLocation();

  useEffect(() => {
    dispatch(validateTokens());
    setChecking(false);
  }, [location, dispatch]);

  if (checking)
    return (
      <div className="flex items-center justify-center h-screen text-primary">
        Loading...
      </div>
    );
  if (type === "protected" && !tokens)
    return <Navigate to="/login" replace state={{ from: location }} />;
  if (type === "public" && tokens) return <Navigate to="/dashboard" replace />;
  return <Outlet />;
};

const AppLayout: React.FC = () => {
  const { tokens } = useAppSelector((s) => s.auth);
  const location = useLocation();
  const showNavbar = tokens && location.pathname !== "/login";

  return (
    <>
      {showNavbar && <Navbar />}
      <Routes>
        <Route element={<AuthRoute type="public" />}>
          <Route path="/login" element={<LoginPage />} />
        </Route>
        <Route element={<AuthRoute type="protected" />}>
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/students" element={<StudentPage />} />
          <Route path="/courses" element={<CoursePage />} />
          <Route path="/enrollment" element={<EnrollmentPage />} />
          <Route path="/attendance" element={<AttendancePage />} />
          <Route path="/grades" element={<GradePage />} />
        </Route>
        <Route path="*" element={<Navigate to="/dashboard" replace />} />
      </Routes>
    </>
  );
};

const App: React.FC = () => (
  <Provider store={store}>
    <ToastContainer position="top-right" autoClose={3000} />
    <Router>
      <AppLayout />
    </Router>
  </Provider>
);

export default App;
