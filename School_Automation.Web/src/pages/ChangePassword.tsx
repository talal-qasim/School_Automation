import { useState } from 'react';
import { Eye, EyeOff, ArrowLeft } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

const ChangePassword = () => {
  const [username, setUsername] = useState('');
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  
  const [showCurrentPassword, setShowCurrentPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  
  const [message, setMessage] = useState({ type: '', text: '' });
  const [isLoading, setIsLoading] = useState(false);
  const navigate = useNavigate();

  const handleChangePassword = async (e?: React.FormEvent) => {
    if (e) e.preventDefault();
    if (!username || !currentPassword || !newPassword) return;

    setMessage({ type: '', text: '' });
    setIsLoading(true);

    try {
      // In a real scenario, this connects to an actual endpoint like http://localhost:5159/api/auth/change-password
      // We will mock the success response for the UI until backend is built.
      await new Promise(resolve => setTimeout(resolve, 1000));
      
      // Mock Success
      setMessage({ type: 'success', text: 'Password changed successfully! You can now sign in.' });
      
      setTimeout(() => {
        navigate('/');
      }, 2000);
      
    } catch (err) {
      setMessage({ type: 'error', text: 'Failed to change password. Please check your current credentials.' });
    } finally {
      setIsLoading(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter') {
      handleChangePassword();
    }
  };

  return (
    <div className="min-h-screen w-full flex bg-brand-lavender">
      {/* LEFT SIDE: Abstract Branding */}
      <div className="hidden lg:flex w-1/2 bg-brand-purple relative overflow-hidden flex-col justify-center items-center p-12">
        <div className="absolute top-0 left-0 w-full h-full opacity-20" 
             style={{ background: 'radial-gradient(circle at 20% 30%, rgba(255,255,255,0.4) 0%, transparent 60%)' }}></div>
        <div className="absolute bottom-0 right-0 w-full h-full opacity-10" 
             style={{ background: 'radial-gradient(circle at 80% 80%, rgba(255,255,255,0.4) 0%, transparent 60%)' }}></div>
        
        <div className="z-10 text-center">
          <div className="w-24 h-24 bg-white/20 rounded-2xl backdrop-blur-md mx-auto mb-8 flex items-center justify-center border border-white/30 shadow-xl">
            <span className="text-5xl">🔐</span>
          </div>
          <h1 className="text-4xl font-bold text-white mb-4 tracking-tight">Secure Your Account</h1>
          <p className="text-brand-subtitle text-lg max-w-md mx-auto leading-relaxed">
            Keep your portal access secure by updating your password regularly.
          </p>
        </div>
      </div>

      {/* RIGHT SIDE: Change Password Form */}
      <div className="w-full lg:w-1/2 flex items-center justify-center p-8 lg:p-24 bg-white shadow-[-20px_0_40px_-15px_rgba(0,0,0,0.05)] z-20">
        <div className="w-full max-w-md">
          <button 
            onClick={() => navigate('/')}
            className="flex items-center text-gray-500 hover:text-brand-purple transition-colors mb-6 font-medium text-sm"
          >
            <ArrowLeft size={16} className="mr-2" /> Back to Sign In
          </button>
          
          <h2 className="text-3xl font-bold text-brand-purple mb-2">Change Password</h2>
          <p className="text-gray-500 mb-8">Update your credentials to maintain security</p>

          {message.text && (
            <div className={`p-4 rounded-lg mb-6 text-sm border ${message.type === 'error' ? 'bg-red-50 text-red-600 border-red-100' : 'bg-green-50 text-green-700 border-green-100'}`}>
              {message.text}
            </div>
          )}

          <form onSubmit={handleChangePassword} className="space-y-5">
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
              <label className="block text-sm font-semibold text-gray-700 mb-2">Current Password</label>
              <div className="relative">
                <input 
                  type={showCurrentPassword ? "text" : "password"} 
                  className="w-full px-4 py-3 rounded-lg border border-brand-border focus:outline-none focus:ring-2 focus:ring-brand-purple/50 focus:border-brand-purple transition-all pr-12"
                  placeholder="••••••••"
                  value={currentPassword}
                  onChange={e => setCurrentPassword(e.target.value)}
                  onKeyDown={handleKeyDown}
                  required
                  disabled={isLoading}
                />
                <button
                  type="button"
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-brand-purple transition-colors"
                  onClick={() => setShowCurrentPassword(!showCurrentPassword)}
                  tabIndex={-1}
                >
                  {showCurrentPassword ? <EyeOff size={20} /> : <Eye size={20} />}
                </button>
              </div>
            </div>

            <div className="relative">
              <label className="block text-sm font-semibold text-gray-700 mb-2">New Password</label>
              <div className="relative">
                <input 
                  type={showNewPassword ? "text" : "password"} 
                  className="w-full px-4 py-3 rounded-lg border border-brand-border focus:outline-none focus:ring-2 focus:ring-brand-purple/50 focus:border-brand-purple transition-all pr-12"
                  placeholder="••••••••"
                  value={newPassword}
                  onChange={e => setNewPassword(e.target.value)}
                  onKeyDown={handleKeyDown}
                  required
                  disabled={isLoading}
                />
                <button
                  type="button"
                  className="absolute right-3 top-1/2 -translate-y-1/2 text-gray-400 hover:text-brand-purple transition-colors"
                  onClick={() => setShowNewPassword(!showNewPassword)}
                  tabIndex={-1}
                >
                  {showNewPassword ? <EyeOff size={20} /> : <Eye size={20} />}
                </button>
              </div>
            </div>

            <button 
              type="submit" 
              className="w-full bg-brand-purple hover:bg-[#322A75] text-white font-bold py-3.5 px-4 rounded-lg transition-colors shadow-md shadow-brand-purple/20 mt-6 flex justify-center items-center h-12"
              disabled={isLoading}
            >
              {isLoading ? (
                <div className="w-6 h-6 border-2 border-white border-t-transparent rounded-full animate-spin"></div>
              ) : (
                "Update Password"
              )}
            </button>
          </form>
        </div>
      </div>
    </div>
  );
};

export default ChangePassword;
