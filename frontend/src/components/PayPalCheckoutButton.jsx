import { PayPalButtons } from "@paypal/react-paypal-js";
import { useAxiosPrivate } from "../hooks/useAxiosPrivate";

export const PayPalCheckoutButton = ({
  orderId,
  onPaymentSuccess,
  onPaymentError,
}) => {
  const axiosPrivate = useAxiosPrivate();

  // 1. استدعاء الباك إند لإنشاء الطلب في PayPal
  const handleCreateOrder = async () => {
    try {
      const response = await axiosPrivate.post(
        `/orders/${orderId}/create-paypal-order`,
      );
      return response.data.payPalOrderId;
    } catch (err) {
      onPaymentError(
        err.response?.data?.message || "فشل تهيئة الدفع مع PayPal",
      );
      throw err;
    }
  };

  // 2. استدعاء الباك إند لتأكيد وقبض الدفعة فور موافقة العميل
  const handleApprove = async () => {
    try {
      const response = await axiosPrivate.post(
        `/orders/${orderId}/capture-paypal-order`,
      );
      onPaymentSuccess(response.data);
    } catch (err) {
      onPaymentError(
        err.response?.data?.message || "فشل تأكيد الدفع في السيرفر",
      );
    }
  };

  return (
    <div className="w-full mt-3">
      <PayPalButtons
        style={{ layout: "vertical", shape: "rect", color: "gold" }}
        createOrder={handleCreateOrder}
        onApprove={handleApprove}
        onError={(err) => onPaymentError("حدث خطأ أثناء الاتصال بباي بال")}
      />
    </div>
  );
};
