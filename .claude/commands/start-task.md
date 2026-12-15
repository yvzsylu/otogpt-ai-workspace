---
description: Start a task from a feature's tasks.md (e.g. /start-task T02)
argument-hint: <task-id> [feature]
---
Start task $ARGUMENTS (default feature: maintenance-reminders).

1. Read AGENTS.md, docs/features/<feature>/spec.md, tasks.md and test-plan.md. Check that the task's dependencies are done.
2. Use the **planner** agent to write the plan. If the task has a 🧑 gate, show the plan and STOP until I approve.
3. Create the branch `feat/<feature-short>-<task-id>-<slug>` in the right repo under repos/.
4. Use the **test-writer** agent to add failing tests for the task's ACs.
5. Implement with the matching dev agent (backend-dev / mobile-dev / admin-dev) until all checks pass.
6. Run the **reviewer** agent; fix blockers and majors; re-run until clean.
7. Update the task status in tasks.md, and print the handoff block. Do not push or open a PR until I confirm.
