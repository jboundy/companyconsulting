/* eslint-disable react-refresh/only-export-components */

import type { RouteObject } from 'react-router-dom';
import { lazy } from 'react';
import { ProtectedRoute } from '../components/auth/ProtectedRoute';
const Login = lazy(() => import('../features/account/login/pages/Login'));
const CreateAccount = lazy(() => import('../features/account/create/pages/CreateAccount'));

export const AccountRoutes: RouteObject[] = [
  {
    path: 'account',
    children: [
      {
        path: 'login',
        element: <Login />,
      },
      {
        path: 'createAccount',
        element: <ProtectedRoute><CreateAccount /></ProtectedRoute>
      }
    ],
  },
];
