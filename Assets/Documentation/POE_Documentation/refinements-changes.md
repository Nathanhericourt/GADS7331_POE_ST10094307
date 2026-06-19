# Refinements and Changes
**Student:** Nathan Hericourt - ST10094307
**Module:** Game Design 3A — GADS7331  
**Project:** LLM-Integrated Puzzle Game (Unity 6 + Ollama)  

## POE — Development Refinements
### Initial Concept
The original concept was a very small AI dialogue prototype.
After planning, the scope was expanded into a puzzle room using AI-generated hints.

### Model Change
The project initially considered TinyLlama.
After testing and research, phi3:mini was selected because it produced higher quality dialogue and followed prompts more consistently.

### Prompt Chanage
You are an eerie AI guide trapped inside a puzzle cave.
The player is trying to open a locked purple wooden door.
The room contains heavy lava stone cubes and wooden pressure plates.
Give ONE short mysterious hint that nudges the player toward the solution without directly explaining it.
Maximum 15 words.

### Puzzle Scope Reduction
The original design idea involved several puzzle mechanics.
This was reduced to:
- 2 puzzle cubes
- 2 pressure plates
- 1 locked door
This decision kept the project achievable within the available timeframe.

### Input System Issue
During development, Unity generated an input system conflict because the project was using the newer Input System package.
The issue was solved by changing Active Input Handling to **Both** inside Project Settings.

### Movement System Revision
The Rigidbody MovePosition approach created compatibility problems.
The movement system was simplified to use transform.position movement instead.
This improved reliability and reduced debugging time.

### Dialogue Improvements
Initial dialogue responses were too generic.
Additional context and atmospheric wording were added to prompts to improve immersion.

### Trigger Placement Change
The AI trigger was originally placed near the center of the room.
It was later moved closer to the puzzle area to create a more logical interaction flow.

### UI Refinements
The dialogue UI was adjusted to:
- Use larger text
- Remain visible during gameplay
- Improve readability

## Part 3 — Feedback-Driven Refinements
The following changes were made as a direct result of the external feedback received at the game development student meetup.

### Refinement 1: Player Character Visual Identity
**Feedback source:** Anika (3rd Year Interactive Media Student)  
**Feedback received:** The red capsule player was briefly confused with the puzzle cube objects since both are basic geometric shapes. A new player momentarily could not tell which object they were controlling.  
**Change made:** Added a distinguishing visual marker to the player capsule to clearly separate it from the interactable puzzle objects. This ensures a first-time player can immediately identify which object they control without relying solely on colour.  
**Why this was implemented:** This was a low-effort, high-impact change that directly addresses a genuine onboarding confusion raised by an external reviewer.

### Refinement 2: Hint Trigger Communication
**Feedback source:** Liam (2nd Year Game Design Student)  
**Feedback received:** The hint trigger zone near the door was not intuitive. The reviewer did not know to approach the door when stuck and assumed it was simply the exit.  
**Change made:** Added a subtle UI prompt that appears after a short idle period, nudging the player toward the door area if they have not made progress. This communicates the existence of the hint system without directly breaking immersion or handing the player the solution.  
**Why this was implemented:** As the developer I was blind to this issue because I already knew the system existed. External feedback made it clear that the mechanic needed to be communicated rather than discovered by accident.

### Refinement 3: Pressure Plate Visibility
**Feedback source:** Anika (3rd Year Interactive Media Student)
**Feedback received:** The pressure plates blended into the stone floor and were easy to miss from certain camera angles.
**Change made:** Added a contrasting yellow plane beneath each pressure plate to improve visibility and help players identify puzzle objectives more easily.
**Why this was implemented:** This was a simple visual refinement that significantly improved puzzle readability without affecting gameplay systems.

### What Was Not Changed and Why
| Suggestion | Reason Not Implemented |
|---|---|
| Graduated / state-aware hint system | Would require significant changes to OllamaManager, game state tracking, and prompt pipeline — beyond current scope |
