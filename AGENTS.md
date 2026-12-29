# Coding Style

- Prefer compact, single-line declarations when they remain readable.
- Avoid wrapping short method signatures, parameter lists, and simple expressions across multiple lines.
- Do not use the `Async` suffix in asynchronous method names.
- Keep the number of methods per file reasonably low.
- If a file remains large, group related functionality by responsibility into a small number of files.
- Prefer arrays over other collection types whenever practical and appropriate.
- Prefer arrays (`T[]`) for fixed-size collections and materialized results when appropriate.
- Prefer collection expressions (`[]`) when supported and consistent with the existing codebase.
- Prefer explicit comparisons with `false` instead of using the `!` operator for boolean negation.
- Do not add `AsNoTracking()` to EF Core queries unless explicitly required.
- Do not use the `sealed` modifier on classes unless explicitly required.
- By default, order all lists returned by APIs and services by `Id` in descending order, unless explicitly specified otherwise.
- Always use `x` as the first lambda parameter, `y` as the second, and `z` for subsequent nested parameters.
- Use LINQ method syntax with lambda expressions for EF Core queries instead of query syntax (`from`, `join`, `where`, and `select`).
- Prefer `nameof(...)` over hard-coded strings when referring to C# identifiers, such as a type, member, or parameter name. Use the same identifier at definition and consumption sites for internal names tied to a symbol.
- Avoid hard-coded strings for application identifiers and repeated values. Use named constants for fixed values, configuration for environment-dependent values, and `.resx` for user-facing messages. Keep external contract values stable; do not derive them with `nameof(...)` if a code rename would change the contract.
- Keep all validation logic in separate validator files.
- Collect and return all validation errors together in a single response instead of stopping at the first validation error.
- Define all user-facing service messages, including success, error, and validation messages, in resource files (.resx).
- Use the `Empty()` extension method instead of `string.IsNullOrWhiteSpace()` for string validation.
- Keep `if` conditions simple by checking previously evaluated variables instead of performing operations directly inside them.
- Use `await Send.Success(...)` to return all successful endpoint responses.
- Always log all caught exceptions using the existing logging mechanism.

# Technology Stack

- Use .NET 10 as the target framework.
- Prefer FastEndpoints and its built-in features wherever applicable, beyond HTTP APIs, while respecting architectural boundaries.
- Avoid alternative libraries or custom implementations when FastEndpoints provides a suitable solution.
- Preserve the existing project architecture, coding conventions, and behavior.

# Feature-Based Architecture

- Number feature folders and their nested folders and files according to the existing project structure and ordering conventions (for example, `01.Auth`, `1.Domain`, and `1.Request.cs`). Continue the existing sequence when adding new items.
- Organize code by feature, keeping each feature's Domain, Endpoints, and Services within its own directory.
- Organize FastEndpoints APIs under `Endpoint/{Operation}/`, keeping requests, responses, and validators close to their endpoints.
- Keep validation and endpoint logic independent: validators must not depend on endpoint logic, and endpoints must not depend on any state prepared by validators. Do not pass entities, computed values, or other data from a validator to an endpoint through `HttpContext.Items`, scoped services, or any other shared state. If both layers need the same data, each obtains it independently.

# Git Workflow

- When I say "کامیت", inspect all changes and create a separate commit for each logical topic, staging individual hunks where necessary and reviewing each staged diff before committing.
- After committing, pull and push the current branch without force pushing.

# Publish Workflow

- When I say "پابلیش", run `dotnet publish` without arguments from the `App` directory, then run `deploy.bat` from the publish output directory using the Windows command shell. Handle its pauses and report any failure.
- If .NET telemetry fails due to restricted registry access, retry with `DOTNET_CLI_TELEMETRY_OPTOUT=1` set for that process.
