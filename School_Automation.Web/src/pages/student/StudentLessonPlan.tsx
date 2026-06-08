import { useState, useEffect } from 'react';
import { BookOpen, ChevronRight } from 'lucide-react';

const StudentLessonPlan = () => {
  const [subject, setSubject] = useState('All Subjects');
  const [lessons, setLessons] = useState<any[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchLessons = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/lessonplan/student-lessons', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const data = await response.json();
          setLessons(data);
        }
      } catch (err) {
        console.error('Failed to fetch lesson plans', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchLessons();
  }, []);

  // Get unique subjects for the filter dropdown
  const uniqueSubjects = ['All Subjects', ...Array.from(new Set(lessons.map(l => l.subject)))];

  const filteredLessons = lessons.filter(l => subject === 'All Subjects' || l.subject === subject);

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Lesson Plans</h2>
          <p className="text-gray-500">Track what's being taught in your classes</p>
        </div>
        <div className="flex items-center space-x-3">
          <label className="text-sm font-medium text-gray-700">Filter:</label>
          <select 
            className="border border-gray-300 rounded-lg px-4 py-2 focus:ring-2 focus:ring-brand-purple focus:border-brand-purple outline-none transition-all"
            value={subject}
            onChange={(e) => setSubject(e.target.value)}
          >
            {uniqueSubjects.map(sub => (
              <option key={sub as string} value={sub as string}>{sub as string}</option>
            ))}
          </select>
        </div>
      </div>

      <div className="relative border-l-2 border-brand-purple/20 ml-6 md:ml-8 space-y-8 py-4">
        {isLoading ? (
          <div className="pl-8 md:pl-12 text-gray-500">Loading lesson plans...</div>
        ) : filteredLessons.length === 0 ? (
          <div className="pl-8 md:pl-12 text-gray-500">No lesson plans found.</div>
        ) : (
          filteredLessons.map((lesson, idx) => {
            const dateObj = new Date(lesson.date);
            const day = dateObj.getDate();
            const month = dateObj.toLocaleDateString('en-US', { month: 'short' });

            return (
              <div key={idx} className="relative pl-8 md:pl-12 hover:-translate-y-1 transition-transform duration-300">
                {/* Timeline dot */}
                <div className="absolute -left-[11px] top-4 w-5 h-5 rounded-full bg-brand-purple border-4 border-brand-lavender shadow-sm"></div>
                
                <div className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 flex flex-col md:flex-row gap-6 hover:shadow-md transition-shadow">
                  {/* Date Block */}
                  <div className="flex-shrink-0 flex flex-col items-center justify-center bg-brand-lavender/50 rounded-xl p-4 w-20 h-20 text-brand-purple border border-brand-purple/10">
                    <span className="text-2xl font-bold leading-none">{day}</span>
                    <span className="text-sm font-medium uppercase tracking-wider">{month}</span>
                  </div>

                  {/* Content */}
                  <div className="flex-1">
                    <div className="flex items-center space-x-2 mb-1">
                      <BookOpen size={16} className="text-gray-400" />
                      <span className="text-sm font-semibold text-brand-purple uppercase tracking-wider">{lesson.subject}</span>
                    </div>
                    <h3 className="text-xl font-bold text-gray-900 mb-2">{lesson.topic}</h3>
                    <p className="text-gray-600 leading-relaxed">{lesson.desc}</p>
                  </div>
                  
                  {/* Action */}
                  <div className="flex items-center justify-end md:justify-center md:pl-6 md:border-l border-gray-100">
                    <button className="text-brand-purple bg-brand-lavender hover:bg-brand-purple hover:text-white p-3 rounded-xl transition-colors flex items-center group">
                      <span className="md:hidden mr-2 font-medium">View Materials</span>
                      <ChevronRight size={20} className="group-hover:translate-x-1 transition-transform" />
                    </button>
                  </div>
                </div>
              </div>
            );
          })
        )}
      </div>
    </div>
  );
};

export default StudentLessonPlan;
