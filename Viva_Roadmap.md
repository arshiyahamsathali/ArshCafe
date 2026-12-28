# One-week viva roadmap (.NET full stack)

Covers syllabus topics 3 to 23. 29 December to 4 January.

## How to study each day (about 6 hours)

1. **Read** the "Know" lines, and look up anything you can't explain (2 hrs).
2. **Do** the practice task (2 hrs).
3. **Cover the answers** and reply to each question aloud (1 hr).
4. **Retry** the questions you missed, including yesterday's (1 hr).

Tick a box only when you can answer without looking. **ArshCafe** shows where to see it in your project.

| Day | Date | Topics |
|---|---|---|
| 1 | Tue 29 Dec | Git, tools, debugging, SQL |
| 2 | Wed 30 Dec | ASP.NET Core, MVC, REST |
| 3 | Thu 31 Dec | EF Core, security |
| 4 | Fri 1 Jan | Testing, logging, SOLID, patterns |
| 5 | Sat 2 Jan | HTML, CSS, JavaScript, TypeScript |
| 6 | Sun 3 Jan | Angular, Angular testing, integration |
| 7 | Mon 4 Jan | Microservices, Docker, cloud, OWASP, AI, Agile, mock viva |

---

## Day 1: Git, tools and SQL

### 3. Git
**Know:** init, clone, add, commit, push, pull, `.gitignore`, SSH keys, branches, merge, rebase, conflicts.

- [ ] **fetch vs pull?** Fetch downloads changes; pull downloads and merges them.
- [ ] **merge vs rebase?** Merge joins histories with a merge commit; rebase replays your commits on top, giving a straight history. Don't rebase shared commits.
- [ ] **How do you resolve a conflict?** Edit the marked lines, `git add`, then commit (or `git rebase --continue`).
- [ ] **What is `.gitignore`?** A list of files Git should not track, such as `bin`, `obj`, `node_modules` and secrets.
- [ ] **Why SSH?** A key pair proves who you are without typing a password.

### 4. Build tools, IDE and debugging
**Know:** `dotnet new/build/run/publish`, solution vs project, `.csproj`, NuGet, breakpoints (normal, conditional, logpoint), step over/into/out, watch, call stack, hot reload, diagnostic tools, debugging with Copilot.

- [ ] **build vs publish?** Build compiles; publish produces the files you deploy.
- [ ] **What is NuGet?** .NET's package manager. `dotnet restore` downloads the listed packages.
- [ ] **Step over vs step into?** Over runs the method call; into goes inside it.
- [ ] **Conditional breakpoint?** Pauses only when an expression is true. A logpoint prints without pausing.
- [ ] **How do you read a stack trace?** Read the exception message, then the first line that points to your own code.
- [ ] **Can you trust an AI's debugging answer?** Only after reproducing the error and testing the fix.

### 5. SQL and database
**Know:** tables, keys, relationships, 1NF to 3NF, CRUD, WHERE/IN/BETWEEN/LIKE, joins, GROUP BY, HAVING, COUNT/SUM/AVG, indexes, execution plans, transactions, ACID, isolation levels, views, constraints, cascading, triggers, functions, stored procedures.

- [ ] **1NF, 2NF, 3NF?** 1NF: one value per cell. 2NF: no dependency on part of a key. 3NF: no dependency between non-key columns.
- [ ] **INNER, LEFT, RIGHT, FULL join?** Matches only; all left rows; all right rows; all rows from both.
- [ ] **WHERE vs HAVING?** WHERE filters rows before grouping; HAVING filters groups.
- [ ] **Clustered vs non-clustered index?** Clustered sets the order of the table data (one per table); non-clustered is a separate lookup structure (many).
- [ ] **When not to index?** Small tables, or columns that change often and are rarely searched.
- [ ] **ACID?** Atomicity, Consistency, Isolation, Durability.
- [ ] **Isolation levels?** Read Uncommitted, Read Committed (SQL Server default), Repeatable Read, Snapshot, Serializable.
- [ ] **View vs stored procedure?** A view is a saved SELECT; a procedure is saved logic that takes parameters and can change data.
- [ ] **Function vs procedure?** A function returns a value and can be used in a SELECT.
- [ ] **What is a trigger?** Code that runs automatically on insert, update or delete.
- [ ] **AI-written joins: what do you check?** Join keys, join type, duplicate rows and totals against a manual count.

**Practise:** in SSMS, write orders per customer (LEFT JOIN, GROUP BY, HAVING), one view and one stored procedure. Turn on the execution plan with Ctrl+M.
**Assessment 2:** build a small C# console app with database CRUD and LINQ.

---

## Day 2: ASP.NET Core, MVC and REST

### 6a. ASP.NET Core fundamentals
**Know:** project structure, startup, `Program.cs`, middleware, routing, dependency injection, configuration, environments, minimal APIs.
**ArshCafe:** `RestaurantManagement.Api/Program.cs`

- [ ] **What is middleware?** A step in the request pipeline. Order matters: authentication comes before authorization.
- [ ] **Service lifetimes?** Transient: new each time. Scoped: one per request. Singleton: one for the app.
- [ ] **Where does configuration come from?** `appsettings.json`, environment files, user-secrets, environment variables. Later ones override earlier ones.
- [ ] **Minimal API vs controllers?** Minimal APIs map routes directly (your `/health`); controllers group actions in classes.

### 6b. MVC and Razor
**Know:** request flow, controllers, actions, views, models, view models, layouts, partial views, routing, Razor syntax, tag helpers, form binding, validation, TempData, ViewData.
**ArshCafe:** `RestaurantManagement.Web`

- [ ] **Explain MVC.** The controller handles the request, the model holds data, the view displays it.
- [ ] **Model vs view model?** A view model holds exactly what one screen needs.
- [ ] **ViewData vs TempData?** ViewData lasts for the current request; TempData survives a redirect.
- [ ] **Layout vs partial view?** A layout is the shared page frame; a partial is a reusable piece.
- [ ] **What are tag helpers?** Server-side attributes such as `asp-for` and `asp-action` that generate HTML.

### 6c. REST, API development, versioning, validation, documentation
**Know:** HTTP methods, status codes, resources, naming, statelessness, idempotency, HATEOAS, attribute routing, model binding, DTOs, path and query parameters, content negotiation, API-first, versioning, data annotations, ModelState, FluentValidation, global exception handling, filters, ProblemDetails, OpenAPI, Swagger.
**ArshCafe:** `Controllers`, `Dtos`, `Middleware/GlobalExceptionHandler.cs`

- [ ] **PUT vs PATCH?** PUT replaces the whole resource; PATCH changes part of it.
- [ ] **Which methods are idempotent?** GET, PUT and DELETE. POST is not; PATCH is not guaranteed to be.
- [ ] **200, 201, 204, 400, 401, 403, 404, 409, 500?** OK, created, no content, bad request, not logged in, not allowed, not found, conflict, server error.
- [ ] **What is HATEOAS?** Responses include links to the next possible actions.
- [ ] **Why DTOs?** To control what goes in and out, and hide fields like `PasswordHash`.
- [ ] **Path vs query parameter?** Path identifies a resource; query filters or pages.
- [ ] **What is content negotiation?** The `Accept` header asks for a response format.
- [ ] **API-first?** Design the API contract before writing the code.
- [ ] **URL vs header versioning?** `/api/v2/...` is visible and simple (yours); header versioning keeps URLs clean.
- [ ] **What is backward compatibility?** Old clients keep working after a change.
- [ ] **Data annotations vs FluentValidation?** Attributes on the class vs rules in a separate validator class. You use annotations.
- [ ] **What is ProblemDetails?** A standard error format (RFC 7807, now RFC 9457).
- [ ] **Swagger vs OpenAPI?** OpenAPI is the specification; Swagger is the tooling.

**Practise:** add one `GET` endpoint, test it in Swagger, and trigger a 400 and a 404.

---

## Day 3: EF Core and security

### 6d. EF Core, authorization, concurrency
**Know:** DbContext, entities, relationships, migrations, LINQ, change tracking, repository pattern, SaveChanges, transactions, optimistic and pessimistic concurrency, AI code review.
**ArshCafe:** `Data`, `Repositories`, `Services/OrderService.cs`

- [ ] **What is DbContext?** The session with the database; it tracks entities and saves them.
- [ ] **What does `AsNoTracking` do?** Skips change tracking, so reads are faster.
- [ ] **What is a migration?** A versioned change to the database structure.
- [ ] **IQueryable vs IEnumerable?** IQueryable is translated to SQL; IEnumerable filters in memory.
- [ ] **Is SaveChanges a transaction?** Yes, for one call. For several calls, start a transaction (see `OrderService`).
- [ ] **Optimistic vs pessimistic concurrency?** Optimistic checks a RowVersion at save time (you use this on menu items); pessimistic locks the row first.
- [ ] **What do you check in AI-generated code?** Missing validation, missing `[Authorize]`, exposed entities, wrong status codes.

### 7. Security
**Know:** authentication, authorization, Identity, roles, policies, JWT, refresh tokens, CORS, CSRF, common mistakes.
**ArshCafe:** `Services/AuthService.cs`, `Program.cs`

- [ ] **Authentication vs authorization?** Who you are vs what you may do.
- [ ] **What is ASP.NET Core Identity?** A built-in user management system. You use only its password hasher.
- [ ] **Role vs policy?** A role is a label; a policy is a named rule (`CanDeleteRecords`).
- [ ] **Three parts of a JWT?** Header, payload, signature. The payload is readable, so it holds no secrets.
- [ ] **What is validated?** Signature, issuer, audience and expiry.
- [ ] **Why stateless?** The server doesn't store sessions; the token carries the claims.
- [ ] **Why refresh tokens?** Access tokens stay short-lived. Yours are stored hashed and used once.
- [ ] **What is CORS?** A browser rule controlling which origins may call your API. It is not authentication.
- [ ] **What is CSRF?** A site tricks your browser into sending a request with your cookies. Tokens sent in a header avoid this.
- [ ] **Common AI mistakes?** `AllowAnyOrigin`, secrets in code, letting the client choose its role, no expiry check.

**Practise:** decode your token at jwt.io using a test account only, then explain each claim.

---

## Day 4: Testing, logging and design

### 8. Backend testing and code quality
**Know:** xUnit, assertions, fixtures, `[Theory]`, Moq (setup, returns, verify, callback, `It` matchers), WebApplicationFactory, TestContainers, in-memory database, clean code, coding standards, coverage, SonarQube, AI-written tests.
**ArshCafe:** `RestaurantManagement.Tests`

- [ ] **Fact vs Theory?** Fact is one case; Theory runs with several `InlineData` values.
- [ ] **IClassFixture vs ICollectionFixture?** Shares setup within one class vs across several classes.
- [ ] **Unit vs integration test?** One piece with fakes vs real parts working together.
- [ ] **What does Moq do?** Creates fake dependencies. `Setup` defines behaviour, `Verify` checks calls, `It.IsAny<T>()` matches any value.
- [ ] **What is WebApplicationFactory?** Runs your API in memory for tests.
- [ ] **What are TestContainers?** Real databases in Docker for tests, more accurate than in-memory.
- [ ] **Line vs branch coverage?** Lines run vs decision paths taken. High coverage doesn't prove good tests.
- [ ] **Bug, code smell, vulnerability?** Wrong behaviour, hard-to-maintain code, security weakness.
- [ ] **What is a quality gate?** Conditions code must meet to pass.
- [ ] **What is a magic value?** An unexplained literal; give it a named constant.

**Practise:** write one `[Theory]` test for order status changes.
**Assessment 3:** API with JWT, validation, EF Core and more than 60% coverage. Your project has few tests, so check the number with `dotnet test --collect:"XPlat Code Coverage"`.

### 9. Logging
- [ ] **Log levels?** Trace, Debug, Information, Warning, Error, Critical (Serilog names them Verbose to Fatal).
- [ ] **What is structured logging?** Values are saved as named properties, such as `{OrderNumber}`, so you can search them.
- [ ] **What must never be logged?** Passwords, tokens, secrets and personal data.

### 10. SOLID and design patterns
- [ ] **S:** one class, one reason to change.
- [ ] **O:** add behaviour without editing working code.
- [ ] **L:** a subclass can replace its base class safely.
- [ ] **I:** many small interfaces beat one large one.
- [ ] **D:** depend on interfaces (`OrderService` uses `IOrderRepository`).
- [ ] **Repository:** hides data access.
- [ ] **Factory:** creates objects for you.
- [ ] **Singleton:** one shared instance.
- [ ] **Adapter:** converts one interface into another that the caller expects.

---

## Day 5: HTML, CSS, JavaScript, TypeScript

### 11. HTML5, CSS3, Bootstrap
- [ ] **Semantic elements?** `header`, `nav`, `main`, `section`, `footer`: tags that describe meaning.
- [ ] **What is ARIA?** Attributes that help screen readers.
- [ ] **Box model?** Content, padding, border, margin.
- [ ] **Flexbox vs grid?** One direction vs rows and columns.
- [ ] **Media query?** CSS that applies at certain screen sizes.
- [ ] **Bootstrap grid?** 12 columns inside `container` and `row`; breakpoints sm, md, lg, xl, xxl.

### 12. JavaScript
- [ ] **var, let, const?** var is function-scoped; let and const are block-scoped; const can't be reassigned.
- [ ] **== vs ===?** `==` converts types first; `===` does not.
- [ ] **Closure?** A function that remembers variables from where it was created.
- [ ] **Hoisting?** Declarations are processed first; let and const can't be used before their line.
- [ ] **Scope chain?** Names are looked up in the current scope, then outer ones.
- [ ] **Event delegation?** One listener on a parent handles its children's events.
- [ ] **DOM traversal?** Moving between elements with `parentElement`, `children`, `closest`.
- [ ] **Spread vs rest?** `...` expands values, or collects them.
- [ ] **Destructuring?** `const { name } = user;`
- [ ] **Callback, Promise, async/await?** Three ways to handle later results; use try/catch with await.
- [ ] **Does `fetch` fail on 404?** No. Check `response.ok`.
- [ ] **JSON methods?** `JSON.parse`, `JSON.stringify`; reshape data with `map`, `filter`, `reduce`.

### 13. TypeScript
- [ ] **interface vs type?** Both describe shapes; interfaces can be extended and merged, types can express unions.
- [ ] **Union vs intersection?** `A | B` is either; `A & B` is both.
- [ ] **Enum and type inference?** Named constants; the compiler works out types itself.
- [ ] **implements vs extends?** Follow a contract vs inherit code.
- [ ] **Abstract class?** A base class that can't be created directly.
- [ ] **Access modifiers?** public, private, protected.
- [ ] **Generics?** Types as parameters, such as `Array<T>`.
- [ ] **Utility types?** `Partial`, `Pick`, `Omit`, `Readonly`, `Record`.
- [ ] **Type guard?** A check that narrows a type, such as `typeof`.
- [ ] **Discriminated union?** A union told apart by a common field.
- [ ] **Module declaration?** Describes types for code that has none.
- [ ] **Decorator?** `@Component`, `@Injectable`: adds metadata to a class, method or property.

**Practise:** write a closure, fetch your menu API with async/await, and create one generic function.

---

## Day 6: Angular and full stack

### 14. Angular
**Know:** CLI, structure, modules, components, templates, binding, Input/Output, lifecycle hooks, ViewChild, content projection, directives, pipes, DI, interceptors, routing, lazy loading, RxJS, HttpClient, forms, state, NgRx, standalone, signals, change detection, AI code review.
**ArshCafe:** `restaurant-ui/src/app`

- [ ] **Four bindings?** `{{ }}`, `[property]`, `(event)`, `[(ngModel)]`.
- [ ] **Input and Output?** Data from parent to child; events from child to parent.
- [ ] **Lifecycle hooks?** `ngOnInit`, `ngOnChanges`, `ngAfterViewInit`, `ngOnDestroy`.
- [ ] **ViewChild and content projection?** Access a child element; `<ng-content>` places the parent's markup inside.
- [ ] **Structural vs attribute directive?** Adds or removes elements (`@if`, `@for`) vs changes their look or behaviour.
- [ ] **What is a pipe?** Formats a value in a template (`date`).
- [ ] **providedIn: 'root'?** One service instance for the whole app.
- [ ] **What is an interceptor?** Code run on every HTTP request; yours adds the token.
- [ ] **What is a route guard?** Decides whether a page may open. The API must still check.
- [ ] **Route params and nested routes?** Values such as `/order/:id`; child routes inside a page.
- [ ] **Lazy loading?** Loads a page's code only when visited (`loadComponent`).
- [ ] **Subject vs BehaviorSubject?** BehaviorSubject keeps the latest value for new subscribers.
- [ ] **map, filter, switchMap, mergeMap, combineLatest?** Transform; keep some; switch to the newest request and cancel the old; run all together; join latest values.
- [ ] **How do you avoid memory leaks?** Use the `async` pipe or `takeUntilDestroyed`.
- [ ] **Template-driven vs reactive forms?** Logic in HTML vs in TypeScript (yours). `FormArray` holds a variable list.
- [ ] **Service state vs NgRx?** A service is enough for small apps (your cart); NgRx (Store, Actions, Reducers, Effects) suits large shared state.
- [ ] **What is a signal?** A value that updates the screen when it changes; `computed` derives from it.
- [ ] **Standalone component?** Needs no NgModule.
- [ ] **Change detection?** How Angular updates the screen; `OnPush` checks less often.

### 15. Angular testing
Your syllabus says Jasmine and Karma, but **your project uses Vitest**. Say so if asked. The `describe`, `it`, `expect` style is similar.

- [ ] **TestBed?** Sets up Angular for a test.
- [ ] **Spy?** Records calls to a function.
- [ ] **Shallow vs deep testing?** Without child components vs with them.
- [ ] **How do you test HTTP calls?** `HttpTestingController` (`provideHttpClientTesting`, formerly `HttpClientTestingModule`).

**Assessment 4:** Angular app with routing, service state, forms and component tests.

### 16. Full-stack integration
- [ ] **Trace a request.** Form → service → controller → service → EF Core → database → response → Observable → screen.
- [ ] **Why a proxy?** In development the browser sees one origin, so no CORS problem.
- [ ] **Auth flow?** Login → token stored → interceptor adds header → guard protects pages → API checks roles.
- [ ] **Error flow?** API validation error → error interceptor → message on screen.
- [ ] **Environments?** Development, Staging, Production; Angular uses `environment.ts` files.

**Practise:** add `@Input`/`@Output` to a small child component, then explain "place order" from button to database.

---

## Day 7: Architecture, cloud, AI, Agile and mock viva

### 17. Microservices
- [ ] **Monolith vs microservices?** One deployable app vs small independent services. Start with a monolith unless scale or teams need more.
- [ ] **Domain-driven design?** Design around business areas.
- [ ] **API gateway?** One entry point (Ocelot, YARP).
- [ ] **Service discovery and load balancing?** Finding services; spreading requests between copies.
- [ ] **Sync vs async communication?** REST waits for a reply; messaging (RabbitMQ, Azure Service Bus) does not. Event-driven services react to events.

### 18. Docker and CI/CD
- [ ] **Image vs container?** Template vs running instance.
- [ ] **Dockerfile and multi-stage build?** Build instructions; build with the SDK, run on the smaller runtime.
- [ ] **Docker Compose?** Runs several containers together.
- [ ] **CI vs CD?** Build and test every change; release it automatically.
- [ ] **Pipeline?** Build → test → scan → deploy (GitHub Actions: workflow, job, step).
- [ ] **Pod, deployment, service?** Smallest unit; manages pod copies; stable network address.

### 19. Cloud
- [ ] **IaaS, PaaS, SaaS?** Rent machines; rent a platform; use software.
- [ ] **Key services?** Compute, storage, managed database (RDS), API gateway, serverless. Providers: AWS, Azure, GCP.

### 20. OWASP Top 10 (2025 list)
- [ ] Broken access control, security misconfiguration, software supply chain failures, cryptographic failures, injection, insecure design, authentication failures, software or data integrity failures, security logging and alerting failures, mishandling of exceptional conditions.
- [ ] **What changed from 2021?** Supply chain and exceptional conditions are new headings; server-side request forgery moved under broken access control.
- [ ] **How do you stop SQL injection?** Parameterised queries, as EF Core does.
- [ ] **What is XSS?** Running attacker script in a page. Angular escapes values by default.

### 21. AI-augmented development
- [ ] **LLM and NLP?** A model trained on text to generate language; processing human language.
- [ ] **AI vs agent vs agentic AI?** Answers; uses tools to do a task; plans and acts over many steps with less supervision.
- [ ] **Where does GenAI fit in the SDLC?** Requirements, design, code, tests, review, documentation.
- [ ] **Few-shot, persona, chain-of-thought?** Give examples; give a role; ask for step-by-step reasoning.
- [ ] **Context management?** Give the relevant files and constraints, and refine in steps.
- [ ] **Secure prompting and responsible use?** Never paste secrets or private data; review everything.
- [ ] **Copilot modes?** Ask, edit, agent, plan (names change, so check yours); it can also review code.

### 22. Agile
- [ ] **Sprint, standup, retrospective?** Short work cycle; daily sync; review of how to improve.
- [ ] **User story?** "As a customer, I want ... so that ..."
- [ ] **Estimation and Definition of Done?** Story points; the checklist a task must meet.
- [ ] **How do you raise a blocker?** Early: what's stuck, what you tried, what you need.
- [ ] **Good PR description?** What changed, why, and how it was tested.
- [ ] **Code review?** Comment on the code, not the person; accept feedback calmly.

### 23. Capstone and Assessment 5
Evaluated on validation, exception handling, logging, security and best practices. Be ready to show each in ArshCafe.

**Mock viva (last 2 hours):**
1. Demo ArshCafe in 5 minutes.
2. Walk through the code for one order.
3. Answer 30 random questions from this file.
4. Retry every box still unticked.
