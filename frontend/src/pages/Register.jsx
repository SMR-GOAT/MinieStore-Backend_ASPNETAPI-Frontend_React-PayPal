import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import axios from "../api/axios";
import { useAuth } from "../hooks/useAuth";

export const Register = () => {
  const { setAuth } = useAuth();
  const navigate = useNavigate();

  const [formData, setFormData] = useState({
    fullName: "",
    email: "",
    password: "",
  });
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError("");
    setLoading(true);

    try {
      const response = await axios.post("/auth/register", formData, {
        withCredentials: true,
      });

      setAuth(response.data);
      navigate("/", { replace: true });
    } catch (err) {
      setError(err.response?.data?.message || "تعذر إنشاء الحساب");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-[80vh] flex items-center justify-center p-4">
      <div className="card w-full max-w-md bg-base-100 border border-base-200 shadow-sm p-6">
        <h2 className="text-2xl font-bold text-center mb-6">إنشاء حساب جديد</h2>

        {error && (
          <div className="alert alert-error text-sm mb-4 py-2">{error}</div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div className="form-control">
            <label className="label">
              <span className="label-text">الاسم الكامل</span>
            </label>
            <input
              type="text"
              required
              className="input input-bordered w-full"
              value={formData.fullName}
              onChange={(e) =>
                setFormData({ ...formData, fullName: e.target.value })
              }
            />
          </div>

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
              minLength={6}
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
              "تسجيل"
            )}
          </button>
        </form>

        <p className="text-center text-sm text-base-content/70 mt-4">
          لديك حساب بالفعل؟{" "}
          <Link to="/login" className="link link-primary font-semibold">
            تسجيل الدخول
          </Link>
        </p>
      </div>
    </div>
  );
};
