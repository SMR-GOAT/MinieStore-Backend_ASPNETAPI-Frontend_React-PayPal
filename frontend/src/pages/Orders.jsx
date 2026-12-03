import { useState, useEffect } from "react";
import { useAxiosPrivate } from "../hooks/useAxiosPrivate";
import { PayPalCheckoutButton } from "../components/PayPalCheckoutButton";

export const Orders = () => {
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [successMsg, setSuccessMsg] = useState("");
  const axiosPrivate = useAxiosPrivate();

  const fetchOrders = async () => {
    try {
      const response = await axiosPrivate.get("/orders");
      setOrders(response.data);
    } catch {
      setError("فشل جلب قائمة الطلبات");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchOrders();
  }, []);

  const handlePaymentSuccess = (data) => {
    setSuccessMsg("تمت عملية الدفع بنجاح! تم تحديث حالة الطلب إلى مدفوع.");
    fetchOrders(); // إعادة جلب الطلبات لتتحول الحالة إلى Paid
  };

  const handlePaymentError = (msg) => {
    setError(msg);
  };

  if (loading) {
    return (
      <div className="flex justify-center items-center py-20">
        <span className="loading loading-spinner loading-lg text-primary"></span>
      </div>
    );
  }

  return (
    <div className="container mx-auto px-4 py-8 max-w-4xl">
      <h1 className="text-2xl font-bold mb-6">طلباتي</h1>

      {successMsg && (
        <div className="alert alert-success text-sm mb-4">{successMsg}</div>
      )}
      {error && <div className="alert alert-error text-sm mb-4">{error}</div>}

      {orders.length === 0 ? (
        <div className="text-center py-12 text-base-content/70">
          لا توجد طلبات سابقة.
        </div>
      ) : (
        <div className="space-y-6">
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
                  <span
                    className={`badge ${order.status === "Paid" ? "badge-success" : "badge-warning"}`}
                  >
                    {order.status === "Paid"
                      ? "تم الدفع بنجاح"
                      : "في انتظار الدفع"}
                  </span>
                  <span className="font-bold text-lg">
                    ${order.totalAmount.toFixed(2)}
                  </span>
                </div>
              </div>

              <div className="space-y-2 mb-4">
                {order.items.map((item, idx) => (
                  <div key={idx} className="flex justify-between text-sm py-1">
                    <span>
                      {item.productName} × {item.quantity}
                    </span>
                    <span className="font-semibold">
                      ${item.totalPrice.toFixed(2)}
                    </span>
                  </div>
                ))}
              </div>

              {/* إذا كان الطلب معلقاً، نعرض زر PayPal المباشر */}
              {order.status === "Pending" && (
                <div className="pt-2 border-t border-base-200">
                  <p className="text-xs text-base-content/70 mb-2">
                    اختر وسيلة الدفع لإتمام هذا الطلب:
                  </p>
                  <div className="max-w-xs">
                    <PayPalCheckoutButton
                      orderId={order.id}
                      onPaymentSuccess={handlePaymentSuccess}
                      onPaymentError={handlePaymentError}
                    />
                  </div>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
