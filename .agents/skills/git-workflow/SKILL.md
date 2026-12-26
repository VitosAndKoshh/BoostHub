---
name: git-workflow
description: Git workflow for BoostHub. Use when creating or switching branches, reviewing changes, staging files, creating commits, pushing changes, creating or updating Pull Requests, merging branches, rebasing, resolving conflicts, or cleaning up branches.
---

# Git Workflow

## 1. Purpose

This Skill defines the Git workflow for the BoostHub repository.

It covers:

- Branch management;
- Change inspection;
- Staging;
- Commit creation;
- Remote synchronization;
- Pull Requests;
- Branch integration;
- Conflict resolution;
- Branch cleanup.

The global Git restrictions defined in the repository's `AGENTS.md` always apply.

**No Git operation that modifies repository history, changes remote state, or changes the user's working context may be performed without the required explicit user approval.**

## 2. General Rules

### 2.1. Inspect Before Acting

Before performing any Git operation:

1. Inspect the current branch.
2. Run `git status`.
3. Review relevant changes.
4. Identify untracked files.
5. Check whether the working tree contains unrelated user changes.
6. Verify the intended base branch and target branch when relevant.

Never assume that the working tree is clean.

Never assume that all existing changes belong to the current task.

### 2.2. Protect User Changes

The agent must preserve all unrelated user changes.

Do not:

- Discard changes that were not created by the current task.
- Overwrite user modifications.
- Stage unrelated files.
- Include unrelated changes in commits.
- Reset the working tree to make it clean.
- Use destructive Git commands to simplify the workflow.

If it is unclear whether a change belongs to the current task, ask the user.

### 2.3. Explicit Approval

The following operations require explicit user approval:

- Creating a branch;
- Switching branches;
- Staging changes;
- Creating commits;
- Pushing changes;
- Creating or updating Pull Requests;
- Merging branches;
- Rebasing branches;
- Cherry-picking commits;
- Reverting commits;
- Resetting branches;
- Deleting local or remote branches;
- Force-pushing.

Approval for one operation does not automatically authorize other operations.

For example, approval to create a commit does not authorize pushing it.

Read-only operations such as `git status`, `git diff`, `git log`, `git branch`, and inspection of remote information do not require approval.

## 3. Branch Management

### 3.1. Branch Naming Convention

Use the following format:

`type/base-branch/description`

Where:

- `type` identifies the task type;
- `base-branch` identifies the branch from which the task originates;
- `description` is a short description containing 1–3 words separated by hyphens.

Supported types:

| Type | Purpose |
|---|---|
| `feat` | New functionality |
| `fix` | Bug fixes |
| `refactor` | Code restructuring without changing intended behavior |
| `docs` | Documentation changes |
| `test` | Test-related changes |
| `chore` | Maintenance tasks |
| `build` | Build configuration changes |
| `ci` | CI/CD configuration changes |
| `perf` | Performance improvements |
| `style` | Formatting and style-only changes |
| `revert` | Reverting previous changes |

Examples:

```text
feat/dev/user-profile
fix/dev/pagination
refactor/dev/domain-errors
docs/dev/update-architecture
test/dev/order-creation
```

The current development branch is `dev`.

### 3.2. Base Branch Selection

Use `dev` as the default base branch for development tasks.

The `main` branch represents a stable product release and must not be used as the default base for ongoing development.

Before creating a branch:

1. Inspect the current branch.
2. Verify that the intended base branch exists.
3. Check whether the base branch is up to date when remote access is available.
4. Check whether the requested branch name already exists.
5. Identify uncommitted changes that could be affected by switching branches.

Do not automatically switch branches or update the base branch without approval.

### 3.3. Branch Reuse

Do not automatically reuse an existing task branch for a new task.

If a branch with the intended name already exists:

- Inspect its status and recent commits.
- Determine whether it belongs to the current task.
- Ask the user whether it should be reused or a different branch should be created.

Never overwrite or delete an existing branch to reuse its name.

## 4. Change Inspection

### 4.1. Review the Working Tree

Before staging or committing changes, inspect:

```bash
git status
git diff
git diff --stat
git ls-files --others --exclude-standard
```

Review both tracked and untracked files.

Do not rely exclusively on `git diff`, because it does not show untracked files.

### 4.2. Review the Final Changes

Before creating a commit:

- Inspect every modified file.
- Inspect every newly created file.
- Inspect deleted files.
- Verify that changes belong to the current task.
- Check for accidental formatting changes.
- Check for secrets, credentials, environment files, generated files, and other sensitive data.
- Verify that no unrelated user changes are included.

If the changes are too large to review reliably, split the task into smaller commits when appropriate.

### 4.3. Unexpected Changes

If unexpected changes appear:

1. Stop the Git operation.
2. Identify the affected files.
3. Determine whether they are user changes, generated changes, or task-related changes.
4. Inform the user.
5. Continue only after the situation is clear.

Do not automatically clean up unexpected changes.

## 5. Staging

### 5.1. General Rules

Stage only files that belong to the current task.

Prefer explicit file paths:

```bash
git add path/to/file1 path/to/file2
```

Avoid broad staging commands such as:

```bash
git add .
git add -A
```

These commands may include unrelated user changes.

They may only be used when the agent has verified that every affected change belongs to the current task and the user has approved staging.

### 5.2. Verify Staged Changes

After staging, inspect:

```bash
git status
git diff --cached
git diff --cached --stat
```

Verify that:

- Only intended files are staged.
- No unrelated changes are staged.
- No secrets or generated artifacts are included.
- The staged content matches the task requirements.

If unintended files are staged, do not unstage or modify them without considering whether they contain user changes. Ask for approval when necessary.

## 6. Commit Management

### 6.1. Commit Approval

Creating a commit always requires explicit user approval.

Before asking for approval, provide:

- A summary of the changes;
- The list of files to be committed;
- The proposed commit message;
- The result of relevant build and test checks.

Do not create a commit merely because implementation and verification are complete.

### 6.2. Commit Message Convention

Use Conventional Commits:

`type(scope): description`

Examples:

```text
feat(booster): add application approval
fix(order): correct dispute creation
refactor(domain): centralize aggregate mutations
test(offer): cover offer rejection
docs(architecture): update backend structure
chore(deps): update dependencies
```

Rules:

- Use lowercase types and scopes.
- Keep the description concise and meaningful.
- Use the imperative mood where practical.
- Do not end the subject with a period.
- Use the appropriate task type.
- Do not use vague messages such as `update`, `changes`, or `fix`.

Common commit types:

| Type | Purpose |
|---|---|
| `feat` | New functionality |
| `fix` | Bug fixes |
| `refactor` | Internal restructuring |
| `test` | Test changes |
| `docs` | Documentation |
| `chore` | Maintenance |
| `build` | Build-related changes |
| `ci` | CI/CD changes |
| `perf` | Performance improvements |
| `style` | Formatting-only changes |
| `revert` | Reverting previous changes |

### 6.3. Commit Execution

After approval:

1. Verify the current branch.
2. Verify staged changes.
3. Verify the proposed commit message.
4. Create the commit.
5. Inspect the resulting commit.
6. Run `git status`.
7. Report the commit hash and result.

Do not amend existing commits unless explicitly requested and approved.

Do not rewrite commit history without explicit approval.

## 7. Remote Synchronization

### 7.1. Fetch and Pull

Remote synchronization must be handled carefully.

Before fetching or pulling:

- Verify the remote repository.
- Verify the current branch.
- Inspect the working tree.
- Understand whether local changes could be affected.

Fetching remote information does not authorize merging or rebasing it into the current branch.

Pulling changes modifies the local branch and therefore requires explicit approval.

### 7.2. Push

Pushing requires explicit user approval.

Before pushing:

1. Verify the remote.
2. Verify the current branch.
3. Inspect the commits that will be pushed.
4. Verify that the intended commits belong to the current task.
5. Check whether the remote branch has diverged.
6. Confirm that the push target is correct.

Never force-push unless the user explicitly requests and approves it.

Prefer normal pushes.

If a push is rejected, inspect the reason and ask the user before attempting synchronization or history changes.

## 8. Pull Requests

### 8.1. General Rules

Creating or modifying a Pull Request requires explicit user approval.

The default target branch for development Pull Requests is `dev`.

Do not create a PR targeting `main` unless the user explicitly requests it.

### 8.2. Before Creating a PR

Verify:

- Source branch;
- Target branch;
- Commits included in the PR;
- Changed files;
- Build result;
- Test result;
- Whether the branch is up to date with the target branch;
- Whether the PR contains unrelated changes.

### 8.3. Pull Request Description

A PR description should include:

- Summary;
- Main changes;
- Relevant technical details;
- Tests performed;
- Known limitations or remaining work.

Do not claim that tests or checks passed unless they were actually executed successfully.

### 8.4. Updating an Existing PR

Before modifying an existing PR:

- Inspect its current title and description.
- Review its source and target branches.
- Understand the existing changes.
- Ensure the new changes belong to the same task.

Do not silently repurpose an existing PR for unrelated work.

## 9. Branch Integration

### 9.1. Merge

Merging branches requires explicit user approval.

Before merging:

- Inspect both branches.
- Verify the intended merge direction.
- Review the commits being integrated.
- Check for potential conflicts.
- Verify relevant tests and build results.

Do not merge unfinished or unrelated work.

### 9.2. Rebase

Rebasing requires explicit user approval.

Before rebasing:

- Inspect the branch history.
- Identify commits that will be replayed.
- Verify the target base.
- Check whether the branch has already been shared remotely.

Never rebase shared history without explicit approval.

### 9.3. Cherry-pick

Cherry-picking requires explicit user approval.

Before cherry-picking:

- Inspect the source commit.
- Verify its dependencies.
- Check whether its changes are already present in the target branch.
- Identify potential conflicts.

Do not cherry-pick commits without understanding their context.

## 10. Conflict Resolution

When a merge, rebase, cherry-pick, or other operation results in conflicts:

1. Stop and inspect the conflicted files.
2. Identify the source and target changes.
3. Understand the purpose of both implementations.
4. Do not blindly select one side.
5. Do not discard user changes.
6. Resolve only conflicts that are within the approved task scope.

If the correct resolution is unclear, ask the user.

After resolving conflicts:

- Inspect the resulting diff.
- Verify that no intended behavior was lost.
- Run relevant build and tests.
- Report the resolution.

Do not continue an interrupted Git operation without explicit approval if doing so requires an additional history-changing operation.

## 11. Revert and Reset

### 11.1. Revert

Reverting a commit requires explicit approval.

Before reverting:

- Inspect the target commit.
- Understand its effects.
- Check whether subsequent commits depend on it.
- Explain the expected result.

Prefer `git revert` over rewriting shared history when undoing published changes.

### 11.2. Reset

Resetting a branch requires explicit approval.

Commands such as:

```bash
git reset --soft
git reset --mixed
git reset --hard
```

must never be executed without explicit approval.

`git reset --hard` is destructive and may permanently discard uncommitted changes.

Never use reset as a routine cleanup operation.

## 12. Branch Cleanup

Deleting local or remote branches requires explicit approval.

Before deletion:

- Verify the branch name.
- Verify that the branch is no longer needed.
- Check whether its changes have been integrated.
- Check whether it contains unmerged commits.
- Confirm that it does not contain user work that must be preserved.

Do not automatically delete branches after merging a PR.

## 13. Task Completion

After completing a Git-related task, provide a concise report.

Include the relevant information:

- Current branch;
- Branch created or switched, if applicable;
- Files staged;
- Commit hash and message, if created;
- Push result, if performed;
- Pull Request link, if created;
- Merge or rebase result, if performed;
- Remaining uncommitted changes;
- Any unresolved conflicts or issues.

Clearly distinguish between:

- Proposed operations;
- Approved operations;
- Successfully completed operations;
- Operations that were not performed.

Never report an operation as completed unless Git confirms its success.

## 14. Final Principle

Git operations must preserve the user's work and repository history.

When uncertain, inspect first and ask before acting.

Explicit approval is required for every operation that changes repository history, remote state, or the user's working context.