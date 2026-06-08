import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { 
  LogOut, 
  LayoutDashboard, 
  Users, 
  BookOpen, 
  Settings,
  GraduationCap,
  CreditCard
} from 'lucide-react';

const DashboardLayout = () => {
  const navigate = useNavigate();
  const location = useLocation();
  const role = localStorage.getItem('role') || 'User';

  const handleLogout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('role');
    navigate('/');
  };

  const getNavLinks = () => {
    const commonLinks: any[] = [];

    if (role === 'Admin') {
      return [
        { name: 'Dashboard', icon: <LayoutDashboard size={20} />, path: '/admin-dashboard' },
        { name: 'Students', icon: <GraduationCap size={20} />, path: '/students' },
        { name: 'Faculty', icon: <Users size={20} />, path: '/faculty' },
        { name: 'Classes', icon: <BookOpen size={20} />, path: '/classes' },
        ...commonLinks
      ];
    } else if (role === 'Teacher') {
      return [
        { name: 'Dashboard', icon: <LayoutDashboard size={20} />, path: '/teacher-dashboard' },
        { name: 'Mark Attendance', icon: <Users size={20} />, path: '/teacher-dashboard/attendance' },
        { name: 'Enter Results', icon: <BookOpen size={20} />, path: '/teacher-dashboard/results' },
        { name: 'Lesson Plan', icon: <BookOpen size={20} />, path: '/teacher-dashboard/lesson-plan' },
        { name: 'Promotions', icon: <GraduationCap size={20} />, path: '/teacher-dashboard/promotions' },
        { name: 'Fee Status', icon: <CreditCard size={20} />, path: '/teacher-dashboard/fees' },
        { name: 'My Salary', icon: <CreditCard size={20} />, path: '/teacher-dashboard/salary' },
        { name: 'Notices', icon: <LayoutDashboard size={20} />, path: '/teacher-dashboard/notices' },
        ...commonLinks
      ];
    } else {
      // Student Routes mapped from WPF
      return [
        { name: 'Home', icon: <LayoutDashboard size={20} />, path: '/student-portal' },
        { name: 'My Results', icon: <BookOpen size={20} />, path: '/student-portal/results' },
        { name: 'My Attendance', icon: <Users size={20} />, path: '/student-portal/attendance' },
        { name: 'Fee Status', icon: <GraduationCap size={20} />, path: '/student-portal/fees' },
        { name: 'Lesson Plan', icon: <BookOpen size={20} />, path: '/student-portal/lesson-plan' },
        { name: 'Notices', icon: <LayoutDashboard size={20} />, path: '/student-portal/notices' },
        ...commonLinks
      ];
    }
  };

  const navLinks = getNavLinks();

  return (
    <div className="flex h-screen bg-brand-lavender overflow-hidden">
      {/* Sidebar */}
      <aside className="w-64 bg-brand-purple text-white flex flex-col shadow-xl z-10">
        <div className="h-20 flex items-center px-6 border-b border-white/10">
          <span className="text-2xl mr-3">🎓</span>
          <h1 className="font-bold text-xl tracking-tight">QAS Portal</h1>
        </div>
        
        <div className="flex-1 overflow-y-auto py-6">
          <nav className="space-y-1 px-3">
            {navLinks.map((link) => {
              const isActive = location.pathname === link.path;
              return (
                <button
                  key={link.name}
                  onClick={() => navigate(link.path)}
                  className={`w-full flex items-center px-3 py-3 rounded-lg transition-colors ${
                    isActive 
                      ? 'bg-white/20 text-white font-semibold' 
                      : 'text-brand-subtitle hover:bg-white/10 hover:text-white'
                  }`}
                >
                  <span className="mr-3">{link.icon}</span>
                  {link.name}
                </button>
              );
            })}
          </nav>
        </div>

        <div className="p-4 border-t border-white/10">
          <button
            onClick={handleLogout}
            className="w-full flex items-center px-3 py-3 rounded-lg text-brand-subtitle hover:bg-white/10 hover:text-white transition-colors"
          >
            <LogOut size={20} className="mr-3" />
            Sign Out
          </button>
        </div>
      </aside>

      {/* Main Content Area */}
      <div className="flex-1 flex flex-col h-screen overflow-hidden">
        {/* Header */}
        <header className="h-20 bg-white shadow-sm flex items-center justify-between px-8 z-0">
          <h2 className="text-2xl font-semibold text-gray-800 capitalize">
            {location.pathname.replace('/', '').replace('-', ' ') || 'Dashboard'}
          </h2>
          <div className="flex items-center space-x-4">
            <div className="text-right">
              <p className="text-sm font-medium text-gray-900">Current User</p>
              <p className="text-xs text-brand-purple font-semibold">{role}</p>
            </div>
            <div className="w-10 h-10 rounded-full bg-brand-lavender border border-brand-border flex items-center justify-center text-brand-purple font-bold">
              {role.charAt(0)}
            </div>
          </div>
        </header>

        {/* Page Content */}
        <main className="flex-1 overflow-y-auto p-8">
          <Outlet />
        </main>
      </div>
    </div>
  );
};

export default DashboardLayout;
