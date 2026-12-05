# REST API Rules

Always follow REST principles when writing or changing API code. They apply to all new and changed endpoints; when you touch an existing endpoint that breaks them, fix it within the scope of the change.

## URLs are resources

- Name resources with plural nouns, not verbs: `api/Orders`, `api/Products/{id}`. Never `api/GetOrders` or `api/Products/DeleteProduct`.
- Express relationships by nesting: `api/Users/{userId}/Orders`.
- Put the identity of a resource in the route (`{id}`), and put filtering, sorting and paging in the query string (`?minPrice=10&categoryIds=1&categoryIds=2`).
- An action that doesn't fit CRUD (such as `POST api/Users/login`) is acceptable as a `POST` sub-route. Keep these rare and model the action as a resource when it can be.

## HTTP methods carry the meaning

| Method   | Use for                              | Safe | Idempotent |
|----------|--------------------------------------|------|------------|
| `GET`    | Read a resource or a collection      | Yes  | Yes        |
| `POST`   | Create a new resource                | No   | No         |
| `PUT`    | Replace an existing resource fully   | No   | Yes        |
| `PATCH`  | Update part of a resource            | No   | No         |
| `DELETE` | Remove a resource                    | No   | Yes        |

A `GET` never changes data. The id of a `PUT`/`DELETE` comes from the route, not the body.

## Status codes match the outcome

- `200 OK`: successful `GET`, or an update that returns the resource.
- `201 Created`: successful `POST`, returned with `CreatedAtAction(...)` so the response has a `Location` header and the created resource.
- `204 No Content`: successful `PUT`/`PATCH`/`DELETE` with no body to return.
- `400 Bad Request`: invalid input (`[ApiController]` returns this automatically for failed validation attributes).
- `401 Unauthorized` / `403 Forbidden`: not logged in / not allowed. For a failed login, return `401`.
- `404 Not Found`: the requested resource does not exist. Do **not** use `204` for "not found".
- `409 Conflict`: the request conflicts with current state (e.g. the email already exists).
- An empty collection is not an error: return `200 OK` with `[]`.

Note: existing controllers return `204 NoContent()` when an item isn't found. New and changed code returns `404 NotFound()` instead.

## Representations

- Requests and responses are JSON DTOs, never entities.
- Return errors in a consistent shape: use `Problem(...)`, `ValidationProblem(...)`, `NotFound()`, `Conflict(...)` (ASP.NET Core's ProblemDetails) rather than plain strings.
- Bind parameters explicitly where it matters: `[FromRoute]`, `[FromQuery]`, `[FromBody]`.
- Document possible responses with `[ProducesResponseType]` so Swagger shows them.

## Stateless

Each request carries everything the server needs to handle it. Don't keep per-client state on the server between requests (no static fields holding request data, no server-side session).
