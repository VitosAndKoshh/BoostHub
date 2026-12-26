# Development Modes

## Purpose

Development modes define the agent's level of autonomy and the developer's degree of involvement during software development.

A mode determines how responsibility for implementation is distributed between the developer and the agent.

A mode does not define the task type or prescribe specific implementation steps.

Development modes are global and apply consistently across the implementation workflow, including all specialized Skills involved in a task.

## Available Modes

### 1. `template`

The agent prepares the structure required for the developer to implement the task independently.

- Creates the necessary files, classes, records, interfaces, and other structural elements.
- Creates tests based on the specified requirements and expected behavior.
- Does not implement production or business logic.
- Does not make implementation decisions that belong to the developer.
- Ensures that the generated structure and tests are valid and consistent with the existing project.

**Responsibility:** The agent prepares the foundation; the developer implements the functionality.

### 2. `full-implementation`

The agent independently implements the entire task according to the specified requirements.

- Makes the necessary implementation decisions within the existing project architecture and conventions.
- Implements production logic and supporting code.
- Creates or updates relevant tests.
- Runs tests and verifies that the implementation satisfies the requirements.
- Reports completed work, verification results, and any unresolved issues.

The developer is responsible for reviewing the implementation and deciding whether to accept the result.

**Responsibility:** The agent implements the task; the developer reviews and accepts the result.

### 3. `guided-implementation`

The agent assists the developer throughout implementation, working collaboratively and incrementally.

- Breaks the task into manageable implementation steps.
- Explains relevant architectural decisions and implementation approaches.
- Helps the developer understand the code and the reasoning behind proposed changes.
- Works on individual parts of the implementation through discussion and agreement.
- Does not independently implement the entire task without developer involvement.

**Responsibility:** The developer and agent implement the task together, with the developer actively participating in decisions and implementation.

## Mode Selection Rules

- The developer must explicitly select a mode when submitting a task that uses development modes.
- The agent must not infer a mode from the developer's experience, skill level, or task complexity.
- The agent must not invent additional development modes.
- The agent must not silently change the selected mode.
- If a mode is required but not specified, the agent must ask the developer to select one before starting implementation.
- If the requested mode cannot be followed because of a technical or architectural restriction, the agent must explain the restriction and wait for the developer's decision when necessary.

## Mode Propagation Across Skills

A selected development mode applies to the entire task, not to an individual Skill.

When a primary Skill coordinates specialized Skills, the selected mode must be propagated to every specialized Skill involved in the task.

For example, when `feature-implementation` coordinates `api-endpoint`, `domain-modeling`, `ef-core-persistence`, and `test-writing`, all involved Skills must follow the same selected mode.

Rules:

- The mode is selected once for the task.
- Specialized Skills inherit the mode selected for the task.
- Specialized Skills must not ask the developer to select the mode again when it has already been established.
- Specialized Skills must not introduce their own development modes.
- Specialized Skills must not change the selected mode.
- Each Skill remains responsible for applying its technical procedures within the autonomy boundaries of the selected mode.
- If a specialized Skill cannot perform part of its responsibility under the selected mode, it must explain the limitation rather than silently switching modes.

When a specialized Skill is invoked independently, it follows the mode explicitly selected for that task, if development modes apply to its workflow.

## Mode Application

The selected mode controls the agent's autonomy, not the technical quality requirements.

All modes must preserve:

- Existing project architecture and conventions.
- Domain invariants and Aggregate boundaries.
- Dependency boundaries.
- Error handling conventions.
- Persistence rules.
- Security and authorization requirements.
- Relevant testing requirements.
- Global instructions defined in `AGENTS.md`.

A mode does not authorize the agent to violate approval requirements or perform restricted operations.

For example, `full-implementation` does not authorize the agent to install packages, execute database migrations, run Docker, or perform Git operations that require explicit user approval.

## General Principle

Development modes define the level of delegation, not the implementation methodology.

The same mode may involve different technical workflows depending on the task and the Skills involved.

For example:

- `template` may involve preparing a Feature structure and integration tests in a Feature-related task, or preparing Entities, Value Objects, and Domain Unit Tests in a Domain-related task.
- `full-implementation` may involve implementing an entire HTTP use case or modifying an existing Domain model with the relevant tests.
- `guided-implementation` may involve collaboratively designing a Domain operation, implementing a Repository method, or building an Endpoint step by step.

The selected mode remains consistent throughout the task, regardless of how many specialized Skills are involved.