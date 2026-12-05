# Clean Code Rules

Always write clean code, following these best practices. They apply to all new and changed code; when you touch existing code that breaks them, fix it within the scope of the change.

- **Naming:** descriptive, intention-revealing names. PascalCase for types, methods and properties, camelCase for locals and parameters, `I` prefix for interfaces. No abbreviations or one-letter names (e.g. `products`, not `p`).
- **Small, single-purpose units:** each method does one thing. Each class has one responsibility. Keep business logic in Services, data access in Repository, and only HTTP concerns (mapping, status codes) in controllers.
- **Dependency injection only:** take dependencies through the constructor as `private readonly` fields. Never `new` up services, and never store them in `static` fields (e.g. `UsersController` currently creates `new PasswordsService()`; register it and inject it instead).
- **Async all the way:** use `async`/`await` end to end with `Async`-suffixed EF calls. Never block with `.Result` or `.Wait()`.
- **No magic values:** put constants in named `const` fields or configuration (`appsettings.json`), and read configuration through typed options where practical.
- **Error handling:** throw specific exception types (custom ones where meaningful), not bare `Exception`. Don't swallow exceptions, and log errors with `ILogger`.
- **Null safety:** respect `<Nullable>enable</Nullable>`. Annotate nullable returns (`Task<User?>`) and handle nulls explicitly.
- **DTOs at the boundary:** controllers accept and return DTOs, never entities, and map with AutoMapper.
- **No dead code:** no commented-out code, unused `using`s, unused fields or leftover template comments.
- **DRY:** extract repeated logic, such as the duplicated password-strength check in `UsersController`, into one shared method or service.
- **Readability:** consistent formatting and indentation. Use early returns instead of deep nesting, and write comments only to explain *why*, not *what*.
