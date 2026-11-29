import { useState } from "react";
import { Link, useNavigate, useLocation } from "react-router-dom";
import axios from "../api/axios";
import { useAuth } from "../hooks/useAuth";

export const Login = () => {
  const { setAuth } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const from = location.state?.from?.pathname || "/";

  const [formData, setFormData] = useState({ email: "", password: "" });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      const response = await axios.post("/auth/login", formData, {
        withCredentials: true,
      });

      setAuth(response.data);
      navigate(from, { replace: true });
    } catch (err) {
      setError(
        err.response?.data?.message ||
          "فشل تسجيل الدخول، تحقق من البيانات المدخلة",
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-[80vh] flex items-center justify-center p-4">
      <div className="card w-full max-w-md bg-base-100 border border-base-200 shadow-sm p-6">
        <h2 className="text-2xl font-bold text-center mb-6">تسجيل الدخول</h2>

        {error && (
          <div className="alert alert-error text-sm mb-4 py-2">{error}</div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="form-control">
            <label className="label">
              <span className="label-text">البريد الإلكتروني</span>
            </label>
            <input
              type="email"
              required
              className="input input-bordered w-full"
              value={formData.email}
              onChange={(e) =>
                setFormData({ ...formData, email: e.target.value })
              }
            />
          </div>

          <div className="form-control">
            <label className="label">
              <span className="label-text">كلمة المرور</span>
            </label>
            <input
              type="password"
              required
              className="input input-bordered w-full"
              value={formData.password}
              onChange={(e) =>
                setFormData({ ...formData, password: e.target.value })
              }
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className="btn btn-primary w-full mt-4"
          >
            {loading ? (
              <span className="loading loading-spinner"></span>
            ) : (
              "دخول"
            )}
          </button>
        </form>

        <p className="text-center text-sm text-base-content/70 mt-4">
          ليس لديك حساب؟{" "}
          <Link to="/register" className="link link-primary font-semibold">
            إنشاء حساب جديد
          </Link>
        </p>
      </div>
    </div>
  );
};
