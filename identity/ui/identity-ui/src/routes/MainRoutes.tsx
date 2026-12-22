import { useRoutes } from 'react-router-dom';
import MainLayout from '../components/layout/MainLayout';
import { AccountRoutes } from './AccountRoutes';
import { SigninOidcCallback } from '../components/auth/SigninOIDCCallback';

export default function MainRoutes() {
  return useRoutes([
    {
      element: <MainLayout />,
      children: [...AccountRoutes],
    },
    {
      path: '/signin-oidc',
      element: <SigninOidcCallback />,
    },
  ]);
}
