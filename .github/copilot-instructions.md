# GitHub Copilot Instructions for Star Wars - Factions (Continued)

## Mod Overview and Purpose

**Star Wars - Factions (Continued)** is a RimWorld mod that adds classic Star Wars factions, including the Galactic Empire, Rebel Alliance, and various scum and villainy, to the game. This mod is based on the original work by Xen and Jecrell but has been updated to support RimWorld 1.6 and later versions.

## Key Features and Systems

- **Factions:** Adds the Galactic Empire, Rebel Alliance, and other Star Wars factions to RimWorld.
- **XML Integration:** Extensive use of XML files to define new game elements such as apparel, buildings, and damage definitions.
- **Harmony Patching:** Utilizes Harmony for patching existing game code to integrate new factions and features seamlessly.
- **Utility Functions:** Includes utility functions for checking the presence of force powers and lightsabers, as well as mod compatibility checks.
- **World Components:** Implements world components to manage faction interactions, taxes, and other dynamic systems.

## Coding Patterns and Conventions

- **C# Coding Style:** Follows standard C# conventions with consistent naming, formatting, and commenting.
- **XML Structure:** XML files are organized in a clear and modular manner, with separate files for different types of definitions (e.g., apparel, buildings).
- **Harmony Patches:** Patches are named descriptively and are organized into separate classes for clarity and maintainability.
- **Utility Functions:** Utility functions are grouped into static classes and are named to reflect their purpose (e.g., `Utility.AreForcePowersLoaded`).

## XML Integration

The mod extensively uses XML files to define new game elements. Here are some key XML files and their purposes:

- **Apparel Definitions:** Define new apparel items for the Star Wars factions.
- **Building Definitions:** Define new buildings specific to the Star Wars factions.
- **Damage Definitions:** Define new damage types and maneuvers used in faction interactions.

## Harmony Patching

Harmony is used to patch existing game code to integrate new factions and features. Key patches include:

- **Planet Name Generation:** Patches the planet name generation system to include Star Wars-themed names.
- **Faction Interactions:** Patches the faction interaction system to include new factions and their behaviors.
- **Tax and Trade:** Patches the tax and trade systems to include faction-specific interactions.

## Suggestions for Copilot

### General Suggestions

- **Use Descriptive Names:** When suggesting code or XML elements, use descriptive names that clearly convey their purpose and function.
- **Consistent Formatting:** Ensure that suggested code and XML align with the existing coding and formatting standards of the mod.
- **Modular Design:** Suggest code and XML that is organized in a modular manner, making it easy to maintain and extend.

### C# Suggestions

- **Utility Functions:** Suggest utility functions for common tasks, such as checking for the presence of specific assets or mod compatibility.
- **Harmony Patches:** Suggest Harmony patches for existing game code, ensuring that the patches are well-named and organized.
- **World Components:** Suggest world components for managing faction-specific interactions and dynamics.

### XML Suggestions

- **Apparel Definitions:** Suggest new apparel definitions that fit the Star Wars theme and are consistent with the existing XML structure.
- **Building Definitions:** Suggest new building definitions that fit the Star Wars theme and are consistent with the existing XML structure.
- **Damage Definitions:** Suggest new damage definitions and maneuvers that fit the Star Wars theme and are consistent with the existing XML structure.

By following these guidelines, you can contribute effectively to the Star Wars - Factions (Continued) mod, ensuring that your contributions align with the existing coding and design patterns.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

