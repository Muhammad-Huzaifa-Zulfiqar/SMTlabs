# Lab 10 – Part B: Testing the FormForge REST API using Swagger

## Objective
Use Swagger UI (OpenAPI) to test every FormForge endpoint, check the HTTP status codes against the
functional requirements (FR) and use cases (UC), and record the results with screenshots.

## What is Swagger?
Swagger (OpenAPI) describes a REST API in a machine-readable document (`/swagger/v1/swagger.json`).
**Swagger UI** turns that document into a web page where each endpoint can be opened, filled in
and executed with **Try it out → Execute**, showing the request URL, the curl command, the response
body, headers and status code. In ASP.NET Core it is added with the **Swashbuckle.AspNetCore** package:

```csharp
builder.Services.AddSwaggerGen(...);   // generate the OpenAPI document
app.UseSwagger();                      // serve /swagger/v1/swagger.json
app.UseSwaggerUI();                    // serve the UI at /swagger
```
This project also adds: XML comments (summaries and response codes shown in the UI),
a **JWT "Authorize"** button, and a custom operation filter that shows both JSON and
form-encoded bodies for `POST /f/{id}`.

---

## Setup
1. Start SQL Server and run the API (see README). Swagger opens at `https://localhost:7080/swagger`.
2. Endpoints are grouped: **0. Health, 1. Auth, 2. Account & Plan, 3. Forms,
   4. Public Submission (Visitor), 5. Submissions (Owner), 6. Webhooks**.
3. For each test: expand the endpoint → **Try it out** → enter data → **Execute** →
   check **Code** and **Response body** → take a screenshot.

### How to authorize (needed for every 🔒 endpoint)
1. Run TC-02 (register) or TC-04 (login) and copy the value of `token` (without quotes).
2. Click the green **Authorize** button at the top right.
3. Paste the token (do **not** type "Bearer") → **Authorize** → **Close**. Locks now show closed.

> **Rate limit note:** every call to `POST /f/{id}` counts toward the limit of 5 per minute for that form.
> If you get an unexpected **429** in TC-13 to TC-18, wait one minute and repeat.

> Write down your **form id** from TC-08 (for example `a1b2c3d4e5f6`). It is used as `{id}` / `{formId}` below.

---

## Test cases

| TC | Endpoint | Input | Expected result | Req. | Actual | Pass/Fail |
|---|---|---|---|---|---|---|
| TC-01 | GET `/health` | – | **200** `{"status":"healthy"}` | NFR-3 | | |
| TC-02 | POST `/api/auth/register` | `{"email":"owner@formforge.dev","password":"Passw0rd!"}` | **201**, body has `token`, `plan: "Free"` | FR-9, UC-02 | | |
| TC-03 | POST `/api/auth/register` | same email again | **409** "already exists" | FR-9 | | |
| TC-04 | POST `/api/auth/login` | correct email + password | **200** + `token` | FR-9 | | |
| TC-05 | POST `/api/auth/login` | password `wrong123` | **401** "Invalid email or password" | UC-02 alt. | | |
| TC-06 | GET `/api/forms` | **before** Authorize | **401 Unauthorized** | UC-02 alt. | | |
| TC-07 | POST `/api/forms` | `{"name":"   "}` | **400** "Form name is required." | UC-03 alt. | | |
| TC-08 | POST `/api/forms` | `{"name":"Contact Form"}` | **201**, `id` (12 chars) and `endpointUrl` …`/f/{id}` | FR-10, UC-03 | | |
| TC-09 | GET `/api/forms` | – | **200**, list contains "Contact Form" | FR-12 | | |
| TC-10 | PUT `/api/forms/{id}` | `{"name":"Contact Us"}` | **200**, name changed | FR-10 | | |
| TC-11 | PUT `/api/forms/{id}/settings` | `{"notificationEmail":"not-an-email","allowedDomain":null,"recaptchaEnabled":false}` | **400** validation error | UC-04 alt. | | |
| TC-12 | PUT `/api/forms/{id}/settings` | `{"notificationEmail":"owner@formforge.dev","allowedDomain":null,"recaptchaEnabled":false}` | **200**, settings saved | FR-11, UC-04 | | |
| TC-13 | POST `/f/{id}` (JSON) | `{"name":"Ali Khan","email":"ali@example.com","message":"Hello","_gotcha":""}` | **200** `{"ok":true}`; console shows `[EMAIL] To: owner@formforge.dev` | FR-1, FR-7, FR-16 | | |
| TC-14 | POST `/f/{id}` (choose **application/x-www-form-urlencoded** in the body drop-down) | name=Sara, email=sara@example.com, message=Hi, leave `_gotcha` empty | **200** `{"ok":true}` | FR-1 | | |
| TC-15 | POST `/f/doesnotexist` | any valid JSON | **404** "Form not found." | FR-2 | | |
| TC-16 | POST `/f/{id}` | `{"name":"Bot","_gotcha":"i-am-a-bot"}` | **200** `{"ok":true}` (bot not told) – row stored with `isSpam: true` | FR-3 | | |
| TC-17 | POST `/f/{id}` | body `null` | **400** (fixed known issue – was 500) | Known issue 2 | | |
| TC-18 | POST `/f/{id}` | body `[1,2,3]` | **400** | Known issue 2 | | |
| TC-19 | GET `/api/forms/{formId}/submissions` | – | **200**, newest first, spam row has `isSpam: true` | FR-12, UC-05 | | |
| TC-20 | GET `/api/forms/{formId}/submissions/export` | – | **200**, `text/csv`; click **Download file**; columns: id, submitted_at, is_spam, email, message, name | FR-13, UC-06 | | |
| TC-21 | POST `/api/forms/{formId}/webhooks` | `{"url":"ftp://bad"}` | **400** invalid URL | UC-07 alt. | | |
| TC-22 | POST `/api/forms/{formId}/webhooks` | `{"url":"https://webhook.site/<your-id>"}` (get a free URL at webhook.site) | **201** webhook created | FR-14, UC-07 | | |
| TC-23 | POST `/f/{id}` then GET `/api/forms/{formId}/webhooks/logs` | normal JSON submission | log row with `statusCode: 200`, `success: true`; data visible on webhook.site | FR-15 | | |
| TC-24 | POST `/api/forms/{formId}/webhooks` → POST `/f/{id}` → GET logs | `{"url":"https://localhost:1/nothing"}` | submission still **200**; log has `success: false` + error | NFR-11, UC-07 alt. | | |
| TC-25 | POST `/f/{id}` **6 times within one minute** (use a new form or wait 1 min after earlier tests) | valid JSON | requests 1–5 → **200**, request 6 → **429** | FR-4, NFR-9 | | |
| TC-26 | PUT settings `allowedDomain: "example.com"`, then POST `/f/{id}` from Swagger | valid JSON | **403** – Swagger page origin is localhost, not example.com | FR-11 | | |
| TC-27 | PUT settings `recaptchaEnabled: true`, `allowedDomain: null`, then POST `/f/{id}` without `g-recaptcha-response` | `{"name":"Test"}` | **400** "reCAPTCHA verification failed." | FR-5 | | |
| TC-28 | Same form, POST `/f/{id}` with token | `{"name":"Test","g-recaptcha-response":"any-test-token"}` | **200** (Google test secret key accepts any token; needs internet) | FR-5 | | |
| TC-29 | Register a **second** user, Authorize with its token, GET `/api/forms/{id}` using the first user's form id | – | **404** – owners only see their own forms | FR-12, NFR-6 | | |
| TC-30 | GET `/api/account/me` | – | **200**, `plan: "Free"`, `monthlyQuota: 50`, `usedThisMonth` | NFR-12 | | |
| TC-31 | POST `/api/account/upgrade` | – | **200**, `plan: "Paid"`, `monthlyQuota: 1000` | FR-17, UC-09 | | |
| TC-32 | DELETE `/api/forms/{id}` then GET `/api/forms/{id}` | – | **204**, then **404**; its submissions & webhooks are gone (check SSMS) | FR-10, UC-03 | | |

### Optional tests
* **Quota (FR-6, 402):** in SSMS run `UPDATE Users SET MonthlyQuota = 1 WHERE Email='owner@formforge.dev'`,
  then submit twice (wait for the rate limit) → second non-spam submission returns **402**.
* **Open-redirect fix (FR-8):** set `allowedDomain` to `example.com` and call `/f/{id}` with **curl**
  (no Origin header): `_redirect=https://evil.com` → **200** (ignored); `_redirect=https://example.com/thanks` → **302**.
* **1 MB limit (NFR-13):** send a body larger than 1 MB with Postman or curl → **413**.

---

## Verify in SQL Server (SSMS)
```sql
USE FormForgeDb;
SELECT Id, Email, [Plan], MonthlyQuota FROM Users;          -- PasswordHash is a hash, not the password (NFR-8)
SELECT Id, OwnerId, Name, NotificationEmail, AllowedDomain, RecaptchaEnabled FROM Forms;
SELECT Id, FormId, IsSpam, IpHash, DataJson, CreatedAt FROM Submissions ORDER BY CreatedAt DESC;  -- no raw IP (NFR-10)
SELECT * FROM WebhookLogs ORDER BY CreatedAt DESC;
```

## Screenshots to include in the lab report
1. Swagger UI home page showing all endpoint groups.
2. Authorize dialog with the JWT token.
3. One screenshot per test case showing the request and the response code/body.
4. SSMS showing the tables and stored rows (spam flag and hashed IP visible).
5. Downloaded CSV opened in Excel.

## Conclusion (sample)
A RESTful API for FormForge was built with ASP.NET Core 8 and MS SQL Server using Entity Framework Core.
It covers user registration and JWT sign-in, form management, public form submission with honeypot
spam filtering, rate limiting, reCAPTCHA, monthly quotas, CSV export and webhooks. All endpoints were
documented with Swagger/OpenAPI and tested in Swagger UI; the observed status codes matched the
expected results in the requirements and use cases, and the four known issues from the specification
were confirmed as fixed.
