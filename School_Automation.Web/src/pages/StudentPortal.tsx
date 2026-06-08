import { useState, useEffect } from 'react';
import { Calendar, FileText, Bell, ChevronRight, PlayCircle } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

const StudentPortal = () => {
  const navigate = useNavigate();
  const [stats, setStats] = useState({ attendance: 0, upcomingExams: 0, unreadNotices: 0, className: 'Loading...' });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/dashboard/student-stats', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const data = await response.json();
          setStats(data);
        }
      } catch (err) {
        console.error('Failed to fetch dashboard stats', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchStats();
  }, []);

  return (
    <div className="space-y-6 animate-[fade-in_0.5s_ease-out]">
      {/* Welcome Banner */}
      <div className="bg-gradient-to-r from-brand-purple to-[#2A2360] rounded-2xl p-8 text-white relative overflow-hidden shadow-xl hover:shadow-2xl transition-shadow duration-300">
        <div className="absolute top-0 right-0 w-64 h-64 bg-white opacity-5 rounded-full -translate-y-1/2 translate-x-1/3 animate-[pulse_4s_ease-in-out_infinite]"></div>
        <div className="absolute bottom-0 right-32 w-32 h-32 bg-white opacity-5 rounded-full translate-y-1/2 animate-[pulse_3s_ease-in-out_infinite_reverse]"></div>
        
        <div className="relative z-10">
          <div className="flex items-center space-x-2 mb-2 opacity-80 text-sm font-medium tracking-wider uppercase">
            <span>{stats.className}</span>
          </div>
          <h2 className="text-4xl font-bold mb-3 tracking-tight">Welcome back, Student!</h2>
          <p className="text-brand-lavender text-lg max-w-xl">
            You have {stats.upcomingExams} upcoming exams and your attendance is looking great. Keep up the good work!
          </p>
          
          <button 
            onClick={() => navigate('/student-portal/lesson-plan')}
            className="mt-6 bg-white text-brand-purple px-6 py-3 rounded-xl font-bold shadow-lg hover:bg-gray-50 hover:scale-105 transition-all duration-300 flex items-center"
          >
            <PlayCircle size={20} className="mr-2" /> Resume Learning
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div 
          onClick={() => navigate('/student-portal/attendance')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-blue-50 text-blue-600 flex items-center justify-center group-hover:bg-blue-600 group-hover:text-white transition-colors duration-300">
              <Calendar size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Attendance</h3>
              <p className="text-sm text-gray-500">Current Semester</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-20 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.attendance}%</p>
            )}
            <span className="px-3 py-1 bg-green-100 text-green-700 text-xs font-bold rounded-full">Good Standing</span>
          </div>
        </div>

        <div 
          onClick={() => navigate('/student-portal/results')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-orange-50 text-orange-600 flex items-center justify-center group-hover:bg-orange-600 group-hover:text-white transition-colors duration-300">
              <FileText size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Upcoming Exams</h3>
              <p className="text-sm text-gray-500">Scheduled tests</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-12 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.upcomingExams}</p>
            )}
            <span className="text-sm text-brand-purple font-bold flex items-center">View all <ChevronRight size={16} /></span>
          </div>
        </div>

        <div 
          onClick={() => navigate('/student-portal/notices')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-green-50 text-green-600 flex items-center justify-center group-hover:bg-green-600 group-hover:text-white transition-colors duration-300">
              <Bell size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Notices</h3>
              <p className="text-sm text-gray-500">Unread announcements</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-12 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.unreadNotices}</p>
            )}
            <span className="text-sm text-gray-500 font-medium">Check board</span>
          </div>
        </div>
      </div>
    </div>
  );
};

export default StudentPortal;
