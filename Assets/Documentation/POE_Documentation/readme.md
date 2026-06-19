# Local LLM Puzzle Hint System
**Student:** Nathan Hericourt - ST10094307
**Module:** Game Design 3A — GADS7331  

## Project Overview
This prototype demonstrates the integration of a locally hosted large language model inside Unity using Ollama. The project focuses primarily on AI-assisted gameplay through a dynamic hint system rather than delivering a fully polished game experience.

Players must solve a small puzzle by pushing cubes onto pressure plates in order to open a locked door. If the player becomes stuck, they can enter a designated trigger zone near the door which activates the local AI model and generates a contextual hint displayed through the in-game dialogue UI.

## Main Features
- Local LLM integration using Ollama
- AI-generated atmospheric gameplay hints
- Pressure plate puzzle system
- Dynamic dialogue UI (TextMeshPro)
- Trigger-based AI interaction
- Fully offline inference
- Visual player identity marker (added in Part 3 refinement)
- Idle-based hint trigger prompt (added in Part 3 refinement)

## Technologies Used
| Technology | Purpose |
|---|---|
| Unity 6 | Game engine |
| C# | Scripting |
| Ollama | Local LLM inference server |
| Phi3:mini | AI language model |
| TextMeshPro | Dialogue UI rendering |

## Controls
| Action | Input |
|---|---|
| Move | WASD |

## How To Run
### Step 1 — Install Ollama
1. Download Ollama from the official website: https://ollama.com
2. Run the installer.
3. Open Command Prompt and verify the installation.

### Step 2 — Download the Model in Command Prompt
```
ollama run phi3:mini
```
The model will automatically download on first run. Keep the terminal open.

### Step 3 — Launch the Unity Project
1. Open the Unity project in Unity 6.
2. Press **Play**.
3. Use **WASD** to move the player.
4. Push the cubes onto the brown pressure plates to open the door.
5. If stuck, approach the door area to trigger an AI-generated hint.
### The Ollama terminal must remain running in the background while the Unity scene is active.

## AI Integration
Unity communicates with Ollama using HTTP POST requests sent to the local API endpoint:
```
http://localhost:11434/api/generate
```
The OllamaManager script handles the request, receives the generated response, and passes it to the dialogue UI. The model processes all prompts locally — no internet connection is required during gameplay.

## Prompt Engineering
The final prompt used in the project:

> *"You are an eerie AI guide trapped inside a puzzle cave. The player is trying to open a locked purple wooden door. The room contains heavy lava stone cubes and wooden pressure plates. Give ONE short mysterious hint that nudges the player toward the solution without directly explaining it. Maximum 15 words."*

Three prompt iterations were tested before arriving at this version. See `prompts-used.md` for the full prompt development history.

## Hardware Requirements
| Component | Requirement |
|---|---|
| OS | Windows 11 |
| RAM | 8GB minimum, 16GB recommended |
| GPU | Not required (CPU inference supported) |
| Internet | Only required for initial model download |

## Known Limitations
- Local inference can result in a few seconds of latency before the hint appears
- Generated text may occasionally repeat if triggered multiple times
- Weaker hardware may experience longer response times
- The hint system currently gives the same response regardless of puzzle state
- The hint system also uses a static prompt and does not adapt to puzzle progress
- Small local models such as phi3:mini may occasionally produce repetitive or vague responses

## Part 3 Changes (Feedback-Driven)
The following updates were made after external feedback was gathered at a game development student meetup:

- **Player visual identity** — Simple arms and facial features were added to the player capsule after feedback to improve visual clarity and prevent confusion with puzzle cubes
- **Hint trigger communication** — Added an idle-based UI nudge to inform players that approaching the door will generate a hint
- **Pressure plate visibility** - A contrasting yellow plane was added beneath each pressure plate after feedback to improve visibility against the stone floor.

See `refinements-changes.md` for full details.

## Credits
Developed as part of Game Design 3A — GADS7331.

**AI tools used during development:**
- ChatGPT (prompt development assistance)
- Ollama (local inference server)
- Phi3:mini (language model)
