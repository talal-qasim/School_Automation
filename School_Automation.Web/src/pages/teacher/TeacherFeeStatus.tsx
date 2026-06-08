import { CreditCard, AlertCircle } from 'lucide-react';

const MOCK_FEES = [
  { id: 1, rollNo: '101', name: 'Alice Smith', status: 'Paid', amount: '$450' },
  { id: 2, rollNo: '102', name: 'Bob Jones', status: 'Pending', amount: '$450' },
  { id: 3, rollNo: '103', name: 'Charlie Brown', status: 'Paid', amount: '$450' },
  { id: 4, rollNo: '104', name: 'Diana Prince', status: 'Pending', amount: '$450' },
];

const TeacherFeeStatus = () => {
  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Class Fee Status</h2>
          <p className="text-gray-500">View fee payment defaults for your class</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple">
          <CreditCard size={28} />
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex items-center bg-gray-50/50 justify-between">
          <div>
            <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Select Class</label>
            <select className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none">
              <option>Class 10-A</option>
            </select>
          </div>
          <button className="text-brand-purple font-bold hover:underline flex items-center">
            <AlertCircle size={16} className="mr-1" /> Send Reminders
          </button>
        </div>
        
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                <th className="px-6 py-4 font-medium">Roll No</th>
                <th className="px-6 py-4 font-medium">Student Name</th>
                <th className="px-6 py-4 font-medium">Fee Amount</th>
                <th className="px-6 py-4 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {MOCK_FEES.map((student) => (
                <tr key={student.id} className="hover:bg-gray-50 transition-colors">
                  <td className="px-6 py-4 font-medium text-gray-500">{student.rollNo}</td>
                  <td className="px-6 py-4 font-bold text-gray-900">{student.name}</td>
                  <td className="px-6 py-4 text-gray-600">{student.amount}</td>
                  <td className="px-6 py-4">
                    <span className={`inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold ${student.status === 'Paid' ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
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

export default TeacherFeeStatus;
