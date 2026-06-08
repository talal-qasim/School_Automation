import { DollarSign, Download, Clock } from 'lucide-react';

const MOCK_SALARY = [
  { id: 1, month: 'October 2023', amount: '$3,200', date: '2023-11-01', status: 'Paid' },
  { id: 2, month: 'September 2023', amount: '$3,200', date: '2023-10-01', status: 'Paid' },
  { id: 3, month: 'August 2023', amount: '$3,200', date: '2023-09-01', status: 'Paid' },
];

const TeacherSalary = () => {
  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">My Salary</h2>
          <p className="text-gray-500">View your payroll history and download payslips</p>
        </div>
        <div className="bg-green-50 p-3 rounded-xl text-green-600">
          <DollarSign size={28} />
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <div className="lg:col-span-1">
          <div className="bg-gradient-to-br from-brand-purple to-[#2A2360] rounded-2xl p-6 text-white shadow-xl">
            <h3 className="font-medium text-brand-lavender mb-6">Next Payout</h3>
            <div className="flex items-baseline mb-2">
              <span className="text-5xl font-bold">$3,200</span>
            </div>
            <p className="text-sm text-brand-lavender mb-8 flex items-center"><Clock size={14} className="mr-1" /> Expected Nov 1, 2023</p>
            
            <div className="bg-white/10 rounded-xl p-4 text-sm">
              <div className="flex justify-between mb-2"><span>Basic Pay</span><span>$3,000</span></div>
              <div className="flex justify-between"><span>Allowances</span><span>$200</span></div>
            </div>
          </div>
        </div>

        <div className="lg:col-span-2">
          <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden h-full">
            <div className="p-6 border-b border-gray-100 bg-gray-50/50">
              <h3 className="font-bold text-gray-800 text-lg">Payment History</h3>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                    <th className="px-6 py-4 font-medium">Month</th>
                    <th className="px-6 py-4 font-medium">Amount</th>
                    <th className="px-6 py-4 font-medium">Date Paid</th>
                    <th className="px-6 py-4 font-medium">Status</th>
                    <th className="px-6 py-4 font-medium text-right">Action</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-100">
                  {MOCK_SALARY.map((salary) => (
                    <tr key={salary.id} className="hover:bg-gray-50 transition-colors">
                      <td className="px-6 py-4 font-medium text-gray-900">{salary.month}</td>
                      <td className="px-6 py-4 font-bold text-gray-900">{salary.amount}</td>
                      <td className="px-6 py-4 text-gray-500">{salary.date}</td>
                      <td className="px-6 py-4">
                        <span className="inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold bg-green-100 text-green-800">
                          {salary.status}
                        </span>
                      </td>
                      <td className="px-6 py-4 text-right">
                        <button className="text-gray-500 hover:text-brand-purple hover:bg-brand-lavender p-2 rounded-lg transition-colors inline-flex items-center">
                          <Download size={16} className="mr-1" /> Payslip
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default TeacherSalary;
