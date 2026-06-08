import { useState, useEffect } from 'react';
import { Users, BookOpen, FileText, ChevronRight, PlayCircle } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

const TeacherDashboard = () => {
  const navigate = useNavigate();
  const [stats, setStats] = useState({ TotalStudents: 0, ActiveLessonPlans: 0, ExamsToGrade: 0 });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/dashboard/teacher-stats', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const data = await response.json();
          setStats(data);
        }
      } catch (err) {
        console.error('Failed to fetch teacher stats', err);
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
            <span>Academic Year</span>
          </div>
          <h2 className="text-4xl font-bold mb-3 tracking-tight">Welcome back, Teacher!</h2>
          <p className="text-brand-lavender text-lg max-w-xl">
            You have {stats.ActiveLessonPlans} active lesson plans to manage and {stats.ExamsToGrade} exams to grade.
          </p>
          
          <button 
            onClick={() => navigate('/teacher-dashboard/attendance')}
            className="mt-6 bg-white text-brand-purple px-6 py-3 rounded-xl font-bold shadow-lg hover:bg-gray-50 hover:scale-105 transition-all duration-300 flex items-center"
          >
            <PlayCircle size={20} className="mr-2" /> Mark Attendance
          </button>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div 
          onClick={() => navigate('/teacher-dashboard/attendance')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-blue-50 text-blue-600 flex items-center justify-center group-hover:bg-blue-600 group-hover:text-white transition-colors duration-300">
              <Users size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Total Students</h3>
              <p className="text-sm text-gray-500">Across all classes</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-20 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.TotalStudents}</p>
            )}
            <span className="text-sm text-brand-purple font-bold flex items-center">View all <ChevronRight size={16} /></span>
          </div>
        </div>

        <div 
          onClick={() => navigate('/teacher-dashboard/lesson-plan')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-orange-50 text-orange-600 flex items-center justify-center group-hover:bg-orange-600 group-hover:text-white transition-colors duration-300">
              <BookOpen size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Lesson Plans</h3>
              <p className="text-sm text-gray-500">Active status</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-12 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.ActiveLessonPlans}</p>
            )}
            <span className="px-3 py-1 bg-green-100 text-green-700 text-xs font-bold rounded-full">On Track</span>
          </div>
        </div>

        <div 
          onClick={() => navigate('/teacher-dashboard/results')}
          className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-lg hover:-translate-y-1 transition-all duration-300 cursor-pointer group"
        >
          <div className="flex items-center space-x-4 mb-4">
            <div className="w-14 h-14 rounded-xl bg-green-50 text-green-600 flex items-center justify-center group-hover:bg-green-600 group-hover:text-white transition-colors duration-300">
              <FileText size={28} />
            </div>
            <div>
              <h3 className="text-xl font-bold text-gray-900 group-hover:text-brand-purple transition-colors">Exams to Grade</h3>
              <p className="text-sm text-gray-500">Pending</p>
            </div>
          </div>
          <div className="flex items-end justify-between">
            {isLoading ? (
              <div className="h-10 w-12 bg-gray-200 animate-pulse rounded"></div>
            ) : (
              <p className="text-4xl font-bold text-gray-900">{stats.ExamsToGrade}</p>
            )}
            <span className="text-sm text-red-500 font-bold flex items-center">Pending</span>
          </div>
        </div>
      </div>
    </div>
  );
};

export default TeacherDashboard;
