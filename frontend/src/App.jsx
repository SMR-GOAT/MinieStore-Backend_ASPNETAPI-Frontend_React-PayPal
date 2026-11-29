import { Routes, Route } from "react-router-dom";
import { Navbar } from "./components/Navbar";
import { Home } from "./pages/Home";
import { Login } from "./pages/Login";
import { Register } from "./pages/Register";
import { Cart } from "./pages/Cart";
import { Orders } from "./pages/Orders";
import { ProtectedRoute } from "./components/ProtectedRoute";
import { PersistLogin } from "./components/PersistLogin";

function App() {
  return (
    <div
      className="min-h-screen bg-base-200/50 flex flex-col font-sans"
      dir="rtl"
    >
      <Navbar />
      <main className="flex-1">
        <Routes>
          {/* مسار استعادة الجلسة بالـ Refresh Token للجميع */}
          <Route element={<PersistLogin />}>
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/cart" element={<Cart />} />

            {/* مسارات محمية تتطلب تسجيل الدخول */}
            <Route element={<ProtectedRoute />}>
              <Route path="/orders" element={<Orders />} />
            </Route>
          </Route>
        </Routes>
      </main>
    </div>
  );
}

export default App;
