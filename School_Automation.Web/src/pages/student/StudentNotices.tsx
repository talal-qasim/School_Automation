import { useState, useEffect } from 'react';
import { Bell, Calendar, ChevronRight } from 'lucide-react';

const StudentNotices = () => {
  const [notices, setNotices] = useState<any[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    const fetchNotices = async () => {
      try {
        const token = localStorage.getItem('token');
        const response = await fetch('http://localhost:5159/api/notice/active-notices', {
          headers: {
            'Authorization': `Bearer ${token}`
          }
        });
        if (response.ok) {
          const data = await response.json();
          setNotices(data);
        }
      } catch (err) {
        console.error('Failed to fetch notices', err);
      } finally {
        setIsLoading(false);
      }
    };
    fetchNotices();
  }, []);

  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Notice Board</h2>
          <p className="text-gray-500">Stay updated with the latest school announcements</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple relative">
          <Bell size={28} />
          {notices.length > 0 && (
            <span className="absolute top-1 right-1 w-3 h-3 bg-red-500 rounded-full border-2 border-white animate-pulse"></span>
          )}
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6">
        {isLoading ? (
          <div className="text-gray-500 p-6 bg-white rounded-2xl">Loading notices...</div>
        ) : notices.length === 0 ? (
          <div className="text-gray-500 p-6 bg-white rounded-2xl">No active notices found.</div>
        ) : (
          notices.map((notice, idx) => (
            <div 
              key={notice.id} 
              className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-md hover:-translate-y-1 transition-all duration-300 relative overflow-hidden group"
              style={{ animationDelay: `${idx * 100}ms` }}
            >
              {/* Color Accent based on type */}
              <div className={`absolute top-0 left-0 w-1.5 h-full ${notice.type === 'Event' ? 'bg-purple-500' : notice.type === 'Academic' ? 'bg-blue-500' : 'bg-green-500'}`}></div>
              
              <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
                <div className="flex-1">
                  <div className="flex items-center space-x-3 mb-2">
                    <span className={`inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold ${
                      notice.type === 'Event' ? 'bg-purple-100 text-purple-800' : 
                      notice.type === 'Academic' ? 'bg-blue-100 text-blue-800' : 'bg-green-100 text-green-800'
                    }`}>
                      {notice.type}
                    </span>
                    <span className="flex items-center text-sm text-gray-500">
                      <Calendar size={14} className="mr-1" />
                      {new Date(notice.date).toLocaleDateString('en-US', { month: 'short', day: 'numeric', year: 'numeric' })}
                    </span>
                  </div>
                  <h3 className="text-xl font-bold text-gray-900 mb-2 group-hover:text-brand-purple transition-colors">{notice.title}</h3>
                  <p className="text-gray-600 leading-relaxed max-w-3xl">{notice.content}</p>
                </div>
                
                <div className="flex-shrink-0 flex items-center justify-end">
                  <button className="text-brand-purple flex items-center font-medium hover:underline">
                    Read More <ChevronRight size={16} className="ml-1 group-hover:translate-x-1 transition-transform" />
                  </button>
                </div>
              </div>
            </div>
          ))
        )}
      </div>
    </div>
  );
};

export default StudentNotices;
