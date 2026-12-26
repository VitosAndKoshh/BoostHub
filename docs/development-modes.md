# Development Modes

## Purpose

Development modes define the agent's level of autonomy and the developer's degree of involvement during software development.

A mode determines **how responsibility for implementation is distributed** between the developer and the agent. It does not define the task type or prescribe specific implementation steps.

Each Skill that supports development modes must define its own supported modes and follow the corresponding global mode definitions.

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
- Reports completed work, test results, and any unresolved issues.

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

- The developer must explicitly select a mode when submitting a task to a Skill that supports development modes.
- The agent must not infer a mode from the developer's experience, skill level, or task complexity.
- Each Skill must explicitly declare its supported modes.
- A Skill must follow the global definition of each supported mode.
- If a requested mode is not supported by the selected Skill, the agent must inform the developer instead of improvising another workflow.
- If a mode is required but not specified, the agent must ask the developer to select one before starting the task.

## General Principle

Development modes define the **level of delegation**, not the implementation methodology.

The same mode may involve different workflows depending on the selected Skill.

For example, `template` may involve preparing a Feature structure and integration tests in a Feature-related Skill, while preparing Entities, Value Objects, and unit tests in a Domain-related Skill.