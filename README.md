# Demo .NET authentication with Keycloak

A .NET demo using the Keycloak as the identity provider.

The overview of the authentication flow is as follows:
```mermaid
sequenceDiagram
    autonumber

    App-->>Keycloak: Authenticate
    Keycloak-->>App: Access token
    App->>Api: Api Request (JWT in Authorization header)
    Api-->>Keycloak: OAuth metadata
    Keycloak-->>Api: OAuth metadata Response
    Api->>App: API Response
```

| Service    | URL                           |
|------------|-------------------------------|
| Demo API   | http://localhost:8080/swagger |
| Keycloak   | http://localhost:8081         |

- Keycloak admin credentials: `admin` / `admin`
- Demo user credentials: `user` / `user`



## Keycloak details

* LoginUI: `http://{{KeycloakHost}}/realms/{{Realm_Name}}/account`
  * LoginUI: `http://localhost:8081/realms/demo-realm/account`
* OAuth metadata: `http://{{KeycloakHost}}/realms/{{Realm_Name}}/.well-known/openid-configuration`
  * OAuth metadata: `http://localhost:8081/realms/demo-realm/.well-known/openid-configuration`
* Authorization endpoint: `http://{{KeycloakHost}}/realms/{{Realm_Name}}/protocol/openid-connect/auth`
  * Authorization endpoint: `http://localhost:8081/realms/demo-realm/protocol/openid-connect/auth`


### Useful URLs

- Keycloak Test Authentication App:
  - `https://www.keycloak.org/app`
  - Redirect URI: `https://www.keycloak.org/app/*`
- Postman callback:
  - `https://oauth.pstmn.io/vl/callback`
  - `https://oauth.pstmn.io/v1/vscode-callback` - on VSCode



## Authentication flows

### Authorization Code with PKCE

```mermaid
sequenceDiagram
    autonumber
    actor User

    User->>App: Open Login Page
    App->>App: Generate Code Verifier + Code Challenge
    App->>Keycloak: Authorization code request + Code challenge '/authorize'
    Keycloak->>User: Redirect to login/authorization prompt
    User->>Keycloak: Authenticate + consent
    Keycloak->>App: Authenticate Code
    App->>Keycloak: Authorization code + Code Verifier to /oauth2/token
    Keycloak->>Keycloak: Validate Code Verifier and Challenge
    Keycloak->>App: ID Token and Access Token
    App-->>Api: Api Request (JWT in Authorization header)
    Api-->>App: Api Response
```



## References

- [KeyCloak](https://www.keycloak.org)
- [JWT.io](https://www.jwt.io/)
