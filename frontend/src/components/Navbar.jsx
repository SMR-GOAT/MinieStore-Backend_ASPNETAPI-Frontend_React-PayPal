import { Link, useNavigate } from 'react-router-dom';
import { ShoppingCart, Package, User, LogOut } from 'lucide-react';
import { useAuth } from '../hooks/useAuth';
import { useCart } from '../context/CartContext';
import axios from '../api/axios';

export const Navbar = () => {
  const { auth, logout } = useAuth();
  const { cartItems } = useCart();
  const navigate = useNavigate();

  const totalItemsCount = cartItems.reduce((acc, item) => acc + item.quantity, 0);

  const handleLogout = async () => {
    try {
      await axios.post('/auth/logout', {}, { withCredentials: true });
    } catch {
      // تجاهل الخطأ في حال كان التوكن منتهياً بالفعل
    } finally {
      logout();
      navigate('/login');
    }
  };

  return (
    <div className="navbar bg-base-100 shadow-sm border-b border-base-200 px-4 md:px-8">
      <div className="flex-1">
        <Link to="/" className="text-xl font-bold tracking-tight text-primary">
          MiniStore
        </Link>
      </div>

      <div className="flex-none gap-2">
        <Link to="/cart" className="btn btn-ghost btn-circle">
          <div className="indicator">
            <ShoppingCart className="w-5 h-5" />
            {totalItemsCount > 0 && (
              <span className="badge badge-sm badge-primary indicator-item">
                {totalItemsCount}
              </span>
            )}
          </div>
        </Link>

        {auth?.accessToken ? (
          <div className="dropdown dropdown-end">
            <label tabIndex={0} className="btn btn-ghost btn-circle avatar placeholder">
              <div className="bg-neutral text-neutral-content rounded-full w-10">
                <span className="text-sm font-semibold">
                  {auth.fullName ? auth.fullName.charAt(0).toUpperCase() : 'U'}
                </span>
              </div>
            </label>
            <ul
              tabIndex={0}
              className="mt-3 z-[1] p-2 shadow menu menu-sm dropdown-content bg-base-100 rounded-box w-52"
            >
              <li className="menu-title px-4 py-2 border-b border-base-200">
                <span className="font-semibold text-base-content">{auth.fullName}</span>
                <span className="text-xs text-base-content/60">{auth.email}</span>
              </li>
              <li>
                <Link to="/orders" className="py-2">
                  <Package className="w-4 h-4" /> طلباتي
                </Link>
              </li>
              <li>
                <button onClick={handleLogout} className="py-2 text-error">
                  <LogOut className="w-4 h-4" /> تسجيل الخروج
                </button>
              </li>
            </ul>
          </div>
        ) : (
          <div className="flex items-center gap-2">
            <Link to="/login" className="btn btn-ghost btn-sm">
              <User className="w-4 h-4" /> تسجيل الدخول
            </Link>
            <Link to="/register" className="btn btn-primary btn-sm">
              حساب جديد
            </Link>
          </div>
        )}
      </div>
    </div>
  );
};