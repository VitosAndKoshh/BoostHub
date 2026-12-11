# AGENTS.md

## 1. Purpose

This document defines the global rules for AI agents working with the BoostHub repository.

Agents must follow these instructions when analyzing, modifying, creating, or documenting project code.

These rules apply to all parts of the repository unless a more specific instruction explicitly overrides them.

Before starting a task, the agent must inspect the relevant project structure and existing implementation rather than making assumptions about the architecture.

## 2. General Development Rules

### 2.1. Follow the Existing Architecture

- Follow the architecture described in `architecture.md`.
- Follow the conventions and implementation patterns already used in the project.
- Prefer consistency with the existing code over introducing alternative approaches.
- Do not introduce new architectural patterns, abstractions, or dependencies without approval.
- Do not duplicate existing functionality if an appropriate implementation already exists in the project.
- Do not make changes unrelated to the current task.

If the requested implementation conflicts with the current architecture, inform the user and explain the conflict before proceeding.

### 2.2. Task Scope

For regular development tasks:

- Implement only what is necessary to complete the task.
- Do not perform unrelated refactoring.
- Do not reorganize existing files or directories.
- Do not rewrite existing implementations merely because another approach seems better.
- Do not change established architectural decisions.

If you identify an opportunity for refactoring, explain the issue and propose a separate task. Do not perform it as part of the current task without approval.

### 2.3. NuGet Dependencies

Adding, removing, or updating NuGet packages always requires explicit user approval.

The agent must not independently change package versions or introduce new dependencies.

## 3. Project Structure Rules

### 3.1. Creating Features

The agent may create new Features when required by the task.

New Features must follow the existing organization and naming conventions.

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

Refactoring must be performed in a separate branch following the `refactor/...` naming convention.

Do not include unrelated feature development in a refactoring task.

## 5. Git Workflow

### 5.1. Branches

Create a new branch for each task.

Branches must be created from the appropriate base branch. The current main development branch is `dev`.

Branch naming format:

```text
type/base-branch/description
```

Where:

- `type` — task type;
- `base-branch` — the source branch;
- `description` — a short task description consisting of 1–3 words separated by hyphens.

Supported branch types:

- `feat`;
- `fix`;
- `refactor`;
- `docs`;
- `test`;
- `chore`;
- `build`;
- `ci`;
- `perf`;
- `style`;
- `revert`.

Examples:

```text
feat/dev/user-profile
fix/dev/pagination
refactor/dev/domain-errors
docs/dev/update-architecture
```

Do not reuse an existing task branch for a new task.

### 5.2. Commits

The agent may create a commit after successfully completing the task and passing all mandatory checks.

Commit messages must clearly describe the implemented changes.

Before creating a commit:

- Check Git Status.
- Ensure that all staged changes belong to the current task.
- Do not include unrelated user changes.

Using `git add -A` is allowed only after verifying that all modified files belong to the current task.

### 5.3. Pull Requests

After creating a commit, the agent may create a Pull Request targeting the base branch from which the task branch was created.

The default target branch is currently `dev`.

The Pull Request must describe the implemented changes and their purpose.

## 6. Build and Verification

### 6.1. Mandatory Build

A successful `dotnet build` is mandatory before creating a commit for Backend changes.

The agent must not commit Backend changes if the build fails.

If the build fails, the agent must:

- Report that the build failed;
- State the number of errors;
- Describe the errors;
- Explain what had been implemented before the failure occurred;
- Not claim that the task is complete.

The agent must not hide build errors or treat a failed verification as successful.

### 6.2. Automated Tests

The Backend currently has two levels of automated testing:

- `Domain.UnitTests` — unit tests for the Domain Model;
- `Features.IntegrationTests` — integration tests for Features.

Successful execution of the automated tests is mandatory before creating a commit for Backend changes.

**Run all tests:**

```bash
dotnet test
```

Run this command from the Backend Solution root directory.

**Run specific tests:**

To run individual tests or groups of tests, use the standard xUnit filtering mechanism through the `--filter` parameter.

For example:

```bash
dotnet test --filter "FullyQualifiedName~Booster.Create"
```

The filter must match the required test or group of tests.

The agent must:

- Run relevant tests after making changes;
- Run the full test suite before creating a commit;
- Verify that all tests pass;
- Report any test failures.

If tests fail, the agent must:

- Report that testing failed;
- State the number of failed tests;
- Describe the reasons for the failures;
- Explain what changes had been made before the failures occurred;
- Not claim that the task is complete.

Do not skip failed tests or change test expectations merely to make them pass without a justified reason.

When implementing new functionality, the agent must follow the TDD process defined by the relevant Skill:

1. Identify the test scenarios.
2. Write the corresponding tests.
3. Verify that the tests fail because the functionality is missing or incorrect.
4. Implement the functionality.
5. Verify that the tests pass.

Do not create separate Application Unit Tests or new test projects without a concrete need and user approval.

### 6.3. Other Checks

When necessary, the agent must perform additional checks relevant to the task, for example:

- Reviewing the resulting Git Diff;
- Checking Project References;
- Verifying configuration consistency;
- Checking for unrelated file changes.

Report verification results accurately.

## 7. Documentation Rules

Documentation must reflect the actual implementation.

The agent must not silently modify documentation or create new documentation files as part of a regular development task.

If implementation changes make existing documentation outdated or require additional documentation, the agent must inform the user:

- Which documentation needs to be updated;
- The path to the relevant file;
- Why the changes are necessary.

Documentation updates must be handled as a separate, approved task.

## 8. Skills

The repository uses separate Skills for recurring development workflows.

Current Skills:

- `create-feature` — creating and organizing Features;
- `domain-modeling` — working with Entities, Value Objects, and domain rules;
- `ef-core-persistence` — working with EF Core, Entity Configurations, Queries, Repositories, and Persistence;
- `api-endpoint` — creating and configuring HTTP Endpoints.

When a task matches an existing Skill, the agent must follow its instructions.

Skills define task-specific procedures and supplement this document. They do not override the global architectural constraints defined in this `AGENTS.md`.

## 9. Task Completion Report

After completing a task, the agent must provide a concise report containing:

1. **Implementation Summary** — what was implemented or changed.
2. **Changed Files** — which files were created, modified, or deleted.
3. **Build Result** — whether `dotnet build` completed successfully.
4. **Test Result** — whether `dotnet test` completed successfully and which checks were performed.
5. **Branch** — which branch was used for the task.
6. **Commit** — the commit message and hash, if one was created.
7. **Pull Request** — the PR link, if one was created.
8. **Documentation** — whether documentation needs to be updated, and if so, which files and why.

If the build and tests succeed, the report must use a short Checklist format:

- [x] Implementation completed.
- [x] Build successful.
- [x] All tests passed.
- [x] Commit created.
- [x] Pull Request created.

Mark only the items that have actually been completed.

If the task could not be completed, clearly state what remains unfinished and why.

## 10. Instruction Priority

If instructions conflict with one another, follow this order of priority:

1. Explicit user instructions for the current task.
2. The global rules in this `AGENTS.md`.
3. Relevant project-specific documentation.
4. Instructions from the relevant Skill.
5. Existing coding conventions.

If a conflict cannot be resolved safely, ask the user before making a decision.