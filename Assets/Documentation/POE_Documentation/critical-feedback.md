# Critical Engagement with Feedback
**Student:** Nathan Hericourt - ST10094307  
**Module:** Game Design 3A — GADS7331  
**Project:** Part 2 — LLM-Integrated Puzzle Game (Unity 6 + Ollama)  

## What Did I Expect?
Before attending the meetup, I expected most of the feedback to focus on the technical side of the project — specifically the Ollama integration and whether the local LLM concept made sense to someone seeing it for the first time. Since the main goal of Part 2 was demonstrating AI integration rather than building a polished game, I assumed reviewers would be most curious about how the hint system worked under the hood.

I also expected some criticism around the visual quality of the prototype. Because the project prioritised functionality over aesthetics, I knew the placeholder assets — the red capsule player, basic cube objects, and simple stone environment — would draw attention. I anticipated someone pointing out that it did not look like a finished game.

What I did not expect was feedback about the intuitiveness of the hint trigger itself. I assumed players would naturally explore the room and walk toward the door when stuck, but I had not considered that someone with no prior knowledge of the system would have no reason to know that approaching the door would trigger anything at all.

## What Surprised Me?
The most unexpected piece of feedback came from Liam, who mentioned that he did not realise the door was an interactive hint trigger — he assumed it was simply the exit. This surprised me because the trigger felt obvious to me as the developer. It highlighted a classic case of the "curse of knowledge" — I had built the system and therefore could not see it through fresh eyes.

Anika's comment about the player capsule being briefly confused with the puzzle cubes also caught me off guard. Since the player is red and the cubes are a different colour, I assumed the distinction was clear. But hearing that the lack of any character-like features caused even a moment of confusion made me realise that colour alone is not enough to communicate "this is you" to a new player.

Interestingly, neither reviewer criticised the latency of the Ollama responses or the fact that the model runs locally. I had identified slow inference as a known risk in my Ollama integration plan and expected it to be raised. The fact that both reviewers responded positively to the LLM concept itself — and focused more on design and UX — was genuinely encouraging.

## What Did I Choose to Implement?
Based on the feedback, I identified two refinements that were both feasible and meaningful within the scope of this project:

**1. Improved visual distinction for the player character**  
Anika's feedback about confusing the player with the puzzle objects was valid and easy to address. Adding a simple texture or visual marker to the player capsule requires minimal technical work and meaningfully improves player onboarding.

**2. Clearer hint trigger communication**  
Liam's feedback about not knowing to approach the door was the most impactful critique I received. I plan to add a subtle UI prompt or visual indicator near the door that activates after a short idle period, guiding the player toward the hint trigger without breaking immersion.

**3. Presure plate visibility**
Anika suggested making the pressure plates more visible. Rather than adding post-processing effects, I chose to add a contrasting yellow plane beneath each pressure plate. This achieved the same gameplay goal while keeping the project technically simple.

## What Did I Choose Not to Implement?
**Graduated hint difficulty / state-aware prompting**  
Both reviewers suggested making the hint system smarter — either scaling hint specificity based on how many times the player asks, or passing game state into the prompt so Ollama knows which cubes have been moved. While this is an excellent idea in principle, implementing it within the current timeframe would require significant changes to the OllamaManager script, the game state tracking system, and the prompt engineering pipeline. This feedback is noted as a strong direction for future development but falls outside the feasible scope of this refinement cycle.

**Glow effect on target pressure plates**  
Anika suggested adding a glow or visible border to the brown pressure plates to improve visibility. While I agree the plates can be hard to spot at certain camera angles. This refinement was considered lower priority than player readability and hint accessibility, and adding one purely for this effect would introduce unnecessary complexity. A simpler colour or emissive material adjustment could partially address this and is considered a low-priority refinement. Therefor to make up for this a simple yellow plane was placed onder the pressure plates to highlight them a bit more.

## Evaluation of Feasibility
The two refinements I chose to implement — player visual identity and hint trigger communication — are both achievable within Unity 6 without requiring changes to the Ollama pipeline or core game systems. They address genuine usability issues raised by first-time viewers and align with the project's goal of demonstrating a functional and accessible LLM-integrated prototype.

The suggestions I did not implement — state-aware prompting and post-processing effects — would require either significant additional scripting or infrastructure changes that go beyond what is realistic in this phase.

## Final Judgement
This feedback session reinforced that the technical foundation of the project is solid. Both reviewers responded positively to the Ollama integration, which was the core deliverable of Part 2. The criticisms I received were focused on player communication and visual clarity — areas that are genuinely worth improving and that I had partially overlooked due to my familiarity with the system.

The experience of presenting to people outside my immediate circle and receiving unfiltered reactions was valuable. It made clear that designing for yourself and designing for a new player are very different challenges, and that even a technically successful project can create confusion if the UX layer is underdeveloped. This is something I will carry forward into future projects, particularly when working with AI-driven systems where the mechanics are not immediately visible to the player.
