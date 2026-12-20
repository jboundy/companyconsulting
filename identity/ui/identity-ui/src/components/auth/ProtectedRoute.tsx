import { type ReactNode, useEffect } from "react";
import { useAuth } from "react-oidc-context";

interface ProtectedRouteProps {
    children: ReactNode;
}

export function ProtectedRoute({ children }: ProtectedRouteProps) {
    const auth = useAuth();

    useEffect(() => {
        if (!auth.isLoading && !auth.isAuthenticated && !auth.activeNavigator) {
            void auth.signinRedirect({
                state: { returnTo: window.location.pathname + window.location.search },
            });
        }
    }, [auth.isLoading, auth.isAuthenticated, auth.activeNavigator, auth]);

    if (auth.isLoading || auth.activeNavigator) {
        return <div>Signing you in...</div>;
    }

    if (auth.error) {
        return <div>Authentication error: {auth.error.message}</div>;
    }

    if (!auth.isAuthenticated) {
        return null;
    }

    return <>{children}</>;
}