import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { userManager } from "../../api/apiClient";

// Keyed by the callback URL so StrictMode remounts share the same in-flight promise,
// while a genuinely new OIDC redirect with a new code/state still runs.
const inflightCallbacks = new Map<string, Promise<unknown>>();

export function SigninOidcCallback() {
    const navigate = useNavigate();
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let active = true;
        const callbackUrl = window.location.href;

        let promise = inflightCallbacks.get(callbackUrl);
        if (!promise) {
            promise = userManager.signinRedirectCallback(callbackUrl).finally(() => {
                // Keep briefly in case a duplicate mount checks immediately after resolution
                window.setTimeout(() => {
                    if (inflightCallbacks.get(callbackUrl) === promise) {
                        inflightCallbacks.delete(callbackUrl);
                    }
                }, 5000);
            });
            inflightCallbacks.set(callbackUrl, promise);
        }

        promise
            .then(() => {
                if (!active) return;
                navigate("/", { replace: true });
            })
            .catch((err) => {
                console.error("OIDC callback failed:", err);
                // Remove ?code=...&state=... so a refresh doesn't keep replaying a dead code
                window.history.replaceState({}, document.title, window.location.pathname);
                if (!active) return;
                setError("Sign-in could not be completed. Please try signing in again.");
            });

        return () => {
            active = false;
        };
    }, [navigate]);

    if (error) {
        return (
            <div>
                <p>{error}</p>
                <button type="button" onClick={() => navigate("/login", { replace: true })}>
                    Return to sign in
                </button>
            </div>
        );
    }

    return <div>Completing sign-in...</div>;
}