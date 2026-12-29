import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { userManager } from "../../api/apiClient";

// Share an in-flight promise across StrictMode remounts for the exact same callback URL,
// and delete it immediately on failure so retries don't stay pinned to a dead promise.
const inflightCallbacks = new Map<string, Promise<unknown>>();

type OidcErrorLike = {
    message?: string;
    error?: string;
    error_description?: string;
    stack?: string;
};

function formatOidcError(err: unknown): OidcErrorLike {
    if (err && typeof err === "object") {
        const record = err as Record<string, unknown>;
        return {
            message: typeof record.message === "string" ? record.message : undefined,
            error: typeof record.error === "string" ? record.error : undefined,
            error_description:
                typeof record.error_description === "string"
                    ? record.error_description
                    : undefined,
            stack: typeof record.stack === "string" ? record.stack : undefined,
        };
    }
    return { message: String(err) };
}

function clearCallbackParams() {
    window.history.replaceState({}, document.title, window.location.pathname);
}

export function SigninOidcCallback() {
    const navigate = useNavigate();
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        let active = true;
        const callbackUrl = window.location.href;
        const url = new URL(callbackUrl);
        const hasOidcParams =
            url.searchParams.has("code") ||
            url.searchParams.has("state") ||
            url.searchParams.has("error");

        if (!hasOidcParams) {
            navigate("/", { replace: true });
            return;
        }

        let promise = inflightCallbacks.get(callbackUrl);
        console.log('hopefully is token endpoint: ', callbackUrl);
        if (!promise) {
            promise = userManager
                .signinRedirectCallback(callbackUrl)
                .then((user) => {
                    // Clean ?code=...&state=... before navigating away
                    clearCallbackParams();
                    window.setTimeout(() => {
                        if (inflightCallbacks.get(callbackUrl) === promise) {
                            inflightCallbacks.delete(callbackUrl);
                        }
                    }, 5000);
                    return user;
                })
                .catch((err) => {
                    // Evict failed entries immediately so a new login attempt isn't blocked
                    if (inflightCallbacks.get(callbackUrl) === promise) {
                        inflightCallbacks.delete(callbackUrl);
                    }
                    clearCallbackParams();
                    throw err;
                });

            inflightCallbacks.set(callbackUrl, promise);
        }

        promise
            .then(() => {
                if (!active) return;
                navigate("/", { replace: true });
            })
            .catch((err) => {
                const details = formatOidcError(err);
                console.error("OIDC callback failed:", {
                    callbackPath: url.pathname,
                    hasCode: url.searchParams.has("code"),
                    hasState: url.searchParams.has("state"),
                    ...details,
                });

                if (!active) return;
                setError("Sign-in could not be completed. Please try signing in again.");
            });

        return () => {
            active = false;
        };
    }, [navigate]);

    const handleReturnToSignIn = () => {
        clearCallbackParams();
        navigate("/account/login", { replace: true });
    };

    if (error) {
        return (
            <div>
                <p>{error}</p>
                <button type="button" onClick={handleReturnToSignIn}>
                    Return to sign in
                </button>
            </div>
        );
    }

    return <div>Completing sign-in...</div>;
}