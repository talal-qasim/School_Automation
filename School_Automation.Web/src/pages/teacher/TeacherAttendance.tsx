import { useState } from 'react';
import { Users, Check, X, AlertCircle, Save } from 'lucide-react';

const MOCK_STUDENTS = [
  { id: 1, rollNo: '101', name: 'Alice Smith', status: 'Present' },
  { id: 2, rollNo: '102', name: 'Bob Jones', status: 'Present' },
  { id: 3, rollNo: '103', name: 'Charlie Brown', status: 'Absent' },
  { id: 4, rollNo: '104', name: 'Diana Prince', status: 'Present' },
  { id: 5, rollNo: '105', name: 'Evan Wright', status: 'Leave' },
];

const TeacherAttendance = () => {
  const [students, setStudents] = useState(MOCK_STUDENTS);
  const [selectedClass, setSelectedClass] = useState('Class 10-A');
  const [date, setDate] = useState(new Date().toISOString().split('T')[0]);

  const handleStatusChange = (id: number, newStatus: string) => {
    setStudents(students.map(s => s.id === id ? { ...s, status: newStatus } : s));
  };

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Mark Attendance</h2>
          <p className="text-gray-500">Record daily attendance for your classes</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple">
          <Users size={28} />
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex flex-wrap gap-4 items-center bg-gray-50/50 justify-between">
          <div className="flex gap-4">
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Class</label>
              <select 
                className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple focus:border-brand-purple outline-none transition-all"
                value={selectedClass}
                onChange={(e) => setSelectedClass(e.target.value)}
              >
                <option>Class 10-A</option>
                <option>Class 12-B</option>
                <option>Class 9-C</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Date</label>
              <input 
                type="date" 
                className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple focus:border-brand-purple outline-none transition-all"
                value={date}
                onChange={(e) => setDate(e.target.value)}
              />
            </div>
          </div>
          
          <button className="bg-brand-purple text-white px-6 py-2 rounded-xl font-bold shadow-md hover:bg-brand-purple/90 transition-colors flex items-center h-10 mt-5">
            <Save size={18} className="mr-2" /> Save Attendance
          </button>
        </div>
        
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                <th className="px-6 py-4 font-medium">Roll No</th>
                <th className="px-6 py-4 font-medium">Student Name</th>
                <th className="px-6 py-4 font-medium text-center">Status Action</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {students.map((student, idx) => (
                <tr 
                  key={student.id} 
                  className="hover:bg-gray-50 transition-colors duration-200"
                  style={{ animationDelay: `${idx * 50}ms` }}
                >
                  <td className="px-6 py-4 font-medium text-gray-500">{student.rollNo}</td>
                  <td className="px-6 py-4 font-bold text-gray-900">{student.name}</td>
                  <td className="px-6 py-4">
                    <div className="flex items-center justify-center space-x-2">
                      <button 
                        onClick={() => handleStatusChange(student.id, 'Present')}
                        className={`flex items-center px-4 py-2 rounded-l-lg border font-medium text-sm transition-all ${student.status === 'Present' ? 'bg-green-500 text-white border-green-500 shadow-inner' : 'bg-white text-gray-600 border-gray-200 hover:bg-gray-50'}`}
                      >
                        <Check size={16} className="mr-1" /> Present
                      </button>
                      <button 
                        onClick={() => handleStatusChange(student.id, 'Absent')}
                        className={`flex items-center px-4 py-2 border-y border-x font-medium text-sm transition-all ${student.status === 'Absent' ? 'bg-red-500 text-white border-red-500 shadow-inner' : 'bg-white text-gray-600 border-gray-200 hover:bg-gray-50'}`}
                      >
                        <X size={16} className="mr-1" /> Absent
                      </button>
                      <button 
                        onClick={() => handleStatusChange(student.id, 'Leave')}
                        className={`flex items-center px-4 py-2 rounded-r-lg border font-medium text-sm transition-all ${student.status === 'Leave' ? 'bg-yellow-500 text-white border-yellow-500 shadow-inner' : 'bg-white text-gray-600 border-gray-200 hover:bg-gray-50'}`}
                      >
                        <AlertCircle size={16} className="mr-1" /> Leave
                      </button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default TeacherAttendance;
