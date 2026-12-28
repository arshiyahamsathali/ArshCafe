# Restaurant Management: Real-World Q&A (viva notes)

Questions that come up while building and explaining the project, with short answers and a Swiggy example.

---

## Q1. Was `staff / Staff@123` already in the C# code?

**Yes.** It is in `UserSeeder.cs`, which creates two demo users when the API starts:

| Username | Password | Role |
|---|---|---|
| admin | Admin@123 | Admin |
| staff | Staff@123 | Staff |

The code only does this in **Development**, and only if the Users table is empty. It is meant for learning. A real company would never put passwords in code.

---

## Q2. How does a new staff member log in, and how is the role assigned?

The login page only asks for a username and password. **The role is not typed by the user.** The role is stored in the database, in the `Role` column of the Users table, and the server reads it at login.

How roles get assigned in this project:

- **Customers:** The Register page always creates a Customer. The server sets the role in the code (`Role = UserRoles.Customer`). Nobody can pick their own role on the form, so no one can register themselves as Admin.
- **Admin and Staff:** Only the two demo users above exist. There is no screen or API to create new staff.

**Swiggy example:**

- Anyone can sign up as a customer in the app.
- A delivery partner or a restaurant partner is not created by signing up. The company creates and approves those accounts.

**A real system would have this:** An Admin-only endpoint, like `POST /api/users` with `[Authorize(Roles = "Admin")]`, to create a staff account. This is a good "future improvement" to mention in the viva.

---

## Q3. What are the roles of the refresh token and the JWT?

**JWT (the access token), the wristband:**

- It is a signed text that says who you are and what role you have. It carries your user id, name, role and customerId.
- On every request, the API reads it and decides: "may this person do this?" That is how `[Authorize(Roles = "Admin")]` works.
- It is short-lived (60 minutes), so a stolen one stops working soon.

**Refresh token, the long-term ticket:**

- It has no role information. It is just a secret that proves "this user logged in recently".
- Its only job is to get a new JWT when the old one expires, so the user does not have to log in again.
- It lasts longer (7 days), but it is stored in the database (as a hash), so the server can cancel it. A JWT cannot be cancelled.

**Swiggy example:**

- JWT: the entry pass that shows your name and access level. It expires quickly.
- Refresh token: the receipt that lets you get a new pass without queueing again.

**Interview line:** "The JWT carries the user's identity and role and is checked on every request. It is short-lived. The refresh token carries no permissions. It only lets the client get a new JWT, and it is stored hashed in the database so it can be revoked."

---

## Q4. How exactly do migrations work in the project?

**Purpose:** the C# classes and the database tables must match. A migration is a **change note** that moves the database from the old shape to the new shape without losing data.

**Swiggy example:** Swiggy adds "Save for later". The team does not delete the live database. They run a small change note that adds one table.

What is in the `Migrations` folder:

- `..._InitialCreate`: the first tables.
- `..._AddCustomersAndOrders`: customers and orders.
- `..._AddRefreshTokens`: the refresh token table.
- Each note has `Up` (apply the change) and `Down` (undo it).
- `RestaurantDbContextModelSnapshot` is a photo of how the model looked after the last migration.

The two commands:

1. `Add-Migration Name`: EF compares the classes to the snapshot and writes a note with the **difference**.
2. `Update-Database`: runs the notes that have not run yet and records each one in the `__EFMigrationsHistory` table, so a note never runs twice.

Common error: `Invalid object name 'RefreshTokens'` means the note was written but not applied yet. Run `Update-Database`.

**Interview line:** "Migrations are versioned database changes generated from my model. Add-Migration writes the change and Update-Database applies it, and EF tracks what has been applied."

---

## Q5. What is the backend workflow, in small details?

**At startup (`Program.cs`):**

- **Stage 1, register services:** controllers, Serilog, API versioning, Swagger, JWT, CORS, the database connection, and each interface paired with its class.
- **Stage 2, build the pipeline** (the order matters):

```
Request
 -> RequestTimingMiddleware   (measures how long it takes)
 -> ExceptionHandler          (catches crashes, returns a clean error)
 -> HTTPS redirect
 -> CORS                      (is this website allowed?)
 -> Authentication            (is the token real?)
 -> Authorization             (is the role allowed?)
 -> Controller
```

**For one request, for example `GET /api/v2/menuitems?page=2`:**

1. **Routing** finds the controller method from the URL and the verb.
2. **Model binding** turns query-string or JSON values into C# values.
3. **Validation:** `[ApiController]` rejects bad input with 400 automatically.
4. The **controller** calls the **service**.
5. The service applies the **business rules**.
6. The **repository** or DbContext turns C# into **SQL** and sends it to SQL Server.
7. Rows come back as objects and become **DTOs**.
8. The response is sent as **JSON** with a **status code**.
9. If anything crashes, `GlobalExceptionHandler` returns a clean error (ProblemDetails).
10. **Serilog** writes what happened to the console and the daily log file.

---

## Q6. What are the HTTP verbs?

| Verb | Meaning | Swiggy example | In this project |
|---|---|---|---|
| **GET** | read | view the menu | list menu items |
| **POST** | create | place an order | `POST /api/my-orders` |
| **PUT** | replace the whole thing | edit all fields of a dish | menu item update (with RowVersion) |
| **PATCH** | change a few fields | change only the price | `PatchMenuItemDto` |
| **DELETE** | remove | remove a dish | delete menu item (Admin only) |

**Status codes:** 200 OK, 201 Created, 204 No Content, 400 bad input, 401 not logged in, 403 not allowed, 404 not found, 409 conflict.

---

## Q7. Why do we use a View when we have a table?

- A **table** is where data is **stored** in the database. Customers never see it.
- A **View** (Razor `.cshtml`) is the **screen**: an HTML template that turns data into a page.

**Swiggy example:** the table is the kitchen's stock register. The View is the menu card shown to customers. Same dishes, but one is for storage and one is for people.

In MVC the flow is: the **Controller** gets the data (the model) and passes it to the **View**, which draws the HTML.

(This project has no SQL views. A SQL view is a different thing: a saved query that looks like a table.)

---

## Q8. What is the running URL in Angular?

- `ng serve` starts a small **development web server** at `http://localhost:4200`. It serves the Angular files (HTML, JS, CSS) to the browser.
- The **API** is at a different address: `https://localhost:7276`.
- A different port counts as a different **origin**, so the browser would block the calls because of CORS rules.
- `proxy.conf.json` fixes this in development. The browser asks `4200/api/...` and Angular's server forwards it to `7276`.
- `-o` just means "open the browser for me".

---

## Q9. API request vs MVC: what is the difference?

| | **MVC (`RestaurantManagement.Web`)** | **API + Angular** |
|---|---|---|
| Server sends | finished **HTML pages** | only **JSON data** |
| Who draws the screen | the **server** (Razor views) | the **browser** (Angular) |
| Controller returns | `View(...)` | `Ok(...)`, `Created(...)` |
| Data source here | in-memory `MenuStore` | SQL Server through EF Core |

**Swiggy example:**

- **MVC** is like getting a printed menu already laid out.
- **API + Angular** is like getting a list of dishes, and the app draws the menu on your phone.

**Why APIs are used in real apps:** one API can serve a website, an Android app and an iPhone app, because it only sends data.

**Interview line:** "MVC renders HTML on the server. A REST API returns JSON, and a client such as Angular renders the UI. I built both, so I can compare them."

---

## Network basics for this project

### N1. What is HTTP vs HTTPS?

- **HTTP** sends data as plain text. Anyone on the network between you and the server could read it.
- **HTTPS** is HTTP plus encryption (the "S" is for secure). Only the browser and the server can read the data.
- **Why it matters here:** passwords and the JWT travel between Angular and the API. HTTPS keeps them private. The Angular proxy points at the https address.
- In `launchSettings.json`, the `http` profile listens on port 5273 only. The `https` profile listens on 7276 (secure) and 5273.
- **Swiggy example:** your card details and login must never travel as readable text.

### N2. What is a port?

- The **address** (`localhost`) says which computer. The **port** says which program on that computer.
- **Swiggy example:** the building address is the computer, and the port is the flat number.
- Ports used in this project:

| Port | What runs there |
|---|---|
| 4200 | Angular (`ng serve`) |
| 7276 | the API over HTTPS |
| 5273 | the API over HTTP |
| 7188 / 5262 | the MVC web site (HTTPS / HTTP) |
| 1433 (default) | SQL Server |

- `localhost` means "this same computer". Nobody else can reach it, so it is only for development.

### N3. What is an origin, and what is CORS?

- An **origin** is protocol + host + port. `http://localhost:4200` and `https://localhost:7276` are different origins.
- Browsers block a page from calling a different origin unless that server allows it. This is **CORS**.
- The API allows `localhost:4200` and `localhost:4300` in `appsettings.json` (`Cors:AllowedOrigins`).
- In development, the **proxy** avoids the problem. In production, the CORS list must contain the real front-end address.

### N4. What happens on the network when the app calls the API?

```
Browser (Angular)
   |  1. HTTPS connection to localhost:7276 (encrypted)
   |  2. Request: verb + URL + headers (Authorization: Bearer <JWT>) + body (JSON)
   v
API (Kestrel web server)
   |  3. Pipeline, controller, service, database
   v
Response: status code + headers + body (JSON)
   |
   v
Angular shows the result
```

- **Kestrel** is the web server built into ASP.NET Core. It listens on the ports.
- **Headers** carry extra information, such as the token or the content type.
- A browser can send a **preflight** (an `OPTIONS` request) first, to ask whether CORS allows the real call.

### N5. What is a trigger?

(I am reading "tigger" as a **database trigger**. Tell me if you meant something else.)

- A **trigger** is code stored **inside the database** that runs automatically when a row is inserted, updated or deleted.
- **Swiggy example:** when an order's status changes to Delivered, a trigger could automatically write a row in an audit table.
- **This project has no triggers.** The same rules live in C# instead:
  - the status rules and the transaction are in `OrderService`,
  - the edit-conflict check uses `RowVersion`.
- **Why many teams prefer code over triggers:** the rules are easier to test and to see, because trigger logic is hidden in the database.

**Interview line:** "I kept the business rules in the service layer instead of database triggers, so they are visible, unit-testable and version-controlled."

---

## Q10. How did you implement refresh tokens, and why?

**Problem:** the JWT expires after 60 minutes and the user would have to log in again. A long-lived JWT is risky, because the server cannot cancel it.

**Solution:** a short-lived JWT plus a long-lived refresh token.

- **Login** returns the JWT and a refresh token (64 random bytes, 7 days).
- The database stores only a **SHA-256 hash** of the refresh token (table `RefreshTokens`), never the token itself.
- **`POST /api/auth/refresh`** checks the token is found, not used and not expired. It marks it as used, then returns a new JWT and a **new** refresh token (**rotation**).
- **`POST /api/auth/logout`** cancels the refresh token.
- **Angular:** the error interceptor catches a 401, calls refresh, and repeats the failed request. Only if the refresh fails does it log the user out.

**Swiggy example:** your short entry pass expires, so the app quietly swaps your receipt for a new pass. You never see a login screen.

**How I tested it:** in Swagger, the first refresh returned 200 and reusing the old token returned 401. In the browser, I broke the `token` value in session storage on purpose, and the Orders page still opened.

**Interview line:** "I used a short-lived access token and a rotating refresh token that is stored hashed in the database, so it can be revoked. The Angular interceptor refreshes on a 401 and retries the request."

**Known limitation to mention:** if several requests fail at the same moment, each tries to refresh with the same token, and only the first succeeds. A production app would queue them so only one refresh happens.
