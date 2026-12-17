---
name: create-endpoint
description: Step-by-step workflow for adding a new API endpoint to this ASP.NET Core Web API (controller action + service + repository + DTOs + AutoMapper mapping + DI registration). Use this skill whenever the user asks to add, create or build an endpoint, route, API action, controller method, or a new GET/POST/PUT/DELETE for a resource (users, products, categories, orders, or a new one), even if they don't say "endpoint" explicitly, e.g. "let users delete their order" or "I need an API to get products by category".
---

# Create a new endpoint

This project is layered: `WebApi` (controllers, AutoMapper, DI) → `Services` → `Repository` → `Entities`, with request/response records in `DTOs`. A new endpoint usually touches every layer, so work through them in order and keep each layer to its own job. Also follow `.claude/rules/clean-code.md` and `.claude/rules/rest-api.md`.

## Step 1: Understand the request and read the existing code

Figure out the resource, the HTTP method, the route and what the endpoint should return. If any of this is unclear, ask.

Then read what already exists for that resource before planning anything:
- the entity in `Entities/` and its mapping in `Repositories/storeDBContext.cs`
- `I<X>Repository` / `<X>Repository` and `I<X>Service` / `<X>Service`
- the controller in `WebApi/Controllers/`
- existing DTOs in `DTOs/` and the mappings in `WebApi/AutoMapping.cs`
- the registrations in `WebApi/Program.cs`

## Step 2: Stop and plan the DTOs with the user

**Do not write any code yet.** The user wants to design every DTO together with you, because the DTO is the public contract of the endpoint and decides what data goes in and out. Do this every time, even when an existing DTO looks like it fits; in that case propose reusing it and let the user confirm.

Present a short proposal and wait for the user's answer:

- **Request DTO** (`From<X>DTO`), if the endpoint takes a body: fields, types and validation attributes (`[Required]`, `[EmailAddress]`, ...).
- **Response DTO** (`To<X>DTO`): fields and types. Point out what is deliberately left out (e.g. `Password`, navigation collections).
- **Flattened fields** that come from related entities (e.g. `CategoryName` from `Product.Category`). These need `ForCtorParam` in AutoMapper and an `Include` in the repository query.
- **Reuse vs. new**: which existing DTOs can be reused.

Example of the proposal format:

```
Proposed DTOs for GET api/Orders/user/{userId}:

Response: ToOrderDTO (reuse existing)
  record ToOrderDTO(int Id, DateOnly Date, decimal OrderSum, int UserId, Collection<ToOrderItemDTO> OrderItems)
  - OrderItems needs Include(o => o.OrderItems).ThenInclude(oi => oi.Product) for ProductName

No request DTO (userId comes from the route).

Does this look right, or would you like to change any fields?
```

Continue only after the user agrees on the DTOs. If they change them, update the plan and confirm again if anything is still open.

## Step 3: Implement, bottom-up

Work from the data layer up, so that each layer compiles against the one below it.

1. **Repository**: add the method to `I<X>Repository` and implement it in `<X>Repository`. Database calls are I/O, so make them `async` and use EF's `Async` methods (`FindAsync`, `ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`, `SaveChangesAsync`). Add `Include`/`ThenInclude` for any navigation data the DTO needs.
2. **Service**: add the method to `I<X>Service` and implement it in `<X>Service`. Business rules go here (e.g. checking that something exists or is unique). Services work with entities, not DTOs. Use `async`/`await` when the method calls something async; pure in-memory logic (like `PasswordsService`) can stay synchronous, since wrapping it in `Task` adds nothing.
3. **DI registration**: if you created a new repository or service, register it in `WebApi/Program.cs` with **`AddTransient<IInterface, Implementation>()`**, next to the existing registrations. All services in this project are transient, so stay consistent. Inject dependencies through the constructor into `private readonly` fields; never create them with `new`.
4. **DTOs**: add the agreed records to the matching file in `DTOs/` (positional `record`s, as in the existing files).
5. **AutoMapper**: add the mappings to `WebApi/AutoMapping.cs`. Since the DTOs are positional records, map flattened or renamed fields with `ForCtorParam("ParamName", opt => opt.MapFrom(...))`.
6. **Controller**: add the action to the resource's controller (or create `<X>Controller` with `[Route("api/[controller]")]` and `[ApiController]`). The action is `async Task<ActionResult<...>>`, accepts and returns DTOs only, and maps with `IMapper`. Design the route, HTTP method and status codes according to `.claude/rules/rest-api.md`, for example:
   - not found → `NotFound()` (404)
   - create → `CreatedAtAction(nameof(Get), new { id = ... }, dto)` (201)
   - update or delete with no body → `NoContent()` (204)
   - conflict such as a duplicate email → `Conflict(...)` (409)
   - invalid input → `BadRequest(...)` / `ValidationProblem(...)` (400)

## Step 4: Build and summarize

Run `dotnet build WebApi.slnx` and fix any errors. Then tell the user:
- the route and HTTP method of the new endpoint
- the files that changed, and what changed in each
- a sample request they can add to `WebApi/WebApi.http` or try in Swagger
