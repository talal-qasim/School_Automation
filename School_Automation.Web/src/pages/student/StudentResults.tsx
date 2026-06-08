import { useState, useEffect } from 'react';
import { BookOpen, CheckCircle, Clock } from 'lucide-react';

const StudentResults = () => {
  const [spell, setSpell] = useState('Final Spell');
  const [data, setData] = useState({
    gpa: '0.0',
    totalCredits: 0,
    status: 'N/A',
    records: [] as any[]
  });
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    const fetchResults = async () => {
      setIsLoading(true);
      try {
        const token = localStorage.getItem('token');
        const response = await fetch(`http://localhost:5159/api/results/student-results?spell=${encodeURIComponent(spell)}`, {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const result = await response.json();
          setData(result);
        }
      } catch (err) {
        console.error('Failed to fetch results', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchResults();
  }, [spell]);

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">My Results</h2>
          <p className="text-gray-500">View your academic performance and grades</p>
        </div>
        <div className="flex items-center space-x-3">
          <label className="text-sm font-medium text-gray-700">Exam Spell:</label>
          <select 
            className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple focus:border-brand-purple outline-none transition-all"
            value={spell}
            onChange={(e) => setSpell(e.target.value)}
          >
            <option>First Spell</option>
            <option>Mid Term</option>
            <option>Final Spell</option>
          </select>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
        <div className="bg-gradient-to-br from-brand-purple to-[#2A2360] rounded-2xl p-6 text-white shadow-lg hover:-translate-y-1 transition-transform duration-300">
          <div className="flex items-center justify-between mb-4">
            <h3 className="font-medium text-brand-lavender">GPA (Current)</h3>
            <div className="bg-white/20 p-2 rounded-lg">
              <BookOpen size={20} />
            </div>
          </div>
          {isLoading ? (
            <div className="h-10 w-20 bg-white/20 animate-pulse rounded"></div>
          ) : (
            <p className="text-4xl font-bold">{data.gpa}<span className="text-lg font-normal text-brand-lavender">/4.0</span></p>
          )}
        </div>

        <div className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:-translate-y-1 transition-transform duration-300">
          <div className="flex items-center justify-between mb-4">
            <h3 className="font-medium text-gray-500">Total Credits</h3>
            <div className="bg-green-50 text-green-600 p-2 rounded-lg">
              <CheckCircle size={20} />
            </div>
          </div>
          {isLoading ? (
            <div className="h-10 w-12 bg-gray-200 animate-pulse rounded"></div>
          ) : (
            <p className="text-4xl font-bold text-gray-900">{data.totalCredits}</p>
          )}
        </div>

        <div className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:-translate-y-1 transition-transform duration-300">
          <div className="flex items-center justify-between mb-4">
            <h3 className="font-medium text-gray-500">Status</h3>
            <div className="bg-blue-50 text-blue-600 p-2 rounded-lg">
              <Clock size={20} />
            </div>
          </div>
          {isLoading ? (
            <div className="h-10 w-24 bg-gray-200 animate-pulse rounded"></div>
          ) : (
            <p className="text-4xl font-bold text-gray-900">{data.status}</p>
          )}
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex justify-between items-center bg-gray-50/50">
          <h3 className="font-bold text-gray-800 text-lg">Detailed Subject Performance</h3>
          <button className="text-sm font-medium text-brand-purple hover:underline">Download Transcript</button>
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-gray-50 text-gray-500 text-sm uppercase tracking-wider">
                <th className="px-6 py-4 font-medium">Subject</th>
                <th className="px-6 py-4 font-medium">Date</th>
                <th className="px-6 py-4 font-medium">Marks</th>
                <th className="px-6 py-4 font-medium">Grade</th>
                <th className="px-6 py-4 font-medium">Status</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {isLoading ? (
                <tr>
                  <td colSpan={5} className="px-6 py-8 text-center text-gray-500">Loading results...</td>
                </tr>
              ) : data.records.length === 0 ? (
                <tr>
                  <td colSpan={5} className="px-6 py-8 text-center text-gray-500">No results published for this spell yet.</td>
                </tr>
              ) : (
                data.records.map((result, idx) => (
                  <tr 
                    key={result.id || idx} 
                    className="hover:bg-brand-lavender/30 transition-colors duration-200"
                    style={{ animationDelay: `${idx * 100}ms` }}
                  >
                    <td className="px-6 py-4 font-medium text-gray-900">{result.subject}</td>
                    <td className="px-6 py-4 text-gray-500">{result.date}</td>
                    <td className="px-6 py-4">
                      <div className="flex items-center">
                        <span className="font-semibold text-gray-800 mr-2">{result.marks}</span>
                        <span className="text-gray-400 text-sm">/ {result.total}</span>
                        <div className="ml-4 w-24 h-2 bg-gray-100 rounded-full overflow-hidden">
                          <div 
                            className={`h-full rounded-full ${result.marks >= 90 ? 'bg-green-500' : result.marks >= 75 ? 'bg-blue-500' : 'bg-yellow-500'}`}
                            style={{ width: `${(result.marks / result.total) * 100}%` }}
                          ></div>
                        </div>
                      </div>
                    </td>
                    <td className="px-6 py-4">
                      <span className="inline-flex items-center justify-center px-2.5 py-1 rounded-full text-xs font-bold bg-brand-purple/10 text-brand-purple">
                        {result.grade}
                      </span>
                    </td>
                    <td className="px-6 py-4">
                      <span className={`inline-flex items-center text-sm font-medium ${result.status === 'Pending' ? 'text-yellow-600' : 'text-green-600'}`}>
                        {result.status === 'Pass' && <CheckCircle size={16} className="mr-1.5" />}
                        {result.status}
                      </span>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default StudentResults;
