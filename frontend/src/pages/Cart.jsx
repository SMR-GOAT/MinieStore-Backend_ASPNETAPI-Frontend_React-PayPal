import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Trash2, Plus, Minus, ArrowLeft } from 'lucide-react';
import { useCart } from '../context/CartContext';
import { useAuth } from '../hooks/useAuth';
import { useAxiosPrivate } from '../hooks/useAxiosPrivate';

export const Cart = () => {
  const { cartItems, removeFromCart, updateQuantity, clearCart, totalAmount } = useCart();
  const { auth } = useAuth();
  const axiosPrivate = useAxiosPrivate();
  const navigate = useNavigate();

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const handleCheckout = async () => {
    if (!auth?.accessToken) {
      navigate('/login', { state: { from: { pathname: '/cart' } } });
      return;
    }

    setLoading(true);
    setError('');

    try {
      const payload = {
        items: cartItems.map((item) => ({
          productId: item.id,
          quantity: item.quantity,
        })),
      };

      await axiosPrivate.post('/orders', payload);
      clearCart();
      navigate('/orders');
    } catch (err) {
      setError(err.response?.data?.message || 'فشل إنشاء الطلب، يرجى المحاولة لاحقاً');
    } finally {
      setLoading(false);
    }
  };

  if (cartItems.length === 0) {
    return (
      <div className="container mx-auto px-4 py-16 text-center">
        <h2 className="text-2xl font-bold mb-4">سلة المشتريات فارغة</h2>
        <p className="text-base-content/70 mb-6">لم تقم بإضافة أي منتجات للسلة بعد.</p>
        <Link to="/" className="btn btn-primary gap-2">
          <ArrowLeft className="w-4 h-4" /> تصفح المنتجات
        </Link>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-8 max-w-4xl">
      <h1 className="text-2xl font-bold mb-6">سلة المشتريات</h1>

      {error && <div className="alert alert-error text-sm mb-4">{error}</div>}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
        <div className="lg:col-span-2 space-y-4">
          {cartItems.map((item) => (
            <div
              key={item.id}
              className="card card-side bg-base-100 border border-base-200 shadow-sm p-3 items-center gap-4"
            >
              <img
                src={item.imageUrl}
                alt={item.name}
                className="w-20 h-20 object-cover rounded-lg"
              />
              <div className="flex-1">
                <h3 className="font-bold text-sm md:text-base">{item.name}</h3>
                <p className="text-primary font-semibold mt-1">
                  {item.price.toFixed(2)} ر.س
                </p>
              </div>

              <div className="flex items-center gap-2">
                <button
                  onClick={() => updateQuantity(item.id, -1)}
                  className="btn btn-xs btn-outline btn-square"
                >
                  <Minus className="w-3 h-3" />
                </button>
                <span className="font-bold px-2">{item.quantity}</span>
                <button
                  onClick={() => updateQuantity(item.id, 1)}
                  className="btn btn-xs btn-outline btn-square"
                >
                  <Plus className="w-3 h-3" />
                </button>
              </div>

              <button
                onClick={() => removeFromCart(item.id)}
                className="btn btn-ghost btn-xs text-error btn-square"
              >
                <Trash2 className="w-4 h-4" />
              </button>
            </div>
          ))}
        </div>

        <div className="card bg-base-100 border border-base-200 shadow-sm p-6 h-fit">
          <h3 className="font-bold text-lg mb-4">ملخص الطلب</h3>
          <div className="flex justify-between py-2 border-b border-base-200">
            <span>المجموع</span>
            <span className="font-bold">{totalAmount.toFixed(2)} ر.س</span>
          </div>
          <div className="flex justify-between py-2 text-sm text-base-content/70">
            <span>الشحن</span>
            <span>مجاني</span>
          </div>
          <div className="flex justify-between py-3 text-lg font-bold">
            <span>الإجمالي</span>
            <span className="text-primary">{totalAmount.toFixed(2)} ر.س</span>
          </div>

          <button
            onClick={handleCheckout}
            disabled={loading}
            className="btn btn-primary w-full mt-4"
          >
            {loading ? <span className="loading loading-spinner"></span> : 'إتمام الطلب'}
          </button>
        </div>
      </div>
    </div>
  );
};