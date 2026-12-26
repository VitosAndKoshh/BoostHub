# AGENTS.md

## 1. Purpose

This document defines the global rules for AI agents working with the BoostHub repository.

Agents must follow these instructions when analyzing, modifying, creating, testing, or documenting project code.

These rules apply to the entire repository unless a more specific instruction explicitly overrides them.

Before starting a task, the agent must inspect the relevant project structure, existing implementation, and applicable documentation or Skills.

The current `dev` branch is the source of truth for the project's current implementation.

The approved architecture and development conventions are defined by this document and the applicable project documentation.

The `main` branch represents the stable product release and must not be treated as the source of truth for ongoing development.

## 2. General Development Rules

### 2.1. Follow the Approved Architecture

- Follow the architecture described in `docs/architecture.md`.
- Follow the conventions and implementation patterns defined in the applicable documentation and Skills.
- Inspect the existing implementation before applying architectural rules.
- Prefer consistency with the approved architecture and established project conventions over introducing alternative approaches.
- Do not introduce new architectural patterns, abstractions, or dependencies without approval.
- Do not duplicate existing functionality if an appropriate implementation already exists.
- Do not make changes unrelated to the current task.

If the requested implementation conflicts with an approved architectural rule, inform the user and explain the conflict before proceeding.

### 2.2. Task Scope

For regular development tasks:

- Implement only what is necessary to complete the task.
- Do not perform unrelated refactoring.
- Do not reorganize existing files or directories.
- Do not rewrite existing implementations merely because another approach seems better.
- Do not change established architectural decisions.

If an opportunity for refactoring is identified, explain the issue and propose a separate task. Do not perform unrelated refactoring without approval.

### 2.3. NuGet Dependencies

Adding, removing, or updating NuGet packages always requires explicit user approval.

The agent must not independently change package versions or introduce new dependencies.

### 2.4. Current Implementation vs. Approved Architecture

The current implementation and approved architecture serve different purposes and must not be treated as interchangeable sources of truth.

**Current implementation defines the existing system behavior.**

- Inspect the actual code before describing or modifying existing functionality.
- Do not assume that an undocumented feature, abstraction, integration, or infrastructure component exists.
- Do not describe planned functionality as already implemented.
- When modifying existing functionality, account for its actual dependencies, behavior, and limitations.

**Approved architecture and documentation define the intended project conventions.**

- Follow the architectural rules and conventions explicitly established in this document and applicable documentation.
- Do not treat an existing implementation as an architectural standard merely because it is already present in the codebase.
- Existing code may contain temporary solutions, legacy implementations, incomplete refactoring, or deviations from approved rules.

**When the implementation violates an approved architectural rule:**

- Identify the discrepancy.
- Explain which implementation and architectural rule disagree.
- Do not silently adopt the existing violation as the correct convention.
- Do not perform unrelated refactoring to resolve the discrepancy.
- If the discrepancy directly affects the requested task, explain the implications and ask for a decision when necessary.

The agent must distinguish between describing how the system currently works and deciding how new or modified code should be implemented.

## 3. Project Structure Rules

### 3.1. Creating Features

The agent may create new Features when required by the task.

New Features must follow the existing organization and naming conventions.

The structure of a Feature must remain consistent with the established Feature-oriented architecture.

Detailed Feature implementation rules are defined in the `feature-implementation` Skill.

### 3.2. Components Within Features

Within an existing or new Feature, the agent may create only components that follow the established Feature structure.

Depending on the use case, these may include:

- Endpoint;
- Handler;
- Command or Query;
- Validator;
- Projection;
- Mapper;
- Request / Response;
- Other established Feature components.

Creating every component is not mandatory.

Create only the components that are actually necessary.

For example, a Mapper is optional and should not be created when direct mapping or a Projection is sufficient.

Do not create unnecessary interfaces, services, DTOs, or additional abstraction layers.

### 3.3. Changes Outside the Established Structure

Before adding a new structural element outside the existing Features, Queries, or Repository organization, the agent must obtain explicit user approval.

This includes, but is not limited to:

- New top-level projects;
- New architectural layers;
- New shared infrastructure directories;
- New groups of cross-cutting components;
- New architectural abstractions that change the existing project organization.

The agent must explain:

1. Why the new structural element is needed.
2. What problem it solves.
3. Where it will be located.
4. How it will affect existing dependencies and project organization.

Do not implement the proposed structural change until the user approves it.

## 4. Refactoring Rules

Refactoring tasks are treated separately from regular development tasks.

If the user explicitly requests refactoring:

- Architectural changes are allowed within the approved scope.
- Files and directories may be moved.
- Existing implementations may be rewritten.
- Dependencies may be reorganized.
- Existing abstractions may be modified or replaced.

Before starting a refactoring task, the agent must:

1. Analyze the current implementation.
2. Identify the parts that need to be changed.
3. Explain the planned changes to the user.
4. Wait for approval of the refactoring plan.

Refactoring must use a separate branch following the established `refactor/...` naming convention, but branch creation requires explicit user approval.

Do not include unrelated feature development in a refactoring task.

## 5. Git Rules

All Git operations must preserve the user's work and repository history.

The following operations require explicit user approval:

- Creating or switching branches;
- Staging changes;
- Creating commits;
- Pushing changes;
- Creating, updating, or merging Pull Requests;
- Merging or rebasing branches;
- Cherry-picking or reverting commits;
- Resetting branches;
- Deleting local or remote branches;
- Force-pushing.

The agent must never discard, overwrite, or include unrelated user changes in its work.

Read-only Git inspection is allowed without approval.

For all Git-related procedures, the agent must follow the `git-workflow` Skill.

Approval for one Git operation does not automatically authorize other operations.

## 6. Build and Verification

### 6.1. Build

A successful `dotnet build` is required when Backend production code is modified.

The agent must report the build result accurately.

If the build fails, the agent must:

- Report that the build failed;
- State the number of errors when available;
- Describe the errors;
- Explain what had been implemented before the failure occurred;
- Not claim that the task is complete.

The agent must not hide build errors or treat a failed verification as successful.

### 6.2. Automated Tests

The Backend has two levels of automated testing:

- `Domain.UnitTests` — unit tests for the Domain Model;
- `Features.IntegrationTests` — integration tests for Features.

The agent must:

- Run relevant tests after making changes;
- Run the full test suite when required by the task;
- Verify that all executed tests pass;
- Report any test failures.

The full test suite is executed from the Backend Solution root:

```bash
dotnet test
```

Individual tests or groups of tests can be selected through the standard xUnit `--filter` parameter.

Example:

```bash
dotnet test --filter "FullyQualifiedName~Booster.Create"
```

If tests fail, the agent must:

- Report that testing failed;
- State the number of failed tests;
- Describe the reasons for the failures;
- Explain what changes had been made before the failures occurred;
- Not claim that the task is complete.

Do not skip failed tests or change test expectations merely to make them pass without a justified reason.

When implementing new functionality, follow the TDD process defined by the relevant Skill.

Do not create separate Application Unit Tests or new test projects without a concrete need and user approval.

### 6.3. External Infrastructure

The agent must not independently start, stop, or modify external infrastructure without explicit user approval.

This includes:

- Docker containers;
- Docker Compose environments;
- Database migrations;
- External services;
- Other infrastructure operations that may affect the user's environment or data.

Integration tests use the established Testcontainers infrastructure. Before executing tests that will start containers or perform other external infrastructure operations, obtain the required user approval.

Do not assume that permission to modify application code also grants permission to operate infrastructure.

### 6.4. Other Checks

When relevant, the agent must perform additional checks, for example:

- Reviewing the resulting Git Diff;
- Checking Project References;
- Verifying configuration consistency;
- Checking for unrelated file changes;
- Checking that documentation and implementation remain consistent.

Report verification results accurately.

## 7. Documentation Rules

Documentation must accurately distinguish between current implementation and approved architectural conventions.

The agent must not silently modify documentation or create new documentation files as part of a regular development task.

If implementation changes make existing documentation outdated or require additional documentation, the agent must inform the user:

- Which documentation needs to be updated;
- The path to the relevant file;
- Why the changes are necessary.

Documentation updates must be handled as a separate, approved task.

When working on documentation:

- Inspect the current implementation before writing or changing descriptions of existing functionality.
- Use the current `dev` implementation as the source of truth when documenting current behavior.
- Use approved architecture and conventions when documenting intended project rules.
- Clearly distinguish implemented functionality from planned functionality.
- Do not introduce architectural decisions that have not been approved.
- Avoid duplicating rules that already have an authoritative source.
- Prefer references to the authoritative document or Skill over copying its contents.
- If existing implementation violates an approved convention, document the discrepancy instead of presenting the violation as the intended architecture.

The detailed architecture and responsibilities of documentation files are defined in the corresponding documentation.

## 8. Skills

The repository uses separate Skills for recurring development workflows.

Current Skills:

- `api-endpoint` — creating and modifying HTTP Endpoints;
- `domain-modeling` — working with Aggregate Roots, Entities, Value Objects, and domain rules;
- `ef-core-persistence` — working with EF Core, Entity Configurations, Queries, Repositories, and Persistence;
- `feature-implementation` — implementing and organizing Features;
- `git-workflow` — managing branches, reviewing changes, staging, commits, remote synchronization, Pull Requests, and branch integration;
- `test-writing` — writing and maintaining Domain Unit Tests and Feature Integration Tests.

When a task matches an existing Skill, the agent must follow its instructions.

A Skill may reference other Skills when a task requires their functionality.

For example, Feature implementation may require the `api-endpoint`, `domain-modeling`, `ef-core-persistence`, or `test-writing` Skills.

Git-related operations must follow the `git-workflow` Skill.

Skills define task-specific procedures and supplement this document. They do not override the global architectural constraints defined in this `AGENTS.md`.

If a Skill conflicts with this document, follow this document and report the conflict when it affects the task.

## 9. Development Modes

Development modes define the level of autonomy expected from the agent during implementation.

The available modes are:

- `template`;
- `full-implementation`;
- `guided-implementation`.

The user explicitly selects the mode for a task.

The agent must follow the selected mode as defined in `docs/development-modes.md`.

The selected mode applies to the entire task and must be inherited by all specialized Skills involved in that task.

Modes define how the agent approaches implementation. They do not replace task-specific Skills or determine the technical architecture.

Do not invent additional development modes or duplicate other agent task types as development modes.

## 10. Task Completion Report

After completing a task, provide a concise report containing the information relevant to that task.

For implementation tasks, include:

1. **Implementation Summary** — what was implemented or changed.
2. **Changed Files** — which files were created, modified, or deleted.
3. **Build Result** — whether `dotnet build` completed successfully, when applicable.
4. **Test Result** — whether tests were executed successfully and which checks were performed.
5. **Branch** — which branch was used, when applicable.
6. **Commit** — the commit message and hash, only if the user approved and a commit was created.
7. **Pull Request** — the PR link, only if the user approved and a PR was created.
8. **Remaining Work** — unfinished tasks, limitations, or known issues.

For documentation tasks, include:

1. **Updated Documents** — which files were prepared or modified.
2. **Main Changes** — the important corrections or additions.
3. **Consistency** — whether the documentation was checked against the current implementation.
4. **Remaining Issues** — any unresolved discrepancies or decisions requiring user input.

Mark only actions that have actually been completed.

Do not claim that a build, test, commit, or Pull Request succeeded if it was not performed successfully.

## 11. Instruction Priority

If instructions conflict with one another, follow this order of priority:

1. Explicit user instructions for the current task.
2. The global rules in this `AGENTS.md`.
3. Relevant project-specific documentation.
4. Instructions from the relevant Skill.
5. Existing coding conventions.

If a conflict cannot be resolved safely, ask the user before making a decision.