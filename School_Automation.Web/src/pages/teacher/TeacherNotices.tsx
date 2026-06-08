import { Bell, Calendar, ChevronRight } from 'lucide-react';

const MOCK_NOTICES = [
  { id: 1, title: 'Staff Meeting on Friday', content: 'There will be a mandatory staff meeting this Friday at 3:00 PM in the main auditorium to discuss the upcoming mid-term exams.', date: '2023-11-01', type: 'Staff' },
  { id: 2, title: 'Mid-Term Examination Papers', content: 'All teachers must submit their mid-term examination question papers to the admin office by next Monday.', date: '2023-10-28', type: 'Academic' },
  { id: 3, title: 'Annual Sports Day 2023', content: 'Please encourage students to participate. Duty rosters for teachers during the event will be shared shortly.', date: '2023-10-20', type: 'Event' },
];

const TeacherNotices = () => {
  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex justify-between items-center bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Notice Board</h2>
          <p className="text-gray-500">Important announcements for faculty</p>
        </div>
        <div className="bg-brand-lavender p-3 rounded-xl text-brand-purple relative">
          <Bell size={28} />
          <span className="absolute top-1 right-1 w-3 h-3 bg-red-500 rounded-full border-2 border-white"></span>
        </div>
      </div>

      <div className="grid grid-cols-1 gap-6">
        {MOCK_NOTICES.map((notice, idx) => (
          <div 
            key={notice.id} 
            className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-md hover:-translate-y-1 transition-all duration-300 relative overflow-hidden group"
            style={{ animationDelay: `${idx * 100}ms` }}
          >
            {/* Color Accent */}
            <div className={`absolute top-0 left-0 w-1.5 h-full ${notice.type === 'Staff' ? 'bg-orange-500' : notice.type === 'Event' ? 'bg-purple-500' : 'bg-blue-500'}`}></div>
            
            <div className="flex flex-col md:flex-row md:items-center justify-between gap-4">
              <div className="flex-1">
                <div className="flex items-center space-x-3 mb-2">
                  <span className={`inline-flex items-center px-2.5 py-1 rounded-full text-xs font-bold ${
                    notice.type === 'Staff' ? 'bg-orange-100 text-orange-800' : 
                    notice.type === 'Event' ? 'bg-purple-100 text-purple-800' : 'bg-blue-100 text-blue-800'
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
        ))}
      </div>
    </div>
  );
};

export default TeacherNotices;
