import axios from 'axios';

const BASE_URL = 'http://localhost:5005/api';

// النسخة العامة للطلبات المفتوحة (عرض المنتجات، تسجيل الدخول)
export default axios.create({
  baseURL: BASE_URL,
});

// النسخة الخاصة بالعمليات المحمية (إنشاء وتتبع الطلبات)
export const axiosPrivate = axios.create({
  baseURL: BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  withCredentials: true, // ضروري لنقل الـ HttpOnly Cookie مع كل طلب
});