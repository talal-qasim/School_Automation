import { GraduationCap, ArrowRight, UserCheck } from 'lucide-react';

const MOCK_PROMOTIONS = [
  { id: 1, rollNo: '101', name: 'Alice Smith', currentClass: '10-A', percentage: 88, status: 'Eligible' },
  { id: 2, rollNo: '102', name: 'Bob Jones', currentClass: '10-A', percentage: 45, status: 'Needs Review' },
  { id: 3, rollNo: '103', name: 'Charlie Brown', currentClass: '10-A', percentage: 92, status: 'Eligible' },
];

const TeacherPromotion = () => {
  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Student Promotions</h2>
          <p className="text-gray-500">Promote eligible students to the next academic year</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple">
          <GraduationCap size={28} />
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex flex-wrap gap-4 items-center bg-gray-50/50 justify-between">
          <div className="flex gap-4 items-center">
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">From Class</label>
              <select className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none">
                <option>Class 10-A</option>
              </select>
            </div>
            <ArrowRight className="text-gray-400 mt-5" />
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">To Class</label>
              <select className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none">
                <option>Class 11-A</option>
                <option>Class 11-B</option>
              </select>
            </div>
          </div>
          
          <button className="bg-brand-purple text-white px-6 py-2 rounded-xl font-bold shadow-md hover:bg-brand-purple/90 transition-colors mt-5 h-10">
            Promote Selected
          </button>
        </div>
        
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                <th className="px-6 py-4 w-12"><input type="checkbox" className="rounded text-brand-purple focus:ring-brand-purple w-4 h-4" /></th>
                <th className="px-6 py-4 font-medium">Roll No</th>
                <th className="px-6 py-4 font-medium">Student Name</th>
                <th className="px-6 py-4 font-medium">Overall %</th>
                <th className="px-6 py-4 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {MOCK_PROMOTIONS.map((student) => (
                <tr key={student.id} className="hover:bg-gray-50 transition-colors">
                  <td className="px-6 py-4"><input type="checkbox" className="rounded text-brand-purple focus:ring-brand-purple w-4 h-4" defaultChecked={student.status === 'Eligible'} /></td>
                  <td className="px-6 py-4 font-medium text-gray-500">{student.rollNo}</td>
                  <td className="px-6 py-4 font-bold text-gray-900">{student.name}</td>
                  <td className="px-6 py-4 font-bold text-brand-purple">{student.percentage}%</td>
                  <td className="px-6 py-4">
                    <span className={`inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold ${student.status === 'Eligible' ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
                      {student.status === 'Eligible' ? <UserCheck size={14} className="mr-1"/> : null}
                      {student.status}
                    </span>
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

export default TeacherPromotion;
