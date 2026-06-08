import { Users, GraduationCap, DollarSign, Bell } from 'lucide-react';

const StatCard = ({ title, value, icon, trend }: { title: string, value: string, icon: React.ReactNode, trend?: string }) => (
  <div className="bg-white rounded-xl p-6 shadow-sm border border-brand-border/50 flex items-center justify-between">
    <div>
      <p className="text-sm font-medium text-gray-500 mb-1">{title}</p>
      <h3 className="text-3xl font-bold text-gray-900">{value}</h3>
      {trend && <p className="text-xs text-green-600 mt-2 font-medium">↑ {trend} from last month</p>}
    </div>
    <div className="w-14 h-14 rounded-full bg-brand-lavender text-brand-purple flex items-center justify-center">
      {icon}
    </div>
  </div>
);

const AdminDashboard = () => {
  return (
    <div className="space-y-6">
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <StatCard title="Total Students" value="1,248" icon={<GraduationCap size={28} />} trend="12%" />
        <StatCard title="Active Faculty" value="84" icon={<Users size={28} />} trend="2%" />
        <StatCard title="Revenue (MTD)" value="$45,200" icon={<DollarSign size={28} />} trend="8%" />
        <StatCard title="Pending Alerts" value="12" icon={<Bell size={28} />} />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-2 bg-white rounded-xl shadow-sm border border-brand-border/50 p-6 min-h-[400px]">
          <h3 className="text-lg font-bold text-gray-800 mb-4">Recent Enrollments</h3>
          <div className="flex items-center justify-center h-64 border-2 border-dashed border-gray-200 rounded-lg">
            <p className="text-gray-400">Chart data will populate here from API</p>
          </div>
        </div>
        
        <div className="bg-white rounded-xl shadow-sm border border-brand-border/50 p-6 min-h-[400px]">
          <h3 className="text-lg font-bold text-gray-800 mb-4">System Notices</h3>
          <div className="space-y-4">
            {[1, 2, 3].map((i) => (
              <div key={i} className="p-4 rounded-lg bg-brand-lavender/50 border border-brand-border">
                <p className="text-sm font-semibold text-brand-purple">Upcoming Parent-Teacher Meeting</p>
                <p className="text-xs text-gray-500 mt-1">Scheduled for next Friday.</p>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
