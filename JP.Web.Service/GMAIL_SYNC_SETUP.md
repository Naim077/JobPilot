# JobPilot Gmail selective mailbox sync

The Gmail worker runs inside `JP.Web.Service`. It processes queued `ImportJob` records and imports only likely job-application correspondence.

## What is imported

The worker uses two filters:

1. Gmail `users.messages.list` query restricted to job, application, recruiter, interview, assessment, offer and related phrases within the selected date range.
2. A second relevance classifier checks each candidate's subject and text body before saving it.

Messages that pass the filter are stored with sender, recipients, subject, a snippet (up to 300 characters), received timestamp and classification. Full message bodies and attachments are not stored.

The worker:
- imports inbound messages only (sent messages are excluded);
- does not include Spam or Trash;
- excludes common newsletters and digest emails unless they contain direct application/interview evidence;
- checks the exact UTC date range after Gmail returns candidate messages;
- avoids duplicate messages using the existing provider message ID uniqueness rule;
- processes up to 500 candidates per import job;
- currently supports Google Gmail accounts only.

Job-related messages include application acknowledgements and updates, recruiter communication, interviews, assessments, job offers, rejections, shortlist notifications and job alerts. The classifier is deliberately conservative, but no keyword filter can be perfect; check the review queue for false positives or missed messages.

## Required OAuth scope

Connect Gmail with:

```text
https://www.googleapis.com/auth/gmail.readonly
```

Do not use your Gmail password. Use an OAuth access token and, for ongoing unattended imports, a refresh token.

## Configure Google OAuth refresh credentials

Create OAuth credentials in Google Cloud Console for the same OAuth client that issued the refresh token. Enable the Gmail API and configure the OAuth consent screen.

The client ID and secret are required only when the access token needs refreshing.

From the solution root, initialize user secrets for Web Service if it does not already have a UserSecretsId:

```powershell
dotnet user-secrets init --project JP.Web.Service
dotnet user-secrets set "GoogleOAuth:ClientId" "YOUR_GOOGLE_OAUTH_CLIENT_ID" --project JP.Web.Service
dotnet user-secrets set "GoogleOAuth:ClientSecret" "YOUR_GOOGLE_OAUTH_CLIENT_SECRET" --project JP.Web.Service
```

The refresh token must have been issued to that OAuth client and with offline access. If the refresh token was issued by OAuth Playground's built-in client, configure the matching client credentials or re-authorize with your own client.

## Shared Data Protection key ring

The Web UI protects mailbox tokens and the Web Service worker unprotects them. Both projects now use:
- Data Protection application name: `JobPilot`
- shared key-ring path: `JP.Web.UI/App_Data/DataProtection-Keys`

That directory is ignored by Git and must be kept private and backed up securely. Do not delete it while encrypted account tokens depend on it.

Because the previous UI used its default Data Protection configuration, existing mailbox tokens may not decrypt with the new shared key ring. After deploying this change, reconnect the mailbox once through the UI to store tokens using the shared key ring.

For multiple machines or production deployments, configure the same protected/shared key ring and application name on every UI and Web Service instance. Use a secure shared location and protect the key ring at rest.

## Run both applications

Terminal 1 — Web Service (runs the worker):

```powershell
dotnet run --project JP.Web.Service
```

Terminal 2 — Web UI:

```powershell
dotnet run --project JP.Web.UI
```

The UI alone does not run the Gmail worker. The Web Service polls for queued import jobs every five seconds.

## Use it

1. Sign in to JobPilot.
2. Open **Mailbox Sync**.
3. Reconnect Google with a valid Gmail readonly access token and refresh token. Enter the access token lifetime in seconds (Google commonly returns 3600).
4. Click **Import 30d**.
5. Refresh the Mailbox Sync page to see Queued, Running, Done or Failed status and the number of job-related messages imported.

The existing ImportJob table already has status, progress, found_count, error and finished_at fields; this worker does not require a database migration.

## Troubleshooting

- **Job remains Queued:** Make sure `JP.Web.Service` is running and connected to the same database.
- **Job fails with reauthorization:** Reconnect Gmail with `gmail.readonly` and offline access, include a refresh token, and ensure the Web Service has matching OAuth client credentials.
- **Shared key ring decryption error:** Ensure UI and Service use the same `DataProtection:ApplicationName` and `DataProtection:KeyRingPath`. Reconnect the mailbox after the shared key ring is set up.
- **No emails imported:** The worker only imports messages matching the Gmail query and the second-stage classifier. Confirm that messages fall within the selected date range and relate to an application, recruiter, interview, assessment, offer or job alert.
- **Permission denied:** Re-authorize with the Gmail readonly scope. The `gmail.metadata` scope is insufficient because the worker reads message bodies to filter job-related content.
