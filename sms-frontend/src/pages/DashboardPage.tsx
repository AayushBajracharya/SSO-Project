import { useAppSelector } from "../hooks/useAppSelector";

const DashboardPage: React.FC = () => {
  const { username, role } = useAppSelector((s) => s.auth);

  const cards = [
    { label: "Students", emoji: "👨‍🎓", to: "/students" },
    { label: "Courses", emoji: "📚", to: "/courses" },
    { label: "Enrollment", emoji: "📋", to: "/enrollment" },
    { label: "Attendance", emoji: "✅", to: "/attendance" },
    { label: "Grades", emoji: "🏆", to: "/grades" },
  ];

  return (
    <div className="p-8">
      <div className="mb-8">
        <h1 className="text-3xl font-bold text-[#2d6a4f]">
          Welcome, {username} 👋
        </h1>
        <p className="text-gray-500 mt-1">
          Role: <span className="font-medium text-[#2d6a4f]">{role}</span>
        </p>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-5 gap-4">
        {cards.map((c) => (
          <a
            key={c.to}
            href={c.to}
            className="bg-white border border-gray-200 hover:border-[#2d6a4f] hover:shadow-md
                       rounded-xl p-6 flex flex-col items-center gap-3 transition-all"
          >
            <span className="text-4xl">{c.emoji}</span>
            <span className="font-semibold text-gray-700">{c.label}</span>
          </a>
        ))}
      </div>
    </div>
  );
};

export default DashboardPage;
