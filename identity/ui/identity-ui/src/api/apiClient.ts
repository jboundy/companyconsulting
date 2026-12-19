import { FetchRequestAdapter } from "@microsoft/kiota-http-fetchlibrary";
import { createIdentityWebApi } from "./identityWebApi";
import { OidcBearerAuthProvider } from "./oidcBearerAuthProvider";
import { UserManager, WebStorageStateStore } from "oidc-client-ts";
export const authority = "http://localhost:5105";
export const clientId = "web-app";
export const userManager = new UserManager({
    authority,
    client_id: clientId,
    redirect_uri: window.location.origin,
    userStore: new WebStorageStateStore({ store: window.sessionStorage }),
});
const adapter = new FetchRequestAdapter(
    new OidcBearerAuthProvider(userManager)
);
adapter.baseUrl = "http://localhost:5106";

export const apiClient = createIdentityWebApi(adapter);