import { useState, useEffect } from "react";
import { useAxiosPrivate } from "../hooks/useAxiosPrivate";

export const Orders = () => {
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const axiosPrivate = useAxiosPrivate();

  useEffect(() => {
    let isMounted = true;
    const fetchOrders = async () => {
      try {
        const response = await axiosPrivate.get("/orders");
        if (isMounted) setOrders(response.data);
      } catch {
        if (isMounted) setError("فشل جلب قائمة الطلبات");
      } finally {
        if (isMounted) setLoading(false);
      }
    };

    fetchOrders();

    return () => {
      isMounted = false;
    };
  }, []);

  if (loading) {
    return (
      <div className="flex justify-center items-center py-20">
        <span className="loading loading-spinner loading-lg text-primary"></span>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-8 max-w-4xl">
      <h1 className="text-2xl font-bold mb-6">طلباتي السابقة</h1>

      {error && <div className="alert alert-error text-sm mb-4">{error}</div>}

      {orders.length === 0 ? (
        <div className="text-center py-12 text-base-content/70">
          لا توجد طلبات سابقة حتى الآن.
        </div>
      ) : (
        <div className="space-y-4">
          {orders.map((order) => (
            <div
              key={order.id}
              className="card bg-base-100 border border-base-200 shadow-sm p-5"
            >
              <div className="flex flex-wrap items-center justify-between gap-2 border-b border-base-200 pb-3 mb-3">
                <div>
                  <span className="font-bold text-primary">
                    #{order.orderNumber}
                  </span>
                  <span className="text-xs text-base-content/60 block">
                    {new Date(order.createdAt).toLocaleDateString("ar-SA")}
                  </span>
                </div>
                <div className="flex items-center gap-4">
                  <span className="badge badge-warning">{order.status}</span>
                  <span className="font-bold text-lg">
                    {order.totalAmount.toFixed(2)} ر.س
                  </span>
                </div>
              </div>

              <div className="space-y-2">
                {order.items.map((item, idx) => (
                  <div key={idx} className="flex justify-between text-sm py-1">
                    <span>
                      {item.productName} × {item.quantity}
                    </span>
                    <span className="font-semibold">
                      {item.totalPrice.toFixed(2)} ر.س
                    </span>
                  </div>
                ))}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
