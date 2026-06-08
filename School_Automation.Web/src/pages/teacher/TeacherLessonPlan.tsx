import { BookOpen, Plus, Calendar, Trash2, Edit } from 'lucide-react';

const MOCK_PLANS = [
  { id: 1, class: 'Class 10-A', subject: 'Mathematics', topic: 'Quadratic Equations', date: '2023-11-05', status: 'Upcoming' },
  { id: 2, class: 'Class 12-B', subject: 'Physics', topic: 'Thermodynamics', date: '2023-11-04', status: 'Completed' },
  { id: 3, class: 'Class 10-A', subject: 'Mathematics', topic: 'Linear Equations', date: '2023-11-02', status: 'Completed' },
];

const TeacherLessonPlan = () => {
  return (
    <div className="space-y-6 animate-[fade-in_0.4s_ease-out]">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 bg-white p-6 rounded-2xl shadow-sm border border-brand-border/50">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Lesson Plans</h2>
          <p className="text-gray-500">Create and manage your teaching schedule</p>
        </div>
        <button className="bg-brand-purple text-white px-6 py-3 rounded-xl font-bold shadow-md hover:bg-brand-purple/90 transition-colors flex items-center">
          <Plus size={20} className="mr-2" /> Create New Plan
        </button>
      </div>

      <div className="grid grid-cols-1 gap-6">
        {MOCK_PLANS.map((plan) => (
          <div key={plan.id} className="bg-white rounded-2xl p-6 shadow-sm border border-brand-border/50 hover:shadow-md transition-shadow flex flex-col md:flex-row justify-between items-center gap-4">
            <div className="flex items-center gap-6 flex-1 w-full">
              <div className="w-16 h-16 rounded-xl bg-orange-50 text-orange-600 flex items-center justify-center flex-shrink-0 border border-orange-100">
                <BookOpen size={28} />
              </div>
              <div className="flex-1">
                <div className="flex items-center gap-3 mb-1">
                  <span className="text-xs font-bold text-brand-purple uppercase tracking-wider">{plan.class}</span>
                  <span className="w-1 h-1 bg-gray-300 rounded-full"></span>
                  <span className="text-xs font-bold text-gray-500 uppercase tracking-wider">{plan.subject}</span>
                </div>
                <h3 className="text-xl font-bold text-gray-900">{plan.topic}</h3>
                <div className="flex items-center text-sm text-gray-500 mt-2">
                  <Calendar size={14} className="mr-1" /> Scheduled for {new Date(plan.date).toLocaleDateString()}
                </div>
              </div>
            </div>
            
            <div className="flex items-center gap-4 w-full md:w-auto justify-between md:justify-end">
              <span className={`px-3 py-1 rounded-full text-xs font-bold ${plan.status === 'Upcoming' ? 'bg-blue-100 text-blue-800' : 'bg-green-100 text-green-800'}`}>
                {plan.status}
              </span>
              <div className="flex items-center space-x-2">
                <button className="p-2 text-gray-400 hover:text-brand-purple hover:bg-brand-lavender rounded-lg transition-colors">
                  <Edit size={18} />
                </button>
                <button className="p-2 text-gray-400 hover:text-red-500 hover:bg-red-50 rounded-lg transition-colors">
                  <Trash2 size={18} />
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};

export default TeacherLessonPlan;
