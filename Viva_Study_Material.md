# Restaurant Management – Viva Study Material

Dec 17, 2026 · @SAJTECH

## How to use this guide

This guide covers 84 viva concepts across the three apps in the Restaurant Management solution, each tied to the real code. Every concept has four parts:

- **Definition:** the textbook line to say first.
- **Simple:** the idea in plain words, often with an everyday comparison.
- **In my project:** the file and the code that show it, so you can open it during the viva.
- **Interview:** a likely question and a short answer.

| App | Type | Talks to | Main folder |
| --- | --- | --- | --- |
| RestaurantManagement.Api | ASP.NET Core Web API (.NET 10) | SQL Server through EF Core | Controllers, Services, Repositories, Data |
| RestaurantManagement.Web | ASP.NET Core MVC with Razor views | An in-memory list (MenuStore), no database | Controllers, Views, Services |
| restaurant-ui | Angular 21 single-page app | The API on port 7276, through a dev proxy | src/app |

The request path for the Angular app is: browser (restaurant-ui) → JWT in the Authorization header → API controller → service → repository → EF Core → SQL Server.

Logins seeded by UserSeeder: **admin / Admin@123** (Admin) and **staff / Staff@123** (Staff). Customers create their own accounts on the sign-up page.

## Part 1: RestaurantManagement.Api (40 concepts)

The API is the back end: it owns the database, checks who the caller is, and enforces every business rule.

### A. Structure and design

#### 1. Layered architecture (Controller → Service → Repository)

- **Definition:** Code is split into layers, and each layer talks only to the one below it.
- **Simple:** In a restaurant, the waiter takes the order, the chef decides how to cook it, and the storekeeper fetches ingredients. Nobody does another’s job.
- **In my project:** `OrdersController` receives the HTTP request. `OrderService` checks the rules (at least one item, items available, valid status change). `OrderRepository` runs the EF Core queries.
- **Interview:** *Why not put everything in the controller?* Each layer can change and be tested alone. The rules live in one place, so `OrdersController` and `MyOrdersController` both reuse `OrderService.PlaceOrderAsync`.

#### 2. REST API

- **Definition:** REST is a style where everything is a resource with a URL, and HTTP verbs (GET, POST, PUT, PATCH, DELETE) act on it.
- **Simple:** URLs are nouns (`/api/orders`), verbs say the action. The server keeps no session: each request carries everything, including the token.
- **In my project:** `GET /api/menuitems`, `POST /api/orders`, `PATCH /api/orders/5/status`, `DELETE /api/customers/3`.
- **Interview:** *What does stateless mean?* The server does not remember the caller between requests. The JWT is sent every time.

#### 3. HTTP status codes

- **Definition:** A three-digit number in every response that tells the client what happened.
- **Simple:** 2xx means it worked, 4xx means the caller did something wrong, 5xx means the server failed.
- **In my project:**

| Code | Meaning | Where it comes from |
| --- | --- | --- |
| 200 OK | Success with data | `Ok(...)` in GET and PATCH |
| 201 Created | New resource made | `CreatedAtAction(...)` after POST |
| 204 No Content | Success, nothing to return | `NoContent()` after PUT and DELETE |
| 400 Bad Request | Invalid input | `[ApiController]` validation, `ServiceError.Invalid` |
| 401 Unauthorized | No valid token | JWT middleware |
| 403 Forbidden | Logged in, wrong role | `[Authorize(Roles = ...)]`, `Forbid()` |
| 404 Not Found | Id does not exist | `NotFound()` |
| 409 Conflict | Clashes with current data | Duplicate phone, bad status change, RowVersion mismatch |
| 500 Server Error | Unexpected crash | `GlobalExceptionHandler` |

- **Interview:** *401 vs 403?* 401 means “I don’t know who you are”. 403 means “I know who you are, but you may not do this”.

#### 4. Controllers and \[ApiController\]

- **Definition:** A controller is a class whose public methods (actions) handle HTTP requests. `[ApiController]` switches on API behaviours.
- **Simple:** It’s the reception desk: it receives the request, calls the right service, and picks the response.
- **In my project:** `MenuItemsController : ControllerBase` with `[ApiController]` and `[Route("api/menuitems")]`. Because of `[ApiController]`, an invalid DTO returns 400 automatically and the body binds without `[FromBody]`.
- **Interview:** *Why `ControllerBase` and not `Controller`?* `Controller` adds view support for MVC. An API returns JSON, so it doesn’t need views.

#### 5. PUT vs PATCH

- **Definition:** PUT replaces the whole resource. PATCH changes only the fields sent.
- **Simple:** PUT is repainting the whole wall. PATCH is touching up one spot.
- **In my project:** `PUT /api/menuitems/{id}` uses `UpdateMenuItemDto`, needs every field plus `RowVersion`, and returns 204. `PATCH` uses `PatchMenuItemDto` where every field is nullable, so only non-null fields change, and returns 200 with the item.
- **Interview:** *Is PUT idempotent?* Yes: sending the same PUT twice leaves the same result.

#### 6. DTOs (Data Transfer Objects)

- **Definition:** Simple classes that define exactly what goes in and out of the API, separate from the database entities.
- **Simple:** The entity is the kitchen’s full recipe. The DTO is the menu card the customer sees.
- **In my project:** `CreateMenuItemDto` (input), `MenuItemDto` (output, adds `CategoryName`), `OrderMapper.ToDto` turns an `Order` into an `OrderDto`. `AppUser.PasswordHash` never leaves the API.
- **Interview:** *Why not return the entity?* It would leak fields like password hashes, cause JSON loops through navigation properties, and tie the API contract to the database.

#### 7. Validation with data annotations

- **Definition:** Attributes on DTO properties that declare the rules for valid input.
- **Simple:** A form that won’t submit until required boxes are filled.
- **In my project:** `CreateMenuItemDto` has `[Required]`, `[StringLength(150)]`, `[Range(0.01, 100000)]` on Price and `[Range(1, int.MaxValue)]` on CategoryId. `[ApiController]` returns 400 with the messages before the action runs.
- **Interview:** *Where do rules that need the database go?* In the service, for example “category must exist” or “customer must exist”.

#### 8. Repository pattern

- **Definition:** A class that hides data-access code behind an interface.
- **Simple:** The storekeeper. You ask for “order 5”, and you don’t care which shelf it’s on.
- **In my project:** `IOrderRepository` / `OrderRepository`, `ICustomerRepository`, `IUserRepository`. `OrderRepository.OrdersWithDetails()` holds the `Include` chain once.
- **Interview:** *EF Core is already a repository, so why add one?* It keeps queries in one place and lets services be tested with a fake. The menu items use `EfMenuItemService` directly on the DbContext, which is a known inconsistency.

#### 9. Service layer

- **Definition:** The layer that holds business logic, between controllers and data access.
- **Simple:** The chef’s rules: what can be cooked, in what order.
- **In my project:** `OrderService` merges duplicate lines, takes prices from the database (not the client), computes the total, and allows only Pending → Preparing → Completed (or Cancelled).
- **Interview:** *Why take the price from the database?* A client could send a fake price of 1 rupee.

#### 10. Result pattern (ServiceResult\<T>)

- **Definition:** A method returns an object that says success or failure, with a reason, instead of throwing exceptions for expected problems.
- **Simple:** A delivery slip that says “delivered” or “failed: address not found”.
- **In my project:** `ServiceResult<T>` has `Succeeded`, `Error` (NotFound, Invalid, Conflict), `Message` and `Value`. `OrdersController.MapError` turns `Invalid` into 400, `NotFound` into 404 and `Conflict` into 409.
- **Interview:** *Why not throw exceptions?* Exceptions are for unexpected failures. “Item unavailable” is a normal business outcome, and it’s cheaper and clearer to return it.

#### 11. SOLID principles

- **Definition:** Five design rules: Single responsibility, Open/closed, Liskov substitution, Interface segregation, Dependency inversion.
- **Simple:** Small focused classes, extend without editing, swap parts safely, small interfaces, depend on contracts.
- **In my project:**
  - **S:** `RequestTimingMiddleware` only times requests. `AuthService` only handles login and sign-up.
  - **O:** API v2 was added as `MenuItemsV2Controller` without changing v1.
  - **L:** any `IMenuItemService` implementation can replace `EfMenuItemService`.
  - **I:** separate `IOrderRepository`, `ICustomerRepository`, `IUserRepository`.
  - **D:** controllers depend on `IOrderService`, not `OrderService`.
- **Interview:** *Which one matters most here?* Dependency inversion, because DI makes it work everywhere in the project.

### B. Dependency injection and config

#### 12. Dependency Injection (DI)

- **Definition:** A class receives the objects it needs (its dependencies) from outside, usually through its constructor, instead of creating them with `new`.
- **Simple:** A chef doesn’t build their own stove. The restaurant hands them one when they start work.
- **In my project:** `Program.cs` registers `builder.Services.AddScoped<IOrderService, OrderService>()`. `OrdersController(IOrderService orders)` then receives it automatically. `OrderService` in turn receives `IOrderRepository`, `ICustomerRepository` and `ILogger<OrderService>`.
- **Interview:** *What’s the benefit?* Loose coupling: swap the real repository for a fake in tests, or change the implementation in one line in `Program.cs`.

#### 13. DI lifetimes (Singleton, Scoped, Transient)

- **Definition:** How long the DI container keeps an object it creates.
- **Simple:**

| Lifetime | One object per | Everyday comparison | Good for |
| --- | --- | --- | --- |
| Singleton | Whole app run | One clock on the wall for everyone | Stateless helpers, caches, config |
| Scoped | HTTP request | One tray per customer visit | DbContext, repositories, services that use it |
| Transient | Every time it’s asked for | A paper napkin, new each time | Small, lightweight, stateless classes |

- **In my project:** All services and repositories are `AddScoped`. `AddDbContext` is scoped by default, so one request shares one DbContext and one transaction.
- **Interview:** *What goes wrong if a Singleton uses a Scoped DbContext?* The “captive dependency” problem: the DbContext lives forever, is shared across threads, and ASP.NET Core throws an error at startup in Development.

#### 14. Options pattern

- **Definition:** Binding a section of configuration to a strongly typed class, read through `IOptions<T>`.
- **Simple:** Instead of reading loose strings like `config["Jwt:Issuer"]` everywhere, you get a typed object with properties.
- **In my project:** `JwtOptions` (Issuer, Audience, Key, ExpiryMinutes) and `RestaurantOptions` (Name, Currency). `Program.cs` calls `builder.Services.Configure<JwtOptions>(jwtSection)`. `AuthService` receives `IOptions<JwtOptions>` and uses `_jwt.Value`. The `/api/hello` endpoint reads `IOptions<RestaurantOptions>` and returns “Spice Garden” and “INR”.
- **Interview:** *`IOptions` vs `IOptionsSnapshot` vs `IOptionsMonitor`?* `IOptions` reads once (singleton). `IOptionsSnapshot` re-reads per request. `IOptionsMonitor` sends live change notifications.

#### 15. Configuration and user secrets

- **Definition:** ASP.NET Core merges settings from several sources: `appsettings.json`, `appsettings.{Environment}.json`, user secrets (Development only), environment variables and command-line arguments. Later sources override earlier ones.
- **Simple:** Shared settings go in the file everyone sees. Passwords go in a private drawer on your own machine.
- **In my project:** `appsettings.json` holds the connection string `RestaurantMgmtDB` on `.\SQLEXPRESS`, the CORS origins (ports 4200 and 4300) and the Jwt Issuer and Audience. **`Jwt:Key` is deliberately not in the file:** it’s in user secrets. `Program.cs` throws at startup if the key is missing or shorter than 32 characters.
- **Interview:** *Where do secrets go in production?* Not in user secrets, which are for development only. Use environment variables or a vault such as Azure Key Vault.

### C. Database (EF Core and SQL Server)

#### 16. Entity Framework Core

- **Definition:** Microsoft’s ORM (Object-Relational Mapper). It maps C# classes to database tables and turns LINQ into SQL.
- **Simple:** You write C#. EF Core writes the SQL for you.
- **In my project:** `RestaurantDbContext` has a `DbSet` for Categories, MenuItems, Customers, Orders, OrderItems and Users. `AddDbContext` with `UseSqlServer` connects it to `RestaurantMgmtDB`.
- **Interview:** *What is DbContext?* A unit of work: it tracks changes to loaded entities and saves them all in one `SaveChangesAsync()` call.

#### 17. Migrations

- **Definition:** Versioned C# files that describe how to change the database schema step by step.
- **Simple:** Git commits for your database tables.
- **In my project:** 4 migrations in order: `InitialCreate`, `AddCustomersAndOrders`, `AddUsers`, `AddRowVersion`. Commands: `Add-Migration AddUsers` then `Update-Database` (or `dotnet ef migrations add` / `dotnet ef database update`).
- **Interview:** *How does EF know which migrations ran?* It stores them in the `__EFMigrationsHistory` table.

#### 18. Fluent API

- **Definition:** Configuring the model in code inside `OnModelCreating`, instead of with attributes.
- **Simple:** Writing the table’s rules in one central place.
- **In my project:** `Price` has `HasPrecision(10, 2)`. `Category.Name` and `Customer.Phone` have unique indexes. `Order.Status` uses `HasConversion<string>()` so the database stores “Pending”, not 0. `RowVersion` is set with `IsRowVersion()`.
- **Interview:** *Fluent API or data annotations?* Annotations suit simple rules. Fluent API can do everything: relationships, delete behaviour, conversions, and it keeps entity classes clean.

#### 19. Relationships, Include, N+1

- **Definition:** Relationships link entities through foreign keys. `Include` loads related data in the same query. N+1 is the problem where 1 query loads a list and then N more queries load each item’s related data.
- **Simple:** N+1 is like going to the shop once for the list, then once more for every item on it.
- **In my project:**
  - Category 1-to-many MenuItems. Customer 1-to-many Orders. Order 1-to-many OrderItems. OrderItem many-to-1 MenuItem.
  - Delete rules: OrderItems **Cascade** with their Order. Customer, Category and MenuItem are **Restrict**, so a customer with orders can’t be deleted.
  - `OrdersWithDetails()` uses `.Include(o => o.Customer).Include(o => o.Items).ThenInclude(i => i.MenuItem)`, so one query loads everything and there’s no N+1.
- **Interview:** *How do you spot N+1?* Turn on SQL logging. The project logs `Microsoft.EntityFrameworkCore.Database.Command` at Information, so every SQL query shows in the console.

#### 20. Tracking vs AsNoTracking

- **Definition:** By default EF Core tracks loaded entities so it can detect changes. `AsNoTracking()` skips that.
- **Simple:** Tracking is watching an object to save its edits later. No tracking is just reading it.
- **In my project:** `GetAllAsync` in `EfMenuItemService` and `OrderRepository` uses `AsNoTracking()` for read-only lists. `GetByIdAsync` stays tracked, so the PUT, PATCH and status updates can be saved with `SaveChangesAsync()`.
- **Interview:** *Why use AsNoTracking?* It’s faster and uses less memory for data you only display.

#### 21. Transactions

- **Definition:** A group of database operations that all succeed together or all roll back (atomicity).
- **Simple:** A bank transfer: the money leaves one account and arrives in the other, or neither happens.
- **In my project:** `OrderService.PlaceOrderAsync` saves the order, then sets `OrderNumber = "ORD-00005"` from the new Id and saves again. Both saves sit inside `BeginTransactionAsync()` … `CommitAsync()`. If the second save fails, the order isn’t left without a number.
- **Interview:** *Isn’t one `SaveChangesAsync` already a transaction?* Yes. An explicit transaction is needed only when you call `SaveChanges` more than once, as here.

#### 22. Async/await

- **Definition:** Asynchronous code frees the thread while waiting for I/O, such as the database, and resumes when the result arrives.
- **Simple:** A waiter takes your order to the kitchen and serves other tables instead of standing and waiting.
- **In my project:** Every controller action is `async Task<...>`. Repositories use `ToListAsync`, `FirstOrDefaultAsync` and `SaveChangesAsync`.
- **Interview:** *Does async make one request faster?* No. It lets the server handle more requests at once, because threads aren’t blocked.

#### 23. Data seeding

- **Definition:** Putting starting data into the database automatically.
- **Simple:** A new restaurant opens with a few dishes already on the menu.
- **In my project:** Two ways:
  - `HasData(...)` in `OnModelCreating` seeds 5 categories, 3 menu items (Paneer Tikka, Butter Chicken, Gulab Jamun) and 2 customers through migrations.
  - `UserSeeder.SeedAsync` runs at startup in Development and adds `admin` and `staff`, because their passwords must be hashed by code.
- **Interview:** *Why not seed users with HasData?* `HasData` needs fixed values, and a password hash includes a random salt that changes each run.

#### 24. Optimistic concurrency (RowVersion)

- **Definition:** Detecting that someone else changed a row since you read it, without locking it. If they did, the save fails.
- **Simple:** Two staff edit the same dish. The second save is told “someone changed this, reload first”, instead of silently overwriting.
- **In my project:** `MenuItem.RowVersion` is configured with `IsRowVersion()`, so SQL Server changes it on every update. GET returns it in `MenuItemDto`. PUT sends it back, and `SetOriginalRowVersion` puts it in the `WHERE` clause. A mismatch throws `DbUpdateConcurrencyException`, and `GlobalExceptionHandler` returns **409** “Someone else changed this record.”
- **Interview:** *Optimistic vs pessimistic?* Optimistic checks at save time (no locks, good when conflicts are rare). Pessimistic locks the row while you edit (safer, but blocks others).

### D. Pipeline and errors

#### 25. Middleware pipeline

- **Definition:** A chain of components that each handle the HTTP request, then pass it to the next, and see the response on the way back out.
- **Simple:** Airport security: check-in, then the passport desk, then the security scan, then the gate. Order matters.
- **In my project:** The order in `Program.cs` is:
  1. `RequestTimingMiddleware` (times everything)
  2. `UseExceptionHandler` (catches crashes from later steps)
  3. `UseStatusCodePages`
  4. Swagger (Development only)
  5. `UseHttpsRedirection`
  6. `UseCors("Frontend")`
  7. `UseAuthentication` (who are you?)
  8. `UseAuthorization` (what may you do?)
  9. `MapControllers` and the minimal API endpoints
- **Interview:** *Why must authentication come before authorization?* Authorization needs to know the user’s roles, which authentication reads from the token.

#### 26. Custom middleware

- **Definition:** Your own class in the pipeline, with a constructor that takes `RequestDelegate next` and an `InvokeAsync(HttpContext)` method.
- **Simple:** Adding your own checkpoint to the airport line.
- **In my project:** `RequestTimingMiddleware` starts a `Stopwatch`, calls `await _next(context)`, then logs `GET /api/menuitems -> 200 in 35 ms`. It’s registered first with `app.UseMiddleware<RequestTimingMiddleware>()`, so it measures the full time.
- **Interview:** *What happens if middleware doesn’t call `next`?* It short-circuits: the request stops there, and later middleware and controllers never run.

#### 27. Global exception handling and ProblemDetails

- **Definition:** One central place catches every unhandled exception and returns a standard error response. ProblemDetails is the standard JSON error format (RFC 7807, updated as RFC 9457) with `type`, `title`, `status`, `detail` and `instance`.
- **Simple:** One complaints desk for the whole restaurant, with one standard form.
- **In my project:** `GlobalExceptionHandler : IExceptionHandler`, registered with `AddExceptionHandler<GlobalExceptionHandler>()` and `AddProblemDetails()`. It logs the full error and maps:
  - `DbUpdateConcurrencyException` → 409
  - SQL errors 2601 or 2627 (duplicate key) and 547 (foreign key) → 409
  - anything else → 500

  The `detail` field (the exception message) is shown only in Development. Test it with `GET /api/boom`.
- **Interview:** *Why hide the details in production?* Stack traces and SQL messages help attackers. The full error goes to the log instead.

#### 28. CORS (Cross-Origin Resource Sharing)

- **Definition:** A browser rule that blocks a page on one origin (scheme + host + port) from calling an API on another origin, unless the API allows it.
- **Simple:** The API keeps a guest list of websites allowed to call it from a browser.
- **In my project:** The “Frontend” policy allows only `http://localhost:4200` and `http://localhost:4300` (from `Cors:AllowedOrigins`), with any header (needed for `Authorization`) and any method. `UseCors` comes **before** authentication, so the browser’s preflight `OPTIONS` request is answered.
- **Interview:** *Does CORS protect the API from Postman?* No. CORS is enforced only by browsers. Real protection is authentication and authorization.

### E. Security

#### 29. Authentication vs authorization

- **Definition:** Authentication proves **who** you are. Authorization decides **what** you may do.
- **Simple:** Showing your ID at the hotel desk is authentication. Your room key opening only your room is authorization.
- **In my project:** `UseAuthentication()` reads and checks the JWT. `UseAuthorization()` applies `[Authorize]` rules. Failing the first gives 401, failing the second gives 403.
- **Interview:** *Which runs first?* Authentication, because authorization needs the user’s identity and roles.

#### 30. JWT (JSON Web Token)

- **Definition:** A signed token in three Base64Url parts, `header.payload.signature`. The payload carries claims about the user.
- **Simple:** A tamper-proof wristband at an event. Anyone can read it, but nobody can change it without breaking the seal.
- **In my project:** `AuthService.CreateToken` adds the claims `sub` (user id), `name`, `role` and `customerId` (for customers). It signs with HMAC-SHA256 using `Jwt:Key`, sets Issuer, Audience and a 60-minute expiry. `Program.cs` validates the issuer, audience, lifetime and signing key on every request. The client sends `Authorization: Bearer <token>`.
- **Interview:** *Is a JWT encrypted?* No, only signed. Anyone can decode the payload, so never put secrets in it. The signature only stops changes.

#### 31. Password hashing

- **Definition:** Storing a one-way, salted hash of a password instead of the password itself.
- **Simple:** You can turn a fruit into juice but not juice back into fruit. To check a login, you juice the typed password and compare.
- **In my project:** `IPasswordHasher<AppUser>` (ASP.NET Core Identity’s `PasswordHasher`, which uses PBKDF2 with a random salt). Sign-up calls `HashPassword`. Login calls `VerifyHashedPassword`. Only `PasswordHash` is stored.
- **Interview:** *Hashing vs encryption?* Encryption can be reversed with a key. Hashing can’t be reversed. *What’s a salt for?* It makes identical passwords produce different hashes, which defeats precomputed lookup tables.

#### 32. Role-based authorization

- **Definition:** Access decided by the user’s role claim.
- **Simple:** Only kitchen staff may enter the kitchen.
- **In my project:** Three roles in `UserRoles`: Admin, Staff, Customer.
  - `MenuItemsController`: `[Authorize(Roles = "Admin")]` on the class, with `[AllowAnonymous]` on the two GET actions, so anyone can view the menu.
  - `OrdersController` and `CustomersController`: `[Authorize(Roles = UserRoles.AdminOrStaff)]`, which is “Admin,Staff” and means **either** role.
  - `MyOrdersController`: Customer only.
- **Interview:** *Comma vs two attributes?* `Roles = "Admin,Staff"` means OR. Two separate `[Authorize(Roles=...)]` attributes mean AND.

#### 33. Policy-based authorization

- **Definition:** A named rule registered once and applied with `[Authorize(Policy = "...")]`. It can combine roles, claims or custom logic.
- **Simple:** A rule with a name, such as “Can delete records”, instead of repeating role lists everywhere.
- **In my project:** `AddPolicy("CanDeleteRecords", policy => policy.RequireRole(UserRoles.Admin))`. `CustomersController.Delete` uses it, so Staff can view and edit customers but only Admin can delete.
- **Interview:** *Why a policy if it just checks a role?* Change the rule once (for example add a claim check) and every endpoint using it follows.

#### 34. Self-registration with the server assigning the role

- **Definition:** Users create their own accounts, but the server, not the client, decides their role.
- **Simple:** You can sign up as a member, but you can’t sign yourself up as the manager.
- **In my project:** `POST /api/auth/register` with `RegisterDto`, which **deliberately has no Role property**. `AuthService.RegisterAsync` always sets `Role = UserRoles.Customer`, creates the linked `Customer` row, and returns a token (201). A duplicate username or phone returns 409. The DTO validates a 3 to 30 character username, an 8+ character password and a 10-digit phone.
- **Interview:** *What if someone adds `"role":"Admin"` to the JSON?* It’s ignored, because the DTO has no such property. This prevents over-posting (mass assignment).

#### 35. Customer-scoped endpoints (customer id from the JWT, IDOR)

- **Definition:** IDOR (Insecure Direct Object Reference) is when a user changes an id in a request to reach someone else’s data. The fix is to take the id from the trusted token.
- **Simple:** A customer shouldn’t see another customer’s bill just by changing a number in the URL.
- **In my project:** `MyOrdersController` (`/api/my-orders`) never accepts a customer id. `TryGetCustomerId` reads the `customerId` claim from the JWT. `GetMine` returns only that customer’s orders, and `PlaceMine` sets `CustomerId` from the token, not the body. No claim means 403 (`Forbid()`).
- **Interview:** *Why a separate controller instead of one more action in OrdersController?* `OrdersController` has a class-level Admin/Staff rule, and an action-level attribute can’t loosen it. A separate controller keeps the customer rules clear.

### F. Tools and extras

#### 36. Serilog structured logging and log levels

- **Definition:** Serilog is a logging library. Structured logging stores values as named, searchable fields, not just text.
- **Simple:** A diary where every entry also has labelled boxes, so you can search “all entries where CustomerId = 2”.
- **In my project:** `builder.Host.UseSerilog(...)` writes to the console and to `Logs/restaurant-.log`, with a new file each day. The minimum level is Information, with `Microsoft.AspNetCore` raised to Warning to cut framework noise. `OrderService` logs `"Order {OrderNumber} placed for customer {CustomerId}, total {Total}"` (Information) and unavailable items (Warning). `GlobalExceptionHandler` logs Error.
- **Levels, low to high:** Trace (Verbose), Debug, Information, Warning, Error, Critical (Fatal).
- **Interview:** *Why `{CustomerId}` instead of `$"{id}"`?* With a placeholder the value is kept as its own field. Interpolation bakes it into plain text.

#### 37. Swagger / OpenAPI

- **Definition:** OpenAPI is a standard JSON description of an API. Swagger UI is a web page built from it, for reading and trying the endpoints.
- **Simple:** An interactive menu card for the API.
- **In my project:** `AddSwaggerGen` creates two documents, v1 and v2, shown in Development only. A `bearer` security scheme adds an **Authorize** button: paste the token and Swagger sends the `Authorization` header.
- **Interview:** *Why only in Development?* So the public doesn’t get a map of every endpoint in production.

#### 38. API versioning

- **Definition:** Running more than one version of an API at once, so old clients keep working when the contract changes.
- **Simple:** A new menu design for new customers, while regulars can still order from the old menu.
- **In my project:** `Asp.Versioning` with `UrlSegmentApiVersionReader`. `MenuItemsController` is v1 at `/api/v1/menuitems` (and `/api/menuitems`, because `AssumeDefaultVersionWhenUnspecified = true`). `MenuItemsV2Controller` is v2 at `/api/v2/menuitems` and wraps the list as `{ version, count, items }` with a `DisplayPrice` like “INR 220.00”. `ReportApiVersions = true` adds the supported versions in response headers.
- **Interview:** *Other ways to version?* A query string (`?api-version=2.0`), a header, or the media type. URL segments are the easiest to see and test.

#### 39. Health endpoint and minimal APIs

- **Definition:** A health endpoint tells monitoring tools whether the app is up. Minimal APIs define endpoints with `app.MapGet(...)` lambdas, without a controller.
- **Simple:** A quick “are you alive?” check.
- **In my project:** `app.MapGet("/health", ...)` returns `{ "status": "Healthy" }`. `/api/hello` is a minimal API that injects `IGreetingService` and `IOptions<RestaurantOptions>` directly into the lambda. `/api/boom` throws on purpose to test the exception handler.
- **Interview:** *Controllers or minimal APIs?* Minimal APIs suit small, simple endpoints. Controllers suit larger groups with shared routes, filters and attributes.

#### 40. Weak spots you can name yourself

Naming limits shows you understand the design. Say what it is and how you’d fix it.

| Weak spot | Why it matters | Fix |
| --- | --- | --- |
| `/health` always says Healthy | It doesn’t check the database | `AddHealthChecks().AddDbContextCheck<RestaurantDbContext>()` and `MapHealthChecks` |
| `/api/boom` runs in every environment | Anyone can trigger errors in production | Map it only inside `IsDevelopment()` |
| PATCH on menu items skips the RowVersion check | Two PATCHes can overwrite each other | Send RowVersion with PATCH too |
| PUT uses `dto.RowVersion!` | A missing RowVersion causes a server error, not a clear 400 | Add `[Required]` to RowVersion |
| Menu items skip the repository layer | `EfMenuItemService` uses DbContext directly, unlike orders | Add `IMenuItemRepository` |
| No refresh tokens or logout | A stolen token works until its 60 minutes end | Short-lived access tokens plus refresh tokens, or a revocation list |
| No rate limiting on login | Passwords can be brute-forced | `AddRateLimiter` on `/api/auth/login` |
| No paging on lists | Large tables return everything | `page` and `pageSize` with `Skip` and `Take` |
| Seed passwords are in code | They’re known to anyone reading the repo | Development only, read from secrets |
| Mapping code is repeated in controllers | `ToDto` methods are duplicated | A mapper class (like `OrderMapper`) for every entity, or AutoMapper/Mapster |

## Part 2: RestaurantManagement.Web (17 concepts)

The Web app is a server-rendered ASP.NET Core MVC site: the server builds full HTML pages. It has a menu list page and an Add Item form, storing data in memory.

#### 1. MVC pattern

- **Definition:** Model-View-Controller splits an app into data (Model), screen (View) and request handling (Controller).
- **Simple:** The controller is the waiter, the model is the food, and the view is the plate it’s served on.
- **In my project:** Model `MenuItemViewModel`, controller `MenuController`, views `Views/Menu/Index.cshtml` and `Create.cshtml`.
- **Interview:** *Who picks the view?* The controller, with `return View(model)`. By convention it looks for `Views/{Controller}/{Action}.cshtml`.

#### 2. MVC vs Web API

- **Definition:** MVC returns HTML pages. Web API returns data (JSON) for another client to display.
- **Simple:** MVC serves a cooked meal. The API hands over ingredients, and the Angular app cooks them.
- **In my project:** `MenuController : Controller` returns `View(...)`. The API’s `MenuItemsController : ControllerBase` returns `Ok(...)` as JSON. The Web project uses `AddControllersWithViews()`, the API uses `AddControllers()`.
- **Interview:** *Can one app do both?* Yes. Both use the same controller and routing system.

#### 3. Conventional routing

- **Definition:** One URL pattern in `Program.cs` maps URLs to controllers and actions.
- **Simple:** A street-address rule: `/Menu/Create` means the Menu controller, Create action.
- **In my project:** `MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}")`. `/` goes to `Home/Index`, and `/Menu` goes to `Menu/Index`.
- **Interview:** *Conventional vs attribute routing?* Conventional uses one central pattern (typical for MVC). Attribute routing puts `[Route]` on each controller (typical for APIs, as in my API project).

#### 4. Razor

- **Definition:** A syntax that mixes C# into HTML using `@`, compiled on the server into HTML.
- **Simple:** An HTML template with blanks that C# fills in.
- **In my project:** `@foreach (var item in Model)` builds table rows. `@(Model.IsAvailable ? "Yes" : "No")` in `_MenuRow.cshtml`. `@Model.Price.ToString("0.00")` formats the price.
- **Interview:** *Does Razor run in the browser?* No. It runs on the server, and the browser receives plain HTML.

#### 5. Strongly typed views

- **Definition:** A view that declares its model type with `@model`, so `Model` has IntelliSense and compile-time checks.
- **Simple:** The view knows exactly what shape of data it gets.
- **In my project:** `Index.cshtml` starts with `@model IReadOnlyList<MenuItemViewModel>`. `Create.cshtml` and `_MenuRow.cshtml` use `@model MenuItemViewModel`.
- **Interview:** *Why better than ViewBag?* Typos are caught at compile time, and Tag Helpers like `asp-for` need a typed model.

#### 6. Layout and \_ViewStart

- **Definition:** A layout is the shared page frame (header, nav, footer). `_ViewStart.cshtml` runs before every view and sets which layout to use.
- **Simple:** The same picture frame for every photo.
- **In my project:** `_ViewStart.cshtml` sets `Layout = "_Layout"`. `Views/Shared/_Layout.cshtml` holds the navbar and Bootstrap and calls `@RenderBody()` where each page goes. `@RenderSection("Scripts", required: false)` lets `Create.cshtml` add its validation scripts. `_ViewImports.cshtml` holds shared `@using` lines and `@addTagHelper`.
- **Interview:** *What does `RenderBody` do?* It marks where the current view’s content is inserted into the layout.

#### 7. Partial views

- **Definition:** A reusable piece of a view, named with a leading underscore by convention.
- **Simple:** A rubber stamp used again and again.
- **In my project:** `_MenuRow.cshtml` renders one `<tr>`. `Index.cshtml` calls `<partial name="_MenuRow" model="item" />` inside the loop. `_ValidationScriptsPartial` is another one.
- **Interview:** *Partial view vs View Component?* A partial only displays the model it’s given. A View Component has its own logic class and can load its own data.

#### 8. ViewModel

- **Definition:** A class shaped for one screen, holding exactly what the view needs, including display and validation rules.
- **Simple:** The data packed specifically for one page.
- **In my project:** `MenuItemViewModel` has `[Required]`, `[Range(1, 100000)]` and `[Display(Name = "Price (INR)")]`, so the label shows “Price (INR)”.
- **Interview:** *ViewModel vs entity?* An entity matches a database table. A ViewModel matches a screen. It’s the MVC counterpart of a DTO.

#### 9. Tag Helpers

- **Definition:** Server-side attributes such as `asp-for` and `asp-action` that generate correct HTML from the model and routes.
- **Simple:** Smart HTML attributes that fill in names, ids, labels and links for you.
- **In my project:** `<input asp-for="Name">` creates the right `name`, `id`, `type` and validation attributes. `<label asp-for="Price">` shows “Price (INR)”. `<span asp-validation-for="Name">` shows errors. `<a asp-action="Create">` builds the link. `<form asp-action="Create">` adds the anti-forgery token automatically.
- **Interview:** *Tag Helpers vs HTML Helpers?* Same result, but Tag Helpers look like normal HTML (`asp-for`), while HTML Helpers are C# calls (`@Html.TextBoxFor`).

#### 10. Model binding and ModelState

- **Definition:** Model binding fills action parameters from form fields, the route and the query string. `ModelState` holds the binding and validation results.
- **Simple:** The form’s boxes are automatically copied into a C# object, and ModelState is the checklist of what passed.
- **In my project:** `Create(MenuItemViewModel item)` is filled from the posted form. `if (!ModelState.IsValid) return View(item);` re-shows the form with the user’s input and error messages.
- **Interview:** *Why check ModelState in MVC but not in the API?* In the API, `[ApiController]` returns 400 automatically. In MVC you must check it yourself and re-show the form.

#### 11. Client vs server validation

- **Definition:** Client validation runs in the browser with JavaScript. Server validation runs in C# on the server.
- **Simple:** The client check is a friendly early warning. The server check is the real lock, because the browser can be bypassed.
- **In my project:** The same data annotations drive both. `_ValidationScriptsPartial` (jQuery Validation Unobtrusive) checks in the browser, and `ModelState.IsValid` checks on the server.
- **Interview:** *Is client validation enough?* Never. Anyone can switch off JavaScript or post directly with Postman.

#### 12. Post-Redirect-Get (PRG) and TempData

- **Definition:** After a successful POST, redirect to a GET page instead of returning a view.
- **Simple:** After you pay, the shop sends you to a receipt page, so pressing refresh doesn’t pay twice.
- **In my project:** `Create` POST saves, sets `TempData["Message"] = "... was added."` and returns `RedirectToAction(nameof(Index))`. `Index.cshtml` shows the message once in a green alert.
- **Interview:** *Why TempData and not ViewData here?* ViewData is lost on a redirect. TempData survives exactly one redirect.

#### 13. ViewData / ViewBag / TempData

| Store | Type | Lives for | In my project |
| --- | --- | --- | --- |
| ViewData | Dictionary, `ViewData["Title"]` | Current request only | Page titles in `Index` and `Create` |
| ViewBag | Dynamic wrapper over ViewData, `ViewBag.Title` | Current request only | Not used (same store as ViewData) |
| TempData | Dictionary, stored in a cookie by default | Until it’s read, which survives one redirect | The “was added” message |

- **Interview:** *ViewData vs ViewBag?* The same data. ViewBag is dynamic, so typos only fail at runtime.

#### 14. Anti-forgery token (CSRF)

- **Definition:** CSRF (Cross-Site Request Forgery) tricks a logged-in user’s browser into posting to your site. An anti-forgery token is a secret value that a fake form can’t know.
- **Simple:** A secret stamp on every genuine form. A forged form doesn’t have it, so the server rejects it.
- **In my project:** `<form asp-action="Create" method="post">` adds a hidden `__RequestVerificationToken`. `[ValidateAntiForgeryToken]` on the `Create` POST checks it.
- **Interview:** *Why doesn’t the JWT API need this?* CSRF abuses cookies the browser sends automatically. The API’s JWT is added by code in a header, which a forged form can’t do.

#### 15. Singleton in-memory store

- **Definition:** One shared instance for the whole app, holding data in a `List` in memory.
- **Simple:** A single whiteboard everyone writes on. Wipe the board (restart the app) and it’s gone.
- **In my project:** `builder.Services.AddSingleton<MenuStore>()`. `MenuStore` holds 3 starting items and assigns `Id = Max + 1` in `Add`.
- **Interview:** *Why Singleton and not Scoped?* Scoped would create a new store, and new data, for every request, so added items would vanish.

#### 16. Static files

- **Definition:** Files sent to the browser as they are: CSS, JavaScript, images, served from `wwwroot`.
- **Simple:** The ready-made decorations, served without any processing.
- **In my project:** `app.MapStaticAssets()` (.NET 9+) serves `wwwroot` (Bootstrap, jQuery, `site.css`, `site.js`) with compression and cache-busting fingerprints. `.WithStaticAssets()` on the route lets views use those fingerprinted URLs.
- **Interview:** *Older equivalent?* `app.UseStaticFiles()`.

#### 17. Weak spots

| Weak spot | Fix |
| --- | --- |
| Data is lost on restart | Use EF Core and SQL Server, or call the API |
| `List<T>` in a Singleton isn’t thread-safe | Use a `lock` or `ConcurrentDictionary` |
| `MenuController` depends on the concrete `MenuStore` | Add an `IMenuStore` interface |
| Categories are hard-coded in the `<select>` | Load them from the store, or the API’s Categories |
| No Edit or Delete, and no login | Add them, with `[Authorize]` and cookie authentication |
| Doesn’t share data with the API | Call the API with `HttpClient`, so there’s one source of truth |

## Part 3: restaurant-ui (Angular 21, 27 concepts)

restaurant-ui is the customer and staff front end, branded “ARSH CAFE”. It shows the menu, holds a cart, signs people in and places orders through the API.

#### 1. Single-Page Application (SPA)

- **Definition:** One HTML page is loaded once. JavaScript then swaps views and fetches data as JSON, without full page reloads.
- **Simple:** Like a mobile app in the browser: the screen changes, but the page never reloads.
- **In my project:** `index.html` holds `<app-root>`. Moving from Menu to Cart to My orders changes the component inside `<router-outlet />`, and data comes from the API with `HttpClient`.
- **Interview:** *SPA vs MVC?* MVC builds each page on the server. An SPA builds pages in the browser and only asks the server for data.

#### 2. Components

- **Definition:** The building block of Angular: a TypeScript class plus an HTML template (and optional CSS), with a selector tag.
- **Simple:** A Lego brick for one part of the screen.
- **In my project:** `Menu` (`app-menu`), `Cart`, `Login`, `Register`, `Orders` and the root `App`. Each has a `.ts` file and a `.html` template.
- **Interview:** *What’s in `@Component`?* `selector`, `templateUrl` (or `template`), `styleUrl` and `imports`.

#### 3. Standalone components

- **Definition:** Components that declare their own dependencies in `imports`, with no `NgModule`. This is the default since Angular 19.
- **Simple:** Each brick carries its own tools.
- **In my project:** `Register` has `imports: [ReactiveFormsModule, RouterLink]`. `Orders` has `imports: [DatePipe]`. `main.ts` calls `bootstrapApplication(App, appConfig)`, and there’s no `AppModule`.
- **Interview:** *Why standalone?* Less boilerplate, clearer dependencies, and easier lazy loading.

#### 4. Signals and computed

- **Definition:** A signal is a value that notifies Angular when it changes. `computed` derives a read-only value from other signals and recalculates automatically.
- **Simple:** A signal is a cell in a spreadsheet. A computed is a formula cell that updates when its inputs change.
- **In my project:**
  - `Menu`: `items`, `search` and `category` are signals. `filtered = computed(...)` filters by search text and category, and `categories = computed(...)` builds the category tiles.
  - `CartService`: `lines` is a signal, and `count` and `total` are computed.
  - `AuthService`: `role` is a signal, and `isStaff` and `isCustomer` are computed.
- **Interview:** *`set` vs `update`?* `set(value)` replaces the value. `update(fn)` computes the new value from the old one, as in `cart.lines.update(...)`.

#### 5. Zoneless change detection

- **Definition:** Angular updates the screen when signals change or events fire, without Zone.js patching every browser API. It’s the default in Angular 21.
- **Simple:** Instead of a guard checking every room constantly, the rooms ring a bell when something changes.
- **In my project:** There’s no `zone.js` in `package.json`, and the state is held in signals, so changing a signal updates the view.
- **Interview:** *Why does zoneless need signals?* Without Zone.js, Angular doesn’t know when a plain variable changes. Signals tell it.

#### 6. Data binding

- **Definition:** Connecting the component class and the template.
- **In my project:**

| Type | Syntax | Example in my project |
| --- | --- | --- |
| Interpolation | `{{ }}` | `{{ item.name }}`, `₹{{ item.price }}` |
| Property binding | `[prop]` | `[src]="src"`, `[class.active]="category() === c"` |
| Event binding | `(event)` | `(click)="cart.add(item)"`, `(input)="onSearch($event)"` |
| Two-way binding | `[(ngModel)]` | Not used: forms use Reactive Forms instead |

- **Interview:** *Which direction does each go?* Interpolation and property binding go class to template. Event binding goes template to class. Two-way goes both ways.

#### 7. Control flow (@if, @for)

- **Definition:** Built-in template blocks for conditions and loops, replacing `*ngIf` and `*ngFor`.
- **Simple:** If-else and for-each written straight in the HTML.
- **In my project:** `menu.html` uses `@if (loading()) { spinner } @else if (error()) { alert } @else { cards }`, and `@for (item of filtered(); track item.id) { ... } @empty { No dishes match }`. `app.html` shows Login or Logout with `@if (auth.role())`.
- **Interview:** *Why is `track` required?* It tells Angular which item is which, so it re-renders only the items that changed.

#### 8. Services and inject()

- **Definition:** A service is a class for shared logic or data, registered with `@Injectable({ providedIn: 'root' })`. `inject()` gets a dependency without a constructor.
- **Simple:** A shared helper every component can call on, with one copy for the whole app.
- **In my project:** `MenuService`, `OrderService`, `AuthService`, `CartService`. Components use `private auth = inject(AuthService)`.
- **Interview:** *What does `providedIn: 'root'` mean?* One singleton for the whole app, and it’s removed from the bundle if nothing uses it (tree-shakable).

#### 9. HttpClient

- **Definition:** Angular’s service for HTTP calls. It returns Observables and parses JSON automatically.
- **In my project:** `OrderService.getMine()` calls `http.get<Order[]>('/api/my-orders')`. `placeMine(items)` calls `http.post<Order>('/api/my-orders', { items })`, and it deliberately sends no customer id. It’s enabled with `provideHttpClient(withInterceptors([...]))` in `app.config.ts`.
- **Interview:** *Does `http.get` send the request immediately?* No. Nothing is sent until something subscribes.

#### 10. Observables and RxJS

- **Definition:** An Observable is a stream of values over time. RxJS provides operators like `pipe`, `tap`, `map` and `catchError`.
- **Simple:** A promise gives one answer once. An Observable is a subscription that can deliver many answers.
- **In my project:** `AuthService.login` uses `.pipe(tap(res => this.store(res)))` to save the token. `errorInterceptor` uses `catchError`. Components call `.subscribe({ next, error })`.
- **Interview:** *Observable vs Promise?* Observables are lazy, can emit many values, can be cancelled, and have operators. Promises are eager and resolve once.

#### 11. TypeScript interfaces

- **Definition:** A type that describes the shape of an object, checked at compile time and removed at runtime.
- **In my project:** `MenuItem`, `Order`, `LoginResponse { token, role, expiresAt }`, `RegisterRequest`, `CartLine { item, quantity }`. They mirror the API’s DTOs.
- **Interview:** *Interface vs class?* An interface only describes a shape and produces no JavaScript. A class creates real objects.

#### 12. Dev proxy and CORS

- **Definition:** During `ng serve`, a proxy forwards matching requests to another server, so the browser sees one origin.
- **Simple:** A receptionist passes your call to the right department, so you never dial a different number.
- **In my project:** `proxy.conf.json` sends `/api` to `https://localhost:7276` with `"secure": false` (the self-signed dev certificate). The npm script is `ng serve --proxy-config proxy.conf.json`. Because the browser only talks to `localhost:4200`, CORS isn’t triggered in development.
- **Interview:** *Then why does the API still configure CORS?* For the production build, where the browser calls the API directly.

#### 13. Environment files

- **Definition:** Files holding settings that differ per build, swapped in at build time.
- **In my project:** `environment.development.ts` has `apiUrl: ''`, so URLs are relative and go through the proxy. `environment.ts` (production) has `apiUrl: 'https://localhost:7276'`, which must change to the real API address when deployed.
- **Interview:** *Can you store secrets there?* No. They’re compiled into JavaScript that anyone can read.

#### 14. Routing

- **Definition:** Maps browser URLs to components, without reloading the page.
- **In my project:** `app.routes.ts`:

| Path | Component | Guard |
| --- | --- | --- |
| `''` | Menu | none |
| `login`, `register`, `cart` | Login, Register, Cart | none |
| `orders` | Orders | `staffGuard` |
| `my-orders` | Orders, with `data: { mine: true }` | `authGuard` |
| `**` | redirects to `''` | none |

- One `Orders` component serves two routes. It reads `ActivatedRoute.snapshot.data['mine']` to choose `getMine()` or `getAll()`.
- **Interview:** *What is `**`?* The wildcard route for unknown URLs. It must come last, because routes match in order.

#### 15. App shell

- **Definition:** The root component’s frame (navbar, footer) that stays on screen while the routed content changes.
- **In my project:** `app.html` has the ARSH CAFE navbar with a cart badge (`cart.count()`), role-aware links and a Logout button, then `<router-outlet />`, then the footer and a phone-only bottom tab bar (`d-md-none`). `routerLinkActive="active"` highlights the current page.
- **Interview:** *What does `<router-outlet>` do?* It’s the placeholder where the router renders the current route’s component.

#### 16. Reactive forms (with a group validator on the sign-up page)

- **Definition:** Forms defined in TypeScript as a `FormGroup` of `FormControl`s, with validators, rather than in the template.
- **Simple:** The form’s rules live in code, where they’re easy to test and reuse.
- **In my project:** `Register` uses `fb.nonNullable.group({...})` with `Validators.required`, `minLength(8)` for the password, `pattern(/^\d{10}$/)` for the phone, and a username pattern. These match the API’s `RegisterDto`. The **group validator** `passwordsMatch` compares `password` and `confirm` and returns `{ mismatch: true }`. On submit, `markAllAsTouched()` shows every error.
- **Interview:** *Why a group validator?* A field validator sees only its own value. Comparing two fields needs the whole group.

#### 17. Client-side authentication

- **Definition:** The front end logs in, stores the token, sends it with requests and shows or hides UI by role.
- **In my project:** `AuthService.login` posts to `/api/auth/login`, then `store()` saves the token and role and sets the `role` signal. `logout()` clears storage and sets the role to null. The navbar shows Orders for staff and My orders for customers.
- **Interview:** *Is hiding a button security?* No. It’s only user experience. The API’s `[Authorize]` rules are the real security.

#### 18. sessionStorage vs localStorage vs cookies

| Storage | Lifetime | Sent to server automatically | Readable by JavaScript |
| --- | --- | --- | --- |
| sessionStorage | Until the tab closes | No | Yes |
| localStorage | Until cleared | No | Yes |
| Cookie | Set by expiry | Yes, with every request | Not if `HttpOnly` |

- **In my project:** The token and role go in **sessionStorage**, so closing the tab logs the user out.
- **Interview:** *Most secure option?* An `HttpOnly`, `Secure`, `SameSite` cookie, because JavaScript (and so an XSS attack) can’t read it. It needs CSRF protection in return.

#### 19. Route guards (authGuard, staffGuard)

- **Definition:** Functions that run before a route opens and allow it, block it or redirect.
- **In my project:** `authGuard` allows any logged-in user, otherwise it returns `router.createUrlTree(['/login'])`. `staffGuard` sends a logged-out user to `/login` and a logged-in Customer to `/`. Both are functional guards (`CanActivateFn`) using `inject()`.
- **Interview:** *Why return a UrlTree instead of calling `navigate`?* The router handles the redirect cleanly as part of the same navigation.

#### 20. HTTP interceptors

- **Definition:** Functions that sit between `HttpClient` and the server, and can change every request and response.
- **Simple:** A mailroom that stamps every outgoing letter and checks every reply.
- **In my project:**
  - `authInterceptor` clones each request and adds `Authorization: Bearer <token>`. Requests are immutable, so they must be cloned.
  - `errorInterceptor` catches a **401** (except from the login call itself), logs out and goes to `/login`.
  - Registered in order: `withInterceptors([authInterceptor, errorInterceptor])`.
- **Interview:** *Why skip the login call’s 401?* There it just means a wrong password, and the login page shows that message itself.

#### 21. Pipes

- **Definition:** Template functions that format a value for display with `|`.
- **In my project:** `Orders` imports `DatePipe` to format order dates in `orders.html`.
- **Interview:** *Other built-in pipes?* `currency`, `uppercase`, `json`, `async` (subscribes to an Observable in the template). *Pure vs impure?* A pure pipe reruns only when its input changes.

#### 22. Bootstrap

- **Definition:** A CSS framework with a 12-column grid and ready-made components.
- **In my project:** `styles.css` has `@import "bootstrap/dist/css/bootstrap.min.css"` (Bootstrap 5.3). The menu uses `row g-4` and `col-12 col-sm-6 col-lg-4`, which gives 1, 2 or 3 cards per row by screen width. Also `card`, `btn`, `alert`, `spinner-border`, and `d-none d-md-flex` to switch between the desktop navbar and the phone tab bar.
- **Interview:** *What does `col-sm-6` mean?* Half the width (6 of 12 columns) from the small breakpoint (576px) up.

#### 23. Browser DevTools

- **Definition:** The browser’s built-in tools (F12) for inspecting pages, network calls, storage and errors.
- **In my project:** **Network** tab: the `Authorization: Bearer` header on `/api/my-orders`, and status codes like 401 or 409. **Application** tab: the `token` and `role` in sessionStorage. **Console**: errors. **Elements**: Bootstrap classes.
- **Interview:** *How do you debug a CORS error?* Open Network, look at the preflight `OPTIONS` request and check whether the response has `Access-Control-Allow-Origin`.

#### 24. Angular CLI and tooling

| Command | What it does |
| --- | --- |
| `ng new restaurant-ui` | Creates the project |
| `ng serve -o --proxy-config proxy.conf.json` (or `npm start`) | Dev server on port 4200 with the proxy |
| `ng generate component cart` | Creates a component |
| `ng build` | Production build into `dist/` |
| `ng test` | Runs the unit tests |

- **Interview:** *What’s in `angular.json`?* Build and serve settings: build targets, styles and environment file replacements.

#### 25. Unit testing (Vitest)

- **Definition:** Vitest is the test runner Angular 21 uses by default (replacing Karma and Jasmine). jsdom simulates the browser.
- **In my project:** Specs `app.spec.ts`, `auth.service.spec.ts`, `auth.guard.spec.ts` and `interceptors.spec.ts`. `ng test` passed **12 of 12** on 2026-12-17. Example: `auth.guard.spec.ts` uses `TestBed.runInInjectionContext` to run the guard. With a token in sessionStorage it expects `true`. Without one, it expects a UrlTree to `/login`.
- **Interview:** *What is TestBed?* Angular’s testing module: it sets up providers (`provideRouter`, `provideHttpClient`) like a mini app.

#### 26. Cart and checkout

- **In my project:**
  1. `Menu` shows only available dishes and a `+` button calls `cart.add(item)`.
  2. `CartService` holds `lines` as a signal and caps each line at 50 (`MAX_QUANTITY`, matching the API). `decrease` removes a line at 0. `count` and `total` are computed.
  3. `Cart.checkout()`: not logged in sends the user to `/login`, and a staff account gets “Only customer accounts can place orders.”
  4. It maps lines to `{ menuItemId, quantity }` and calls `placeMine` with **no customer id and no prices**.
  5. On success it clears the cart and goes to `/my-orders`. On error it shows the API’s message (for example a 409 for an unavailable item).
- **Interview:** *The cart shows a total, so why does the server recompute it?* Anything from the browser can be changed. The server takes prices from the database.

#### 27. Weak spots

| Weak spot | Fix |
| --- | --- |
| Token in sessionStorage can be read by an XSS attack | HttpOnly cookie, plus a strict Content Security Policy |
| `expiresAt` isn’t checked, so the UI stays “logged in” until a 401 | Check the expiry in the guard, or log out on a timer |
| The role in sessionStorage can be edited by the user | Only changes the UI. The API still blocks access. Could decode the role from the JWT instead |
| The cart is lost on refresh | Save `lines` to sessionStorage |
| Production `apiUrl` is `https://localhost:7276` | Set the real API URL before deploying |
| All routes load up front | Lazy-load with `loadComponent` |
| Manual `subscribe` in constructors | `toSignal()` or `httpResource` for automatic cleanup |
