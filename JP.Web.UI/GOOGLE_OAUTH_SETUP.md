# One-click Gmail connection for JobPilot

JobPilot uses Google's server-side OAuth 2.0 authorization-code flow. Users click **Continue with Google** once, approve the Gmail readonly permission, and return to JobPilot. JobPilot exchanges the one-time authorization code on the server and protects the access and refresh tokens with ASP.NET Core Data Protection.

## 1. Google Cloud setup

1. Open Google Cloud Console: https://console.cloud.google.com/
2. Select or create the project used by JobPilot.
3. Enable **Gmail API**.
4. Configure the Google Auth Platform OAuth consent screen.
5. For an External app in Testing, add your Gmail account as a test user.
6. Create an OAuth Client ID with application type **Web application**.
7. Add this exact Authorized redirect URI for the local port shown in the current JobPilot UI:

```text
https://localhost:7210/EmailIntegration/GoogleCallback
```

If JobPilot uses a different HTTPS port, use the exact callback URL shown in the browser address bar plus `/EmailIntegration/GoogleCallback`. Redirect URIs must match exactly.

The app requests these scopes:

- `openid`
- `email`
- `https://www.googleapis.com/auth/gmail.readonly`

The authorization request sets `access_type=offline`, `include_granted_scopes=true`, and `prompt=consent select_account` so Google can issue a refresh token for background sync.

## 2. Configure Web UI secrets

From the solution root, initialize User Secrets only if `JP.Web.UI` does not already have a `UserSecretsId`:

```powershell
dotnet user-secrets init --project .\JP.Web.UI\JP.Web.UI.csproj
```

Set the same Google OAuth Web Application credentials created in Google Cloud Console:

```powershell
dotnet user-secrets set "GoogleOAuth:ClientId" "YOUR_CLIENT_ID" --project .\JP.Web.UI\JP.Web.UI.csproj
dotnet user-secrets set "GoogleOAuth:ClientSecret" "YOUR_CLIENT_SECRET" --project .\JP.Web.UI\JP.Web.UI.csproj
dotnet user-secrets set "GoogleOAuth:RedirectUri" "https://localhost:7210/EmailIntegration/GoogleCallback" --project .\JP.Web.UI\JP.Web.UI.csproj
```

Change the redirect URI if the app's HTTPS port is different.

## 3. Configure Web Service refresh secrets

The hosted Gmail worker refreshes expired access tokens without asking the user to sign in again. It must use the same OAuth client ID and secret that were used to create the refresh token.

Initialize Web Service User Secrets only if needed:

```powershell
dotnet user-secrets init --project .\JP.Web.Service\JP.Web.Service.csproj
```

Set the same credentials:

```powershell
dotnet user-secrets set "GoogleOAuth:ClientId" "YOUR_CLIENT_ID" --project .\JP.Web.Service\JP.Web.Service.csproj
dotnet user-secrets set "GoogleOAuth:ClientSecret" "YOUR_CLIENT_SECRET" --project .\JP.Web.Service\JP.Web.Service.csproj
```

Never commit the OAuth client secret, access token, or refresh token to Git.

## 4. Shared token encryption key ring

Both projects must use:
- Data Protection application name: `JobPilot`
- Key ring directory: `JP.Web.UI/App_Data/DataProtection-Keys`

Do not delete this directory after tokens have been stored. The Web UI encrypts credentials and the Web Service decrypts them to call Gmail.

Existing mailboxes connected before this shared key ring was configured may need to be connected again once.

## 5. Connect Gmail

1. Start `JP.Web.Service` and keep it running.
2. Start `JP.Web.UI`.
3. Sign in and open **Mailbox Sync**.
4. Click **Continue with Google**.
5. Choose the Gmail account and approve the requested access.
6. JobPilot verifies the Gmail address, encrypts and saves both tokens, then queues an initial 30-day job-related email scan.

No manual token copying and no Gmail password are used.

## 6. Automatic refresh and synchronization

- Google access tokens are short-lived. The Web Service refreshes them using the stored refresh token when the token is near expiry or Gmail returns 401.
- The Gmail worker checks for due accounts regularly and queues an incremental scan when the last successful sync is at least five minutes old.
- Incremental scans overlap the previous sync window by three minutes to reduce the chance of missing mail at a boundary. Existing provider message IDs prevent duplicate storage.
- The initial scan covers the previous 30 days. Later scans cover only the recent delta.
- The UI refreshes the mailbox status page automatically while a sync is running and periodically while a mailbox is connected.

The worker searches and imports only likely job-related incoming mail; it does not send, delete, or modify Gmail messages. Gmail push notifications via Pub/Sub are not configured in this local implementation; it uses scheduled polling.

## 7. Google OAuth testing-mode limitation

For External OAuth apps whose publishing status is **Testing**, Google issues refresh tokens that expire after seven days when Gmail scopes are requested. For a long-running deployment, complete the applicable Google verification/publishing steps and review Gmail restricted-scope requirements. See Google's current OAuth policies before distributing JobPilot to other users.

## 8. Troubleshooting

- **redirect_uri_mismatch:** Ensure the Authorized redirect URI in Google Cloud Console exactly matches `GoogleOAuth:RedirectUri`.
- **Google OAuth client not configured:** Check Web UI User Secrets for ClientId, ClientSecret and RedirectUri.
- **Token refresh fails:** Check that Web Service User Secrets contain the same ClientId and ClientSecret used during authorization.
- **Refresh token missing:** Revoke JobPilot's prior Google grant in the Google Account security settings, then connect again. Do not use OAuth Playground's token for a different OAuth client.
- **Mailbox token cannot be decrypted:** Ensure both applications share the same Data Protection key ring and application name; reconnect the mailbox if it was encrypted under the old key ring.
- **No automatic sync:** Keep `JP.Web.Service` running. The background worker does not run inside `JP.Web.UI`.
