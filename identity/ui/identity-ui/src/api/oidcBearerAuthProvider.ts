import {
    type AuthenticationProvider,
    type RequestInformation,
} from "@microsoft/kiota-abstractions";
import type { UserManager } from "oidc-client-ts";

export class OidcBearerAuthProvider implements AuthenticationProvider {
    constructor(private readonly manager: UserManager) { }

    public async authenticateRequest(request: RequestInformation): Promise<void> {
        const user = await this.manager.getUser();
        const token = user?.access_token;
        if (token) {
            request.headers.tryAdd("Authorization", `Bearer ${token}`);
        }
    }
}