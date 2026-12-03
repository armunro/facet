# Sample AI Agent Configurations for Vellum UI

This directory contains pre-configured prompt guidelines and rule files for popular AI coding assistants. 

Adding the appropriate file to your consuming application repository allows AI agents (like Junie, GitHub Copilot, Cursor, Claude Code, Aider, Codex, etc.) to immediately understand how to implement, style, and structure WPF views with `ARmunro.VellumUI` without wasting tokens or guessing resource names.

---

## Supported AI Providers & Setup

| AI Assistant / Tool | Sample File | Destination in Your Project |
| :--- | :--- | :--- |
| **JetBrains Junie** | [`junie/guidelines.md`](junie/guidelines.md) | `.junie/guidelines.md` |
| **GitHub Copilot** | [`copilot/copilot-instructions.md`](copilot/copilot-instructions.md) | `.github/copilot-instructions.md` |
| **Cursor** | [`cursor/.cursorrules`](cursor/.cursorrules) or [`cursor/vellum-ui.mdc`](cursor/vellum-ui.mdc) | `.cursorrules` or `.cursor/rules/vellum-ui.mdc` |
| **Claude Code** | [`claude/CLAUDE.md`](claude/CLAUDE.md) | `CLAUDE.md` (root directory) |
| **Generic / Aider / Codex** | [`generic/AGENTS.md`](generic/AGENTS.md) | `AGENTS.md` (root directory) |

---

## Quick Setup Instructions

1. Copy the relevant guideline file for your tool into your consuming application's repository at the indicated destination path.
2. Ensure your consuming app has merged the Vellum UI theme dictionary in `App.xaml`:
   ```xml
   <Application.Resources>
       <ResourceDictionary>
           <ResourceDictionary.MergedDictionaries>
               <ResourceDictionary Source="pack://application:,,,/VellumUI;component/Themes/VellumTheme.xaml" />
           </ResourceDictionary.MergedDictionaries>
       </ResourceDictionary>
   </Application.Resources>
   ```
3. Prompt your AI agent to build windows, views, or dashboards using Vellum UI controls and styles.
