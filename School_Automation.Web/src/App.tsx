import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Login from './pages/Login';
import ChangePassword from './pages/ChangePassword';
import DashboardLayout from './layouts/DashboardLayout';
import AdminDashboard from './pages/AdminDashboard';
import TeacherDashboard from './pages/TeacherDashboard';
import TeacherAttendance from './pages/teacher/TeacherAttendance';
import TeacherResults from './pages/teacher/TeacherResults';
import TeacherLessonPlan from './pages/teacher/TeacherLessonPlan';
import TeacherPromotion from './pages/teacher/TeacherPromotion';
import TeacherFeeStatus from './pages/teacher/TeacherFeeStatus';
import TeacherSalary from './pages/teacher/TeacherSalary';
import TeacherNotices from './pages/teacher/TeacherNotices';
import StudentPortal from './pages/StudentPortal';
import StudentResults from './pages/student/StudentResults';
import StudentAttendance from './pages/student/StudentAttendance';
import StudentFee from './pages/student/StudentFee';
import StudentLessonPlan from './pages/student/StudentLessonPlan';
import StudentNotices from './pages/student/StudentNotices';
import ProtectedRoute from './components/ProtectedRoute';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Public Routes */}
        <Route path="/" element={<Login />} />
        <Route path="/change-password" element={<ChangePassword />} />

        {/* Protected Routes wrapped in DashboardLayout */}
        <Route element={<DashboardLayout />}>
          
          {/* Admin Routes */}
          <Route 
            path="/admin-dashboard" 
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <AdminDashboard />
              </ProtectedRoute>
            } 
          />
          
          {/* Teacher Routes */}
          <Route 
            path="/teacher-dashboard" 
            element={
              <ProtectedRoute allowedRoles={['Teacher']}>
                <TeacherDashboard />
              </ProtectedRoute>
            } 
          />
          <Route path="/teacher-dashboard/attendance" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherAttendance /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/results" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherResults /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/lesson-plan" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherLessonPlan /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/promotions" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherPromotion /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/fees" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherFeeStatus /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/salary" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherSalary /></ProtectedRoute>} />
          <Route path="/teacher-dashboard/notices" element={<ProtectedRoute allowedRoles={['Teacher']}><TeacherNotices /></ProtectedRoute>} />

          {/* Student Routes */}
          <Route 
            path="/student-portal" 
            element={
              <ProtectedRoute allowedRoles={['Student']}>
                <StudentPortal />
              </ProtectedRoute>
            } 
          />
          <Route path="/student-portal/results" element={<ProtectedRoute allowedRoles={['Student']}><StudentResults /></ProtectedRoute>} />
          <Route path="/student-portal/attendance" element={<ProtectedRoute allowedRoles={['Student']}><StudentAttendance /></ProtectedRoute>} />
          <Route path="/student-portal/fees" element={<ProtectedRoute allowedRoles={['Student']}><StudentFee /></ProtectedRoute>} />
          <Route path="/student-portal/lesson-plan" element={<ProtectedRoute allowedRoles={['Student']}><StudentLessonPlan /></ProtectedRoute>} />
          <Route path="/student-portal/notices" element={<ProtectedRoute allowedRoles={['Student']}><StudentNotices /></ProtectedRoute>} />

          {/* Fallback route inside dashboard for unmatched paths */}
          <Route 
            path="*" 
            element={
              <div className="flex h-full items-center justify-center">
                <div className="text-center">
                  <h2 className="text-2xl font-bold text-gray-800">Coming Soon</h2>
                  <p className="text-gray-500 mt-2">This module is under development.</p>
                </div>
              </div>
            } 
          />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
