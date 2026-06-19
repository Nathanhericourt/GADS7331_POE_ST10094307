# Feedback Summary
**Student:** Nathan Hericourt - ST10094307  
**Module:** Game Design 3A — GADS7331  
**Project:** Part 2 — LLM-Integrated Puzzle Game (Unity 6 + Ollama)  
**Event:** Game Development Student Meetup  

## Event Description
I attended an in-person game development student meetup at the Goethe-Institut game dev meetup where I demonstrated my Part 2 project — a Unity 6 puzzle game that uses a locally running Ollama LLM to generate contextual hints for the player. I showed a short demo video of the game to two attendees who are not personal acquaintances. The event was selected because it provided a relevant audience of people with a technical and creative background in games and interactive media.

## Attendee Identification
| # | Name | Background |
|---|---|---|
| 1 | Liam | 2nd Year Game Design Student |
| 2 | Anika | 3rd Year Interactive Media Student |

## All Feedback Received
### From Liam (2nd Year Game Design Student)
- The push-block puzzle mechanic was understood immediately — the concept is clear and accessible.
- The Ollama integration running locally inside Unity was seen as impressive and beyond what has been covered in standard modules.
- The hint trigger (approaching the door) was not intuitive — he was not aware he needed to walk up to the door to receive a hint, and initially thought the door was simply the exit.
- He suggested adding a UI tooltip or arrow to communicate the hint mechanic to the player.
- The hint text itself ("Seek warmth from below, not above; align heavy stones with nature's levees for passage through") was appreciated for its cryptic quality, but he felt that players who are very stuck may need a more direct hint if they return multiple times.
- He suggested a graduated hint system where the LLM gives vaguer hints first and more specific ones on repeat visits.
**Direct Quote:**  
*"The Ollama integration was impressive, especially running it locally in Unity. The hint trigger mechanic needs clearer communication to the player."*

### From Anika (3rd Year Interactive Media Student)
- The stone dungeon aesthetic fits the puzzle tone well and creates a coherent visual environment.
- Using an LLM for hints rather than hardcoded text was noted as a more interesting and dynamic design approach.
- The player character (red capsule) was briefly confused with the interactable puzzle cubes since both are basic shapes — she was momentarily unsure which object she was controlling.
- She suggested adding a simple texture, face, or distinguishing feature to the player to separate it visually from the puzzle objects.
- The brown target squares were noted as potentially blending into the stone floor texture at certain camera angles, making them easy to miss.
- She suggested adding a glow effect or visible border around the target squares to make them stand out more clearly.
- Overall she responded positively, saying she would play additional levels if the game were expanded.
**Direct Quote:**  
*"Creative use of Ollama for hints — feels more dynamic than a normal hint system. Visual clarity between the player, the cubes, and the target squares could be improved."*

## Recurring Themes
The following issues were raised by both attendees:
1. **Visual clarity** — Both reviewers noted some confusion around distinguishing game elements from one another (player vs cubes, target squares vs floor).
2. **LLM hint system potential** — Both were impressed by the Ollama integration but felt the hint system could be made smarter or more communicative.

## Initial Reactions While Receiving Feedback
- **Hint trigger not being obvious** — I was surprised by this. I assumed players would naturally explore and walk toward the door, but hearing that it wasn't intuitive made me realise I had designed it from my own knowledge of the system rather than from a fresh player's perspective.
- **Player capsule confusion** — I was not concerned about this during development since I knew which object was the player, but hearing it from someone seeing the game for the first time highlighted a blind spot I had.
- **Positive reception of Ollama** — I was pleased but not entirely surprised. The LLM integration was the part I was most invested in, so it was encouraging to have it acknowledged as a standout feature.
- **Target square visibility** — I agreed with this immediately. I had noticed it myself at certain angles but hadn't prioritised fixing it, so this confirmed it was worth addressing.
