# AGENTS.md

## 1. Purpose

This document defines the global rules for AI agents working with the BoostHub repository.

Agents must follow these instructions when analyzing, modifying, creating, or documenting project code.

The rules apply to all parts of the repository unless a more specific instruction explicitly overrides them.

Before starting a task, the agent must inspect the relevant project structure and existing implementation instead of making assumptions about the architecture.

## 2. General Development Rules

### 2.1. Follow the Existing Architecture

- Follow the architecture documented in `architecture.md`.
- Follow the conventions and implementation patterns already established in the project.
- Prefer consistency with existing code over introducing alternative approaches.
- Do not introduce new architectural patterns, abstractions, or dependencies without approval.
- Do not duplicate existing functionality when an appropriate implementation already exists.
- Do not make unrelated changes outside the task scope.

If the requested implementation conflicts with the current architecture, inform the user and explain the conflict before proceeding.

### 2.2. Task Scope

For regular development tasks:

- Implement only what is required by the task.
- Do not perform unrelated refactoring.
- Do not reorganize existing files or directories.
- Do not rewrite existing implementations simply because another approach seems preferable.
- Do not change established architectural decisions.

If a refactoring opportunity is discovered, explain the issue and propose a separate refactoring task. Do not perform it as part of the current task without approval.

### 2.3. NuGet Dependencies

Adding, removing, or updating NuGet packages always requires explicit user approval.

The agent must not modify package versions or introduce new package dependencies independently.

## 3. Project Structure Rules

### 3.1. Creating Features

The agent is allowed to create new Features when required by the task.

New Features must follow the existing Feature organization and naming conventions.

### 3.2. Components Inside Features

Inside an existing or newly created Feature, the agent may create only components consistent with the established Feature structure.

Depending on the use case, these may include:

- Endpoint;
- Handler;
- Command or Query;
- Validator;
- Projection;
- Mapper;
- Request / Response;
- other already established Feature components.

Only create components that are actually necessary.

For example, a Mapper is optional and must not be created when direct mapping or Projection usage is sufficient.

Do not create unnecessary interfaces, services, DTOs, or additional abstraction layers.

### 3.3. Changes Outside the Established Structure

The agent must ask for explicit user approval before introducing a new structural element outside the established Feature, Queries, or Repository areas.

This includes, but is not limited to:

- new top-level project directories;
- new architectural layers;
- new shared infrastructure directories;
- new cross-cutting component groups;
- new architectural abstractions that change the established project organization.

The agent must explain:

1. Why the new structural element is needed.
2. What problem it solves.
3. Where it will be located.
4. How it affects existing project dependencies and organization.

Do not implement the proposed structural change until the user approves it.

## 4. Refactoring Rules

Refactoring tasks are treated differently from regular development tasks.

When the user explicitly requests a refactoring:

- Architectural changes are allowed within the approved scope.
- Files and directories may be moved.
- Existing implementations may be rewritten.
- Dependencies may be reorganized.
- Existing abstractions may be changed or replaced.

Before starting the refactoring, the agent must:

1. Analyze the current implementation.
2. Identify the parts that need to be changed.
3. Explain the planned changes to the user.
4. Wait for the user's approval of the refactoring plan.

Refactoring must be performed in a dedicated branch following the `refactor/...` naming convention.

Do not include unrelated feature development in a refactoring task.

## 5. Git Workflow

### 5.1. Branching

Create a new branch for each task.

Branches must be based on the appropriate source branch. The current development branch is `dev`.

Branch naming format:

```text
type/base-branch/description
```

Where:

- `type` — task type;
- `base-branch` — source branch;
- `description` — short description of the task, consisting of 1–3 words separated by hyphens.

Supported branch types include:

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

The agent may create a commit after successfully completing the task and passing the required build.

Commit messages must clearly describe the implemented changes.

Before committing:

- Inspect the Git status.
- Verify that all staged changes belong to the current task.
- Do not include unrelated user changes.

Using `git add -A` is allowed only when the agent has verified that all changed files belong to the current task.

### 5.3. Pull Requests

After creating a commit, the agent may create a Pull Request targeting the source branch from which the task branch was created.

The current default target branch is `dev`.

The Pull Request must describe the implemented changes and their purpose.

## 6. Build and Verification

### 6.1. Mandatory Build

A successful `dotnet build` is mandatory before creating a commit for Backend changes.

The agent must not commit Backend changes if the build fails.

If the build fails, the agent must:

- report that the build failed;
- state how many errors occurred;
- describe the errors;
- explain what was implemented before the failure;
- avoid claiming that the task is complete.

The agent must not hide build errors or treat a failed build as successful verification.

### 6.2. Tests

The project currently has no automated test suite.

Do not assume that tests exist or introduce a new testing strategy without an explicit task or approval.

When an automated test suite is introduced in the future, successful test execution will also become a mandatory verification step before committing changes.

### 6.3. Other Verification

When appropriate, the agent should perform additional checks relevant to the task, such as:

- checking the resulting Git diff;
- verifying project references;
- checking configuration consistency;
- checking that no unrelated files were modified.

Report relevant verification results accurately.

## 7. Documentation Rules

Documentation must reflect the actual implementation.

The agent must not silently change documentation or create new documentation files as part of an ordinary feature task.

If an implementation change makes existing documentation outdated or requires additional documentation, the agent must report:

- which documentation needs updating;
- the relevant file path;
- why the change is necessary.

Documentation updates should be handled as a separate approved task.

## 8. Skills

The repository uses dedicated Skills for recurring development workflows.

Current Skills:

- `create-feature` — creating and organizing Features;
- `domain-modeling` — working with Entities, Value Objects, and domain rules;
- `ef-core-persistence` — working with EF Core, Entity Configurations, Queries, Repositories, and persistence;
- `api-endpoint` — creating and configuring HTTP Endpoints.

When a task matches an existing Skill, the agent must follow its instructions.

Skills provide task-specific procedures and complement this document. They do not override the global architectural constraints defined here.

## 9. Task Completion Report

After completing a task, the agent must provide a concise report containing the following information:

1. **Implementation summary** — what was implemented or changed.
2. **Changed files** — the files created, modified, or deleted.
3. **Build result** — whether `dotnet build` succeeded or failed.
4. **Branch** — the branch used for the task.
5. **Commit** — commit message and hash, if created.
6. **Pull Request** — PR link, if created.
7. **Documentation** — whether documentation needs updating and, if so, the relevant file paths and reasons.

When the build succeeds, the report should use a short checklist format:

- [x] Implementation completed.
- [x] Build succeeded.
- [x] Commit created.
- [x] Pull Request created.

Only mark items that were actually completed.

If the task could not be completed, clearly state what remains unfinished and why.

## 10. Priority of Instructions

When instructions conflict, follow this order:

1. Explicit user instructions for the current task.
2. Global rules in this `AGENTS.md`.
3. Relevant project-specific documentation.
4. Relevant Skill instructions.
5. Existing code conventions.

If a conflict cannot be resolved safely, ask the user before making a decision.