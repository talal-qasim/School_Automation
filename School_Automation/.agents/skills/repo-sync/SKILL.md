---
name: repo-sync
description: Use when the user says sync context, update memory bank, refresh your memory, scan the project, or after a major feature is merged.
---

# Skill Protocol — Synchronizing Repository Context

Follow this procedure when requested to sync, refresh, or update the memory bank with the repository state.

---

## 🛠️ Step 1 — Full Repository Directory Scan
Iterate through the `School_Automation/` root workspace to locate any newly added Windows (`.xaml` and `.xaml.cs` pairs), Helper/Utility classes, or updated assets.

## 🔎 Step 2 — Compare Against Feature Map
Cross-examine active files with listings inside [feature-map.md](file:///d:/C%23/School_Automation/School_Automation/memory-bank/feature-map.md). Highlight any newly identified pages, features, or data connectors.

## ✍️ Step 3 — Register Missing Features
Append new features to [feature-map.md](../../../memory-bank/feature-map.md). For schema/column changes, update [.agents/rules/03-database-architecture.md](../../rules/03-database-architecture.md) first — do not recreate `database_schema.md`.

## 🎨 Step 4 — Extract New Design Patterns
If a new feature implements a unique grid layout, control binding structure, or custom styling resource, copy its XAML and C# syntax into [ui-patterns.md](file:///d:/C%23/School_Automation/School_Automation/memory-bank/ui-patterns.md) for future reuse.

## 📣 Step 5 — Report Sync Outcome
Present a concise summary to the user outlining what changed, which memory bank files were updated, and any new design patterns discovered.
