import { FetchRequestAdapter } from "@microsoft/kiota-http-fetchlibrary";
import { createIdentityWebApi } from "./identityWebApi";
import { OidcBearerAuthProvider } from "./oidcBearerAuthProvider";
import { UserManager, WebStorageStateStore } from "oidc-client-ts";

export const authority = "http://localhost:5105"; // OAuth.Server
export const clientId = "identity-app-ui";

export const userManager = new UserManager({
    authority,
    client_id: clientId,
    redirect_uri: "http://localhost:5173/signin-oidc",
    post_logout_redirect_uri: "http://localhost:5173/signout-callback-oidc",
    response_type: "code",
    scope: "openid profile email roles api_scope",
    userStore: new WebStorageStateStore({ store: window.sessionStorage }),
});

const adapter = new FetchRequestAdapter(
    new OidcBearerAuthProvider(userManager)
);
adapter.baseUrl = "http://localhost:5106"; // Identity.Web.Api

export const apiClient = createIdentityWebApi(adapter);