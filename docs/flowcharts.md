# Restaurant Management: Flow Charts (viva notes)

Swiggy example used throughout: you open the app, log in, add biryani to the cart and tap **Place Order**.

---

## 1. The big picture

```
Angular (frontend)  ->  API (backend)  ->  EF Core  ->  SQL Server (database)
  what you see          the rules          translator    where data lives
```

**Opening the menu, step by step**

1. You open the menu page in Angular.
2. Angular sends `GET /api/v1/menuitems`.
3. The controller receives it and asks the service.
4. The service asks EF Core: `_db.MenuItems...`.
5. EF Core creates SQL and sends it to SQL Server.
6. SQL Server returns rows.
7. EF Core turns the rows into `MenuItem` objects.
8. The API sends them back as JSON.
9. Angular shows them as cards.

**Interview line:** "The Angular app calls the REST API over HTTP. The controller passes the request to a service, and the service uses EF Core's DbContext to query SQL Server. EF Core converts my C# LINQ into SQL and maps the rows back to objects."

---

## 2. Login

```
 [Angular: Login page]
   user types username + password
            |
            v
   POST /api/auth/login
            |
            v
 [AuthController] --> [AuthService.LoginAsync]
            |
            v
   Find user in database (EF Core -> SQL Server)
            |
      user found?
      /         \
    NO           YES
     |            |
  return 401      v
  "wrong      Check password (hash compare)
   login"          |
              password OK?
              /         \
            NO           YES
             |            |
          return 401      v
                    Create JWT token containing:
                    user id, name, role, customerId
                    signed with the secret key
                          |
                          v
                 Send back token + role + expiry
                          |
                          v
 [Angular] saves token + role in sessionStorage
```

**Swiggy:** the app checks who you are and gives you a "wristband" (the token).

---

## 3. Add to cart (frontend only)

```
 [Menu page] --> tap "Add" --> [CartService keeps items in memory]
```

No server and no database are involved until checkout.

---

## 4. Place order

```
 [Angular: Cart page]  user taps "Checkout"
            |
      has token? ------ NO ----> go to Login page (cart is kept)
            |
           YES
            |
      is a customer? --- NO ---> show "Only customers can order"
            |
           YES
            |
            v
   JWT interceptor adds:  Authorization: Bearer <token>
            |
            v
   POST /api/my-orders   { items: [ {menuItemId, quantity}, ... ] }
            |
            v
 [API pipeline]  CORS -> Authentication (is the token real?) -> Authorization (role = Customer?)
            |
            v
 [MyOrdersController.PlaceMine]
   reads customerId from the TOKEN (never from the request body)
            |
            v
 [OrderService.PlaceOrderAsync]   the business rules:
   1. at least one item?         NO -> 400 Bad Request
   2. quantity > 0?              NO -> 400 Bad Request
   3. customer exists?           NO -> 400 Bad Request
   4. all menu items exist?      NO -> 400 Bad Request
   5. all items available?       NO -> 409 Conflict (and a warning is logged)
            |
           all OK
            v
   Build the order: copy prices from the database, add up the total
            |
            v
 +--------- TRANSACTION (EF Core) ---------+
 |  save order      -> gets an Id          |
 |  set OrderNumber = ORD-00005            |
 |  save again                             |
 |  COMMIT (if anything fails: ROLLBACK)   |
 +-----------------------------------------+
            |
            v
   Log: "Order ORD-00005 placed for customer 3"
            |
            v
   Return 201 Created + the order
            |
            v
 [Angular] clears the cart, goes to "My Orders" page
```

**Why it is built this way**

- **customerId comes from the token:** a user cannot place an order as someone else.
- **Prices come from the database:** a user cannot change the price in the request.
- **The transaction is all or nothing:** if the second save fails, the first is undone, so there is never an order without its number.

**Interview line:** "The client sends the JWT with the order request. The API checks the token and role, the service validates the business rules, and EF Core saves the order inside a transaction, so it is either fully saved or not saved at all."

---

## 5. Role check (who can open what)

```
 User opens a page, for example /orders
            |
            v
 [Route guard in Angular]
            |
      has token? ---- NO ----> go to Login page
            |
           YES
            |
      staffGuard: is role Admin or Staff?
        /                    \
      NO (Customer)          YES
       |                      |
   go back to Menu       open Orders page
                              |
                              v
              Page calls the API (token attached)
                              |
                              v
 [API: [Authorize(Roles = ...)] checks the token again]
        /                    \
   wrong role              right role
       |                      |
   403 Forbidden          data returned
```

The Angular guard only gives a nicer experience. The API check is the real security, because anyone can fake the front end.

---

## 6. Logout

```
 User clicks "Logout"
            |
            v
 [AuthService.logout]
   POST /api/auth/logout    -> the server cancels the refresh token
   sessionStorage.clear()   -> token, refresh token and role are deleted
   role signal = null
            |
            v
 Guards see "no token" -> protected pages send you to Login
```

---

## 7. Token expired (automatic refresh)

```
 Access token is older than 60 minutes
            |
            v
 User opens a page -> API replies 401 Unauthorized
            |
            v
 [Error interceptor catches the 401]
            |
      is it a login/register/refresh/logout call? --- YES ---> pass the error on
            |
           NO
            |
      has a refresh token? --- NO ---> auth.logout(), go to Login page
            |
           YES
            |
            v
   POST /api/auth/refresh  { refreshToken }
        /                          \
   refresh fails                refresh works
   (expired / already used)     (new access token + new refresh token saved)
       |                              |
   auth.logout()                      v
   go to Login page            repeat the failed request with the new token
                                      |
                                      v
                               the user never notices
```

**Note:** a JWT cannot be cancelled, because the server does not remember it. That is why the access token is short-lived (60 minutes) and the long-lived refresh token (7 days) is stored (as a hash) in the database, where the server can cancel it. Logout cancels the refresh token on the server and clears the browser storage.

**Interview line:** "Login returns a signed JWT with the user's role and a refresh token. The Angular guards control navigation, and the API's role-based authorization is the real protection. When the JWT expires, the interceptor uses the refresh token to get a new one and repeats the request, so the user stays logged in. If the refresh fails, the user is logged out."

---

## 8. Versioning, paging and search

- **v1** keeps the old plain list, so the Angular app keeps working.
- **v2** returns paging information: `page`, `pageSize`, `totalCount`, `totalPages`, `items`.
- Example: `/api/v2/menuitems?search=chicken&isAvailable=true&page=2&pageSize=10`
- `pageSize` is capped at 50.

**Interview line:** "I kept v1 for existing clients and added v2 with paging, so nothing that already worked would break."

---

## 9. Refresh token: the backend flow

```
 POST /api/auth/refresh  { refreshToken: "long random text" }
            |
            v
 [AuthController.Refresh] --> [AuthService.RefreshAsync]
            |
            v
   Hash the text (SHA-256) and look it up in the RefreshTokens table
            |
      found, not used, not expired?
      /                    \
    NO                      YES
     |                       |
  return 401                 v
                      Mark the old token as used (RevokedAt = now)
                             |
                             v
                      Create a new access token (JWT)
                      Create a new refresh token, save only its hash
                             |
                             v
                      Return both to the client
```

- **Rotation:** each refresh token works only once, so a stolen old copy is useless (Swagger test: the second use returns 401).
- **Only the hash is stored.** If the database leaks, the tokens cannot be used.
- **The refresh token has no role information.** The JWT carries the role.
