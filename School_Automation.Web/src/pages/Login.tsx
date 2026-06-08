import { useState } from 'react';
import { Eye, EyeOff } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

const Login = () => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const navigate = useNavigate();

  const handleLogin = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (!username || !password) return;

    setError('');
    setIsLoading(true);

    try {
      const response = await fetch('http://localhost:5159/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password })
      });

      if (!response.ok) {
        throw new Error('Invalid credentials');
      }

      const data = await response.json();
      
      // Save token and role to localStorage
      localStorage.setItem('token', data.token);
      localStorage.setItem('role', data.role);
      
      // Redirect to respective portal based on role
      if (data.role === 'Admin') {
        navigate('/admin-dashboard');
      } else if (data.role === 'Teacher') {
        navigate('/teacher-dashboard');
      } else {
        navigate('/student-portal');
      }
      
    } catch (err: any) {
      if (err instanceof TypeError && err.message === 'Failed to fetch') {
        setError('Cannot connect to the server. Please ensure the backend API is running.');
      } else {
        setError('Invalid username or password.');
      }
    } finally {
      setIsLoading(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') {
      handleLogin();
    }
  };

  return (
    <div className="min-h-screen w-full flex bg-brand-lavender">
      {/* LEFT SIDE: Abstract Branding (Split Screen) */}
      <div className="hidden lg:flex w-1/2 bg-brand-purple relative overflow-hidden flex-col justify-center items-center p-12">
        <div className="absolute top-0 left-0 w-full h-full opacity-20" 
             style={{ background: 'radial-gradient(circle at 20% 30%, rgba(255,255,255,0.4) 0%, transparent 60%)' }}></div>
        <div className="absolute bottom-0 right-0 w-full h-full opacity-10" 
             style={{ background: 'radial-gradient(circle at 80% 80%, rgba(255,255,255,0.4) 0%, transparent 60%)' }}></div>
        
        <div className="z-10 text-center">
          <div className="w-24 h-24 bg-white/20 rounded-2xl backdrop-blur-md mx-auto mb-8 flex items-center justify-center border border-white/30 shadow-xl">
            <span className="text-5xl">🎓</span>
          </div>
          <h1 className="text-4xl font-bold text-white mb-4 tracking-tight">QAS School System</h1>
          <p className="text-brand-subtitle text-lg max-w-md mx-auto leading-relaxed">
            The premium enterprise portal for managing students, faculty, and academic excellence.
          </p>
        </div>
      </div>

      {/* RIGHT SIDE: Login Form */}
      <div className="w-full lg:w-1/2 flex items-center justify-center p-8 lg:p-24 bg-white shadow-[-20px_0_40px_-15px_rgba(0,0,0,0.05)] z-20">
        <div className="w-full max-w-md">
          <h2 className="text-3xl font-bold text-brand-purple mb-2">Welcome Back</h2>
          <p className="text-gray-500 mb-8">Enter your credentials to access the portal</p>

          {error && (
            <div className="bg-red-50 text-red-600 p-4 rounded-lg mb-6 text-sm border border-red-100 animate-pulse">
              {error}
            </div>
          )}

          <form onSubmit={handleLogin} className="space-y-6">
            <div>
              <label className="block text-sm font-semibold text-gray-700 mb-2">Username</label>
              <input 
                type="text" 
                className="w-full px-4 py-3 rounded-lg border border-brand-border focus:outline-none focus:ring-2 focus:ring-brand-purple/50 focus:border-brand-purple transition-all"
                placeholder="john@qasschoolsystem"
                value={username}
                onChange={e => setUsername(e.target.value)}
                onKeyDown={handleKeyDown}
                required
                disabled={isLoading}
              />
            </div>
            
            <div className="relative">
              <label className="block text-sm font-semibold text-gray-700 mb-2">Password</label>
              <div className="relative">
                <input 
                  type={showPassword ? "text" : "password"} 
                  className="w-full px-4 py-3 rounded-lg border border-brand-border focus:outline-none focus:ring-2 focus:ring-brand-purple/50 focus:border-brand-purple transition-all pr-12"
                  placeholder="••••••••"
                  value={password}
                  onChange={e => setPassword(e.target.value)}
                  onKeyDown={handleKeyDown}
                  required
                  disabled={isLoading}
                />
                <button
                  type="button"
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-brand-purple transition-colors"
                  onClick={() => setShowPassword(!showPassword)}
                  tabIndex={-1}
                >
                  {showPassword ? <EyeOff size={20} /> : <Eye size={20} />}
                </button>
              </div>
            </div>

            <div className="flex items-center justify-between text-sm">
              <label className="flex items-center text-gray-600 cursor-pointer">
                <input type="checkbox" className="mr-2 rounded text-brand-purple focus:ring-brand-purple" />
                Remember me
              </label>
              <button 
                type="button" 
                onClick={() => navigate('/change-password')} 
                className="text-brand-purple font-medium hover:underline focus:outline-none"
              >
                Change Password
              </button>
            </div>

            <button 
              type="submit" 
              className="w-full bg-brand-purple hover:bg-[#322A75] text-white font-bold py-3.5 px-4 rounded-lg transition-colors shadow-md shadow-brand-purple/20 mt-4 flex justify-center items-center h-12"
              disabled={isLoading}
            >
              {isLoading ? (
                <div className="w-6 h-6 border-2 border-white border-t-transparent rounded-full animate-spin"></div>
              ) : (
                "Sign In to Portal"
              )}
            </button>
          </form>

          <p className="text-center text-sm text-gray-500 mt-8">
            Need an account? Contact your administration office.
          </p>
        </div>
      </div>
    </div>
  );
};

export default Login;
