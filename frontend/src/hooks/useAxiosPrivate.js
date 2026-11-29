import { useEffect } from 'react';
import { axiosPrivate } from '../api/axios';
import { useRefreshToken } from './useRefreshToken';
import { useAuth } from './useAuth';

export const useAxiosPrivate = () => {
  const refresh = useRefreshToken();
  const { auth } = useAuth();

  useEffect(() => {
    // 1. اعتراض الطلب قبل خروجه لحقن الـ Bearer Token
    const requestIntercept = axiosPrivate.interceptors.request.use(
      (config) => {
        if (!config.headers['Authorization']) {
          config.headers['Authorization'] = `Bearer ${auth?.accessToken}`;
        }
        return config;
      },
      (error) => Promise.reject(error)
    );

    // 2. اعتراض الاستجابة وإعادة المحاولة عند انتهاء التوكن
    const responseIntercept = axiosPrivate.interceptors.response.use(
      (response) => response,
      async (error) => {
        const prevRequest = error?.config;

        // إذا كان الخطأ 401 ولم نقم بإعادة المحاولة مسبقاً لهذا الطلب
        if (error?.response?.status === 401 && !prevRequest?._retry) {
          prevRequest._retry = true;

          try {
            const newAccessToken = await refresh();
            prevRequest.headers['Authorization'] = `Bearer ${newAccessToken}`;
            return axiosPrivate(prevRequest); // إعادة إرسال الطلب الأصلي تلقائياً
          } catch (refreshError) {
            return Promise.reject(refreshError);
          }
        }

        return Promise.reject(error);
      }
    );

    // 3. تنظيف الـ Interceptors عند إلغاء التركيب لمنع تراكمها
    return () => {
      axiosPrivate.interceptors.request.eject(requestIntercept);
      axiosPrivate.interceptors.response.eject(responseIntercept);
    };
  }, [auth, refresh]);

  return axiosPrivate;
};