import { ShoppingCart } from 'lucide-react';
import { useCart } from '../context/CartContext';

export const ProductCard = ({ product }) => {
  const { addToCart } = useCart();

  return (
    <div className="card bg-base-100 border border-base-200 shadow-sm hover:shadow-md transition-shadow">
      <figure className="h-48 overflow-hidden bg-base-200">
        <img
          src={product.imageUrl}
          alt={product.name}
          className="w-full h-full object-cover transition-transform duration-300 hover:scale-105"
        />
      </figure>
      <div className="card-body p-5">
        <h2 className="card-title text-base font-bold line-clamp-1">{product.name}</h2>
        <p className="text-sm text-base-content/70 line-clamp-2">{product.description}</p>
        
        <div className="flex items-center justify-between mt-4">
          <span className="text-lg font-bold text-primary">
            {product.price.toFixed(2)} ر.س
          </span>
          <span className={`badge ${product.stock > 0 ? 'badge-success badge-outline' : 'badge-error'}`}>
            {product.stock > 0 ? `المتوفر: ${product.stock}` : 'نفد المخزون'}
          </span>
        </div>

        <div className="card-actions justify-end mt-2">
          <button
            onClick={() => addToCart(product)}
            disabled={product.stock === 0}
            className="btn btn-primary btn-sm w-full gap-2"
          >
            <ShoppingCart className="w-4 h-4" />
            إضافة للسلة
          </button>
        </div>
      </div>
    </div>
  );
};