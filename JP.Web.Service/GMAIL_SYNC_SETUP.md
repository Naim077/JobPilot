# JobPilot Gmail selective mailbox sync

The Gmail worker runs inside `JP.Web.Service`. It processes queued import jobs and schedules incremental scans automatically.

## Selective email import

The worker uses two filters:

1. Gmail search restricts candidate messages to job/application/recruiter/interview/assessment/offer phrases in the date range.
2. A second relevance classifier checks the subject and text body before saving a message.

Imported records contain sender, recipients, subject, received time, classification, and a snippet up to 300 characters. The full message body and attachments are not persisted.

The worker:
- imports inbound messages only; excludes sent messages;
- excludes Spam and Trash;
- rejects common newsletters and digests unless direct application/interview signals are present;
- verifies each message's actual timestamp against the requested UTC range;
- relies on the existing provider-message-ID unique index to prevent duplicate rows;
- processes up to 500 search candidates per import job;
- currently supports Google Gmail accounts only.

No keyword filter is perfect. Check the review queue for false positives and missed messages.

## OAuth and initial connection

Configure the one-click Google OAuth flow by following [JP.Web.UI/GOOGLE_OAUTH_SETUP.md](../JP.Web.UI/GOOGLE_OAUTH_SETUP.md).

Users now connect through **Mailbox Sync → Continue with Google**. No manual access-token or refresh-token copy/paste is required.

The authorization requests:

```text
openid
email
https://www.googleapis.com/auth/gmail.readonly
```

The flow requests offline access, validates OAuth state, exchanges the one-time code on the server, verifies the Gmail profile, and encrypts both access and refresh tokens using the shared Data Protection key ring.

## Automatic refresh and sync schedule

- The initial 30-day job-related scan is queued immediately after Google authorization.
- The Web Service worker checks for due accounts every minute.
- A new incremental scan is queued after the account has been at least five minutes since its last successful sync.
- Incremental scans overlap the previous sync window by three minutes to avoid missing messages at the time boundary.
- The unique provider message ID index prevents duplicate stored messages.
- Expired access tokens are refreshed using the stored refresh token and the Google OAuth client credentials.
- Recent failures are backed off for 15 minutes to avoid repeatedly queuing a broken mailbox.

The sync is scheduled polling, not Gmail Pub/Sub push notifications. Gmail push can be added later if the product needs near-real-time notifications and Cloud Pub/Sub infrastructure.

## Shared Data Protection key ring

The UI protects OAuth credentials and the Web Service decrypts them. Both projects must use:
- application name: `JobPilot`;
- key ring: `JP.Web.UI/App_Data/DataProtection-Keys`.

The folder is ignored by Git. Keep it private, back it up securely, and do not delete it while encrypted mailbox credentials are stored. Reconnect accounts that were encrypted using the old default key ring.

## Run both applications

Terminal 1 — Web Service (runs the worker):

```powershell
dotnet run --project JP.Web.Service
```

Terminal 2 — Web UI:

```powershell
dotnet run --project JP.Web.UI
```

Both applications must use the same database and shared Data Protection key ring. The worker is hosted in Web Service; running only Web UI will not process import jobs.

## Verify

1. Connect Gmail using **Continue with Google**.
2. Confirm that an initial 30-day job appears in Recent Mailbox Imports.
3. Keep Web Service running.
4. Confirm the job reaches Done and that the FoundCount reflects job-related messages only.
5. Leave the account connected. New job-related messages are checked automatically every five minutes after a successful sync.

The existing ImportJob table already contains status, progress, found_count, error and finished_at, so this feature does not require a database migration.

## Troubleshooting

- **OAuth redirect mismatch:** Register the exact callback URL `https://localhost:7210/EmailIntegration/GoogleCallback` in Google Cloud Console, or configure the exact actual port in `GoogleOAuth:RedirectUri`.
- **Job remains Queued:** Keep `JP.Web.Service` running and ensure it uses the same database as Web UI.
- **Reauthorization required:** Confirm Web Service User Secrets contain the same OAuth ClientId and ClientSecret used when the refresh token was issued.
- **Data Protection error:** Ensure the applications share the same Data Protection application name and key-ring path. Reconnect a mailbox that was stored using the old key ring.
- **No messages found:** Verify the date range and Gmail readonly permission. The worker intentionally does not ingest unrelated mail and may reject newsletters or messages without recognizable job context.
- **OAuth Testing status:** External apps in Testing may receive refresh tokens that expire after seven days for Gmail scopes. See the Google OAuth setup guide before relying on unattended sync long term.
