import { useState } from 'react';
import { FileText, Save, CheckCircle } from 'lucide-react';

const MOCK_STUDENTS = [
  { id: 1, rollNo: '101', name: 'Alice Smith', marks: 85 },
  { id: 2, rollNo: '102', name: 'Bob Jones', marks: 76 },
  { id: 3, rollNo: '103', name: 'Charlie Brown', marks: 92 },
  { id: 4, rollNo: '104', name: 'Diana Prince', marks: 68 },
  { id: 5, rollNo: '105', name: 'Evan Wright', marks: 88 },
];

const TeacherResults = () => {
  const [students, setStudents] = useState(MOCK_STUDENTS);
  const [selectedClass, setSelectedClass] = useState('Class 10-A');
  const [subject, setSubject] = useState('Mathematics');
  const [examType, setExamType] = useState('Mid Term');
  const [saved, setSaved] = useState(false);

  const handleMarksChange = (id: number, val: string) => {
    const num = parseInt(val) || 0;
    setStudents(students.map(s => s.id === id ? { ...s, marks: num > 100 ? 100 : num < 0 ? 0 : num } : s));
    setSaved(false);
  };

  const handleSave = () => {
    setSaved(true);
    setTimeout(() => setSaved(false), 3000);
  };

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Enter Results</h2>
          <p className="text-gray-500">Input and update examination marks</p>
        </div>
        <div className="bg-green-50 p-3 rounded-xl text-green-600">
          <FileText size={28} />
        </div>
      </div>

      <div className="bg-white rounded-2xl shadow-sm border border-brand-border/50 overflow-hidden">
        <div className="p-6 border-b border-gray-100 flex flex-wrap gap-4 items-center bg-gray-50/50">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4 w-full md:w-auto flex-1">
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Class</label>
              <select className="w-full border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none" value={selectedClass} onChange={(e) => setSelectedClass(e.target.value)}>
                <option>Class 10-A</option>
                <option>Class 12-B</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Subject</label>
              <select className="w-full border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none" value={subject} onChange={(e) => setSubject(e.target.value)}>
                <option>Mathematics</option>
                <option>Physics</option>
              </select>
            </div>
            <div>
              <label className="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-1">Exam Type</label>
              <select className="w-full border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none" value={examType} onChange={(e) => setExamType(e.target.value)}>
                <option>First Spell</option>
                <option>Mid Term</option>
                <option>Final Spell</option>
              </select>
            </div>
          </div>
          
          <div className="flex flex-col items-end w-full md:w-auto">
            <button 
              onClick={handleSave}
              className={`px-6 py-3 rounded-xl font-bold shadow-md transition-all flex items-center h-12 mt-5 ${saved ? 'bg-green-500 text-white' : 'bg-brand-purple text-white hover:bg-brand-purple/90'}`}
            >
              {saved ? <><CheckCircle size={18} className="mr-2" /> Saved!</> : <><Save size={18} className="mr-2" /> Save Results</>}
            </button>
          </div>
        </div>
        
        <div className="overflow-x-auto">
          <table className="w-full text-left border-collapse">
            <thead>
              <tr className="bg-white text-gray-500 text-sm uppercase tracking-wider border-b border-gray-100">
                <th className="px-6 py-4 font-medium">Roll No</th>
                <th className="px-6 py-4 font-medium">Student Name</th>
                <th className="px-6 py-4 font-medium w-48">Marks (Out of 100)</th>
                <th className="px-6 py-4 font-medium">Grade</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {students.map((student, idx) => {
                const grade = student.marks >= 90 ? 'A+' : student.marks >= 80 ? 'A' : student.marks >= 70 ? 'B' : student.marks >= 60 ? 'C' : 'F';
                const gradeColor = grade === 'A+' || grade === 'A' ? 'text-green-600 bg-green-50' : grade === 'F' ? 'text-red-600 bg-red-50' : 'text-blue-600 bg-blue-50';

                return (
                  <tr key={student.id} className="hover:bg-gray-50 transition-colors" style={{ animationDelay: `${idx * 50}ms` }}>
                    <td className="px-6 py-4 font-medium text-gray-500">{student.rollNo}</td>
                    <td className="px-6 py-4 font-bold text-gray-900">{student.name}</td>
                    <td className="px-6 py-4">
                      <input 
                        type="number" 
                        max="100" min="0"
                        className="w-full border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple outline-none font-bold text-gray-900"
                        value={student.marks}
                        onChange={(e) => handleMarksChange(student.id, e.target.value)}
                      />
                    </td>
                    <td className="px-6 py-4">
                      <span className={`inline-flex items-center px-3 py-1 rounded-full text-sm font-bold ${gradeColor}`}>
                        {grade}
                      </span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default TeacherResults;
