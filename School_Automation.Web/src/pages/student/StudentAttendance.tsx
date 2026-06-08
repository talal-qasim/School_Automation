import { useState, useEffect } from 'react';
import { Calendar as CalendarIcon, Check, X, AlertCircle } from 'lucide-react';

const getStatusBadge = (status: string) => {
  switch (status) {
    case 'Present':
      return <span className="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800"><Check size={14} className="mr-1" /> Present</span>;
    case 'Absent':
      return <span className="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800"><X size={14} className="mr-1" /> Absent</span>;
    case 'Leave':
      return <span className="inline-flex items-center px-3 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800"><AlertCircle size={14} className="mr-1" /> Leave</span>;
    default:
      return null;
  }
};

const StudentAttendance = () => {
  const [data, setData] = useState({
    totalPresent: 0,
    totalAbsent: 0,
    totalLeaves: 0,
    overallPercentage: 0,
    records: [] as { date: string; status: string }[]
  });
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchAttendance = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/attendance/student-attendance', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const result = await response.json();
          setData(result);
        }
      } catch (err) {
        console.error('Failed to fetch attendance', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchAttendance();
  }, []);

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">My Attendance</h2>
          <p className="text-gray-500">Track your daily presence and leaves</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple">
          <CalendarIcon size={28} />
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <div className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 flex flex-col justify-center items-center hover:-translate-y-1 transition-transform duration-300">
          <div className="relative w-24 h-24 mb-4">
            <svg className="w-full h-full transform -rotate-90">
              <circle cx="48" cy="48" r="40" stroke="currentColor" strokeWidth="8" fill="transparent" className="text-gray-100" />
              <circle cx="48" cy="48" r="40" stroke="currentColor" strokeWidth="8" fill="transparent" strokeDasharray="251.2" strokeDashoffset={251.2 * (1 - (data.overallPercentage / 100))} className="text-brand-purple transition-all duration-1000" />
            </svg>
            <div className="absolute inset-0 flex items-center justify-center">
              {isLoading ? (
                <div className="h-6 w-10 bg-gray-200 animate-pulse rounded"></div>
              ) : (
                <span className="text-xl font-bold text-gray-800">{data.overallPercentage}%</span>
              )}
            </div>
          </div>
          <h3 className="font-semibold text-gray-700">Overall Attendance</h3>
        </div>

        <div className="bg-white rounded-2xl p-6 shadow-sm border border-l-4 border-l-green-500 hover:-translate-y-1 transition-transform duration-300">
          <h3 className="text-sm font-medium text-gray-500 mb-1">Total Present</h3>
          {isLoading ? (
            <div className="h-10 w-12 bg-gray-200 animate-pulse rounded my-1"></div>
          ) : (
            <p className="text-4xl font-bold text-gray-900">{data.totalPresent}</p>
          )}
          <p className="text-sm text-green-600 mt-2 flex items-center"><Check size={14} className="mr-1" /> On Track</p>
        </div>

        <div className="bg-white rounded-2xl p-6 shadow-sm border border-l-4 border-l-red-500 hover:-translate-y-1 transition-transform duration-300">
          <h3 className="text-sm font-medium text-gray-500 mb-1">Total Absent</h3>
          {isLoading ? (
            <div className="h-10 w-12 bg-gray-200 animate-pulse rounded my-1"></div>
          ) : (
            <p className="text-4xl font-bold text-gray-900">{data.totalAbsent}</p>
          )}
          <p className="text-sm text-red-600 mt-2 flex items-center"><X size={14} className="mr-1" /> Requires attention</p>
        </div>

        <div className="bg-white rounded-2xl p-6 shadow-sm border border-l-4 border-l-yellow-500 hover:-translate-y-1 transition-transform duration-300">
          <h3 className="text-sm font-medium text-gray-500 mb-1">Approved Leaves</h3>
          {isLoading ? (
            <div className="h-10 w-12 bg-gray-200 animate-pulse rounded my-1"></div>
          ) : (
            <p className="text-4xl font-bold text-gray-900">{data.totalLeaves}</p>
          )}
          <p className="text-sm text-yellow-600 mt-2 flex items-center"><AlertCircle size={14} className="mr-1" /> Excused</p>
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex justify-between items-center bg-gray-50/50">
          <h3 className="font-bold text-gray-800 text-lg">Recent Records</h3>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-gray-50 text-gray-500 text-sm uppercase tracking-wider">
                <th className="px-6 py-4 font-medium">Date</th>
                <th className="px-6 py-4 font-medium">Day</th>
                <th className="px-6 py-4 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {isLoading ? (
                <tr>
                  <td colSpan={3} className="px-6 py-8 text-center text-gray-500">Loading attendance records...</td>
                </tr>
              ) : data.records.length === 0 ? (
                <tr>
                  <td colSpan={3} className="px-6 py-8 text-center text-gray-500">No attendance records found.</td>
                </tr>
              ) : (
                data.records.map((record, idx) => {
                  const dateObj = new Date(record.date);
                  const dayName = dateObj.toLocaleDateString('en-US', { weekday: 'long' });
                  const formattedDate = dateObj.toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' });
                  
                  return (
                    <tr 
                      key={idx} 
                      className="hover:bg-brand-lavender/30 transition-colors duration-200"
                    >
                      <td className="px-6 py-4 font-medium text-gray-900">{formattedDate}</td>
                      <td className="px-6 py-4 text-gray-500">{dayName}</td>
                      <td className="px-6 py-4">
                        {getStatusBadge(record.status)}
                      </td>
                    </tr>
                  );
                })
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default StudentAttendance;
